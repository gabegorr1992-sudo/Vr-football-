using UnityEngine;

namespace Gridiron.Core
{
    [System.Serializable]
    public class ComfortSettings
    {
        public float walkSpeed = 3.2f;      // m/s
        public float sprintSpeed = 6.5f;
        public float acceleration = 14f;
        public bool snapTurn = true;
        public float snapAngle = 30f;
        public float smoothTurnSpeed = 90f; // deg/s
        public bool seated = false;
        public float standingEyeHeight = 1.75f;
        public float heightOffset = 0f;
    }
}
