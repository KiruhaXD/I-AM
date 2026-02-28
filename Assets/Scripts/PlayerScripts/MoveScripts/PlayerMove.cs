using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] CharacterController _characterController;

    [SerializeField] float _moveSpeed = 2.5f;

    [SerializeField] AudioSource _audioWalk;

    private void Update()
    {
        Move();
    }

    public void Move()
    {
        float hor = Input.GetAxis("Horizontal");
        float ver = Input.GetAxis("Vertical");

        Vector3 move = transform.TransformDirection(new Vector3(hor, 0f, ver));

        _characterController.Move(move * _moveSpeed * Time.deltaTime);

        if (hor > 0 || hor < 0 || ver > 0 || ver < 0) 
        {
            if (_audioWalk.isPlaying) return;

            _audioWalk.Play();
        }

        else 
            _audioWalk.Stop();


    }
}
