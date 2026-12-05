using System.Linq;
using UnityEngine;

public class EmblemOfPainBehaviour : PickableItemBehaviour
{
    #region Variables
    [SerializeField] private GameplayEffectBehaviour _emblemOfPainEffect;
    [SerializeField] private SoundEffectSO _pickupSound;
    #endregion

    #region Methods
    protected override void DoPickUpLogic(HeroBehaviour hero)
    {
        hero.AddEffect(_emblemOfPainEffect);
        SoundManager.UIInstance.PlaySFX(_pickupSound, transform.position);
    }
    protected override bool CheckPickUpCondition(HeroBehaviour hero)
    {
        var effect = hero.GetActiveEffects().FirstOrDefault(e => e.EffectSO.ID == _emblemOfPainEffect.EffectSO.ID);
        if (effect == null || effect.Stacks < 3)
        {
            return true;
        }
        return false;
    }
    #endregion
}
