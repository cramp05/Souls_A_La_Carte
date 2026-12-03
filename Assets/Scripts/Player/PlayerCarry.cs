using UnityEngine;

public class PlayerCarry : MonoBehaviour
{
    [SerializeField] private Transform holdPoint;

    private GameObject carriedObject;
    private Rigidbody carriedRigidbody;
    private Collider[] carriedColliders;

    public bool IsCarrying => carriedObject != null;

    public void TryPickup(GameObject item)
    {
        if (IsCarrying) return;

        carriedObject = item;
        carriedRigidbody = item.GetComponent<Rigidbody>();
        carriedColliders = item.GetComponentsInChildren<Collider>();

        if (carriedRigidbody != null)
        {
            carriedRigidbody.isKinematic = true;
            carriedRigidbody.useGravity = false;
        }

        foreach (Collider col in carriedColliders)
            col.enabled = false;

        item.transform.SetParent(holdPoint);
        item.transform.localPosition = Vector3.zero;
        item.transform.localRotation = Quaternion.identity;
    }

    public void Drop()
    {
        if (!IsCarrying) return;

        carriedObject.transform.SetParent(null);

        foreach (Collider col in carriedColliders)
            col.enabled = true;

        if (carriedRigidbody != null)
        {
            carriedRigidbody.isKinematic = false;
            carriedRigidbody.useGravity = true;
        }

        carriedObject = null;
        carriedRigidbody = null;
        carriedColliders = null;
    }
    public GameObject GetCarriedObject()
    {
        return carriedObject;
    }
}