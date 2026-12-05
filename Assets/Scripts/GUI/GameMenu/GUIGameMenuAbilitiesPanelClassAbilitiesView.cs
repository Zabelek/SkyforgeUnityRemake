using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GUIGameMenuAbilitiesPanelClassAbilitiesView : MonoBehaviour
{
    #region Variables
    public HeroClassSO ClassSO;
    [SerializeField] private GUIGameMenuAbilitiesPanelClassAbilitiesViewStanceSwitch[] StanceSwitches;
    [SerializeField] private GUIGameMenuAbilitiesPanelComboWidget _comboWidgetReference;
    [SerializeField] private Transform[] _thingsToCearOnSwitch;
    private List<GUIGameMenuAbilitiesPanelAbilityIcon> _abilityIcons;
    private List<GUIGameMenuAbilitiesPanelAbilityIcon> _talentIcons;
    #endregion

    #region Mono
    private void Awake()
    {
        foreach(var stanceSwitch in StanceSwitches)
        {
            stanceSwitch.SetClassView(this);
        }
        _abilityIcons = GetComponentsInChildren<GUIGameMenuAbilitiesPanelAbilityIcon>().Where(a => a.CurrentAbility != null).ToList();
        _talentIcons = GetComponentsInChildren<GUIGameMenuAbilitiesPanelAbilityIcon>().Where(a => a.CurrentAbility == null && a.CurrentPerk == null).ToList();
    }
    #endregion

    #region Methods
    public void UpdateView(HeroClassBehaviour currentClass, List<LockablePerk> perks)
    {
        var stances = currentClass.GetComponentsInChildren<HeroClassStance>();
        foreach (var stance in stances)
        {
            var stanceSwitch = StanceSwitches.FirstOrDefault(s => s.Number == stance.Number);
            if(stanceSwitch != null)
            {
                var abilities = stance.GetComponentsInChildren<LockableAbility>();
                foreach (Transform child in stanceSwitch.GetComboAbilitiesParent().transform)
                {
                    if(child.gameObject.activeSelf)
                        Destroy(child.gameObject);
                }
                foreach (var ability in abilities)
                {
                    //combo
                    if(ability.Ability.AbilitySO.StateType != HeroClassBehaviour.ComboState.N)
                    {
                        var widget = Instantiate(_comboWidgetReference, stanceSwitch.GetComboAbilitiesParent());
                        widget.gameObject.SetActive(true);
                        widget.SetAbility(ability.Ability.AbilitySO);
                        if(ability.Ability.AbilitySO.StateType == HeroClassBehaviour.ComboState.B)
                        {
                            var widget2 = Instantiate(_comboWidgetReference, stanceSwitch.GetComboAbilitiesParent());
                            widget2.gameObject.SetActive(true);
                            widget2.SetAbility(ability.Ability.AbilitySO, true);
                        }
                    }
                    //abilities
                    else if(_abilityIcons.Any(a => a.CurrentAbility.ID == ability.Ability.AbilitySO.ID))
                    {
                        foreach(var abicon in _abilityIcons)
                        {
                            if(abicon.CurrentAbility != null && abicon.CurrentAbility.ID == ability.Ability.AbilitySO.ID)
                            {
                                abicon.SetLocked(!ability.Unlocked);
                            }
                        }
                    }
                }
                //talents
                var talents = perks.Where(p => p.Enabled && p.Perk.VisibleAsTalent).Select(p => p.Perk).ToList();
                foreach(var icon in _talentIcons)
                {
                    icon.SetPerk(null);
                }
                for(int i=0; i < talents.Count; i++)
                {
                    _talentIcons[i].SetPerk(talents[i]);
                    if (i == _talentIcons.Count - 1)
                        break;
                }
            }
        }
        StanceSwitches[0].SwitchOn();
    }
    public void ClearView()
    {
        foreach (var parent in _thingsToCearOnSwitch)
        {
            parent.gameObject.SetActive(false);
        }
    }
    #endregion

    #region EventHandlers
    #endregion
}
