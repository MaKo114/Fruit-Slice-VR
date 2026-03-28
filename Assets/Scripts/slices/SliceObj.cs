using UnityEngine;
using EzySlice;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;


public class SliceObj : MonoBehaviour
{
    //public Transform planeDebug;
    //public GameObject target;
    public SliceEffect sliceEffect;
    public Transform startSlicePoint;
    public Transform endSlicePoint;
    public VelocityEstimator velocityEstimator;
    public LayerMask sliceableLayer;
    private const float SwipeVelocityThreshold = 1.5f;
    private float swipeCooldown = 0f;
    private HapticImpulsePlayer hapticPlayer;

    public Material crossSectionMaterial;
    public float cutForce = 1000;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        velocityEstimator.BeginEstimatingVelocity();
        hapticPlayer = GetComponentInParent<HapticImpulsePlayer>();
    }

    // Update is called once per frame
    void Update()
    {
        swipeCooldown -= Time.deltaTime;

        float velocity = velocityEstimator.GetVelocityEstimate().magnitude;

        if (velocity > SwipeVelocityThreshold)
        {
            Vector3 dir = endSlicePoint.position - startSlicePoint.position;
            float dist = dir.magnitude;

            // ✅ ตรวจทุก object ตลอดเส้นดาบ ไม่ใช่แค่ตัวแรก
            RaycastHit[] hits = Physics.RaycastAll(
                startSlicePoint.position,
                dir.normalized,
                dist,
                sliceableLayer
            );

            foreach (RaycastHit hit in hits)
                Slice(hit.transform.gameObject);

            if (swipeCooldown <= 0f)
            {
                AudioManager.Instance.PlaySwipe();
                swipeCooldown = 0.3f;
            }
        }
    }



    public void Slice(GameObject target)
    {
        // SkinMenuButton
        SkinMenuButton skinMenuBtn = target.GetComponentInParent<SkinMenuButton>();
        if (skinMenuBtn != null)
        {
            AudioManager.Instance.PlayButtonSlice();
            skinMenuBtn.OpenSkinSelector();
            return;
        }

        // start_btn
        if (target.CompareTag("start_btn") || target.transform.root.CompareTag("start_btn"))
        {
            StartButton btn = target.GetComponentInParent<StartButton>();
            AudioManager.Instance.PlayButtonSlice();
            GameManager.Instance.HideStartUI();
            SummaryUI.Instance.Hide();
            GameManager.Instance.SelectModeAndStart(btn != null ? (int)btn.targetMode : 0);
            return;
        }


        // SkinButton
        SkinButton skinBtn = target.GetComponentInParent<SkinButton>();
        if (skinBtn != null)
        {
            AudioManager.Instance.PlayButtonSlice();
            skinBtn.SelectSkin();
            return;
        }

        QuitButton quitBtn = target.GetComponentInParent<QuitButton>();
        if (quitBtn != null)
        {
            AudioManager.Instance.PlayButtonSlice();

            // ถ้ามี menuUI wire อยู่ = BackButton, ถ้าไม่มี = ExitBtn
            if (quitBtn.menuUI != null)
                quitBtn.BackToMenu();
            else
                quitBtn.Quit();

            return;
        }


        // Fix: ป้องกันการตัดซ้ำ
        SliceableObject sliceable = target.GetComponent<SliceableObject>();
        if (sliceable != null && !sliceable.TryMarkSliced()) return;

        Vector3 velocity = velocityEstimator.GetVelocityEstimate();
        Vector3 planeNormal = Vector3.Cross(endSlicePoint.position - startSlicePoint.position, velocity);
        if (planeNormal == Vector3.zero) return;
        planeNormal.Normalize();

        SlicedHull hull = target.Slice(endSlicePoint.position, planeNormal);

        if (hull != null)
        {
            if (target.CompareTag("fruit") || target.CompareTag("icefruit"))
            {
                bool isIce = target.CompareTag("icefruit");
                Vector3 hitPos = target.transform.position;

                GameObject upperHull = hull.CreateUpperHull(target, crossSectionMaterial);
                SetupSlicedComponent(upperHull);
                GameObject lowerHull = hull.CreateLowerHull(target, crossSectionMaterial);
                SetupSlicedComponent(lowerHull);

                PooledFruit pooled = target.GetComponent<PooledFruit>();
                if (pooled != null)
                    pooled.ReturnToPool();
                else
                    Destroy(target);

                Destroy(upperHull, 0.5f);
                Destroy(lowerHull, 0.5f);

                if (isIce)
                {
                    IceSlowEffect.Instance.TriggerIceEffect(hitPos);
                    AudioManager.Instance.PlayIceSlice();
                    Vibrate(0.4f, 0.2f);
                }
                else
                {
                    sliceEffect?.PlayFruitEffect(hitPos);
                    AudioManager.Instance.PlayFruitSlice();
                    Vibrate(0.5f, 0.1f);

                }
                int points = sliceable != null ? sliceable.scoreValue : 1;
                ScoreManager.Instance.AddScore(points);

            }
            else if (target.CompareTag("bomb"))
            {
                Vector3 hitPos = target.transform.position;

                // หยุดเสียง fuse ก่อน destroy
                BombFuse fuse = target.GetComponent<BombFuse>();
                fuse?.StopFuse();

                PooledFruit pooled = target.GetComponent<PooledFruit>();
                if (pooled != null)
                    pooled.ReturnToPool();
                else
                    Destroy(target);
                sliceEffect?.PlayBombEffect(hitPos);
                AudioManager.Instance.PlayBombExplode();
                Vibrate(1.0f, 0.4f);
                GameManager.Instance.OnBombHit();
            }

        }

    }


    public void SetupSlicedComponent(GameObject slicedObject)
    {
        Rigidbody rb = slicedObject.AddComponent<Rigidbody>();
        slicedObject.AddComponent<SphereCollider>();
        rb.AddExplosionForce(cutForce, slicedObject.transform.position, 1);
    }
    private void Vibrate(float amplitude, float duration)
    {
        hapticPlayer?.SendHapticImpulse(amplitude, duration);
    }

}