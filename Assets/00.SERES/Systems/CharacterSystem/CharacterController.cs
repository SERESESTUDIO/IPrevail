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
                switch(myMode)
                {
                    case GameModes.GameMode.Free:
                        manager.onFixedFree += InvokeFixedAction;
                        manager.onFree += InvokeAction;
                        break;
                    case GameModes.GameMode.Lateral:
                        manager.onFixedLateral += InvokeFixedAction;
                        manager.onLateral += InvokeAction;
                        break;
                    case GameModes.GameMode.Attack:
                        manager.onFixedAttack += InvokeFixedAction;
                        manager.onAttack += InvokeAction;
                        break;
                }
            }
            else
            {
                switch(myMode)
                {
                    case GameModes.GameMode.Free:
                        manager.onFixedFree -= InvokeFixedAction;
                        manager.onFree -= InvokeAction;
                        break;
                    case GameModes.GameMode.Lateral:
                        manager.onFixedLateral -= InvokeFixedAction;
                        manager.onLateral -= InvokeAction;
                        break;
                    case GameModes.GameMode.Attack:
                        manager.onFixedAttack -= InvokeFixedAction;
                        manager.onAttack -= InvokeAction;
                        break;
                }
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
