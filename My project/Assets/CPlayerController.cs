using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CPlayerController : MonoBehaviour
{
    Rigidbody rb;
    public float force = 200.0f;
    public float forceTurn = 150.0f;

    public GameObject tankPrefab;

    private bool isLoadStation = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {

        if (Input.GetKey(KeyCode.W))
        {
            rb.AddForce(-transform.forward * force); 
        }

        if (Input.GetKey(KeyCode.S))
        {
            rb.AddForce(transform.forward * force); 
        }

        if (Input.GetKey(KeyCode.A))
        {
            rb.AddTorque(-transform.up * forceTurn);
        }
        if (Input.GetKey(KeyCode.D))
        {
            rb.AddTorque(transform.up * forceTurn);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isLoadStation == true)
            {
                Vector3 pos = transform.position + new Vector3(-0.5f, 3.0f, -4);
                
                Quaternion rot = Quaternion.Euler(90.0f, 0, 0);
                
                Instantiate(tankPrefab, pos, rot);
            }
        }
    }

    void OnTriggerEnter(Collider obj)
    {
        Debug.Log(obj.tag);
        if (obj.tag == "tagLoadStation")
        {
            isLoadStation = true;
            obj.GetComponent<Renderer>().material.color = new Color(1.0f, 0, 0, 1); 
        }
    }

    void OnTriggerExit(Collider obj)
    {
        if (obj.tag == "tagLoadStation")
        {
            isLoadStation = false;
            obj.GetComponent<Renderer>().material.color = new Color(0, 1.0f, 0, 1); 
        }
    }
}
