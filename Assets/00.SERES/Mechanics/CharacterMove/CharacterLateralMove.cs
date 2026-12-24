using UnityEngine;

namespace SERES.Mechanics
{
    public class CharacterLateralMove: MonoBehaviour
    {
        public Rigidbody rBody;
        public CharacterInputs characterInputs;
        public CharacterAnimations characterAnimations;
        public float centeredSmooth;
        public float speed;
        public float acceleration;
        public float rotationSpeed;
        [Tooltip("Yaw con el que el personaje mira hacia la camara. 180 si la camara esta en -Z, 0 si esta en +Z.")]
        public float facingYaw = 180f;

        private float _yaw = 180f;
        private float _velocity;
        private float _direction;

        private void Awake()
        {
            _yaw = facingYaw;
        }

        public void Action()
        {
            Vector2 axis = characterInputs.move.action.ReadValue<Vector2>();
            float dt = Time.fixedDeltaTime;
            float zPosition = Mathf.Lerp(rBody.transform.position.z, 0, centeredSmooth * dt);
            float targetVelocity = 0f;
            if(axis.x != 0)
            {
                rBody.transform.position = new Vector3(rBody.transform.position.x, rBody.transform.position.y, zPosition);
                targetVelocity = speed;
                _direction = axis.x;
                if(_direction < 0) _direction = -1f;
                if(_direction > 0) _direction = 1f;
            }

            // Lerp sobre float (no sobre Quaternion) para forzar el giro pasando por el frente (facingYaw).
            // 90 = mira a la derecha (+X), 270 = mira a la izquierda (-X), 180 = mira hacia la camara.
            if(_direction != 0)
            {
                float targetYaw = _direction > 0 ? facingYaw - 90f : facingYaw + 90f;
                _yaw = Mathf.Lerp(_yaw, targetYaw, rotationSpeed * dt);
            }
            rBody.MoveRotation(Quaternion.Euler(0f, _yaw, 0f));

            _velocity = Mathf.Lerp(_velocity, targetVelocity, acceleration * dt);
            rBody.transform.Translate(Vector3.right * _direction * _velocity * dt, Space.World);
            characterAnimations.SetVelocity(_velocity);
        }
        public void Reset()
        {
            _velocity = 0f;
            characterAnimations.SetVelocity(_velocity);
        }
    }
}