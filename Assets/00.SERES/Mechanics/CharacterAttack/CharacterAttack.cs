using SERES.Systems.AttackSystem;
using UnityEngine;
namespace SERES.Mechanics
{
    public class CharacterAttack : MonoBehaviour
    {
        public CharacterInputs characterInputs;
        public CharacterAnimations characterAnimations;
        public int startPunchIndex;
        public int finalPunchIndex;
        public int startKickIndex;
        public int finalKickIndex;
        public AttackDefinition[] attackDefinitions;

        private bool _savePunchInputState;
        private bool _saveKickInputState;
        public void Action()
        {
            if(characterInputs.hit.action.IsPressed() != _savePunchInputState)
            {
                int ranPunch = Random.Range(startPunchIndex, finalPunchIndex + 1);
                if(characterInputs.hit.action.IsPressed()) characterAnimations.SetAttack(attackDefinitions[ranPunch].attackIndex);
                _savePunchInputState = characterInputs.hit.action.IsPressed();
            }
            if(characterInputs.kick.action.IsPressed() != _saveKickInputState)
            {
                int ranKick = Random.Range(startKickIndex, finalKickIndex + 1);
                if(characterInputs.kick.action.IsPressed()) characterAnimations.SetAttack(attackDefinitions[ranKick].attackIndex);
                _saveKickInputState = characterInputs.kick.action.IsPressed();
            }
        }
        public void Reset()
        {
            _savePunchInputState = false;
            _saveKickInputState = false;
        }
    }
}