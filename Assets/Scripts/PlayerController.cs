using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using TMPro;

public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRb;
    private float roll;
    public float rollR;
    public float rollL;
    private float pitch;
    public float pitchF;
    public float pitchB;
    private float yaw;
    public float yawR;
    public float yawL;
    public float thrust;
    private float bounceForce = 400000;
    private Vector2 leftStickInput;
    private Vector2 rightStickInput;
    private float speed = 350000;
    private float torque = 20000;
    private float scale = 1;
    public int is3D;
    public bool armed;
    private float armedTextTime = 0;
    public bool turtleMode;

    //assets
    public TextMeshProUGUI armedText;
    public AudioSource thrustAudioFL;
    public AudioSource thrustAudioFR;
    public AudioSource thrustAudioBL;
    public AudioSource thrustAudioBR;
    public AudioSource windAudio;
    public GameObject bullet;
    public Camera cam;
    public InputAction fire;
    public InputAction arm;
    public InputAction turtle;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Target")){
            Destroy(other.gameObject);
        }
    }

    public void OnLeftStick(InputAction.CallbackContext context)
    {
        leftStickInput = context.ReadValue<Vector2>();
    }

    public void OnRightStick(InputAction.CallbackContext context)
    {
        rightStickInput = context.ReadValue<Vector2>();
    }

    private void ShootProjectile()
    {
        if (armed){
            GameObject projectile = Instantiate(bullet, transform.position + transform.forward * 2 + transform.up * 0.1f , cam.transform.rotation * bullet.transform.rotation);
            Rigidbody projectileRb = projectile.gameObject.GetComponent<Rigidbody>();
            //projectileRb.AddForce(playerRb.velocity*10);
        }
    }

    private void SetThrustSound(AudioSource audioSource, float intensity){
        if (turtleMode){
            audioSource.volume = intensity * 0.4f;
            audioSource.pitch = intensity * 1.4f;
        } else if (armed){
            audioSource.volume = intensity * 0.2f + 0.05f;
            audioSource.pitch = intensity * 0.7f + 0.5f;
        }else{
            audioSource.volume = 0;
            audioSource.pitch = 0;
        }
    }

    void Start()
    {
        fire.Enable();
        arm.Enable();
        turtle.Enable();
        playerRb = GetComponent<Rigidbody>();
        //audioSource =  GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        thrust = leftStickInput.y + 1 - is3D;

        if (Input.GetKey(KeyCode.Space))
        {
            thrust = 1;
        }
        else thrust = 0;

        if (Input.GetKey(KeyCode.LeftControl)){
            thrust = -1 * is3D;
        }

        arm.performed += context => {
            armedText.gameObject.SetActive(true);
            if (turtle.IsPressed()){
                turtleMode = true;
                Debug.Log("Turtle Mode");
                armedText.text = "turtle";
            }else{
                turtleMode = false;
                armedText.text = "disarmed";
                if (thrust == 0){
                    Debug.Log("armed");
                    armed = true;
                    playerRb.angularDrag = 15;
                    armedText.text = "armed";
                    armedTextTime = 1.5f;
                }
            }
        };
        if (Input.GetKeyDown(KeyCode.P))
        {
            Debug.Log("p");
            thrust = 0;
            armedText.gameObject.SetActive(true);
            if (turtle.IsPressed()){
                turtleMode = true;
                Debug.Log("Turtle Mode");
                armedText.text = "turtle";
            }else{
                turtleMode = false;
                armedText.text = "disarmed";
                if (thrust == 0){
                    Debug.Log("armed");
                    armed = true;
                    playerRb.angularDrag = 15;
                    armedText.text = "armed";
                    armedTextTime = 1.5f;
                }
            }
        };

        if (armedTextTime <= 0 && armed)
        {
            armedText.gameObject.SetActive(false);
        }
        armedTextTime -= Time.deltaTime;

        /*if (!arm.IsPressed())
        {
            //Debug.Log("disarmed");
            armed = false;
            playerRb.angularDrag = 0;
            turtleMode = false;
            armedText.text = "disarmed";
            armedText.gameObject.SetActive(true);
        }*/
        if (!turtle.IsPressed()){
            turtleMode = false;
            if (!armed){armedText.text = "disarmed"; armedText.gameObject.SetActive(true);}
        }
        //Shoot
        if (Input.GetKeyDown(KeyCode.RightShift)){
            ShootProjectile();
        }
        fire.performed += context =>
        {
            ShootProjectile();
        };

        //controls
        roll = rightStickInput.x + Input.GetAxis("Horizontal");
        pitch = rightStickInput.y - Input.GetAxis("Vertical");
        int leftYaw = Input.GetKey(KeyCode.A) ? 1 : 0;
        int rightYaw = Input.GetKey(KeyCode.D) ? 1 : 0;
        yaw = leftStickInput.x + 0.5f*(rightYaw - leftYaw);

        //Sounds
        if (roll > 0){rollR = MathF.Abs(roll);}
        if (roll < 0){rollL = MathF.Abs(roll);}

        if (pitch < 0){pitchF = MathF.Abs(pitch);}
        if (pitch > 0){pitchB = MathF.Abs(pitch);}

        if (yaw > 0){yawR = MathF.Abs(yaw);}
        if (yaw < 0){yawL = MathF.Abs(yaw);}

        if (turtleMode){
            SetThrustSound(thrustAudioBL, 0.4f * (rollR + pitchF + yawR));
            SetThrustSound(thrustAudioBR, 0.4f * (rollL + pitchF + yawL));
            SetThrustSound(thrustAudioFL, 0.4f * (rollR + pitchB + yawL));
            SetThrustSound(thrustAudioFR, 0.4f * (rollL + pitchB + yawR));
        } else {
            SetThrustSound(thrustAudioBL, thrust + 0.4f * (rollR + pitchF + yawR));
            SetThrustSound(thrustAudioBR, thrust + 0.4f * (rollL + pitchF + yawL));
            SetThrustSound(thrustAudioFL, thrust + 0.4f * (rollR + pitchB + yawL));
            SetThrustSound(thrustAudioFR, thrust + 0.4f * (rollL + pitchB + yawR));
        }

        windAudio.volume = playerRb.velocity.magnitude/300;

        //Rotate
        if (armed){
            if (pitch < 0){
                playerRb.AddForceAtPosition(transform.up * MathF.Abs(pitch) * torque * Time.deltaTime
                , transform.position - transform.forward * scale);
            }
            if (pitch > 0){
                playerRb.AddForceAtPosition(transform.up * MathF.Abs(pitch) * torque * Time.deltaTime
                , transform.position + transform.forward * scale);
            }
            if (roll < 0){
                playerRb.AddForceAtPosition(transform.up * MathF.Abs(roll) * torque * Time.deltaTime
                , transform.position + transform.right * scale);
            }
            if (roll > 0){
                playerRb.AddForceAtPosition(transform.up * MathF.Abs(roll) * torque * Time.deltaTime
                , transform.position - transform.right * scale);
            }

            playerRb.AddTorque(transform.up * yaw * torque * scale* Time.deltaTime);
            //playerRb.AddForce(transform.up * speed * (is3D + 1) * thrust * Time.deltaTime, ForceMode.Force);
            playerRb.AddForceAtPosition(transform.up * speed * (is3D + 1) * thrust/4 * Time.deltaTime
            , transform.position + transform.forward * scale);
            playerRb.AddForceAtPosition(transform.up * speed * (is3D + 1) * thrust/4 * Time.deltaTime
            , transform.position - transform.forward * scale);
            playerRb.AddForceAtPosition(transform.up * speed * (is3D + 1) * thrust/4 * Time.deltaTime
            , transform.position + transform.right * scale);
            playerRb.AddForceAtPosition(transform.up * speed * (is3D + 1) * thrust/4 * Time.deltaTime
            , transform.position - transform.right * scale);
        } else if (turtleMode){
            if (pitch > 0){
                playerRb.AddForceAtPosition(-transform.up * MathF.Abs(pitch) * torque * 3 * Time.deltaTime, transform.position - transform.forward * scale);
            }
            if (pitch < 0){
                playerRb.AddForceAtPosition(-transform.up * MathF.Abs(pitch) * torque * 3 * Time.deltaTime, transform.position + transform.forward * scale);
            }
            if (roll > 0){
                playerRb.AddForceAtPosition(-transform.up * MathF.Abs(roll) * torque * 3 * Time.deltaTime, transform.position + transform.right * scale);
            }
            if (roll < 0){
                playerRb.AddForceAtPosition(-transform.up * MathF.Abs(roll) * torque * 3 * Time.deltaTime, transform.position - transform.right * scale);
            }
        }


        //Bounds
        if (transform.position.x > 1000){
            transform.position = new Vector3(1000,transform.position.y,transform.position.z);
            playerRb.AddForce(Vector3.left*bounceForce);
        }
        if (transform.position.x < -1000){
            transform.position = new Vector3(-1000,transform.position.y,transform.position.z);
            playerRb.AddForce(Vector3.right*bounceForce);
        }
        if (transform.position.z > 1000){
            transform.position = new Vector3(transform.position.x,transform.position.y,1000);
            playerRb.AddForce(Vector3.back*bounceForce);
        }
        if (transform.position.z < -1000){
            transform.position = new Vector3(transform.position.x,transform.position.y,-1000);
            playerRb.AddForce(Vector3.forward * bounceForce);
        }
        if (transform.position.y < 0){
            transform.position = new Vector3(transform.position.x,0,transform.position.z);
        }
        if (transform.position.y > 1000){
            transform.position = new Vector3(transform.position.x,1000,transform.position.z);
        }
    }
}
