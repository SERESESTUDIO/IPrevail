using System;
using SERES.Systems.CameraSystem;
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
        public event Action onLateral;
        public event Action onFixedLateral;
        public event Action onAttack;
        public event Action onFixedAttack;
        public event Action onReset;

        [SerializeField]
        private GameModes.GameMode _gameMode;
        private CharacterZoneItem _actualCharacterZone;

        public override void OnGamePlay()
        {
            base.OnGamePlay();
            switch(_gameMode)
            {
                case GameModes.GameMode.Free:
                    onFree?.Invoke();
                    break;
                case GameModes.GameMode.Lateral:
                    onLateral?.Invoke();
                    break;
                case GameModes.GameMode.Attack:
                    onAttack?.Invoke();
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
                case GameModes.GameMode.Lateral:
                    onFixedLateral?.Invoke();
                    break;
                case GameModes.GameMode.Attack:
                    onFixedAttack?.Invoke();
                    break;
            }
        }
        public void SetCharacterZone(CharacterZoneItem characterZone)
        {
            _actualCharacterZone = characterZone;
            _gameMode = _actualCharacterZone.gameMode;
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

        public void SetGameMode(GameModes.GameMode gameMode)
        {
            _gameMode = gameMode;
        }
        public GameModes.GameMode GetGameMode()
        {
            return _gameMode;
        }
    }
}
