using TMPro;
using TMPro.Examples;
using UnityEngine;

public class CounterView : MonoBehaviour
{
    [SerializeField] private Counter _counter;
    [SerializeField] private TextMeshProUGUI _text;

    private void OnEnable()
    {
        if (_counter != null)
            _counter.Changed += OnChanged;
    }

    private void OnDisable()
    {
        if (_counter != null)
            _counter.Changed -= OnChanged;
    }

    private void Start()
    {
        if (_text != null)
            _text.text = _counter != null ? _counter.Value.ToString() : "0";
    }

    private void OnChanged(int newValue) 
    {
        if(_text != null)
            _text.text = newValue.ToString();
    }
}
