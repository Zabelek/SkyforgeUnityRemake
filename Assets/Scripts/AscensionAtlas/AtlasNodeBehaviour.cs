using System;
using System.Linq;
using UnityEngine;

public class AtlasNodeBehaviour : MonoBehaviour
{
    public const float DOUBLE_CLICK_TIME = 0.3f;
    public static Color ACTIVE_COLOR = new Color(1, 0.988f, 0.694f, 1);
    public static Color INACTIVE_COLOR = new Color(0.792f, 0.792f, 0.792f, 1);
    public const float SMALL_EFFECT_MULTIPLIER = 0.25f;

    #region Variables
    public EventHandler OnActivation;
    [SerializeField] protected AscensionAtlasBehaviour _atlas;
    [SerializeField] protected Transform _smallIconsContainer, _bigIconsContainer;
    [SerializeField] protected SpriteRenderer _displayIcon, _activeBorderIcon, _displayIconSmall, _borderIconSmall;
    [SerializeField] protected Collider _bigCollider, _smallCollider;
    [SerializeField] protected Transform _activeBorderMesh;
    [SerializeField] protected AtlasNodeUnlockVisualEffect _unlockEffectBase, _unlockEffectSmallBase;
    [SerializeField] protected SoundEffectSO _unlockSound, _lockedClickSound;
    private Sprite _regularSprite, _activatedSprite;
    public PerkSO PerkSO;
    private bool _isMouseHovered;
    public bool IsActive { get; protected set; }
    private float _doubleClickTimer;
    public AtlasNodeBehaviour[] ChildNodes;
    protected bool _bigNodeDisplaying = false;
    public bool IsInRunicPattern { get; set; } = false;
    public bool IsRunicPatternCenter { get; set; } = false;
    #endregion

    #region Mono
    protected void Awake()
    {
        if(PerkSO != null)
        {
            if(PerkSO.CustomAtlasIcon != null)
            {
                _regularSprite = PerkSO.CustomAtlasIcon;
            }
            else if (PerkSO.AtlasIcon == PerkSO.AtlasIconType.Ball)
            {
                _regularSprite = _atlas.IconBallSprite;
                _activatedSprite = _atlas.IconBallSpriteSelected;
            }
            else if (PerkSO.AtlasIcon == PerkSO.AtlasIconType.Cross)
            {
                _regularSprite = _atlas.IconCrossSprite;
                _activatedSprite = _atlas.IconCrossSpriteSelected;
            }
            else
            {
                _regularSprite = _atlas.IconBoxSprite;
                _activatedSprite = _atlas.IconBoxSpriteSelected;
            }
        }
        else
        {
            _regularSprite = _atlas.IconBoxSprite;
            _activatedSprite = _atlas.IconBoxSpriteSelected;
        }
        SetToActive(false);
        SetDisplayIconSprite();
        SetDisplayIconSpriteSmall();
        _isMouseHovered = false;
        _doubleClickTimer = 0;

        _bigIconsContainer.gameObject.SetActive(false);
        _smallIconsContainer.gameObject.SetActive(true);
        _bigCollider.enabled = false;
        _smallCollider.enabled = true;
        _bigNodeDisplaying = false;
    }
    protected virtual void Update()
    {
        if(_atlas.NodesBig && _bigNodeDisplaying==false)
        {
            _smallIconsContainer.gameObject.SetActive(false);
            _smallCollider.enabled = false;
            if (!IsInRunicPattern || (IsInRunicPattern && IsRunicPatternCenter))
            {
                _bigIconsContainer.gameObject.SetActive(true);
                _bigCollider.enabled = true;
            }
            _bigNodeDisplaying = true;
        }
        else if(!_atlas.NodesBig && _bigNodeDisplaying == true)
        {
            _bigIconsContainer.gameObject.SetActive(false);
            _smallIconsContainer.gameObject.SetActive(true);
            _bigCollider.enabled = false;
            _smallCollider.enabled = true;
            _bigNodeDisplaying = false;
        }
    }
    private void FixedUpdate()
    {
        if(_doubleClickTimer>0)
        {
            _doubleClickTimer -= Time.fixedDeltaTime;
            if (_doubleClickTimer < 0)
                _doubleClickTimer = 0;
        }
    }
    #endregion

