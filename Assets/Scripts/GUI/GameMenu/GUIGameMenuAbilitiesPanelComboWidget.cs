using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GUIGameMenuAbilitiesPanelComboWidget : MonoBehaviour
{
    #region Variables
    public AbilitySO AbilitySO;
    [SerializeField] private GUIGameMenuAbilitiesPanelControls _controls;
    [SerializeField] private Image _abilityImage;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private Transform _mouse1, _mouse2, _mouse3, _mouse4, _mouse5;
    #endregion

    #region Mono
    private void Awake()
    {
        var button = GetComponent<GUICommonButton>();
        button.OnEnter += (a, b) =>
        {
            _controls.CurrentlyDisplayedAbility = AbilitySO;
            _controls.PointerEnterAction(button, EventArgs.Empty);
        };
        button.OnExit += _controls.PointerExitAction;
    }
    private void OnDestroy()
    {
        var button = GetComponent<GUICommonButton>();
        button.OnEnter = null;
        button.OnExit = null;
        button.OnClick = null;
    }
    #endregion

    #region Methods
    public void SetAbility(AbilitySO abilitySO, bool secondBothVeersion = false)
    {
        AbilitySO = abilitySO;
        _abilityImage.sprite = abilitySO.Icon;
        _nameText.text = abilitySO.Name;
        _mouse1.gameObject.SetActive(false);
        _mouse2.gameObject.SetActive(false);
        _mouse3.gameObject.SetActive(false);
        _mouse4.gameObject.SetActive(false);
        _mouse5.gameObject.SetActive(false);
        switch (abilitySO.StateType){
            case (HeroClassBehaviour.ComboState.L):
                _mouse1.gameObject.SetActive(true);
                break;
            case (HeroClassBehaviour.ComboState.LL):
                _mouse1.gameObject.SetActive(true);
                _mouse2.gameObject.SetActive(true);
                break;
            case (HeroClassBehaviour.ComboState.LLL):
                _mouse1.gameObject.SetActive(true);
                _mouse2.gameObject.SetActive(true);
                _mouse3.gameObject.SetActive(true);
                break;
            case (HeroClassBehaviour.ComboState.LLLL):
                _mouse1.gameObject.SetActive(true);
                _mouse2.gameObject.SetActive(true);
                _mouse3.gameObject.SetActive(true);
                _mouse4.gameObject.SetActive(true);
                break;
            case (HeroClassBehaviour.ComboState.R):
                _mouse5.gameObject.SetActive(true);
                break;
            case (HeroClassBehaviour.ComboState.LR):
                _mouse1.gameObject.SetActive(true);
                _mouse5.gameObject.SetActive(true);
                break;
            case (HeroClassBehaviour.ComboState.LLR):
                _mouse1.gameObject.SetActive(true);
                _mouse2.gameObject.SetActive(true);
                _mouse5.gameObject.SetActive(true);
                break;
            case (HeroClassBehaviour.ComboState.LLLR):
                _mouse1.gameObject.SetActive(true);
                _mouse2.gameObject.SetActive(true);
                _mouse3.gameObject.SetActive(true);
                _mouse5.gameObject.SetActive(true);
                break;
            case (HeroClassBehaviour.ComboState.B):
                if(secondBothVeersion)
                    _mouse5.gameObject.SetActive(true);
                else
                    _mouse1.gameObject.SetActive(true);
                break;
        }
    }
    #endregion

    #region EventHandlers
    #endregion
}
