using SERES.Systems.CameraSystem;
using SERES.Systems.CharacterSystem;
using UnityEngine;

namespace SERES.Mechanics
{
    public class CharacterZone: MonoBehaviour
    {
        public CharacterZoneItem characterZoneItem;

        private CameraManager _cameraManager;

        void Update()
        {
            if(!_cameraManager && FindAnyObjectByType<CameraManager>()) _cameraManager = FindAnyObjectByType<CameraManager>();
        }

        private void OnTriggerEnter(Collider collider)
        {
            if(collider.GetComponent<CharacterManager>() && _cameraManager)
            {
                _cameraManager.SetCharacterZone(characterZoneItem);
            }
        }
    }
}