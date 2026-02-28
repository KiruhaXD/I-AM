using UnityEngine;
using UnityEngine.UI;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] Camera _headCamera;

    [SerializeField] float _distanceInteract = 10f;

    [SerializeField] Image _interactionUI;

    private void Update()
    {
        InteractionRay();
    }

    public void InteractionRay() 
    {
        Ray ray = _headCamera.ViewportPointToRay(Vector3.one / 2f);

        RaycastHit hit;

        bool hitSomething = false;

        if (Physics.Raycast(ray, out hit, _distanceInteract))
        {
            IInteract interactable = hit.collider.GetComponent<IInteract>();

            if (interactable != null) 
            {
                hitSomething = true;
                interactable.Interact();
            }
        }

        _interactionUI.gameObject.SetActive(hitSomething);
    }
}
