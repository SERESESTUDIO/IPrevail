using System.Collections;
using SERES.Systems;
using SERES.Systems.AttackSystem;
using UnityEngine;
namespace SERES.Mechanics
{
    public class CharacterAttack : MonoBehaviour
    {
        public CharacterAnimations characterAnimations;
        public EmitCharacterAttack emitCharacterAttack;
        public Rigidbody rBody;
        public int startPunchIndex;
        public int finalPunchIndex;
        public int startKickIndex;
        public int finalKickIndex;
        public AttackDefinition[] attackDefinitions;

        private bool _active;
        private AttackDefinition _actualAttackDefinition;
        private float _timer;

        private EmitCharacterAttack.CharacterAction firstCharacterAction;
        public void Action()
        {
            if (!_active)
            {
                rBody.useGravity = false;
                if (emitCharacterAttack.GetCharacterActions().Length > 0)
                {
                    firstCharacterAction = emitCharacterAttack.GetFastAction();
                }
                if (firstCharacterAction == EmitCharacterAttack.CharacterAction.Hit)
                {
                    int ranPunch = Random.Range(startPunchIndex, finalPunchIndex + 1);
                    characterAnimations.SetAttack(attackDefinitions[ranPunch].attackIndex);
                    _actualAttackDefinition = attackDefinitions[ranPunch];
                }
                if (firstCharacterAction == EmitCharacterAttack.CharacterAction.Kick)
                {
                    int ranKick = Random.Range(startKickIndex, finalKickIndex + 1);
                    characterAnimations.SetAttack(attackDefinitions[ranKick].attackIndex);
                    _actualAttackDefinition = attackDefinitions[ranKick];
                }
                _active = true;
            }
            _timer += Time.deltaTime;
            if (_timer >= _actualAttackDefinition.delay) emitCharacterAttack.RestartPreviewsMode();
        }
        public void Reset()
        {
            _active = false;
            if (_timer != 0) rBody.useGravity = true;
            _timer = 0;
        }
    }
}