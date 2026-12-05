using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class QuestStageBehaviour : MonoBehaviour
{
    #region Variables
    public List<QuestTaskBehaviour> Tasks { get; private set; }
    public bool Updated { get; set; } = true;
    #endregion

    #region Mono
    public void Awake()
    {
        Tasks = GetComponentsInChildren<QuestTaskBehaviour>().ToList();
    }
    public void Update()
    {
        foreach(var task in Tasks)
        {
            if (task.Updated)
                Updated = true;
            task.Updated = false;
        }
    }
    #endregion

    #region Methods
    public bool IsComplete()
    {
        var ret = true;
        foreach(var task in Tasks)
        {
            if(!task.IsCompleted)
            {
                ret = false;
                break;
            }
        }
        return ret;
    }
    #endregion

    #region EventHandlers
    #endregion
}
