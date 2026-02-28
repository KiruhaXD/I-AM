using UnityEngine;

public class TriggerForRoomTwo : Triggers
{
    [SerializeField] PosterizeEffect _posterizeEffect;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _doorAnimator.SetBool("isOpen", false);

            _posterizeEffect.on = false;
        }
    }
}
