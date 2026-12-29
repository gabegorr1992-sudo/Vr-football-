using UnityEngine;
using UnityEngine.InputSystem;

namespace Gridiron.VR
{
    public enum Node { Head, LeftHand, RightHand }

    public class TrackedDevice : MonoBehaviour
    {
        public Node node;
        InputAction pos, rot;

        void OnEnable()
        {
            string dev = node == Node.Head ? "<XRHMD>" : "<XRController>{" + node + "}";
            string prefix = node == Node.Head ? "centerEye" : "device";
            pos = new InputAction(binding: dev + "/" + prefix + "Position");
            rot = new InputAction(binding: dev + "/" + prefix + "Rotation");
            pos.Enable(); rot.Enable();
            Application.onBeforeRender += Apply;
        }

        void OnDisable()
        {
            Application.onBeforeRender -= Apply;
            pos.Disable(); rot.Disable();
        }

        void Update() => Apply();

        void Apply()
        {
            if (pos.controls.Count == 0) return;
            transform.localPosition = pos.ReadValue<Vector3>();
            Quaternion q = rot.ReadValue<Quaternion>();
            if (q != default) transform.localRotation = q;
        }
    }
}
