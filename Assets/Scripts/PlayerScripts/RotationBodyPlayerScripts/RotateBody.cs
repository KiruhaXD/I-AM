using UnityEngine;

public class RotateBody : MonoBehaviour
{
    [SerializeField] Transform _bodyPlayer;

    float xRotation;

    [SerializeField] float _mouseSensivity = 400f;

    private void Update()
    {
        Rotate();
    }

    public void Rotate() 
    {
        float mouseX = Input.GetAxis("Mouse X") * _mouseSensivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * _mouseSensivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -60f, 60f);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        _bodyPlayer.Rotate(Vector3.up * mouseX);
    }
}
