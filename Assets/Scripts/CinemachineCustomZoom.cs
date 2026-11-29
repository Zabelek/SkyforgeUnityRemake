using Unity.Cinemachine;
using UnityEngine;

public class CinemachineCustomZoom : MonoBehaviour
{
    #region Variables
    private CinemachineOrbitalFollow _cameraOrbital;
    private CinemachineFollow _cameraNormal;
    [Tooltip("Zoom smoothing animation speed")]
    [SerializeField] private int _easeSpeed = 1;
    [SerializeField] private float _stopEaseTreshold = 0.0001f;
    [Header("Orbital Follow Variables")]
    [Tooltip("minimal distance the camera allows")]
    [SerializeField] private float _minDistance = 1;
    [Tooltip("Maximal distance the camera allows (when offset is applied, the distance from camera might actually be higher)")]
    [SerializeField] private float _maxDistance = 15;
    private float _destinationDistance = 0;
    public float DistanceOffset = 0;
    [Header("Normal Follow Variables")]
    public float _maxDistanceY = 1;
    public float _maxDistanceZ = 1;
    public float _minDistanceY = 1;
    public float _minDistanceZ = 1;
    public float _scrollSpeed = 1;
    public float _destinationY = 0;
    public float _destinationZ = 0;
    #endregion

    #region Mono
    private void Start()
    {
        _cameraOrbital = GetComponent<CinemachineOrbitalFollow>();
        if (_cameraOrbital == null)
        {
            _cameraNormal = GetComponent<CinemachineFollow>();
            _destinationY = _cameraNormal.FollowOffset.y;
            _destinationZ = _cameraNormal.FollowOffset.z;
}
        else
        {
            _destinationDistance = _cameraOrbital.Radius;
        }
    }
    private void LateUpdate()
    {
        //For Orbital
        if (_cameraOrbital != null)
        {
            if (Input.mouseScrollDelta.y != 0)
            {
                _destinationDistance -= Input.mouseScrollDelta.y;
                if (_destinationDistance < _minDistance + DistanceOffset)
                {
                    _destinationDistance = _minDistance + DistanceOffset;
                }
                else if (_destinationDistance > _maxDistance + DistanceOffset)
                {
                    _destinationDistance = _maxDistance + DistanceOffset;
                }
            }
            if (_destinationDistance - DistanceOffset != _cameraOrbital.Radius)
            {
                for (int i = 0; i < _easeSpeed; i++)
                {
                    var currentAmount = (((_destinationDistance + DistanceOffset) - _cameraOrbital.Radius) * Time.deltaTime);
                    _cameraOrbital.Radius += currentAmount;
                    if (Mathf.Abs(currentAmount) < _stopEaseTreshold)
                    {
                        _cameraOrbital.Radius = _destinationDistance + DistanceOffset;
                        break;
                    }
                }
            }
        }
        //for normal
        else if (_cameraNormal != null)
        {
            if (Input.mouseScrollDelta.y != 0)
            {
                _destinationY -= Input.mouseScrollDelta.y * _scrollSpeed;
                _destinationZ += Input.mouseScrollDelta.y * _scrollSpeed;
            }
            if (_destinationY < _minDistanceY)
                _destinationY = _minDistanceY;
            else if (_destinationY > _maxDistanceY)
                _destinationY = _maxDistanceY;
            if (_destinationZ < _minDistanceZ)
                _destinationZ = _minDistanceZ;
            else if (_destinationZ > _maxDistanceZ)
                _destinationZ = _maxDistanceZ;
            if (_destinationY != _cameraNormal.FollowOffset.y || _destinationZ != _cameraNormal.FollowOffset.z)
            {
                for (int i = 0; i < _easeSpeed; i++)
                {
                    var currentAmountZ = (((_destinationZ) - _cameraNormal.FollowOffset.z) * Time.deltaTime);
                    var currentAmountY = (((_destinationY) - _cameraNormal.FollowOffset.y) * Time.deltaTime);
                    _cameraNormal.FollowOffset = new Vector3(_cameraNormal.FollowOffset.x, _cameraNormal.FollowOffset.y + currentAmountY,
                        _cameraNormal.FollowOffset.z + currentAmountZ);
                    if (Mathf.Abs(currentAmountZ) + Mathf.Abs(currentAmountY) < _stopEaseTreshold)
                    {
                        _cameraNormal.FollowOffset = new Vector3(_cameraNormal.FollowOffset.x, _destinationY, _destinationZ);
                        break;
                    }
                }
            }
        }       
    }
    public void SetRadius(float camFreezeRadiusValue)
    {
        _destinationDistance = camFreezeRadiusValue;
    }
    #endregion
}
