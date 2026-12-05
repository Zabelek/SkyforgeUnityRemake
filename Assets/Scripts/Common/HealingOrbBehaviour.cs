public class HealingOrbBehaviour : PickableItemBehaviour
{
    #region Methods
    protected override void DoPickUpLogic(HeroBehaviour hero)
    {
        hero.HealPercent(0.1f, true);
    }
    protected override bool CheckPickUpCondition(HeroBehaviour hero)
    {
        return hero.Stats.CurrentHP <= hero.Stats.MaxHP;
    }
    #endregion
}
