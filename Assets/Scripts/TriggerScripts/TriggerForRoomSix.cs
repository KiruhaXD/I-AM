using UnityEngine;

public class TriggerForRoomSix : Triggers
{
    [SerializeField] PixcelateEffect _pixcelateEffect;

    [SerializeField] GameObject[] _offObjectsAfterTriggerEnter;

    [SerializeField] GameObject _onObjectWallAfterTriggerEnter;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _doorAnimator.SetBool("isOpen", false);

            _pixcelateEffect.on = false;

            foreach(GameObject gameObject in _offObjectsAfterTriggerEnter)
                gameObject.SetActive(false);

            _onObjectWallAfterTriggerEnter.SetActive(true);
        }
    }
}
