using UnityEngine;
using UnityEngine.InputSystem;

namespace SERES.Mechanics
{
    public class CharacterInputs: MonoBehaviour
    {
        public InputActionReference move;
        public InputActionReference jump;
        
        private void OnEnable()
        {
            move.action.Enable();
            jump.action.Enable();
        }
        private void OnDisable()
        {
            move.action.Disable();
            jump.action.Disable();
        }
    }
}