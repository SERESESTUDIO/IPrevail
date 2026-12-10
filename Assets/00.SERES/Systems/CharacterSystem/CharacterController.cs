using UnityEngine;
using UnityEngine.Events;

namespace SERES.Systems.CharacterSystem
{
    public class CharacterController : MonoBehaviour
    {
        // Manager this controller listens to. Assign it in the Inspector.
        public CharacterManager manager;
        public GameModes.GameMode myMode;
        public UnityEvent onFixedAction;
        public UnityEvent onAction;
        public UnityEvent onReset;

        private GameModes.GameMode _saveCharacterMode;
        private void Awake()
        {
            Execution();
            manager.onReset += InvokeResetAction;
        }
        private void Update()
        {
            if (_saveCharacterMode != manager.GetGameMode())
            {
                Execution();
                _saveCharacterMode = manager.GetGameMode();
            }
        }
        private void Execution()
        {
            if (manager.GetGameMode() == myMode)
            {
                manager.onFixedFree += InvokeFixedAction;
                manager.onFree += InvokeAction;
            }
            else
            {
                manager.onFixedFree -= InvokeFixedAction;
                manager.onFree -= InvokeAction;
                onReset.Invoke();
            }
        }
        private void InvokeAction()
        {
            onAction.Invoke();
        }
        private void InvokeFixedAction()
        {
            onFixedAction.Invoke();
        }
        private void InvokeResetAction()
        {
            onReset.Invoke();
        }
    }
}
