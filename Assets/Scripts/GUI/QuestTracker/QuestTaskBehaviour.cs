using System;
using System.Linq;
using UnityEngine;

public class QuestTaskBehaviour : MonoBehaviour
{
    #region Variables
    public EventHandler OnCompletionEvent;
    public CharacterBehaviour[] ThingsToKill;
    public Transform[] ThingsToInteract;
    public bool IsCompleted { get; private set; }
    public int MaxNumber { get; private set; }
    public int CurrentNumber { get; private set; }
    public bool IsPercentDisplay;
    public bool IsAmountDisplay;
    [Tooltip("If there are more tasks in a stage than one, this variable determines how much this task affects the progress bar. Higher weight means this task, once completed, will fill the bar more than the otrher ones.")]
    public float Weight = 1;
    public string Message;
    public bool Updated { get; set; } = true;
    #endregion

    #region Mono
    public void Awake()
    {
        if(ThingsToKill.Any())
        {
            MaxNumber = ThingsToKill.Count();
            foreach(var thing in ThingsToKill)
            {
                thing.OnDeathEvent += ThingKilledEvent;
            }
        }
        else if(ThingsToInteract.Any())
        {
            MaxNumber = ThingsToInteract.Count();
            foreach (var thing in ThingsToInteract)
            {
                if (thing is IPlayerInteractable)
                    (thing as IPlayerInteractable).OnInteractionEvent += ThingInteractedEvent;
            }
        }
        else
        {
            MaxNumber = 1;
        }
        CurrentNumber = 0;
    }
    public void OnDestroy()
    {
        foreach (var thingToKill in ThingsToKill)
        {
            thingToKill.OnDeathEvent -= ThingKilledEvent;
        }
        foreach (var thingToInteract in ThingsToInteract)
        {
            if (thingToInteract is IPlayerInteractable)
                (thingToInteract as IPlayerInteractable).OnInteractionEvent -= ThingInteractedEvent;
        }
    }
    #endregion

    #region Methods
    public void Complete()
    {
        if(IsCompleted == false)
        {
            CurrentNumber = MaxNumber;
            OnCompletionEvent?.Invoke(this, EventArgs.Empty);
            IsCompleted = true;
            Updated = true;
        }
    }
    #endregion

    #region EventHandlers
    private void ThingKilledEvent(object sender, EventArgs e)
    {
        CurrentNumber++;
        if(sender is CharacterBehaviour)
        {
            (sender as CharacterBehaviour).OnDeathEvent -= ThingKilledEvent;
            Updated = true;
        }
        if(ThingsToKill.All(a => a.IsDead))
        {
            Complete();
        }
    }
    private void ThingInteractedEvent(object sender, EventArgs e)
    {
        CurrentNumber++;
        if (sender is IPlayerInteractable)
        {
            (sender as IPlayerInteractable).OnInteractionEvent -= ThingInteractedEvent;
            Updated = true;
        }
        if (CurrentNumber == MaxNumber)
        {
            Complete();
        }
    }
    #endregion
}
