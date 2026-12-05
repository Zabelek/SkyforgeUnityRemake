using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EffectManager
{
    #region Variables
    private List<GameplayEffectBehaviour> _effects;
    private CharacterBehaviour _character;
    #endregion

    #region Constructors
    public EffectManager(CharacterBehaviour character)
    {
        _character = character;
        _effects = new();
    }
    #endregion

    #region Methods
    public void UpdateEffects()
    {
        var toRemoveList = new List<GameplayEffectBehaviour>();
        foreach (var effect in _effects)
        {
            effect.OnUpdate(_character);
            if((effect.TimeLeft <= 0 && effect.TimeLeft > -100) || effect == null)
            {
                toRemoveList.Add(effect);
            }
        }
        foreach (var effect in toRemoveList)
        {
            RemoveEffect(effect);
        }
    }
    public void AddEffect(GameplayEffectBehaviour effect)
    {
        if (_effects != null)
        {
            GameplayEffectBehaviour existingEffect = null;
            bool stacks = false;
            foreach (var existingEff in _effects)
            {
                if (existingEff.EffectSO.ID == effect.EffectSO.ID)
                {
                    if (existingEff.EffectSO.IsStackable)
                    {
                        stacks = true;
                    }
                    existingEffect = existingEff;
                    break;
                }
            }
            if (existingEffect != null)
            {
                if (stacks)
                {
                    existingEffect.OnStackAdded(_character);
                    if (effect.EffectSO.NewStackResetsDuration)
                        existingEffect.TimeLeft = effect.TimeLeft;
                }
                else
                {
                    RemoveEffect(existingEffect);
                }
            }
            if (stacks == false)
            {
                var newEffect = GameObject.Instantiate(effect, _character.transform);
                _effects.Add(newEffect);
                newEffect.OnApply(_character);
            }
        }     
    }
    public void RemoveEffect(GameplayEffectBehaviour effect)
    {
        if (_effects != null)
        {
            if (effect != null)
            {
                //In case there are two different effects using the same EffectSO (not likely, but better safe than sorry)
                var allTheSame = _effects.Where(e => e.EffectSO.ID == effect.EffectSO.ID).ToList();
                GameplayEffectBehaviour effectToRemove = null;
                if (allTheSame.Count > 1)
                    effectToRemove = _effects.FirstOrDefault(e => e.GetType() == effect.GetType());
                else if(allTheSame.Count > 0)
                    effectToRemove = allTheSame[0];
                if (effectToRemove != null)
                {
                    effectToRemove.TimeLeft = 0;
                    _effects.Remove(effectToRemove);
                    effectToRemove.OnRemove(_character);
                    try { GameObject.Destroy(effectToRemove.gameObject); } catch { }
                }
            }
            else
            {
                _effects.Remove(effect);
            }
        }
    }
    public void ClearEffects()
    {
        if (_effects != null)
        {
            var effectsList = _effects.ToList();
            foreach (var effect in effectsList)
            {
                RemoveEffect(effect);
            }
        }
    }
    public List<GameplayEffectBehaviour> GetActiveEffects()
    {
        return _effects;
    }
    public void Destroy()
    {
        _effects.Clear();
        _effects = null;
        _character = null;
    }
    public void AddEffectStacks(GameplayEffectBehaviour effect, short stacksToAdd, short maxAmount)
    {
        if (effect != null && _effects != null)
        {
            var effectToIncrease = _effects.FirstOrDefault(e => e.GetType() == effect.GetType());
            if (effectToIncrease != null)
            {
                for (int i = 0; i < stacksToAdd; i++)
                {
                    if(effectToIncrease.Stacks < maxAmount)
                        effectToIncrease.OnStackAdded(_character);
                }
            }
        }
    }
    public void RemoveEffectStacks(GameplayEffectBehaviour effect, short stacksToRemove, bool preserveOne)
    {
        if (effect != null && _effects != null)
        {
            var effectToDecrease = _effects.FirstOrDefault(e => e.GetType() == effect.GetType());
            if (effectToDecrease != null)
            {
                effectToDecrease.Stacks -= stacksToRemove;
                if(effectToDecrease.Stacks <= 0)
                {
                    if (preserveOne)
                        effectToDecrease.Stacks = 1;
                    else
                        RemoveEffect(effect);
                }
            }
        }
    }
    #endregion

    #region ModifierGeters
    public float GetMovementSpeedModifiers(float speedMod)
    {
        foreach (var effect in _effects)
        {
            speedMod = effect.GetMovementSpeedModifiers(speedMod);
        }
        return speedMod;
    }
    public virtual float GetDamageModifiers(float damageMod)
    {
        foreach (var effect in _effects)
        {
            damageMod = effect.GetDamageModifiers(damageMod);
        }
        return damageMod;
    }
    public virtual float GetAttackSpeedModifiers(float speedMod)
    {
        foreach (var effect in _effects)
        {
            speedMod = effect.GetAttackSpeedModifiers(speedMod);
        }
        return speedMod;
    }
    public virtual float GetCriticalChanceModifiers(float chanceMod)
    {
        foreach (var effect in _effects)
        {
            chanceMod = effect.GetCriticalChanceModifiers(chanceMod);
        }
        return chanceMod;
    }
    public float GetCombatManaRegenModifiers(float regenMod)
    {
        foreach (var effect in _effects)
        {
            regenMod = effect.GetCombatManaRegenModifiers(regenMod);
        }
        return regenMod;
    }
    public float GetVampirismModifiers(float regenMod)
    {
        foreach (var effect in _effects)
        {
            regenMod = effect.GetVampirismModifiers(regenMod);
        }
        return regenMod;
    }
    public float GetStabilityModifiers(float regenMod)
    {
        foreach (var effect in _effects)
        {
            regenMod = effect.GetStabilityModifiers(regenMod);
        }
        return regenMod;
    }
    public float GetDefenseModifiers(float regenMod)
    {
        foreach (var effect in _effects)
        {
            regenMod = effect.GetDefenseModifiers(regenMod);
        }
        return regenMod;
    }
    public float GetMaxDamageModifiers(float regenMod)
    {
        foreach (var effect in _effects)
        {
            regenMod = effect.GetMaxDamageModifiers(regenMod);
        }
        return regenMod;
    }
    #endregion

    #region EventHandlers
    public void OnDamageDealt(Damage damage)
    {
        foreach (var effect in _effects)
        {
            effect.OnDamageDealt(damage);
        }
    }
    public void OnDamageTaken(Damage damage)
    {
        foreach (var effect in _effects)
        {
            effect.OnDamageTaken(damage);
        }
    }
    public virtual void OnDeath(CharacterBehaviour character)
    {
        foreach (var effect in _effects)
        {
            effect.OnDeath(character);
        }
    }
    public int OnHealingReceived(int healAmount)
    {
        float healingModifier = 1;
        foreach (var effect in _effects)
        {
            healingModifier *= effect.OnHealingReceived();
        }
        return (int)(healAmount * healingModifier);
    }
    public bool CanAct()
    {
        if (_effects.Any(e => e.EffectSO.Types.Any(t => t == EffectSO.EffectType.Fear || t == EffectSO.EffectType.MoveAround || t == EffectSO.EffectType.Stun)))
            return false;
        else
            return true;
    }
    public bool CanMove()
    {
        if (_effects.Any(e => e.EffectSO.Types.Any(t => t == EffectSO.EffectType.MovementStop)))
            return false;
        else
            return true;
    }
    public bool IsInvulnerable()
    {
        if (_effects.Any(e => e.EffectSO.Types.Any(t => t == EffectSO.EffectType.Invulnerability)))
            return true;
        else
            return false;
    }
    #endregion
}
