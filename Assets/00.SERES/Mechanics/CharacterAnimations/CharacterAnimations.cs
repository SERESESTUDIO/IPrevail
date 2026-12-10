using UnityEngine;

namespace SERES.Mechanics
{
    public class CharacterAnimations: MonoBehaviour
    {
        public Animator animator;
        public CharacterSensors characterSensors;
        public string velocityParam;
        public string floorParam;
        public string jumpParam;
        public string doubleJumpParam;

        private float _velocity;

        private void Update()
        {
            animator.SetFloat(velocityParam, _velocity);
            animator.SetBool(floorParam, characterSensors.GetSensors().centralFloor.active);
        }

        public void SetVelocity(float velocity)
        {
            _velocity = velocity;
        }
        public void SetJumpAnimation()
        {
            animator.SetTrigger(jumpParam);
        }
        public void SetDoubleJumpAnimation()
        {
            animator.SetTrigger(doubleJumpParam);
        }
    }
}