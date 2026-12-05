using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GUIGameMenuAbilitiesPanelControls : TooltipDisplayerBehaviour
{
    #region Variables
    [Tooltip("For each of the perk sets, there is one button of this kind needed")]
    [SerializeField] private GUISymbolDropDownIcon[] _dropDowns;
    [Tooltip("Equipment Controls are responsible for updating the preview character, so in case any change happens in this view, the character needs to be updated")]
    [SerializeField] private GUIGameMenuEquipmentControls _equipmentControls;
    [Header("Subviews")]
    [SerializeField] private Transform _symbolsView;
    [SerializeField] private GUIGameMenuAbilitiesPanelAbilitiesView _abilitiesView;
    [Header("Subview Buttons")]
    [SerializeField] private Button _symbolsButton, _abilitiesButton;
    public PerkSO CurrentlyDisplayedPerk { get; set; }
    public AbilitySO CurrentlyDisplayedAbility { get; set; }
    #endregion

    #region Mono
    private void Awake()
    {
        _symbolsButton.onClick.AddListener(SymbolsButtonClicked);
        _abilitiesButton.onClick.AddListener(AbilitiesButtonClicked);
    }
    private void OnDestroy()
    {
        _symbolsButton.onClick.RemoveAllListeners();
        _abilitiesButton.onClick.RemoveAllListeners();
    }
    #endregion

    #region Methods
    public async Task UpdateView(bool animateRig)
    {
        SwitchToSymbolsView();
        foreach (var dropdown in _dropDowns)
        {
            dropdown.UpdatePerkList();
        }
        await _equipmentControls.UpdateCharacterForView(animateRig);
    }
    public void SwitchToSymbolsView()
    {
        ClearAllViews();
        _symbolsView.gameObject.SetActive(true);
    }
    public void SwitchToAbilitiesView()
    {
        ClearAllViews();
        _abilitiesView.gameObject.SetActive(true);
    }
    private void ClearAllViews()
    {
        _abilitiesView.gameObject.SetActive(false);
        _symbolsView.gameObject.SetActive(false);
    }
    #endregion

    #region EventHandlers
    public void PointerExitAction(object sender, EventArgs e)
    {
        DestroyCurrentTooltip();
        CurrentlyDisplayedPerk = null;
        CurrentlyDisplayedAbility = null;
    }
    public void PointerEnterAction(object sender, EventArgs e)
    {
        if(CurrentlyDisplayedPerk != null)
        {
            SetUpNewTooltip();
            _currentTooltip.SetTitle(CurrentlyDisplayedPerk.Name);
            _currentTooltip.SetDescription(CurrentlyDisplayedPerk, _equipmentControls.GetHeroStats());
            _currentTooltip.SetTitleImage(CurrentlyDisplayedPerk.SymbolIcon);
        }
        else if (CurrentlyDisplayedAbility != null)
        {
            SetUpNewTooltip();
            _currentTooltip.SetTitle(CurrentlyDisplayedAbility.Name);
            _currentTooltip.SetDescription(CurrentlyDisplayedAbility, _equipmentControls.GetHeroStats());
            _currentTooltip.SetTitleImage(CurrentlyDisplayedAbility.Icon);
        }
    }
    private void AbilitiesButtonClicked()
    {
        SwitchToAbilitiesView();
    }
    private void SymbolsButtonClicked()
    {
        SwitchToSymbolsView();
    }
    #endregion
}
