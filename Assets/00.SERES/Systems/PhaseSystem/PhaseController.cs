using UnityEngine;

namespace SERES.Systems.PhaseSystem
{
    public class PhaseController: MonoBehaviour
    {
        public PhaseManager phaseManager;
        public PhaseManager.PhaseMode phaseMode => _phaseMode;

        private PhaseManager.PhaseMode _savePhaseMode;

        [SerializeField]
        private PhaseManager.PhaseMode _phaseMode;
        void Awake()
        {
            phaseManager.SetPhaseMode(_phaseMode);
        }

        void Update()
        {
            if(_savePhaseMode != _phaseMode)
            {
                phaseManager.SetPhaseMode(_phaseMode);
                _savePhaseMode = _phaseMode;
            }
        }

    }
}