using UnityEngine;

public class ItemInteract : MonoBehaviour, IInteract
{
    [SerializeField] Animator _doorAnimator;

    [SerializeField] AudioSource _audioPickUpItem;

    public void Interact() 
    {
        if (Input.GetKeyDown(KeyCode.E)) 
        {
            gameObject.SetActive(false);
            _doorAnimator.SetBool("isOpen", true);

            _audioPickUpItem.Play();
        }

    }
}
