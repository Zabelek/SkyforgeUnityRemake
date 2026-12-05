public class EmblemOfMercyBehaviour : PickableItemBehaviour
{
    protected override void DoPickUpLogic(HeroBehaviour hero)
    {
        hero.HealPercent(0.05f, true);
    }
}
