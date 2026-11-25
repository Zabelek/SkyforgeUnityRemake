using System.Linq;
using UnityEngine;

public class AtlasPatternConnectionBehaviour : MonoBehaviour
{
    #region Variables
    [SerializeField] private SpriteRenderer _sprite;
    [SerializeField] private Transform _firstNodeSlot, _secondNodeSlot;
    #endregion

    #region Mono
    protected virtual void Awake()
    {
        _sprite = GetComponentInChildren<SpriteRenderer>();
    }
    #endregion

    #region Methods
    public void CheckActivated()
    {
        var firstNode = _firstNodeSlot.GetComponentInChildren<AtlasNodeBehaviour>();
        var secondNode = _secondNodeSlot.GetComponentInChildren<AtlasNodeBehaviour>();
        if (firstNode != null && secondNode != null)
        {
            if (firstNode.IsActive && secondNode.IsActive)
            {
                _sprite.color = AtlasNodeBehaviour.ACTIVE_COLOR;
            }
            else
            {
                _sprite.color = AtlasNodeBehaviour.INACTIVE_COLOR;
            }
        }
    }
    public void CheckDisplay()
    {
        if(_firstNodeSlot == null || _secondNodeSlot == null)
        {
            gameObject.SetActive(false);
        }
        else
        {
            var firstNode = _firstNodeSlot.GetComponentInChildren<AtlasNodeBehaviour>();
            var secondNode = _secondNodeSlot.GetComponentInChildren<AtlasNodeBehaviour>();
            if (firstNode != null && secondNode != null && (firstNode.ChildNodes.Contains(secondNode) || secondNode.ChildNodes.Contains(firstNode)))
            {
                gameObject.SetActive(true);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
    #endregion

    #region EventHandlers
    #endregion
}
