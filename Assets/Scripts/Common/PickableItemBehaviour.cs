using UnityEngine;

public class PickableItemBehaviour : MonoBehaviour
{
    #region Variables
    [Header("Pickable Item Related Variables")]
    [Tooltip("The core of the item visual. Gets smaller as the emblem is about to disappear")]
    [SerializeField] private Transform _mainSprite;
    [Tooltip("Particle effect spawned on the Player on pivk up")]
    [SerializeField] private Transform _pickUpEffect;
    [Tooltip("Particle effect spawned on the Item on pivk up")]
    [SerializeField] private Transform _selfPickUpEffect;
    [Tooltip("Sound played on Player on pivk up")]
    [SerializeField] private SoundEffectSO _pickUpSound;
    [Tooltip("After this time, the item will despawn")]
    [SerializeField] private float _lifetime;
    [Tooltip("After this time, the item will start to get smaller")]
    [SerializeField] private float _startFadingTimer;
    private float _currentLifetime;
    //to prevent from picking up the sdame item twice
    private bool _alreadyPickedDebug;
    [Tooltip("After spqawn, this will be a time delay until the item ran be picked")]
    [SerializeField] private float _initTime;
    #endregion

    #region Mono
    private void Awake()
    {
        _currentLifetime = 0;
        _alreadyPickedDebug = false;
    }
    private void FixedUpdate()
    {
        _currentLifetime += Time.fixedDeltaTime;
        if (_currentLifetime >= _startFadingTimer)
        {
            float currentSize = (_lifetime - _currentLifetime) / (_lifetime - _startFadingTimer);
            _mainSprite.localScale = new Vector3(currentSize, currentSize, currentSize);
        }
        if (_currentLifetime >= _lifetime)
        {
            Destroy(this.transform.parent.gameObject);
        }
        if (_initTime > 0)
            _initTime -= Time.fixedDeltaTime;
    }
    #endregion

    #region Methods
    private void PerformPickUpAction(HeroBehaviour hero)
    {
        if (!_alreadyPickedDebug)
        {
            if (CheckPickUpCondition(hero))
            {
                if(_pickUpEffect!= null)
                    Instantiate(_pickUpEffect, hero.transform).gameObject.SetActive(true);                
                if(_selfPickUpEffect != null)
                    Instantiate(_selfPickUpEffect, transform.position, _selfPickUpEffect.rotation).gameObject.SetActive(true);
                if (_pickUpSound != null)
                    SoundManager.UIInstance.PlaySFX(_pickUpSound, hero.transform.position);
                DoPickUpLogic(hero);
                Destroy(this.transform.parent.gameObject);
                _alreadyPickedDebug = true;
            }
        }
        else
        {
            Debug.Log("PICKABLE ITEM WARNING: Multiple enter triggers before destroy is called.");
        }
    }
    protected virtual void DoPickUpLogic(HeroBehaviour hero)
    {
    }
    protected virtual bool CheckPickUpCondition(HeroBehaviour hero)
    {
        return true;
    }
    #endregion

    #region EventHandlers
    private void OnTriggerEnter(Collider other)
    {
        if (_initTime <= 0 && CharacterBehaviour.FindCharacterInCollider(other, out CharacterBehaviour character) == true && character is HeroBehaviour)
        {
            PerformPickUpAction(character as HeroBehaviour);
        }
    }
    #endregion
}
