using System;
using SERES.Systems.PhaseSystem;
using UnityEngine;

namespace SERES.Systems.CameraSystem
{
    public class CameraManager : PhaseManager
    {
        public GameModes.GameMode gameMode => _gameMode;
        public event Action onFree;
        public event Action onLateral;
        public event Action onFixedFree;
        public event Action onFixedLateral;
        public event Action onReset;
        
        [SerializeField]
        private CharacterZoneItem _actualCharacterZone;

        [SerializeField]
        private GameModes.GameMode _gameMode;

        public override void OnGamePlay()
        {
            base.OnGamePlay();
            switch (_gameMode)
            {
                case GameModes.GameMode.Free:
                    onFree?.Invoke();
                    break;
                case GameModes.GameMode.Lateral:
                    onLateral?.Invoke();
                    break;
            }
        }

        public override void OnFixedGamePlay()
        {
            base.OnFixedGamePlay();
            switch (_gameMode)
            {
                case GameModes.GameMode.Free:
                    onFixedFree?.Invoke();
                    break;
                case GameModes.GameMode.Lateral:
                    onFixedLateral?.Invoke();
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
        public void SetCharacterZone(CharacterZoneItem characterZone)
        {
            _actualCharacterZone = characterZone;
            _gameMode = _actualCharacterZone.gameMode;
        }
        public CharacterZoneItem GetCharacterZone()
        {
            return _actualCharacterZone;
        }
    }
    [Serializable]
    public class CharacterZoneItem
    {
        public GameModes.GameMode gameMode;
        public bool activeFrontLimit;
        public float frontLimit;
        public bool activeBackLimit;
        public float backLimit;
        public bool activeUpLimit;
        public float upLimit;
        public bool activeDownLimit;
        public float downLimit;
        public bool activeLeftLimit;
        public float leftLimit;
        public bool activeRightLimit;
        public float rightLimit;
        public float lateralDistance;
    }
    
}