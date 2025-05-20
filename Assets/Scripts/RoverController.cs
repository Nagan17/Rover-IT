using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoverController : MonoBehaviour
{
    [Range(10,100)]
    public float moterForceMultiplier;
    public float horizontalInput;
    public float verticalInput;

    private const string HORIZONTAL = "Horizontal";
    private const string VERTICAL = "Vertical";

    private float currentSteerAngle;
    private float currentBreakForce;
    private bool isBraking;
    private bool isSpeeding;

    [SerializeField] private float motorForce;
    [SerializeField] private float breakForce;
    [SerializeField] private float maxSteerAngle;

    [Header("Front Left Wheels")]
    [SerializeField] private WheelCollider frontLeftWheelCollider_1;
    [SerializeField] private WheelCollider frontLeftWheelCollider_2;
    [SerializeField] private Transform frontLeftWheelTransform_1;
    [SerializeField] private Transform frontLeftWheelTransform_2;

    [Header("Front Right Wheels")]
    [SerializeField] private WheelCollider frontRightWheelCollider_1;
    [SerializeField] private WheelCollider frontRightWheelCollider_2;
    [SerializeField] private Transform frontRightWheeTransform_1;
    [SerializeField] private Transform frontRightWheeTransform_2;

    [Header("Rear Left Wheels")]
    [SerializeField] private WheelCollider rearLeftWheelCollider_1;
    [SerializeField] private WheelCollider rearLeftWheelCollider_2;
    [SerializeField] private WheelCollider rearLeftWheelCollider_3;
    [SerializeField] private Transform rearLeftWheelTransform_1;
    [SerializeField] private Transform rearLeftWheelTransform_2;
    [SerializeField] private Transform rearLeftWheelTransform_3;

    [Header("Rear Right Wheels")]
    [SerializeField] private WheelCollider rearRightWheelCollider_1;
    [SerializeField] private WheelCollider rearRightWheelCollider_2;
    [SerializeField] private WheelCollider rearRightWheelCollider_3;
    [SerializeField] private Transform rearRightWheelTransform_1;
    [SerializeField] private Transform rearRightWheelTransform_2;
    [SerializeField] private Transform rearRightWheelTransform_3;

    private void Start()
    {

    }

    private void Update()
    {
        
    }

    private void FixedUpdate()
    {
        GetInput();
        HandleMotor();
        HandleSteering();
        UpdateWheels();
    }

    private void GetInput()
    {
        horizontalInput = Input.GetAxis(HORIZONTAL);
        verticalInput = Input.GetAxis(VERTICAL);
        isBraking = Input.GetKey(KeyCode.Space);
        isSpeeding = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
    }

    private void HandleMotor()
    {
        if(isSpeeding == false) 
        {
            // Apply motor torque to all front wheels
            frontLeftWheelCollider_1.motorTorque = verticalInput * motorForce;
            frontLeftWheelCollider_2.motorTorque = verticalInput * motorForce;
            frontRightWheelCollider_1.motorTorque = verticalInput * motorForce;
            frontRightWheelCollider_2.motorTorque = verticalInput * motorForce;
        }
        else
        {
            // Apply motor torque to all front wheels with speed multiplier
            frontLeftWheelCollider_1.motorTorque = verticalInput * (motorForce * moterForceMultiplier);
            frontLeftWheelCollider_2.motorTorque = verticalInput * (motorForce * moterForceMultiplier);
            frontRightWheelCollider_1.motorTorque = verticalInput * (motorForce * moterForceMultiplier);
            frontRightWheelCollider_2.motorTorque = verticalInput * (motorForce * moterForceMultiplier);
        }
        

        currentBreakForce = isBraking ? breakForce : 0f;
        ApplyBraking();
    }

    private void ApplyBraking()
    {
        // Front
        frontLeftWheelCollider_1.brakeTorque = currentBreakForce;
        frontLeftWheelCollider_2.brakeTorque = currentBreakForce;
        frontRightWheelCollider_1.brakeTorque = currentBreakForce;
        frontRightWheelCollider_2.brakeTorque = currentBreakForce;

        // Rear
        rearLeftWheelCollider_1.brakeTorque = currentBreakForce;
        rearLeftWheelCollider_2.brakeTorque = currentBreakForce;
        rearLeftWheelCollider_3.brakeTorque = currentBreakForce;
        rearRightWheelCollider_1.brakeTorque = currentBreakForce;
        rearRightWheelCollider_2.brakeTorque = currentBreakForce;
        rearRightWheelCollider_3.brakeTorque = currentBreakForce;
    }

    private void HandleSteering()
    {
        currentSteerAngle = maxSteerAngle * horizontalInput;

        frontLeftWheelCollider_1.steerAngle = currentSteerAngle;
        frontLeftWheelCollider_2.steerAngle = currentSteerAngle;
        frontRightWheelCollider_1.steerAngle = currentSteerAngle;
        frontRightWheelCollider_2.steerAngle = currentSteerAngle;
    }

    private void UpdateWheels()
    {
        // Front Left
        UpdateSingleWheel(frontLeftWheelCollider_1, frontLeftWheelTransform_1);
        UpdateSingleWheel(frontLeftWheelCollider_2, frontLeftWheelTransform_2);

        // Front Right
        UpdateSingleWheel(frontRightWheelCollider_1, frontRightWheeTransform_1);
        UpdateSingleWheel(frontRightWheelCollider_2, frontRightWheeTransform_2);

        // Rear Left
        UpdateSingleWheel(rearLeftWheelCollider_1, rearLeftWheelTransform_1);
        UpdateSingleWheel(rearLeftWheelCollider_2, rearLeftWheelTransform_2);
        UpdateSingleWheel(rearLeftWheelCollider_3, rearLeftWheelTransform_3);

        // Rear Right
        UpdateSingleWheel(rearRightWheelCollider_1, rearRightWheelTransform_1);
        UpdateSingleWheel(rearRightWheelCollider_2, rearRightWheelTransform_2);
        UpdateSingleWheel(rearRightWheelCollider_3, rearRightWheelTransform_3);
    }

    private void UpdateSingleWheel(WheelCollider wheelCollider, Transform wheelTransform)
    {
        Vector3 pos;
        Quaternion rot;
        wheelCollider.GetWorldPose(out pos, out rot);
        wheelTransform.position = pos;
        wheelTransform.rotation = rot;
    }
}
