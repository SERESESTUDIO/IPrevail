using UnityEngine;
using UnityEngine.Events;

namespace SERES.Systems.PhaseSystem
{
    public class PhaseUpdateControl : PhaseManager
    {
        public PhaseMode phaseMode;
        public UnityEvent onUpdate;
        public UnityEvent onReset;
        [Header("Only for GamePlay mode")]
        public UnityEvent onFixedUpdate;

        private bool activeInit;
        private bool activeGamePlay;
        private bool activePause;
        private bool activeGameOver;
        public override void OnInit()
        {
            base.OnInit();
            if (phaseMode == PhaseMode.Init)
            {
                onUpdate.Invoke();
                activeInit = true;
            }
            else ExecuteReset();
        }
        public override void OnGamePlay()
        {
            base.OnGamePlay();
            if (phaseMode == PhaseMode.GamePlay)
            {
                onUpdate.Invoke();
                activeGamePlay = true;
            }
            else ExecuteReset();
        }
        public override void OnFixedGamePlay()
        {
            base.OnFixedGamePlay();
            if (phaseMode == PhaseMode.GamePlay)
            {
                onFixedUpdate.Invoke();
            }
            else ExecuteReset();
        }
        public override void OnPause()
        {
            base.OnPause();
            if (phaseMode == PhaseMode.Pause)
            {
                onUpdate.Invoke();
                activePause = true;
            }
            else ExecuteReset();
        }
        public override void OnGameOver()
        {
            base.OnGameOver();
            if (phaseMode == PhaseMode.Pause)
            {
                onUpdate.Invoke();
                activeGameOver = true;
            }
            else ExecuteReset();
        }
        private void ExecuteReset()
        {
            if (phaseMode == PhaseMode.Init && activeInit)
            {
                onReset.Invoke();
                activeInit = false;
            }
            if (phaseMode == PhaseMode.GamePlay && activeGamePlay)
            {
                onReset.Invoke();
                activeGamePlay = false;
            }
            if (phaseMode == PhaseMode.Pause && activePause)
            {
                onReset.Invoke();
                activePause = false;
            }
            if (phaseMode == PhaseMode.GameOver && activeGameOver)
            {
                onReset.Invoke();
                activeGameOver = false;
            }
        }
    }
}