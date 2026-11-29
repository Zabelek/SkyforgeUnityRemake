using System;
using UnityEngine;

public class GUIGameMenuAbilitiesPanelClassAbilitiesViewStanceSwitch : MonoBehaviour
{
    //The name of this class made me rethink my life decissions...
    #region Variables
    [Tooltip("Hasd to be the same as the number of the stance in class prefab")]
    public short Number;
    [SerializeField] private Transform _comboAbilitiesParent, _normalAbilitiesParent;
    [SerializeField] private GUIGameMenuAbilitiesPanelClassAbilitiesView _classView;
    #endregion

    #region Mono
    private void Awake()
    {
        var button = GetComponent<GUICommonButton>();
        button.OnClick += ButtonClickedAction;
    }
    #endregion

    #region Methods
    public void SwitchOn()
    {
        _classView.ClearView();
        _comboAbilitiesParent.gameObject.SetActive(true);
        _normalAbilitiesParent.gameObject.SetActive(true);
    }
    public Transform GetComboAbilitiesParent()
    {
        return _comboAbilitiesParent;
    }

    internal void SetClassView(GUIGameMenuAbilitiesPanelClassAbilitiesView classView)
    {
        _classView = classView;
    }
    #endregion

    #region EventHandlers

    private void ButtonClickedAction(object sender, EventArgs e)
    {
        SwitchOn();
    }
    #endregion
}
