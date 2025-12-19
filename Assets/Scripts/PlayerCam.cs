using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class PlayerCam : MonoBehaviour
{
    public float sensX;
    public float sensY;

    // player
    public Transform player;
    public Transform orientation;

    float xRotation;
    float yRotation;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    private void Update()
    {
        // get mouse input
        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensX * 1 / Time.timeScale + Input.GetAxisRaw("RightStickHorizontal") * Time.deltaTime * sensX * 1 / Time.timeScale;
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensY * 1 / Time.timeScale + Input.GetAxisRaw("RightStickVertical") * Time.deltaTime * sensY * 1 / Time.timeScale;

        yRotation += mouseX;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        // rotate cam and player
        transform.localRotation = Quaternion.Euler(xRotation, 0, 0);
        orientation.localRotation = Quaternion.Euler(xRotation, 0, 0);
        player.rotation = Quaternion.Euler(0, yRotation, 0);
    }
}
