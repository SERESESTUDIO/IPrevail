using UnityEngine;
using UnityEngine.InputSystem;

namespace SERES.Mechanics
{
    public class CharacterInputs: MonoBehaviour
    {
        public InputActionReference move;
        public InputActionReference jump;
        public InputActionReference hit;
        public InputActionReference kick;
        
        private void OnEnable()
        {
            move.action.Enable();
            jump.action.Enable();
            hit.action.Enable();
            kick.action.Enable();
        }
        private void OnDisable()
        {
            move.action.Disable();
            jump.action.Disable();
            hit.action.Disable();
            kick.action.Disable();
        }
    }
}