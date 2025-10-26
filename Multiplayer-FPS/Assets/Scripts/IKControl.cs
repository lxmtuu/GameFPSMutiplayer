using UnityEngine;

[RequireComponent(typeof(Animator))]

public class IKControl : MonoBehaviour {

    [SerializeField]
    private bool ikActive = false;
    [SerializeField]
    private Transform rightHandObj = null;
    [SerializeField]
    private Transform leftHandObj = null;
    [SerializeField]
    private Transform rightElbowObj = null;
    [SerializeField]
    private Transform leftElbowObj = null;
    [SerializeField]
    private Transform lookObj = null;

    private Animator animator;

    /// <summary>
    /// Start được gọi trên khung khi một tập lệnh được bật ngay trước khi
    /// bất kỳ phương thức Update nào được gọi lần đầu tiên.
    /// </summary>
    void Start() {
        animator = GetComponent<Animator>();
    }

    /// <summary>
    /// Gọi lại để thiết lập hoạt ảnh IK (động học ngược).
    /// </summary>
    /// <param name="layerIndex">Chỉ mục của lớp mà trình giải IK được gọi đến.</param>
    void OnAnimatorIK(int layerIndex) {
        // Nếu UK đang hoạt động, hãy đặt vị trí và hướng xoay trực tiếp đến mục tiêu.
        // Nếu UK không hoạt động, hãy đặt vị trí và hướng xoay của tay và đầu trở lại vị trí ban đầu.
        if (ikActive) {
            // Đặt vị trí mục tiêu nhìn, nếu đã được chỉ định.
            if (lookObj != null) {
                animator.SetLookAtWeight(1);
                animator.SetLookAtPosition(lookObj.position);
            }
            // Đặt vị trí mục tiêu bên phải và chế độ xoay, nếu đã được chỉ định.
            if (rightHandObj != null) {
                animator.SetIKPositionWeight(AvatarIKGoal.RightHand, 1);
                animator.SetIKRotationWeight(AvatarIKGoal.RightHand, 1);
                animator.SetIKPosition(AvatarIKGoal.RightHand, rightHandObj.position);
                animator.SetIKRotation(AvatarIKGoal.RightHand, rightHandObj.rotation);
            }
            // Đặt vị trí mục tiêu bên trái và chế độ xoay, nếu đã được chỉ định.
            if (leftHandObj != null) {
                animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, 1);
                animator.SetIKRotationWeight(AvatarIKGoal.LeftHand, 1);
                animator.SetIKPosition(AvatarIKGoal.LeftHand, leftHandObj.position);
                animator.SetIKRotation(AvatarIKGoal.LeftHand, leftHandObj.rotation);
            }
            // Đặt vị trí mục tiêu và xoay khuỷu tay phải, nếu đã được chỉ định.
            if (rightElbowObj != null) {
                animator.SetIKHintPositionWeight(AvatarIKHint.RightElbow, 1);
                animator.SetIKHintPosition(AvatarIKHint.RightElbow, rightElbowObj.position);
            }
            // Đặt vị trí mục tiêu và vòng quay của khuỷu tay trái, nếu đã được chỉ định.
            if (leftElbowObj != null) {
                animator.SetIKHintPositionWeight(AvatarIKHint.LeftElbow, 1);
                animator.SetIKHintPosition(AvatarIKHint.LeftElbow, leftElbowObj.position);
            }
        } else {
            animator.SetIKPositionWeight(AvatarIKGoal.RightHand, 0);
            animator.SetIKRotationWeight(AvatarIKGoal.RightHand, 0);
            animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, 0);
            animator.SetIKRotationWeight(AvatarIKGoal.LeftHand, 0);
            animator.SetIKHintPositionWeight(AvatarIKHint.RightElbow, 0);
            animator.SetIKHintPositionWeight(AvatarIKHint.LeftElbow, 0);
            animator.SetLookAtWeight(0);
        }
    }

}
