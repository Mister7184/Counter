using System.Collections;
using TMPro;
using UnityEngine;

public class Counter : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private float _interval = 0.5f;

    private int _count = 0;
    private bool _isRun = false;
    private Coroutine _coroutine;

    private void Start()
    {
        _text.text = _count.ToString("");
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0)) 
        {
            if (_isRun)
            {
                StopCoroutine(_coroutine);
                _isRun = false;
            }
            else 
            {
                _coroutine = StartCoroutine(Increment());
                _isRun = true;
            }
        }
    }

    private IEnumerator Increment() 
    {
        while (true) 
        {
            _count++;
            _text.text = _count.ToString("");
            yield return new WaitForSeconds(_interval);
        }
    }
}
