using System;
using SERES.Systems.PhaseSystem;
using UnityEngine;

namespace SERES.Systems.CharacterSystem
{
    public class CharacterManager: PhaseManager
    {
        public GameModes.GameMode gameMode => _gameMode;

        // Events owned by THIS manager. Only controllers subscribed to this instance receive them.
        public event Action onFree;
        public event Action onFixedFree;
        public event Action onReset;

        [SerializeField]
        private GameModes.GameMode _gameMode;

        public override void OnGamePlay()
        {
            base.OnGamePlay();
            switch(_gameMode)
            {
                case GameModes.GameMode.Free:
                    onFree?.Invoke();
                    break;
            }
        }

        public override void OnFixedGamePlay()
        {
            base.OnFixedGamePlay();
            switch(_gameMode)
            {
                case GameModes.GameMode.Free:
                    onFixedFree?.Invoke();
                    break;
            }
        }
        public override void OnInit()
        {
            base.OnInit();
            onReset?.Invoke();
        }
        public override void OnPause()
        {
            base.OnPause();
            onReset?.Invoke();
        }
        public override void OnGameOver()
        {
            base.OnGameOver();
            onReset?.Invoke();
        }


        public GameModes.GameMode GetGameMode()
        {
            return _gameMode;
        }
    }
}
