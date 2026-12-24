using SERES.Systems.CameraSystem;
using SERES.Systems.CharacterSystem;
using UnityEngine;

namespace SERES.Mechanics
{
    public class CharacterZone: MonoBehaviour
    {
        public CharacterZoneItem characterZoneItem;
        public float startTimer = 0.5f;

        private CameraManager _cameraManager;
        private CharacterManager[] _characterManagers;
        private float _timer;

        void Awake()
        {
            GetComponent<Collider>().enabled = false;
        }
        void Update()
        {
            if(!_cameraManager && FindAnyObjectByType<CameraManager>()) _cameraManager = FindAnyObjectByType<CameraManager>();
            _characterManagers = FindObjectsByType<CharacterManager>(FindObjectsSortMode.None);
            if(_timer < startTimer)
            {
                _timer += Time.deltaTime;
            }
            else if(_timer >= startTimer && GetComponent<Collider>().enabled == false)
            {
                GetComponent<Collider>().enabled = true;
            }
        }

        private void OnTriggerEnter(Collider collider)
        {
            if(collider.GetComponent<CharacterManager>() && _cameraManager)
            {
                _cameraManager.SetCharacterZone(characterZoneItem);
                foreach(CharacterManager character in _characterManagers)
                {
                    character.SetCharacterZone(characterZoneItem);
                }
            }
        }
    }
}