using UnityEngine;

public class TriggerForRoomThree : Triggers
{
    [SerializeField] ScanlinesEffect _scanlinesEffect;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _doorAnimator.SetBool("isOpen", false);

            _scanlinesEffect.on = false;
        }
    }
}

