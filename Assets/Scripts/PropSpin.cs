using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PropSpin : MonoBehaviour
{
    private float spinSpeed = 3000;
    public float spinDirection;
    public int right;
    public int left;
    public int front;
    public int back;
    public GameObject player;
    private Rigidbody playerRb;
    private PlayerController playerScript;
    // Start is called before the first frame update
    void Start()
    {
        playerScript = player.GetComponent<PlayerController>();
        playerRb = player.GetComponent <Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerScript.turtleMode){
            transform.Rotate(Vector3.forward * (2f*(
                playerScript.rollR*right + playerScript.rollL*left + playerScript.pitchF*front + playerScript.pitchB*back
            ))* spinSpeed * -spinDirection * Time.deltaTime);
        } else
        if (playerScript.armed){
            transform.Rotate(Vector3.forward * ((playerScript.thrust + 0.8f*(
                playerScript.rollR*left + playerScript.rollL*right + playerScript.pitchF*back + playerScript.pitchB*front + playerScript.yawR*right*front + playerScript.yawL*left*front
            )) * 0.5f + 0.5f)* spinSpeed * spinDirection * Time.deltaTime);
        } else {
            Vector3 localDown = transform.TransformDirection(Vector3.forward);
            float downwardVelocity = Vector3.Dot(playerRb.velocity, localDown);
            if (Mathf.Abs(downwardVelocity) > 40){
                transform.Rotate(Vector3.forward * (downwardVelocity - Mathf.Sign(downwardVelocity) * 40) * spinSpeed/200 * spinDirection * Time.deltaTime);
            }
        }
    }
}
