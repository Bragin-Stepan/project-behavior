using UnityEngine;

public class CharacterVFX : MonoBehaviour
{
    [SerializeField] private ParticleSystem _destroyEffectPrefab;
    [SerializeField] private ParticleSystem _playerIndicatorEffect;
    [SerializeField] private GameObject _playerIndicator;
    [SerializeField] private GameObject _alertAreaEffect;
    [SerializeField] private GameObject _agroAreaEffect;

    private Vector3 _startPosition;

    private void Start()
    {
        _startPosition = transform.position;
    }

    public void DestroyEffect()
    {
        if (_destroyEffectPrefab == null)
            return;

        ParticleSystem destroyEffect = Instantiate(_destroyEffectPrefab, transform.position, Quaternion.identity);
        destroyEffect.Play();
    }

    public void PlayerIndicator(bool isVisible)
    {
        if (_playerIndicatorEffect == null || _playerIndicator == null)
            return;

        if (isVisible)
            _playerIndicatorEffect.Play();
    }

    public void AlertAreaEffect(bool isVisible)
    {
        if (_alertAreaEffect == null)
            return;

        _alertAreaEffect.SetActive(isVisible);
    }

    public void AgroAreaEffect(bool isVisible)
    {
        if (_agroAreaEffect == null)
            return;

        _agroAreaEffect.SetActive(isVisible);
    }
}

// Надеюсь уже скоро будет по vfx и его структурированию