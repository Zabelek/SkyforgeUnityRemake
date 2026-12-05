using System;

public interface IPlayerInteractable
{
    public event EventHandler OnInteractionEvent;
    public enum InteractionType { DigitalInterface, GiveItem, OpenClose }
    public string GetInteractionTitle();
    public void Interact(PlayerBehaviour player);
    public InteractionType GetInteractionType();
}
