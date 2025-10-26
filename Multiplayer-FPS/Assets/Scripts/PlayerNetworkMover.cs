using Photon.Pun;
using UnityEngine;
using UnityStandardAssets.CrossPlatformInput;
using UnityStandardAssets.Characters.FirstPerson;
using System.Collections;

[RequireComponent(typeof(FirstPersonController))]

public class PlayerNetworkMover : MonoBehaviourPunCallbacks, IPunObservable {

    [SerializeField]
    private Animator animator;
    [SerializeField]
    private GameObject cameraObject;
    [SerializeField]
    private GameObject gunObject;
    [SerializeField]
    private GameObject playerObject;
    [SerializeField]
    private NameTag nameTag;

    private Vector3 position;
    private Quaternion rotation;
    private bool jump;
    private float smoothing = 10.0f;

    /// <summary>
    /// Di chuyển các đối tượng trò chơi sang một layer khác.
    /// </summary>
    void MoveToLayer(GameObject gameObject, int layer) {
        gameObject.layer = layer;
        foreach(Transform child in gameObject.transform) {
            MoveToLayer(child.gameObject, layer);
        }
    }

    /// <summary>
    /// Awake được gọi khi phiên bản script đang được tải.
    /// </summary>
    void Awake() {
        // FirstPersonController script require cameraObject to be active in its Start function.
        if (photonView.IsMine) {
            cameraObject.SetActive(true);
        }
    }

    /// <summary>
    /// Bắt đầu được gọi trên khung khi một tập lệnh được kích hoạt ngay trước
    /// bất kỳ phương thức Cập nhật nào cũng được gọi lần đầu tiên.
    /// </summary>
    void Start() {
        if (photonView.IsMine) {
            GetComponent<FirstPersonController>().enabled = true;
            MoveToLayer(gunObject, LayerMask.NameToLayer("Hidden"));
            MoveToLayer(playerObject, LayerMask.NameToLayer("Hidden"));
            // Đặt mục tiêu thẻ tên của người chơi khác thành mục tiêu chuyển đổi thẻ tên của người chơi này.
            GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
            foreach (GameObject player in players) {
                player.GetComponentInChildren<NameTag>().target = nameTag.transform;
            }
        } else {
            position = transform.position;
            rotation = transform.rotation;
            // Đặt mục tiêu thẻ tên của người chơi này thành mục tiêu của người chơi khác.
            GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
            foreach (GameObject player in players) {
                if (player != gameObject) {
                    nameTag.target = player.GetComponentInChildren<NameTag>().target;
                    break;
                }
            }
        }
    }

    /// <summary>
    /// Bản cập nhật được gọi ở mọi khung hình nếu MonoBehaviour được bật.
    /// </summary>
    void Update() {
        if (!photonView.IsMine) {
            transform.position = Vector3.Lerp(transform.position, position, Time.deltaTime * smoothing);
            transform.rotation = Quaternion.Lerp(transform.rotation, rotation, Time.deltaTime * smoothing);
        }
    }

    /// <summary>
    /// Hàm này được gọi ở mọi khung hình có tốc độ khung hình cố định nếu MonoBehaviour được bật.
    /// </summary>
    void FixedUpdate() {
        if (photonView.IsMine) {
            animator.SetFloat("Horizontal", CrossPlatformInputManager.GetAxis("Horizontal"));
            animator.SetFloat("Vertical", CrossPlatformInputManager.GetAxis("Vertical"));
            if (CrossPlatformInputManager.GetButtonDown("Jump")) {
                animator.SetTrigger("IsJumping");
            }
            animator.SetBool("Running", Input.GetKey(KeyCode.LeftShift));
        }
    }

    /// <summary>
    /// Được sử dụng để tùy chỉnh việc đồng bộ hóa các biến trong một tập lệnh được theo dõi bởi chế độ xem mạng photon.
    /// </summary>
    /// <param name="stream">Luồng bit mạng.</param>
    /// <param name="info">Thông tin tin nhắn mạng.</param>
    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info) {
        if (stream.IsWriting) {
            stream.SendNext(transform.position);
            stream.SendNext(transform.rotation);
        } else {
            position = (Vector3)stream.ReceiveNext();
            rotation = (Quaternion)stream.ReceiveNext();
        }
    }

}
