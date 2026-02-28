using UnityEngine;

public class PlayerGravity : MonoBehaviour
{
    [SerializeField] CharacterController _characterController;

    [SerializeField] Transform _groundCheck;
    [SerializeField] float _groundDistance = 0.4f;
    [SerializeField] LayerMask _groundMask;

    bool isGrounded = false;

    float _gravity = -9.81f;

    Vector3 _velocity;

    private void Update()
    {
        CheckGravity();
    }

    public void CheckGravity() 
    {
        isGrounded = Physics.CheckSphere(_groundCheck.position, _groundDistance, _groundMask);

        if (isGrounded && _velocity.y < 0) 
        {
            _velocity.y = -2f;
        }

        _velocity.y += _gravity * Time.deltaTime;

        _characterController.Move(_velocity * Time.deltaTime);
    }
}
