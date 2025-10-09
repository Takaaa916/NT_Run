using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HyperCasualStarterKit
{
    public class HorizontalMovement : MonoBehaviour
    {
        [Header("Movement")]
        public float sensitivity = 35f;
        public float forwardMoveSpeed = 15f, xAxisConstrains = 6f;

        [Header("Rotation When Moving")]
        [Min(0)] public float rotationStraightenSpeed = 150f;
        [Min(0)] public float rotationStrength = 36f, maxAngle = 28;
        private float _mouseDeltaX, _lastMousePositionX, _actualMoveSpeed, _targetMoveSpeed, _targetPlayerPosX, _smoothRotOffsetY;
        private bool _allowHorizontalMovement, _slowDown;
        private Animator animator;
        private RagdollActivator _ragdollActivator;
        private Vector3 _smoothDampVelocity;
        private void Start()
        {
            _ragdollActivator = GetComponent<RagdollActivator>();
            animator = GetComponentInChildren<Animator>();

        }
        void Update()
        {
            DoForwardMovement();
            if (_allowHorizontalMovement) DoHorizontalMovement();
        }

        public void UpdateAnimator()
        {
            animator = GetComponentInChildren<Animator>();
            if (animator == null)
            {
                Debug.LogError("Animator not found");
            }
        }

        private void DoForwardMovement()
        {
            _actualMoveSpeed = Mathf.MoveTowards(_actualMoveSpeed, _targetMoveSpeed, Time.deltaTime * 35f);
            transform.Translate(0, 0, _actualMoveSpeed * Time.deltaTime, Space.World);

            if (animator != null)
            {
                UpdateAnimator();
                animator.SetFloat("Speed", _actualMoveSpeed);
                return;
            }
        }


        private void DoHorizontalMovement()
        {
            if (Input.GetMouseButtonDown(0))
            {
                _lastMousePositionX = (Input.mousePosition.x / Screen.width) - 0.5f;
                _targetPlayerPosX = transform.position.x;
            }
            if (Input.GetMouseButton(0))
            {
                _mouseDeltaX = ((Input.mousePosition.x / Screen.width) - 0.5f) - _lastMousePositionX;
                _lastMousePositionX = (Input.mousePosition.x / Screen.width) - 0.5f;

                _targetPlayerPosX += _mouseDeltaX * sensitivity;
                _smoothRotOffsetY += _mouseDeltaX * sensitivity * rotationStrength;
            }
            ApplyPositionAndRotation();
        }

        private void ApplyPositionAndRotation()
        {
            //position
            Vector3 targetPos = new Vector3(_targetPlayerPosX, transform.position.y, transform.position.z);
            transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref _smoothDampVelocity, 4f * Time.deltaTime, 60f);

            //rotation
            _smoothRotOffsetY = Mathf.MoveTowards(_smoothRotOffsetY, 0f, Time.deltaTime * rotationStraightenSpeed);
            transform.eulerAngles = new Vector3(0, _smoothRotOffsetY, 0);
            ApplyConstraints();
        }

        private void ApplyConstraints()
        {
            if (_targetPlayerPosX <= -xAxisConstrains) _targetPlayerPosX = -xAxisConstrains;
            else if (_targetPlayerPosX >= xAxisConstrains) _targetPlayerPosX = xAxisConstrains;

            if (_smoothRotOffsetY >= maxAngle) { _smoothRotOffsetY = maxAngle; }
            if (_smoothRotOffsetY <= -maxAngle) { _smoothRotOffsetY = -maxAngle; }
        }

        public void AllowRunning()
        {
            _allowHorizontalMovement = true;
            _targetMoveSpeed = forwardMoveSpeed;
        }

        public void FinishReached()
        {
            _allowHorizontalMovement = false;
            _targetMoveSpeed = 0;
            if (animator != null)
            {
                animator.SetTrigger("Dance");
            }
            IncreaseLevelByOne();
        }

        private void IncreaseLevelByOne()
        {
            PlayerPrefs.SetInt("CurrentLevel", PlayerPrefs.GetInt("CurrentLevel", 1) + 1);
        }

        public void KillPlayer()
        {
            animator.enabled = false;
            _targetMoveSpeed = 0;
            _allowHorizontalMovement = false;
            _ragdollActivator.ActivateRagdoll();
        }
    }
}
