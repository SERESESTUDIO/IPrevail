using UnityEngine;
using UnityEngine.InputSystem;

namespace SERES.Mechanics
{
    public class CharacterMove : MonoBehaviour
    {
        public Rigidbody rBody;
        public CharacterAnimations characterAnimations;
        public CharacterInputs characterInputs;
        public float speed;
        public float acceleration;
        public float rotationSpeed = 720f;
        public float oppositeAngle = 170f;
        public float oppositeSpeedMultiplier = 2f;

        private float _velocity;
        private float _lastTargetYaw = float.NaN;
        private bool _isOppositeTurn;

        public void Action()
        {
            Vector2 axis = characterInputs.move.action.ReadValue<Vector2>();
            float dt = Time.fixedDeltaTime;
            float targetVelocity = 0f;

            if (axis != Vector2.zero)
            {
                float targetYaw = Mathf.Atan2(axis.x, axis.y) * Mathf.Rad2Deg;
                float currentYaw = rBody.rotation.eulerAngles.y;

                if (!Mathf.Approximately(targetYaw, _lastTargetYaw))
                {
                    _isOppositeTurn = Mathf.Abs(Mathf.DeltaAngle(currentYaw, targetYaw)) >= oppositeAngle;
                    _lastTargetYaw = targetYaw;
                }

                float turnSpeed = _isOppositeTurn ? rotationSpeed * oppositeSpeedMultiplier : rotationSpeed;
                float newYaw = Mathf.MoveTowardsAngle(currentYaw, targetYaw, turnSpeed * dt);
                if (Mathf.Abs(Mathf.DeltaAngle(newYaw, targetYaw)) < 0.01f) _isOppositeTurn = false;
                rBody.MoveRotation(Quaternion.Euler(0f, newYaw, 0f));

                targetVelocity = speed;
            }

            _velocity = _isOppositeTurn ? 0f : Mathf.Lerp(_velocity, targetVelocity, acceleration * dt);
            rBody.transform.Translate(_velocity * dt * Vector3.forward);
            characterAnimations.SetVelocity(_velocity);
        }

        public void Reset()
        {
            _velocity = 0f;
            characterAnimations.SetVelocity(_velocity);
            _lastTargetYaw = float.NaN;
            _isOppositeTurn = false;
        }
    }
}
