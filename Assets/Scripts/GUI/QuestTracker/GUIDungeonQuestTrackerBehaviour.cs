using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class GUIDungeonQuestTrackerBehaviour : MonoBehaviour
{
    #region Variables
    [SerializeField] private RectTransform _textParent;
    [SerializeField] private QuestBehaviour _quest;
    [SerializeField] private GUIQuestTrackerStageBarBehaviour _stageBase;
    [SerializeField] private GUIQuestTrackerBulletPoint _bulletPointBase;
    [SerializeField] private Transform _stagesParent, _bulletPointsParent;
    private List<GUIQuestTrackerStageBarBehaviour> _stageWidgets;
    private List<GUIQuestTrackerBulletPoint> _bulletPointWidgets;
    private Animator _animator;
    #endregion

    #region Mono
    private void Start()
    {
        _stageWidgets = new();
        _bulletPointWidgets = new();
        if (_quest != null)
        {
            foreach(var stage in _quest.Stages)
            {
                var stageWidget = Instantiate(_stageBase, _stagesParent);
                stageWidget.gameObject.SetActive(true);
                stageWidget.Stage = stage;
                stageWidget.UpdateWidget();
                _stageWidgets.Add(stageWidget);
                foreach(var task in stage.Tasks)
                {
                    var bulletPointWidget = Instantiate(_bulletPointBase, _bulletPointsParent);
                    bulletPointWidget.gameObject.SetActive(true);
                    bulletPointWidget.Task = task;
                    bulletPointWidget.UpdateWidget();
                    _bulletPointWidgets.Add(bulletPointWidget);
                }
            }
        }
        _animator = GetComponent<Animator>();
    }
    public void Update()
    {
        if(_quest?.Updated == true)
        {
            UpdateView();
        }    
    }
    private void UpdateView()
    {
        foreach (var stageWidget in _stageWidgets)
        {
            stageWidget.UpdateWidget();
        }
        var currentStage = 0;
        for(int i=0; i<_stageWidgets.Count; i++)
        {
            _stageWidgets[i].UpdateWidget();
            if (_stageWidgets[i].Stage.IsComplete() == false)
            {
                currentStage = i;
                break;
            }
        }
        foreach (var bulletPointWidget in _bulletPointWidgets)
        {
            if(_stageWidgets[currentStage].Stage.Tasks.Contains(bulletPointWidget.Task))
            {
                if (bulletPointWidget.UpdateWidget())
                    _animator.SetTrigger("SmallBump");
                if(!bulletPointWidget.gameObject.activeSelf && !bulletPointWidget.Task.IsCompleted)
                    bulletPointWidget.gameObject.SetActive(true);
            }
            else
            {
                bulletPointWidget.gameObject.SetActive(false);
            }    
        }
        RecalculateSize();
    }
    #endregion

    #region Methods
    public void RecalculateSize()
    {
        if (_textParent != null)
        {
            var rect = this.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(rect.rect.width, 45 + _textParent.rect.height);
        }
    }
    #endregion

    #region EventHandlers
    #endregion
}
