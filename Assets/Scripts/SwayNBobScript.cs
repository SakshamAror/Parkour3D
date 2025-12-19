using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class SwayNBobScript : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private bool _enable = true;
    [SerializeField, Range(0, 10f)] private float _Amplitude = 2.5f;
    [SerializeField, Range(0, 30)] private float _walkFrequency = 22f;
    [SerializeField, Range(0, 30)] private float _sprintFrequency = 22f;
    private float _frequency;
    [SerializeField] private Transform _camera = null; [SerializeField] private Transform _cameraHolder = null;
    [SerializeField, Range(0, 1)] private float objectSwayFactor = 0.05f;
    [SerializeField, Range(0, 1)] private float jumpSway = 0.02f;

    private float _toggleSpeed = 1.0f;
    private Vector3 _startPos;
    private Vector3 initialPosition;
    private Rigidbody rb;
    private PlayerMovementAdvanced _movement;

    private void Awake()
    {
        rb = transform.parent.parent.parent.GetComponent<Rigidbody>();
        _movement = transform.parent.parent.parent.GetComponent<PlayerMovementAdvanced>();
        _startPos = _camera.localPosition;
        initialPosition = transform.localPosition;
    }

    void Update()
    {
        if (!_enable) return;
        CheckMotion();
        ResetPosition();
        // _camera.LookAt(FocusTarget());
    }
    private Vector3 FootStepMotion()
    {
        Vector3 pos = Vector3.zero;
        pos.y += Mathf.Sin(Time.time * _frequency / Time.timeScale) * Time.timeScale * _Amplitude / 10000 * (rb.linearVelocity.magnitude / 2);
        pos.x += Mathf.Cos(Time.time * _frequency / (Time.timeScale * 2)) * Time.timeScale * _Amplitude / 10000 * (rb.linearVelocity.magnitude / 2);
        return pos;
    }
    private void CheckMotion()
    {
        float speed = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z).magnitude;
        if (speed > _movement.walkSpeed / Time.timeScale)
        {
            _frequency = _sprintFrequency;
        }
        else
        {
            _frequency = _walkFrequency;
        }

        if (speed < _toggleSpeed / Time.timeScale && _movement.grounded)
        {
            ResetPosition();
            return;
        }
        else if (!_movement.grounded) //  && !_movement.exitingSlope
        {
            ResetPosition();
            PlayJumpSway();
            return;
        }

        PlayMotion(FootStepMotion());
    }
    private void PlayMotion(Vector3 motion)
    {
        _camera.localPosition += motion;
        Vector3 invertedMotion = motion;
        invertedMotion.y = motion.x;
        invertedMotion.x = 0;
        transform.localPosition += invertedMotion * objectSwayFactor;
    }

    private Vector3 FocusTarget()
    {
        Vector3 pos = new Vector3(transform.position.x, transform.position.y + _cameraHolder.localPosition.y, transform.position.z);
        pos += _cameraHolder.forward * 15.0f;
        return pos;
    }
    private void ResetPosition()
    {
        if (_camera.localPosition == _startPos) return;
        _camera.localPosition = Vector3.Lerp(_camera.localPosition, _startPos, 0.5f * Time.fixedDeltaTime / Time.timeScale);
        transform.localPosition = Vector3.Lerp(transform.localPosition, initialPosition, 1 * Time.deltaTime / Time.timeScale);
    }

    private void PlayJumpSway()
    {
        // if (rb.velocity.y > 0.01)
        // {
        //     transform.localPosition += Vector3.down * jumpSway * Time.fixedDeltaTime;
        // }
        // else
        // {
        //     transform.localPosition = Vector3.Lerp(transform.localPosition, initialPosition, 0.8f * Time.fixedDeltaTime);
        // }
        if ((transform.localPosition.y - initialPosition.y) < 0.1f && (transform.localPosition.y - initialPosition.y) > -0.04f)
            transform.localPosition += new Vector3(0, rb.linearVelocity.y * Time.deltaTime, 0) * jumpSway;
    }
}