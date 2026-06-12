using Core.Pool;
using System.Collections;
using UnityEngine;

public class FxController : MonoBehaviour
{
   
    [SerializeField]
    private float _timeScale;
    private ParticleSystem _particleSystem;
    private Coroutine _lifeCycleCoroutine;

    private void Awake()
    {
        _particleSystem = gameObject.GetComponentInChildren<ParticleSystem>();
    }

    private void OnEnable()
    {
        _lifeCycleCoroutine = StartCoroutine(LifeCycleCoroutine());
    }

    private void OnDisable()
    {
        if (_lifeCycleCoroutine != null)
        {
            StopCoroutine(_lifeCycleCoroutine);
            _lifeCycleCoroutine = null;
        }
    }

    private IEnumerator LifeCycleCoroutine()
    {
        yield return new WaitForSeconds(_timeScale);
        StopEmission();
        yield return new WaitForSeconds(_timeScale);
        CollectPool();
    }

    private void StopEmission()
    {
        _particleSystem.Stop();
    }

    private void CollectPool()
    {
        SmartPool.Instance.Despawn(gameObject);
    }
}
