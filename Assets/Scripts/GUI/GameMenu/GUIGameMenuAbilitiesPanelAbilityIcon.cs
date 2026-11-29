using System;
using UnityEngine;
using UnityEngine.UI;

public class GUIGameMenuAbilitiesPanelAbilityIcon : MonoBehaviour
{
    #region Variables
    [SerializeField] private Image _displayImage;
    public AbilitySO CurrentAbility;
    public PerkSO CurrentPerk;
    [SerializeField] private GUIGameMenuAbilitiesPanelControls _parentView;
    [SerializeField] private Transform _keyTransform;
    private GUICommonButton _button;
    #endregion

    #region Mono
    private void Awake()
    {
        _displayImage.gameObject.SetActive(true);
        if (CurrentAbility != null)
        {
            _displayImage.sprite = CurrentAbility.Icon;
        }
        else if (CurrentPerk != null)
        {
            _displayImage.sprite = CurrentPerk.SymbolIcon;
        }
        else
            _displayImage.gameObject.SetActive(false);
        _button = GetComponent<GUICommonButton>();
        if (_parentView!=null && _button != null)
        {
            _button.OnEnter += (a, b) => 
            {
                if(CurrentAbility!=null)
                {
                    _parentView.CurrentlyDisplayedAbility = CurrentAbility;
                    _parentView.PointerEnterAction(_button, EventArgs.Empty);
                }
                else if (CurrentPerk != null)
                {
                    _parentView.CurrentlyDisplayedPerk = CurrentPerk;
                    _parentView.PointerEnterAction(_button, EventArgs.Empty);
                }
            };
            _button.OnExit += _parentView.PointerExitAction;
        }
    }
    public void OnDestroy()
    {
        if (_button != null)
        {
            _button.OnEnter = null;
            _button.OnExit = null;
        }
    }
    #endregion

    #region Methods
    public void SetAbility(AbilitySO ability)
    {
        CurrentAbility = ability;
        _displayImage.gameObject.SetActive(true);
        if (_keyTransform != null)
            _keyTransform.gameObject.SetActive(true);
        if (CurrentAbility != null)
        {
            _displayImage.sprite = CurrentAbility.Icon;
        }
        else
            _displayImage.gameObject.SetActive(false);
    }
    public void SetPerk(PerkSO perk)
    {
        CurrentPerk = perk;
        _displayImage.gameObject.SetActive(true);
        if (CurrentPerk != null)
        {
            _displayImage.sprite = CurrentPerk.SymbolIcon;
        }
        else
            _displayImage.gameObject.SetActive(false);
    }
    public void SetLocked(bool locked)
    {
        if(locked)
        {
            if(_button!=null)
                _button.enabled = false;
            if (_keyTransform != null)
                _keyTransform.gameObject.SetActive(false);
            _displayImage.gameObject.SetActive(false);
        }
        else
        {
            if (_button != null)
                _button.enabled = true;
            if (_keyTransform != null)
                _keyTransform.gameObject.SetActive(true);
            _displayImage.gameObject.SetActive(true);
        }
    }
    #endregion

    #region EventHandlers
    #endregion
}
