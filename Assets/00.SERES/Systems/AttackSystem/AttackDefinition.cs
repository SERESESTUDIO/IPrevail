using UnityEngine;

namespace SERES.Systems.AttackSystem
{
    [CreateAssetMenu(fileName = "AttackDefinition", menuName = "SERES/Definitions/Attack", order = 0)]
    public class AttackDefinition: ScriptableObject
    {
        public string attackName;
        public int attackIndex;
        public float delay;
    }
}