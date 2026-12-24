using SERES.Systems.CameraSystem;
using UnityEngine;

namespace SERES.Mechanics
{
    public class CharacterCamera : MonoBehaviour
    {
        public GameObject mainCamera;
        public CameraManager cameraManager;
        public Vector3 offset;
        public float ySmooth;
        public float smooth;
        public float rotationSmooth;
        public Vector3 targetOffset;
        public float limitStartSmooth;
        [Range(0,100)]
        public float firstPlayerPercent;
        [SerializeField]
        private float _startSmooth = 0;
        private CharacterCameraTarget[] _targets;
        public void Action()
        {
            _targets = FindObjectsByType<CharacterCameraTarget>(FindObjectsSortMode.InstanceID);
            if(_targets.Length == 1) FollowTarget(_targets[0].transform.position); 
            else if(_targets.Length > 1)
            {
                FollowTarget(GetTargetFromVectorArray(_targets, firstPlayerPercent));
            }
        }
        private Vector3 GetTargetFromVectorArray(CharacterCameraTarget[] targets, float percent)
        {
            float x = 0;
            float y = 0;
            float z = 0;
            foreach(CharacterCameraTarget tar in targets)
            {
                x += tar.transform.position.x;
                y += tar.transform.position.y;
                z += tar.transform.position.z;
            }
            x = x / targets.Length;
            y = y / targets.Length;
            z = z / targets.Length;

            Vector3 midTarget = new Vector3(x, y, z);
            return Vector3.Lerp(midTarget, targets[0].transform.position, percent * 0.01f);
        }
        private void FollowTarget(Vector3 target)
        {
            if(_startSmooth < 1) _startSmooth += Time.deltaTime * limitStartSmooth;
            else _startSmooth = 1;
            float yPosition = Mathf.Lerp(mainCamera.transform.position.y, target.y + offset.y, ySmooth * Time.fixedDeltaTime);
            Vector3 xzPosition = Vector3.Lerp(mainCamera.transform.position, target + offset, smooth * Time.fixedDeltaTime);
            Vector3 passPoss = new Vector3(xzPosition.x, yPosition, xzPosition.z);
            Vector3 passPosition = GetVectorByRestrictions(passPoss, cameraManager.GetCharacterZone());
            Vector3 finalPosition = Vector3.Lerp(mainCamera.transform.position, passPosition, _startSmooth);
            Quaternion quaternion = new Quaternion();
            Vector3 targetDirection = (target + targetOffset) - mainCamera.transform.position;
            quaternion.SetLookRotation(targetDirection);

            Quaternion finalRotation = Quaternion.Lerp(mainCamera.transform.rotation, quaternion, rotationSmooth * Time.fixedDeltaTime);
            finalRotation.eulerAngles = new Vector3(finalRotation.eulerAngles.x, 0,0);
            mainCamera.transform.position = finalPosition;
            mainCamera.transform.rotation = finalRotation;
        }
        private Vector3 GetVectorByRestrictions(Vector3 passPosition, CharacterZoneItem characterZone)
        {
            Vector3 finalPosition = passPosition;
            if(passPosition.z >= characterZone.backLimit && characterZone.activeBackLimit) finalPosition.z = characterZone.backLimit;
            if(passPosition.z <= characterZone.frontLimit && characterZone.activeFrontLimit) finalPosition.z = characterZone.frontLimit;
            if(passPosition.y >= characterZone.upLimit && characterZone.activeUpLimit) finalPosition.y = characterZone.upLimit;
            if(passPosition.y <= characterZone.downLimit && characterZone.activeDownLimit) finalPosition.y = characterZone.downLimit;
            if(passPosition.x <= characterZone.leftLimit && characterZone.activeLeftLimit) finalPosition.x = characterZone.leftLimit;
            if(passPosition.x >= characterZone.rightLimit && characterZone.activeRightLimit) finalPosition.x = characterZone.rightLimit;
            return finalPosition;
        }
        public void Reset()
        {
            _startSmooth = 0;
        }
    }
}