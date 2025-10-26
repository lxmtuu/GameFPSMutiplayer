using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]

public class ImpactLifeCycle : MonoBehaviour {

    [SerializeField]
    private float lifespan = 1.5f;

    private ParticleSystem particleEffect;

    /// <summary>
    /// Start được gọi trên khung khi một tập lệnh được bật ngay trước khi
    /// bất kỳ phương thức Update nào được gọi lần đầu tiên.
    /// </summary>
    void Start() {
        GetComponent<ParticleSystem>().Play();
        Destroy(gameObject, lifespan);
    }

}
