using System.Collections.Generic;
using Gridiron.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

namespace Gridiron.VR
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerLocomotion : MonoBehaviour
    {
        public Transform head, cameraOffset;
        public ComfortSettings settings = new ComfortSettings();

        CharacterController body;
        InputAction move, turn, sprint, recenter;
        Vector3 planar;
        float fall;
        bool turnReady = true, sprinting;

        void Awake()
        {
            body = GetComponent<CharacterController>();
            move = new InputAction(binding: "<XRController>{LeftHand}/{Primary2DAxis}");
            turn = new InputAction(binding: "<XRController>{RightHand}/{Primary2DAxis}");
            sprint = new InputAction(type: InputActionType.Button, binding: "<XRController>{LeftHand}/{Primary2DAxisClick}");
            recenter = new InputAction(type: InputActionType.Button, binding: "<XRController>{RightHand}/{SecondaryButton}");
        }

        void OnEnable() { move.Enable(); turn.Enable(); sprint.Enable(); recenter.Enable(); }
        void OnDisable() { move.Disable(); turn.Disable(); sprint.Disable(); recenter.Disable(); }

        void Start()
        {
            var subs = new List<XRInputSubsystem>();
            SubsystemManager.GetSubsystems(subs);
            var mode = settings.seated ? TrackingOriginModeFlags.Device : TrackingOriginModeFlags.Floor;
            foreach (var s in subs) s.TrySetTrackingOriginMode(mode);
            if (settings.seated) Invoke(nameof(Calibrate), 0.5f);
            else cameraOffset.localPosition = Vector3.up * settings.heightOffset;
        }

        // Seated mode: lift the view to standing eye height. Press B to redo it.
        void Calibrate()
        {
            if (!settings.seated) return;
            cameraOffset.localPosition = Vector3.up * (settings.standingEyeHeight - head.localPosition.y + settings.heightOffset);
        }

        void Update()
        {
            if (recenter.WasPressedThisFrame()) Calibrate();
            FollowHead();
            Turn();
            Move();
        }

        // The capsule stays under the head, so real steps in your room count too.
        void FollowHead()
        {
            Vector3 local = transform.InverseTransformPoint(head.position);
            float height = Mathf.Clamp(local.y, 1f, 2.3f);
            body.height = height;
            body.center = new Vector3(local.x, height / 2f + body.skinWidth, local.z);
        }

        void Turn()
        {
            float x = turn.ReadValue<Vector2>().x;
            if (!settings.snapTurn)
            {
                if (Mathf.Abs(x) > 0.2f)
                    transform.RotateAround(head.position, Vector3.up, x * settings.smoothTurnSpeed * Time.deltaTime);
                return;
            }
            if (turnReady && Mathf.Abs(x) > 0.7f)
            {
                transform.RotateAround(head.position, Vector3.up, Mathf.Sign(x) * settings.snapAngle);
                turnReady = false;
            }
            else if (Mathf.Abs(x) < 0.3f) turnReady = true;
        }

        void Move()
        {
            Vector2 stick = Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f);
            if (stick.magnitude < 0.15f) { stick = Vector2.zero; sprinting = false; }
            if (sprint.WasPressedThisFrame()) sprinting = true;

            Vector3 forward = Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized;
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            float speed = sprinting && stick.y > 0.3f ? settings.sprintSpeed : settings.walkSpeed;
            Vector3 target = (forward * stick.y + right * stick.x) * speed;
            planar = Vector3.MoveTowards(planar, target, settings.acceleration * Time.deltaTime);

            fall = body.isGrounded ? -1f : fall - 9.81f * Time.deltaTime;
            body.Move((planar + Vector3.up * fall) * Time.deltaTime);
        }
    }
}
