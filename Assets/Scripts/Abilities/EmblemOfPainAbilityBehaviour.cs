using System.Linq;
using UnityEngine;

public class EmblemOfPainAbilityBehaviour : AbilityBehaviour
{
    #region Variables
    [SerializeField] private Transform _useParticleBase, _receiveParticleBase;
    private CharacterBehaviour _target;
    [SerializeField] private SoundEffectSO _explosionSound;
    #endregion

    #region Methods
    public override void LaunchAbility(CharacterBehaviour performer)
    {
        base.LaunchAbility(performer);
        if(performer is HeroBehaviour)
        {
            (performer as HeroBehaviour).PlayAnimation("Consumable");
            SoundManager.UIInstance.PlaySFX(_explosionSound, performer.transform.position);
        }
    }
    public override bool CheckPerformAvailability(CharacterBehaviour performer)
    {
        if (performer is PlayerBehaviour && ((PlayerBehaviour)performer).SelectedCharacter != null && performer.GetActiveEffects().Any(e => e.EffectSO.ID == "Base_Common_EmblemOfPain"))
        {
            _target = ((PlayerBehaviour)performer).SelectedCharacter;
            return base.CheckPerformAvailability(performer);
        }
        else return false;
    }
    public override void PerformHit(CharacterBehaviour performer)
    {
        base.PerformHit(performer);
        var effect = performer.GetActiveEffects().FirstOrDefault(e => e.EffectSO.ID == "Base_Common_EmblemOfPain");
        _target.TakeDamage(new Damage(performer, (int)(performer.GetEffectiveDamage() * AbilitySO.DamageMultiplier * effect.Stacks)));
        Instantiate(_receiveParticleBase, _target.HeadBone).gameObject.SetActive(true);
        Instantiate(_useParticleBase, performer.LeftHandBone).gameObject.SetActive(true);
        performer.RemoveEffect(effect);
    }
    public override void Reset()
    {
        base.Reset();
        _target = null;
    }
    #endregion
}
