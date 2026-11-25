using System.Collections.Generic;
using System.Linq;
using Unity.Cinemachine;
using UnityEngine;

public class AscensionAtlasScene : MonoBehaviour
{
    #region Variables
    private List<AscensionAtlasBehaviour> _atlases;
    private AscensionAtlasBehaviour _currentlyDisplayedAtlas;
    [Tooltip("Cinemachine brain that will move the cametra in the AtlasView. It's of type SimpleStayInsideCollider not to cross the bounds of the atlas.")]
    [SerializeField] private SimpleStayInsideCollider _cinemachineTarget;
    [Tooltip("A follow camera brain reference in the atlas scene")]
    [SerializeField] private CinemachineFollow _followRef;
    [Tooltip("A custom zoom camera brain reference in the atlas scene")]
    [SerializeField] private CinemachineCustomZoom _customZoomRef;
    [Tooltip("A mouse drag UI component in the atlas scene")]
    [SerializeField] private MouseDrivenDynamicTransform _mouseX, _mouseY;
    [Tooltip("Monimum and maximum mouse drag influence on Atlas position (depending on zoom level)")]
    public float MinDragSpeed, MaxDragSpeed;
    #endregion

    #region Mono 
    private void Awake()
    {
        _atlases = new();
        foreach (var atlas in GetComponentsInChildren<AscensionAtlasBehaviour>())
        {
            _atlases.Add(atlas);
            atlas.gameObject.SetActive(false);
        }
    }
    private void Update()
    {
        var percent = (_customZoomRef._destinationY - _customZoomRef._minDistanceY) / (_customZoomRef._maxDistanceY - _customZoomRef._minDistanceY);
        var value = Mathf.Lerp(MinDragSpeed, MaxDragSpeed, percent);
        _mouseX.TransformSpeed = value;
        _mouseY.TransformSpeed = value;
    }
    #endregion

    #region Methods
    public void UpdateUnlockedNodes()
    {
        _currentlyDisplayedAtlas.UpdateUnlockedNodes();
    }
    public void ShowCharacterAtlas()
    {
        foreach(var atlasToDisable in _atlases)
        {
            atlasToDisable.gameObject.SetActive(false);
        }
        //Only the character atlast should have this field = null
        var atlas = _atlases.FirstOrDefault(a => a.HeroClassSO == null);
        ShowAtlas(atlas);
    }
    public void ShowClassAtlas()
    {
        foreach (var atlasToDisable in _atlases)
        {
            atlasToDisable.gameObject.SetActive(false);
        }
        if (SkyforgeLoader.CurrentProfile != null)
        {
            var atlas = _atlases.FirstOrDefault(a => a.HeroClassSO?.ID == SkyforgeLoader.CurrentProfile.CurrentlyPickedClass);
            ShowAtlas(atlas);
        }
    }
    private void ShowAtlas(AscensionAtlasBehaviour atlas)
    {
        if (atlas != null)
        {
            atlas.gameObject.SetActive(true);
            _cinemachineTarget.Collider = atlas.AtlasBounds;
            _cinemachineTarget.transform.position = new Vector3(atlas.OriginPoint.position.x, _cinemachineTarget.transform.position.y, atlas.OriginPoint.position.z);
            _currentlyDisplayedAtlas = atlas;
        }
        UpdateUnlockedNodes();
    }
    public void SetCameraToCenter()
    {
        _cinemachineTarget.transform.position = new Vector3(_currentlyDisplayedAtlas.OriginPoint.position.x, _cinemachineTarget.transform.position.y, _currentlyDisplayedAtlas.OriginPoint.position.z);
    }
    #endregion
}
