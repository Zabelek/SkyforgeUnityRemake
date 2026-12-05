using Unity.Cinemachine;
using UnityEngine;

public class EmblemOfDestructionBehaviour : PickableItemBehaviour
{
    #region Variables
    public const float DAMAGE_MULTIPLIER = 3;
    [SerializeField] private SoundEffectSO _explosionSound;
    #endregion

    #region Methods
    protected override void DoPickUpLogic(HeroBehaviour hero)
    {
        Physics.SyncTransforms();
        var potentialCasualities = Physics.OverlapSphere(transform.position, 10);
        foreach (var casuality in potentialCasualities)
        {
            if (casuality == hero)
                continue;
            if (CharacterBehaviour.FindEnemyCharacterInCollider(casuality, hero, out var character))
            {
                var damage = new Damage(hero, (int)(hero.GetEffectiveDamage() * DAMAGE_MULTIPLIER), false, true);
                character.TakeDamage(damage);
            }
        }
        SoundManager.UIInstance.PlaySFX(_explosionSound, transform.position);
    }
    #endregion
}
