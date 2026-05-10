using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class Caja : MonoBehaviour
{
    Vector3 initPos;
    Vector3 initRot;
    bool delivered;
    Rigidbody rb;
    [SerializeField] GameObject deliveryPoint;
    [SerializeField] GameObject deliveryPoint2;
    float deliveryRadius;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        delivered = false;
        initPos = this.transform.position;
        initRot = this.transform.eulerAngles;
        rb = this.GetComponent<Rigidbody>();
        deliveryRadius = 1;
    }

    // Update is called once per frame
    void Update()
    {
        if(Vector3.Distance(transform.position, deliveryPoint.transform.position) < deliveryRadius || Vector3.Distance(transform.position, deliveryPoint2.transform.position) < deliveryRadius)
        {
            delivered = true;
        }
    }

    void RestoreBox()
    {
        this.transform.position = initPos;
        this.transform.eulerAngles = initRot;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
}
