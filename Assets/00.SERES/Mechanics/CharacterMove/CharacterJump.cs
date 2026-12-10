using UnityEngine;
using UnityEngine.InputSystem;

namespace SERES.Mechanics
{
    public class CharacterJump : MonoBehaviour
    {
        public Rigidbody rBody;
        public CharacterSensors characterSensors;
        public CharacterAnimations characterAnimations;
        public CharacterInputs characterInputs;
        public float force => _force;
        public float acceleration => _acceleration;

        private bool _jump;
        private float _velocity;
        private float _timer;
        private int _jumpCount = 0;
        private bool _saveJumpInputState;

        [SerializeField]
        private float _force;
        [SerializeField]
        private float _acceleration;

        public void Action()
        {
            _jump = characterInputs.jump.action.IsPressed();
            SensorBlock sensor = characterSensors.GetSensors();
            
            if(_saveJumpInputState != _jump)
            {
                if(
                    _jump && sensor.centralFloor.active && _jumpCount == 0 ||
                    _jump && sensor.backFloor.active && _jumpCount == 0 || 
                    _jump && !sensor.centralFloor.active && !sensor.backFloor.active && _jumpCount == 1 
                ) 
                {
                    _timer = 0f;
                    _jumpCount++;
                    if(_jumpCount == 1) characterAnimations.SetJumpAnimation();
                    if(_jumpCount == 2) characterAnimations.SetDoubleJumpAnimation();
                }
                _saveJumpInputState = _jump;
            }
            if(sensor.centralFloor.active && !_jump)
            {
                _jumpCount = 0;
            }

            if(!_jump || _timer > 0.25f) 
            {
                _velocity = _force;
                rBody.useGravity = true;
            }

            if(_jumpCount == 1 && _jump || _jumpCount == 2 && _jump)
            {
                _timer += Time.deltaTime;
                _velocity -= _acceleration * Time.deltaTime;
                if(_velocity <= 0) _velocity = 0f;
                if(_timer < 0.25f) ExecuteJump(Vector3.up, _velocity);
            }
        }
        private void ExecuteJump(Vector3 direction, float jumpForce)
        {
            rBody.useGravity = false;
            rBody.linearVelocity = new Vector3(rBody.linearVelocity.x, 0, rBody.linearVelocity.z);
            rBody.transform.Translate(direction * jumpForce * 10 * Time.fixedDeltaTime);
        }
        public void Reset()
        {
            _jump = false;
        }
    }
}
