using UnityEngine;
using UnityEngine.Events;

namespace SERES.Systems.CameraSystem
{
    public class CameraController: MonoBehaviour
    {
        public CameraManager manager;
        public GameModes.GameMode myMode;
        public UnityEvent onFixedAction;
        public UnityEvent onAction;
        public UnityEvent onReset;

        private GameModes.GameMode _saveCameraMode;

        private void Awake()
        {
            Execution();
            manager.onReset += InvokeResetAction;
        }
        private void Update()
        {
            if (_saveCameraMode != manager.GetGameMode())
            {
                Execution();
                _saveCameraMode = manager.GetGameMode();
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