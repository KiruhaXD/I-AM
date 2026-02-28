using UnityEngine;

public class LevitationItems : MonoBehaviour
{
    [SerializeField] float hoverHeight = 2f; // высота левитации
    [SerializeField] float hoverForce = 12f; // сила левитации
    [SerializeField] float spinTorque = 5f; // крутящий момент

    [SerializeField] Rigidbody _rbItem;

    private void FixedUpdate()
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position, Vector3.down, out hit, hoverHeight)) 
        {
            float distanceRatio = 1f - (hit.distance / hoverHeight);
            Vector3 liftForce = Vector3.up * hoverForce * distanceRatio;
            _rbItem.AddForce(liftForce, ForceMode.Acceleration);
        }

        _rbItem.AddTorque(Vector3.up * spinTorque, ForceMode.Acceleration);
    }

}