    #region Methods
    private void SetDisplayIconSpriteSmall()
    {
        //Sprite Renderers have different sizes based on the image resolution. It needs to be rescaled to stay in bounds of the node
        Quaternion oldRotation = _displayIconSmall.transform.rotation;
        _displayIconSmall.transform.rotation = Quaternion.Euler(0, 0, 0);
        Vector3 oldSize = _displayIconSmall.bounds.size;
        _displayIconSmall.sprite = _regularSprite;
        var newSprite = _displayIconSmall.sprite;
        Vector3 newSize = _displayIconSmall.bounds.size;
        _displayIconSmall.transform.localScale = new Vector3(_displayIconSmall.transform.localScale.x * oldSize.x / newSize.x, _displayIconSmall.transform.localScale.y * oldSize.y / newSize.y,
            _displayIconSmall.transform.localScale.z * oldSize.z / newSize.z);
        _displayIconSmall.transform.rotation = oldRotation;
    }
    private void SetDisplayIconSprite()
    {
        //Sprite Renderers have different sizes based on the image resolution. It needs to be rescaled to stay in bounds of the node
        Quaternion oldRotation = _displayIcon.transform.rotation;
        _displayIcon.transform.rotation = Quaternion.Euler(0, 0, 0);
        Vector3 oldSize = _displayIcon.bounds.size;
        _displayIcon.sprite = _regularSprite;
        var newSprite = _displayIcon.sprite;
        Vector3 newSize = _displayIcon.bounds.size;
        _displayIcon.transform.localScale = new Vector3(_displayIcon.transform.localScale.x * oldSize.x / newSize.x, _displayIcon.transform.localScale.y * oldSize.y / newSize.y,
            _displayIcon.transform.localScale.z * oldSize.z / newSize.z);
        _displayIcon.transform.rotation = oldRotation;
    }
    public virtual void SetToActive(bool active)
    {
        if(active)
        {
            IsActive = true;
            if (PerkSO.CustomAtlasIcon != null)
                _displayIcon.color = ACTIVE_COLOR;
            else
                _displayIcon.sprite = _activatedSprite;
            if (_activeBorderIcon != null)
                _activeBorderIcon.gameObject.SetActive(true);
            if (_activeBorderMesh != null)
                _activeBorderMesh.gameObject.SetActive(true);
            if (_displayIconSmall != null)
                _displayIconSmall.color = ACTIVE_COLOR;
            if (_borderIconSmall != null)
                _borderIconSmall.color = ACTIVE_COLOR;
        }
        else
        {
            IsActive = false;
            if (PerkSO.CustomAtlasIcon != null)
                _displayIcon.color = INACTIVE_COLOR;
            else
                _displayIcon.sprite = _regularSprite;
            if (_activeBorderIcon != null)
                _activeBorderIcon.gameObject.SetActive(false);
            if (_activeBorderMesh != null)
                _activeBorderMesh.gameObject.SetActive(false);
            if(_displayIconSmall!= null)
                _displayIconSmall.color = INACTIVE_COLOR;
            if (_borderIconSmall != null)
                _borderIconSmall.color = INACTIVE_COLOR;
        }
        OnActivation?.Invoke(this, EventArgs.Empty);
    }
    #endregion

    #region EventHandlers
    public virtual void OnPointerEnter()
    {
        _isMouseHovered = true;
        _atlas.NodeSelectionSprite.transform.position = this.transform.position;
        if (_bigNodeDisplaying)
            _atlas.NodeSelectionSprite.transform.localScale = new Vector3(1,1,1);
        else
            _atlas.NodeSelectionSprite.transform.localScale = new Vector3(1, 1, 1) * SMALL_EFFECT_MULTIPLIER;
        _atlas.NodeSelectionSprite.SettActivated(IsActive);
        _atlas.NodeSelectionSprite.gameObject.SetActive(true);


    }
    public void OnPointerExit()
    {
        _isMouseHovered = false;
        _atlas.NodeSelectionSprite.gameObject.SetActive(false);
    }
    public void OnPointerUp()
    {
        if(_isMouseHovered && !IsActive)
        {
            if(_doubleClickTimer<=0)
            {
                _doubleClickTimer = DOUBLE_CLICK_TIME;
            }
            else
            {
                if (UnlockPerk())
                    SetToActive(true);
            }
        }
    }
    private bool UnlockPerk()
    {
        if (PerkSO != null)
        {
            if (SkyforgeLoader.CurrentProfile.GameplayResources.AelionEidoses >= PerkSO.EidosCost && !SkyforgeLoader.CurrentProfile.AcquiredPerks.Any(p => p.PerkID == PerkSO.ID)
                && _atlas.CheckChainUnlockCondition(this))
            {
                if(_bigNodeDisplaying==false)
                {
                    var effect = Instantiate(_unlockEffectSmallBase, _atlas.transform);
                    effect.transform.position = this.transform.position;
                }
                else
                {
                    var effect = Instantiate(_unlockEffectBase, _atlas.transform);
                    effect.transform.position = this.transform.position;
                }
                var perkState = new UserProfile.PerkState() { PerkID = PerkSO.ID, Enabled = true };
                SoundManager.UIInstance.PlayGlobalSFX(_unlockSound);
                SkyforgeLoader.CurrentProfile.AcquiredPerks.Add(perkState);
                SkyforgeLoader.CurrentProfile.GameplayResources.AelionEidoses -= PerkSO.EidosCost;
                SkyforgeLoader.EnablePerk(PerkSO);
                SkyforgeLoader.PerksChanged = true;
                return true;
            }
            else
            {
                SoundManager.UIInstance.PlayGlobalSFX(_lockedClickSound);
            }
        }
        return false;
    }
    #endregion
}
