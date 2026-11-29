using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class GUISymbolDropDownIcon : MonoBehaviour
{
    #region Variables
    public PerkSetSO PerkSet;
    [SerializeField] private GUICommonButton _buttonReference;
    [SerializeField] private GUICommonButton _openButton;
    [SerializeField] private Image _displayCurrentSymbolImage;
    private List<GUICommonButton> _symbolButtons;
    [SerializeField] private CanvasGroup _dropDown;
    [SerializeField] private Sprite _lockedSprite;
    [SerializeField] private Camera _uiCamera;
    [SerializeField] private GUIGameMenuAbilitiesPanelControls _parentPanel;
    private PerkSO _currentPerk;

    #endregion

    #region Mono
    private void Awake()
    {
        if(_parentPanel == null)
        {
            _parentPanel = GetComponentInParent<GUIGameMenuAbilitiesPanelControls>();
        }
        if(_parentPanel != null)
        {
            _openButton.OnClick += (a, b) =>
            {
                if (_symbolButtons.Count > 0) _dropDown.gameObject.SetActive(true);
                _parentPanel.PointerExitAction(_openButton, EventArgs.Empty);
            };
            _openButton.OnEnter += (a, b) =>
            {
                _parentPanel.CurrentlyDisplayedPerk = _currentPerk;
                _parentPanel.PointerEnterAction(_openButton, EventArgs.Empty);
            };
            _openButton.OnExit += _parentPanel.PointerExitAction;
        }
        UpdatePerkList();
        //To Do: add onPointerEnter, adding tooltip displayd like in the atlas
    }
    private void Update()
    {
        //if the player clicks somewhere outside the drop down, it hides
        if (Input.GetMouseButtonDown(0))
        {
            var lastClickPosition = Input.mousePosition;
            var rectTransform = _dropDown.GetComponent<RectTransform>();
            if (!RectTransformUtility.RectangleContainsScreenPoint(rectTransform, lastClickPosition, _uiCamera))
            {
                _dropDown.gameObject.SetActive(false);
            }
        }
    }
    #endregion

    #region Methods
    public void UpdatePerkList()
    {
        //first clear all existing buttons
        if (_symbolButtons == null)
            _symbolButtons = new();
        var buttonsToRemove = _symbolButtons.ToList();
        foreach (var button in buttonsToRemove)
        {
            button.ClearAllListeners();
            _symbolButtons.Remove(button);
            Destroy(button.gameObject);
        }
        // then add a button for every perk in the assigned perk that the player has unlocked
        if(SkyforgeLoader.CurrentProfile != null)
        {
            foreach(var perkSO in PerkSet.Perks)
            {
                if (SkyforgeLoader.CurrentProfile.AcquiredPerks.Any(p => p.PerkID == perkSO.ID && p.Enabled))
                {
                    SetCurrentPerk(perkSO);
                }
                if (SkyforgeLoader.CurrentProfile.AcquiredPerks.Any(p => p.PerkID == perkSO.ID))
                {
                    var button = Instantiate(_buttonReference, _dropDown.transform);
                    button.gameObject.SetActive(true);
                    button.transform.localRotation = _buttonReference.transform.localRotation;
                    button.GetComponentInChildren<Image>().sprite = perkSO.SymbolIcon;
                    button.OnClick += (a, b) =>
                    {
                        SkyforgeLoader.EnablePerk(perkSO);
                        SetCurrentPerk(perkSO);
                        _parentPanel.PointerExitAction(button, EventArgs.Empty);
                    };
                    button.OnEnter += (a, b) =>
                    {
                        _parentPanel.CurrentlyDisplayedPerk = perkSO;
                        _parentPanel.PointerEnterAction(button, EventArgs.Empty);
                    };
                    button.OnExit += _parentPanel.PointerExitAction;
                    _symbolButtons.Add(button);
                }
            }
        }
        //if the player has no perks from this current perk set, it displays a lock icon.
        if (_symbolButtons.Count == 0)
        {
            _displayCurrentSymbolImage.sprite = _lockedSprite;
            _displayCurrentSymbolImage.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
            _displayCurrentSymbolImage.color = new Color(1, 1, 1, 0.4f);
        }
        else
        {
            _displayCurrentSymbolImage.transform.localScale = new Vector3(1, 1, 1);
            _displayCurrentSymbolImage.color = new Color(1, 1, 1, 1);
        }
        _dropDown.gameObject.SetActive(false);
    }
    public void SetCurrentPerk(PerkSO perk)
    {
        _currentPerk = perk;
        _displayCurrentSymbolImage.sprite = perk.SymbolIcon;
        _dropDown.gameObject.SetActive(false);
    }
    #endregion
}