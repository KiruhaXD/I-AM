using UnityEngine;

public class TriggerForRoomOne : Triggers
{
    [SerializeField] TraceEdgesEffect _traceEdgesEffect;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) 
        {
            _doorAnimator.SetBool("isOpen", false);

            _traceEdgesEffect.on = false;
        }
    }
}
