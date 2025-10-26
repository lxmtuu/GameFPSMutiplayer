using UnityEngine;

public class CameraRotation : MonoBehaviour {

    [SerializeField]
    private Transform lookPoint;
    [SerializeField]
    private float rotateSpeed = 12f;

    /// <summary>
    /// Bản cập nhật được gọi ở mọi khung hình nếu MonoBehaviour được bật.
    /// </summary>
    void Update() {
        transform.RotateAround(lookPoint.position, Vector3.up, rotateSpeed * Time.deltaTime);
        transform.LookAt(lookPoint, Vector3.up);
    }

}
