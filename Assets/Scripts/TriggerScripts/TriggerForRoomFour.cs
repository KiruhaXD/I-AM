using UnityEngine;

public class TriggerForRoomFour : Triggers
{
    [SerializeField] SlicesEffect _slicesEffect;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _doorAnimator.SetBool("isOpen", false);

            _slicesEffect.on = false;
        }
    }
}
