using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class Counter : MonoBehaviour
{
    [SerializeField] private float _interval = 0.5f;

    private int _count;
    private WaitForSeconds _wait;
    private Coroutine _coroutine;

    public event Action<int> Changed;

    private void Awake()
    {
        _wait = new WaitForSeconds(_interval);
    }

    public void OnEnable()
    {
        InputReader.Clicked += OnClicked;
    }

    public void OnDisable()
    {
        InputReader.Clicked -= OnClicked;

        StopCountingIfRunning();
    }

    private void OnClicked()
    {
        if (_coroutine == null)
        {
            StartCounting();
        }
        else
        {
            StopCounting();
        }
    }

    private void StartCounting()
    {
        if (_coroutine != null)
            return;

        _coroutine = StartCoroutine(Run());
    }

    private void StopCounting()
    {
        if (_coroutine == null)
            return;

        StopCoroutine(_coroutine);
        _coroutine = null;
    }

    private void StopCountingIfRunning()
    {
        if (_coroutine != null) 
        {
            StopCoroutine(_coroutine);
            _coroutine = null;
        }
    }

    private IEnumerator Run() 
    {
        while (enabled) 
        {
            _count++;
            Changed?.Invoke(_count);

            yield return _wait;
        }
    }

    public int Value => _count;
}
