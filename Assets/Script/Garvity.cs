using System.Collections.Generic;
using UnityEngine;

public class Garvity : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public static List<Garvity> otherObject;
    private Rigidbody rb;
    const float G = 0.00667f;
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (otherObject == null )
        {
            otherObject = new List<Garvity>();
        }
        otherObject.Add( this );
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        foreach ( Garvity obj in otherObject )
        {
            if (obj != this) 
            {
                Attract(obj);
            }
        }
    }

    void Attract(Garvity other)
    {
        Rigidbody otherRb = other.rb;
        Vector3 direction = rb.position - otherRb.position; 
        float distance = direction.magnitude;

        if (distance == 0) return;

        float force = G * (rb.mass * otherRb.mass) / Mathf.Pow(distance,2) ;
        Vector3 gravitationForce = force * direction.normalized;
        otherRb.AddForce(gravitationForce);
    }
}
