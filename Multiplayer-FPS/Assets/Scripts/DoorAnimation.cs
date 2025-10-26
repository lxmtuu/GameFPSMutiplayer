using UnityEngine;

[RequireComponent(typeof(Animator))]

public class DoorAnimation : MonoBehaviour {

    [SerializeField]
    private float minPosY = 2.74f;
    [SerializeField]
    private float maxPosY = 5.9f;

    private Animator animator;
    private float posx;
    private float posz;

    /// <summary>
    /// Start được gọi trên khung khi một tập lệnh được bật ngay trước khi
    /// bất kỳ phương thức Update nào được gọi lần đầu tiên.
    /// </summary>
    void Start() {
        animator = GetComponent<Animator>();
        posx = transform.position.x;
        posz = transform.position.z;
    }

    /// <summary>
    /// Bản cập nhật được gọi ở mọi khung hình nếu MonoBehaviour được bật.
    /// </summary>
    void Update() {
        transform.position = new Vector3(posx, Mathf.Clamp(transform.position.y, minPosY, maxPosY), posz);
    }

    /// <summary>
    /// OnTriggerStay được gọi một lần mỗi khung hình cho mỗi Collider khác
    /// chạm vào bộ kích hoạt.
    /// </summary>
    /// <param name="other">Máy va chạm khác có liên quan đến vụ va chạm này.</param>
    void OnTriggerStay(Collider other) {
        if (other.gameObject.tag == "Player") {
            animator.SetBool("Trigger", true);
        }
    }

    /// <summary>
    /// OnTriggerExit được gọi khi Collider kia ngừng chạm vào bộ kích hoạt.
    /// </summary>
    /// <param name="other">Máy va chạm khác có liên quan đến vụ va chạm này.</param>
    void OnTriggerExit(Collider other) {
        if (other.gameObject.tag == "Player") {
            animator.SetBool("Trigger", false);
        }
    }

}
