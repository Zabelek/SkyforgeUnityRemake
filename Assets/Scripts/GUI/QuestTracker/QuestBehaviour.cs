using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class QuestBehaviour : MonoBehaviour
{
    #region Variables
    public List<QuestStageBehaviour> Stages { get; private set; }
    public string Name;
    public bool Updated { get; set; } = true;
    #endregion

    #region Mono
    private void Awake()
    {
        Stages = GetComponentsInChildren<QuestStageBehaviour>().ToList();
    }
    private void Update()
    {
        foreach (var stage in Stages)
        {
            if (stage.Updated)
                Updated = true;
            stage.Updated = false;
        }
    }
    #endregion

    #region Methods
    #endregion

    #region EventHandlers
    #endregion
}
