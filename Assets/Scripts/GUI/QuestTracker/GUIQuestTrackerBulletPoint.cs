using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class GUIQuestTrackerBulletPoint : MonoBehaviour
{
    #region Variables
    public QuestTaskBehaviour Task { get; set; }
    [SerializeField] TextMeshProUGUI _text;
    private int _previousNumber = 0;
    [SerializeField] private Animator _animator;
    #endregion

    #region Mono
    #endregion

    #region Methods
    public bool UpdateWidget()
    {
        bool ret = false;
        if(_previousNumber != Task.CurrentNumber)
        {
            _previousNumber = Task.CurrentNumber;
            ret = true;
            _animator.SetTrigger("UpdateAnimation");
        }    
        if(Task != null)
        {
            _text.text = Task.Message;
            if (Task.IsAmountDisplay)
            {
                _text.text += " [" + Task.CurrentNumber + "/" + Task.MaxNumber + "]";
            }
            else if (Task.IsPercentDisplay)
            {
                _text.text += " [" + ((float)(Task.CurrentNumber) / (float)(Task.MaxNumber)).ToString("0%") + "]";
            }
            if (Task.IsCompleted && gameObject.activeSelf)
            {
                _animator.SetTrigger("FinishAnimation");
                StartCoroutine(RemoveFromView());
            }

        }
        return ret;
    }
    private IEnumerator RemoveFromView()
    {
        yield return new WaitForSeconds(2.5f);
        gameObject.SetActive(false);
    }

    #endregion
}
