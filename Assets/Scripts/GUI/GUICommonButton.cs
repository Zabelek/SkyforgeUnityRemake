using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class GUICommonButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    #region Variables
    public EventHandler OnClick, OnEnter, OnExit;
    [Header("Common Button Variables")]
    [SerializeField] protected TextMeshProUGUI _textBox;
    [SerializeField] protected CanvasGroup _normalBackground, _greyBackground, _highlight;
    private bool _isMouseOver, _isLocked;
    public bool LockedAtStart;
    [SerializeField] protected SoundEffectSO _clickSound;
    #endregion

    #region Mono
    protected void Awake()
    {
        if (LockedAtStart)
            SetLocked(true);
        else
            SetLocked(false);
        _isMouseOver = false;
    }
    protected void OnEnable()
    {
        OnPointerExit(null);
    }
    private void OnDestroy()
    {
        OnClick = null;
        OnEnter = null;
        OnExit = null;
    }
    #endregion

    #region Mathods
    public void SetLocked(bool locked)
    {
        if(locked)
        {
            if(_normalBackground!= null)
                _normalBackground.gameObject.SetActive(false);
            if (_greyBackground != null)
                _greyBackground.gameObject.SetActive(true);
        }
        else
        {
            if (_normalBackground != null)
                _normalBackground.gameObject.SetActive(true);
            if (_greyBackground != null)
                _greyBackground.gameObject.SetActive(false);
        }
        _isLocked = locked;
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if(!_isLocked)
        {
            if(_highlight!= null)
                _highlight.alpha = 0.06f;
            _isMouseOver = true;
            OnEnter?.Invoke(this, EventArgs.Empty);
        }
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        if (!_isLocked)
        {
            if (_highlight != null)
                _highlight.alpha = 0;
            _isMouseOver = false;
            OnExit?.Invoke(this, EventArgs.Empty);
        }
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        if (!_isLocked)
        {
            if (_highlight != null)
                _highlight.alpha = 0.12f;
        }
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        if (!_isLocked)
        {
            if (_isMouseOver)
            {
                if (_clickSound != null)
                    SoundManager.UIInstance.PlayGlobalSFX(_clickSound);
                if (_highlight != null)
                    _highlight.alpha = 0.06f;
                OnClick?.Invoke(this, EventArgs.Empty);
            }
            else if (_highlight != null)
                _highlight.alpha = 0f;
        }
    }
    public void ClearAllListeners()
    {
        OnClick = null;
        OnEnter = null;
        OnExit = null;
    }
    #endregion
}
