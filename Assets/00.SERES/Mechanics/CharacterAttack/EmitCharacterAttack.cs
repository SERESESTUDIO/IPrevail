using System.Collections.Generic;
using SERES.Systems;
using SERES.Systems.CharacterSystem;
using SERES.Systems.PhaseSystem;
using UnityEngine;

namespace SERES.Mechanics
{
    public class EmitCharacterAttack : PhaseManager
    {
        public CharacterManager characterManager;
        public CharacterInputs characterInputs;
        public CharacterAnimations characterAnimations;
        public int maxBuffer;
        public float delay;

        [SerializeField]
        private List<CharacterAction> _characterActionsBuffer;
        private bool _saveHitState;
        private bool _saveKickState;
        private float _timer;
        private CharacterAction _fastAttack;

        public enum CharacterAction { Hit, Kick }
        private GameModes.GameMode _savePreviewsGameMode;

        public override void OnGamePlay()
        {
            base.OnGamePlay();
            if (_saveHitState != characterInputs.hit.action.IsPressed())
            {
                if (characterInputs.hit.action.IsPressed())
                {
                    _characterActionsBuffer.Add(CharacterAction.Hit);
                    ExecuteAttack(CharacterAction.Hit);
                }
                _saveHitState = characterInputs.hit.action.IsPressed();
            }
            if (_saveKickState != characterInputs.kick.action.IsPressed())
            {
                if (characterInputs.kick.action.IsPressed())
                {
                    _characterActionsBuffer.Add(CharacterAction.Kick);
                    ExecuteAttack(CharacterAction.Kick);
                }
                _saveKickState = characterInputs.kick.action.IsPressed();
            }
            if (_characterActionsBuffer.Count > maxBuffer)
            {
                _characterActionsBuffer.RemoveAt(_characterActionsBuffer.Count - 1);
            }

            if (_characterActionsBuffer.Count != 0)
            {
                _timer += Time.deltaTime;
                if (_timer >= delay)
                {
                    _timer = 0;
                    _characterActionsBuffer.Clear();
                }
            }
            if (characterManager.GetGameMode() != GameModes.GameMode.Attack) _savePreviewsGameMode = characterManager.GetGameMode();
        }
        private void ExecuteAttack(CharacterAction action)
        {
            _fastAttack = action;
            characterAnimations.BlockAttackState(true);
            characterManager.SetGameMode(Systems.GameModes.GameMode.Attack);
        }
        public CharacterAction[] GetCharacterActions()
        {
            return _characterActionsBuffer.ToArray();
        }
        public CharacterAction GetFastAction()
        {
            return _fastAttack;
        }
        public void RestartPreviewsMode()
        {
            characterManager.SetGameMode(_savePreviewsGameMode);
            characterAnimations.BlockAttackState(false);
        }
    }
}