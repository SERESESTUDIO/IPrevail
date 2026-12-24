using SERES.Systems.CameraSystem;
using UnityEngine;

namespace SERES.Mechanics
{
    public class LateralCamera: MonoBehaviour
    {
        public GameObject mainCamera;
        public CameraManager cameraManager;
        public Vector2 targetOffset;
        public Vector3 smooth;
        public float rotationSmooth;

        private CharacterCameraTarget[] _targets;
        public void Action()
        {
            _targets = FindObjectsByType<CharacterCameraTarget>(FindObjectsSortMode.InstanceID);
            if(_targets.Length == 1) FollowTarget(_targets[0].transform.position); 
            else if(_targets.Length > 1)
            {
                FollowTarget(GetTargetFromVectorArray(_targets, 50));
            }
        }
        private void FollowTarget(Vector3 target)
        {
            Vector3 passPoss = new Vector3(target.x + targetOffset.x, target.y + targetOffset.y, cameraManager.GetCharacterZone().lateralDistance);
            float xPoss = Mathf.Lerp(mainCamera.transform.position.x, passPoss.x, smooth.x * Time.fixedDeltaTime);
            float yPoss = Mathf.Lerp(mainCamera.transform.position.y, passPoss.y, smooth.y * Time.fixedDeltaTime);
            float zPoss = Mathf.Lerp(mainCamera.transform.position.z, passPoss.z, smooth.z * Time.fixedDeltaTime);
            Vector3 finalPosition = GetVectorByRestrictions(new Vector3(xPoss, yPoss, zPoss), cameraManager.GetCharacterZone());
            mainCamera.transform.position = finalPosition;
            Quaternion quaternion = new Quaternion();
            quaternion.eulerAngles = Vector3.zero;
            mainCamera.transform.rotation = Quaternion.Lerp(mainCamera.transform.rotation, quaternion, rotationSmooth * Time.fixedDeltaTime);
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
        public void Reset()
        {
            
        }
    }
}