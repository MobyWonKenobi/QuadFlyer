using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletController : MonoBehaviour
{
    private float speed = 5000;
    private Rigidbody bulletRb;
    // Start is called before the first frame update
    void Start()
    {
        bulletRb = GetComponent<Rigidbody>();
        bulletRb.AddForce(transform.up * speed);
    }

    // Update is called once per frame
    void Update()
    {
        //transform.Translate(Vector3.up * speed * Time.deltaTime);

        if (transform.position.x > 1000){
            Destroy(gameObject);
        }
        if (transform.position.x < -1000){
            Destroy(gameObject);
        }
        if (transform.position.z > 1000){
            Destroy(gameObject);
        }
        if (transform.position.z < -1000){
            Destroy(gameObject);
        }
        if(transform.position.y < 0){
            Destroy(gameObject);
        }
        if(transform.position.y > 1000){
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Target")){
            Destroy(other.gameObject);
        }
        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}
