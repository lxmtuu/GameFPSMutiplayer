using Photon.Pun;
using UnityEngine;

public class TpsGun : MonoBehaviourPunCallbacks, IPunObservable {

    [Tooltip("Số tỷ lệ để thay đổi vị trí cục bộ Y của súng Tps khi góc ngắm thay đổi.")]
    [SerializeField]
    private float localPositionYScale = 0.007f;
    [SerializeField]
    private ParticleSystem gunParticles;
    [SerializeField]
    private AudioSource gunAudio;
    [SerializeField]
    private FpsGun fpsGun;
    [SerializeField]
    private Animator animator;

    private float timer;
    private Vector3 localPosition;
    private Quaternion localRotation;
    private float smoothing = 2.0f;
    private float defaultLocalPositionY;

    /// <summary>
    /// Bắt đầu được gọi trên khung khi một tập lệnh được kích hoạt ngay trước
    /// bất kỳ phương thức Cập nhật nào cũng được gọi lần đầu tiên.
    /// </summary>
    void Start() {
        if (photonView.IsMine) {
            defaultLocalPositionY = transform.localPosition.y;
        } else {
            localPosition = transform.localPosition;
            localRotation = transform.localRotation;
        }
    }

    /// <summary>
    /// Bản cập nhật được gọi ở mọi khung hình nếu MonoBehaviour được bật.
    /// </summary>
    void Update() {
        if (photonView.IsMine) {
            transform.rotation = fpsGun.transform.rotation;
        }
    }

    /// <summary>
    /// LateUpdate được gọi ở mọi khung hình nếu Hành vi được bật.
    /// Nó được gọi sau khi tất cả các hàm Cập nhật đã được gọi.
    /// </summary>
    void LateUpdate() {
        if (photonView.IsMine) {
            float deltaEulerAngle = 0f;
            if (transform.eulerAngles.x > 180) {
                deltaEulerAngle = 360 - transform.eulerAngles.x;
            } else {
                deltaEulerAngle = -transform.eulerAngles.x;
            }
            transform.localPosition = new Vector3(
                transform.localPosition.x,
                defaultLocalPositionY + deltaEulerAngle * localPositionYScale,
                transform.localPosition.z
            );
        } else {
            transform.localPosition = Vector3.Lerp(transform.localPosition, localPosition, Time.deltaTime * smoothing);
            transform.localRotation = Quaternion.Lerp(transform.localRotation, localRotation, Time.deltaTime * smoothing);
        }
    }

    /// <summary>
    /// Hàm public để gọi RPC shoot.
    /// </summary>
    public void RPCShoot() {
        if (photonView.IsMine) {
            photonView.RPC("Shoot", RpcTarget.All);
        }
    }

    /// <summary>
    /// Chức năng RPC để bắn một lần.
    /// </summary>
    [PunRPC]
    void Shoot() {
        gunAudio.Play();
        if (!photonView.IsMine) {
            if (gunParticles.isPlaying) {
                gunParticles.Stop();
            }
            gunParticles.Play();
        }
    }

    /// <summary>
    /// Được sử dụng để tùy chỉnh việc đồng bộ hóa các biến trong một tập lệnh được theo dõi bởi chế độ xem mạng photon.
    /// </summary>
    /// <param name="stream">The network bit stream.</param>
    /// <param name="info">The network message information.</param>
    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info) {
        if (stream.IsWriting) {
            stream.SendNext(transform.localPosition);
            stream.SendNext(transform.localRotation);
        } else {
            localPosition = (Vector3)stream.ReceiveNext();
            localRotation = (Quaternion)stream.ReceiveNext();
        }
    }

}
