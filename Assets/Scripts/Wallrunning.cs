using System.Collections;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using System;

public class Wallrunning : MonoBehaviour
{
    [Header("Wallrunning")]
    public LayerMask whatIsWall;
    public LayerMask whatIsGround;
    public float wallrunForce;
    [Range(0, 90)] public float tilt;

    private float horizontalInput, verticalInput;
    private float cooldown = 0.7f;

    [Header("Detection")]
    public float wallCheckDistance;
    public float minJumpHeight;
    private RaycastHit leftWallHit;
    private RaycastHit rightWallHit;
    private bool wallLeft;
    private bool wallRight;

    [Header("References")]
    public Transform orientation;
    public Transform cameraHolder;
    private PlayerMovementAdvanced pm;
    private Sliding sliding;
    private Rigidbody rb;

    private bool readyToWallrun = true;

    // Start is called before the first frame update
    void Start()
    {
        pm = GetComponent<PlayerMovementAdvanced>();
        rb = GetComponent<Rigidbody>();
        sliding = GetComponent<Sliding>();
    }

    void Update()
    {
        CheckForWall();
        StateMachine();
    }

    private void CheckForWall()
    {
        wallRight = Physics.Raycast(transform.position, orientation.right, out rightWallHit, wallCheckDistance, whatIsWall);
        wallLeft = Physics.Raycast(transform.position, -orientation.right, out leftWallHit, wallCheckDistance, whatIsWall);
    }

    private void FixedUpdate()
    {
        if (pm.wallrunning)
        {
            WallRunningMovement();
        }
    }

    private bool AboveGround()
    {
        return !Physics.Raycast(transform.position, Vector3.down, minJumpHeight, whatIsGround);
    }

    private void StateMachine()
    {
        // getting input
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");

        // state 1 - wallrunning
        if ((wallLeft || wallRight) && verticalInput > 0 && AboveGround() && readyToWallrun)
        {
            // start wallrun here
            if (!pm.wallrunning)
            {
                StartWallrun();
                pm.jumpCounter = 0;
            }
            cameraHolder.localRotation = Quaternion.Lerp(cameraHolder.localRotation, Quaternion.Euler(0, 0, wallRight ? tilt : -tilt), 5f * Time.deltaTime / Time.timeScale);
        }
        else
        {
            if (pm.wallrunning)
            {
                StopWallrun();
            }
            cameraHolder.localRotation = Quaternion.Lerp(cameraHolder.localRotation, Quaternion.Euler(0, 0, 0), 5f * Time.deltaTime / Time.timeScale);
        }

        // state 2 - jumping after wallrun
        if (pm.wallrunning && Input.GetKeyDown(pm.jumpKey))
        {
            StopWallrun();
            readyToWallrun = false;
            Invoke("resetWallrunReadiness", cooldown * Time.timeScale);
        }
    }

    private void StartWallrun()
    {
        pm.wallrunning = true;
        sliding.enabled = false;
    }

    private void WallRunningMovement()
    {
        rb.useGravity = false;
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);

        Vector3 wallNormal = wallRight ? rightWallHit.normal : leftWallHit.normal;

        Vector3 wallForward = Vector3.Cross(wallNormal, orientation.up);

        if ((orientation.forward - wallForward).magnitude > (orientation.forward + wallForward).magnitude)
        {
            wallForward *= -1;
        }

        // forward force
        rb.AddForce(wallForward * wallrunForce * rb.mass, ForceMode.Force);

        // push to wall force
        if (!(wallLeft && horizontalInput > 0) && !(wallRight && horizontalInput < 0))
            rb.AddForce(-wallNormal * 100 / Time.timeScale * 0.2f, ForceMode.Force);
    }

    private void StopWallrun()
    {
        pm.wallrunning = false;
        rb.useGravity = true;
        sliding.enabled = true;
    }

    private void resetWallrunReadiness()
    {
        readyToWallrun = true;
    }
}
