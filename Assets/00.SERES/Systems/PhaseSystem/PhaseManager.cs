using UnityEngine;

namespace SERES.Systems.PhaseSystem
{
    public class PhaseManager : MonoBehaviour
    {
        private static PhaseManager _phaseManager;
        private static PhaseMode _phaseMode;
        public enum PhaseMode { Init, GamePlay, Pause, GameOver }

        void Awake()
        {
            if (!_phaseManager) _phaseManager = this;
            else
            {
                //if (_phaseManager != this) Destroy(this.gameObject);
            }
        }
        void Update()
        {
            switch (_phaseMode)
            {
                case PhaseMode.Init:
                    OnInit();
                    break;
                case PhaseMode.GamePlay:
                    OnGamePlay();
                    break;
                case PhaseMode.Pause:
                    OnPause();
                    break;
                case PhaseMode.GameOver:
                    OnGameOver();
                    break;
            }
        }
        void FixedUpdate()
        {
            switch (_phaseMode)
            {
                case PhaseMode.GamePlay:
                    OnFixedGamePlay();
                    break;
            }
        }

        public void SetPhaseMode(PhaseMode newPhaseMode)
        {
            _phaseMode = newPhaseMode;
        }

        public virtual void OnInit() { }
        public virtual void OnGamePlay() { }
        public virtual void OnFixedGamePlay() { }
        public virtual void OnPause() { }
        public virtual void OnGameOver() { }
    }
}