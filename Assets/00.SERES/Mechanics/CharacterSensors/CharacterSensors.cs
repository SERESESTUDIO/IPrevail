using System;
using UnityEngine;

namespace SERES.Mechanics
{
    public class CharacterSensors: MonoBehaviour
    {
        public Rigidbody rBody;
        public SensorBlock sensorBlock => _sensorBlock;
        
        [SerializeField]
        private SensorBlock _sensorBlock;
        private void FixedUpdate()
        {
            _sensorBlock.frontFloor.active = CheckSensor(_sensorBlock.frontFloor);
            _sensorBlock.centralFloor.active = CheckSensor(_sensorBlock.centralFloor);
            _sensorBlock.backFloor.active = CheckSensor(_sensorBlock.backFloor);
        }
        private bool CheckSensor(SensorItem sensor)
        {
            // Rotate the local offset by the character's rotation so it follows its facing direction.
            Vector3 origin = rBody.position + rBody.rotation * sensor.offset;
            return IsCollisionate(origin, Vector3.down, sensor.hitMask, sensor.distance, sensor.limit, sensor.activeColor, sensor.inactiveColor);
        }
        private bool IsCollisionate(Vector3 origin, Vector3 direction, LayerMask mask, float distance, float limitDistance, Color activeColor, Color inactiveColor)
        {
            Ray ray = new Ray(origin, direction);
            if(Physics.Raycast(ray, out RaycastHit hit, distance, mask))
            {
                float actualDistance = (origin - hit.point).magnitude;
                if(actualDistance <= limitDistance) {
                    Debug.DrawLine(origin, hit.point, activeColor);
                    return true;
                }
                else
                {
                    Debug.DrawLine(origin, hit.point, inactiveColor);
                }
            }
            return false;
        }
        public SensorBlock GetSensors()
        {
            return _sensorBlock;
        }
    }

    [Serializable]
    public class SensorBlock
    {
        public SensorItem frontFloor;
        public SensorItem centralFloor;
        public SensorItem backFloor;
    }
    [Serializable]
    public class SensorItem
    {
        public LayerMask hitMask;
        public float distance;
        public float limit;
        public Vector3 offset;
        public Color activeColor;
        public Color inactiveColor;
        public bool active;
    }
}