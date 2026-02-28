using UnityEngine;

public class TriggerForRoomFive : Triggers
{
    [SerializeField] VignetteEffect _vignetteEffect;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _doorAnimator.SetBool("isOpen", false);

            _vignetteEffect.on = false;
        }
    }
}
