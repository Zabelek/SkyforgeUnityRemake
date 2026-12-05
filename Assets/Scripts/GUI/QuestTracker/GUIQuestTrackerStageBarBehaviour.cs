using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class GUIQuestTrackerStageBarBehaviour : MonoBehaviour
{
    #region Variables
    public QuestStageBehaviour Stage { get; set; }
    [SerializeField] private Image _fillImage;
    [SerializeField] private Animator _animator;
    private bool _finishAnimationPlayed = false;
    #endregion

    #region Methods
    public void UpdateWidget()
    {
        if(Stage!= null && Stage.Tasks != null)
        {
            var max = 0f;
            var current = 0f;
            foreach (var task in Stage.Tasks)
            {
                max += task.MaxNumber * task.Weight;
                current += task.CurrentNumber * task.Weight;
            }
            _fillImage.fillAmount = current / max;
            if(!_finishAnimationPlayed && current == max)
            {
                _animator.SetTrigger("FinishAnimation");
                _finishAnimationPlayed = true;
            }
        }
    }
    #endregion

}
