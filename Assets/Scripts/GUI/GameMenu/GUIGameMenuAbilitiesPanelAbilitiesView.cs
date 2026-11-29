using UnityEngine;

public class GUIGameMenuAbilitiesPanelAbilitiesView : MonoBehaviour
{
    #region Variables
    [SerializeField] private PlayerBehaviour _previewPlayerInstance;
    [SerializeField] private GUIGameMenuAbilitiesPanelClassAbilitiesView[] _availableClassViews;
    private HeroClassBehaviour _currentClass;
    #endregion

    #region Mono
    private void OnEnable()
    {
        UpdateView();
    }
    #endregion

    #region Methods
    public void UpdateView()
    {
        _currentClass = _previewPlayerInstance.GetHeroClass();
        foreach (var view in _availableClassViews)
        {
            if(view.ClassSO.ID == _currentClass.HeroClassSO.ID)
            {
                _currentClass.gameObject.SetActive(true);
                view.UpdateView(_currentClass, _previewPlayerInstance.GetAllPerks());
            }
            else
            {
                _currentClass.gameObject.SetActive(false);
            }
        }
    }
    #endregion
}
