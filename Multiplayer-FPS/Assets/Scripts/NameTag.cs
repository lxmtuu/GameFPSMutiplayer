using Photon.Pun;
using UnityEngine;
using UnityEngine.UI;

public class NameTag : MonoBehaviourPunCallbacks {

    [HideInInspector]
    public Transform target = null;

    [SerializeField]
    private Text nameText;

    /// <summary>
    /// Start được gọi trên khung khi một tập lệnh được bật ngay trước khi
    /// bất kỳ phương thức Update nào được gọi lần đầu tiên.
    /// </summary>
    void Start() {
        if (photonView.IsMine) {
            photonView.RPC("SetName", RpcTarget.All, PhotonNetwork.NickName);
        } else {
            SetName(photonView.Owner.NickName);
        }
    }

    /// <summary>
    /// Bản cập nhật được gọi ở mọi khung hình nếu MonoBehaviour được bật.
    /// </summary>
    void Update() {
        if (target != null) {
            Vector3 lookAtVec = transform.position + (transform.position - target.position);
            transform.LookAt(lookAtVec, Vector3.up);
        }
    }

    /// <summary>
    /// Chức năng RPC để thiết lập thẻ tên người chơi.
    /// </summary>
    [PunRPC]
    void SetName(string name) {
        nameText.text = name;
    }

}
