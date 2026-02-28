using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeController : MonoBehaviour
{
    [SerializeField] string[] _volumeParameters;
    [SerializeField] Slider _slider;
    [SerializeField] AudioMixer _audioMixer;

    private float _volumeValue;
    private const float _multiplier = 20f;

    private void Awake()
    {
        _slider.onValueChanged.AddListener(HandleSliderValueChanged);
    }

    private void Start()
    {
        for (int i = 0; i < _volumeParameters.Length; i++) 
        {
            _volumeValue = PlayerPrefs.GetFloat(_volumeParameters[i], Mathf.Log10(_slider.value) * _multiplier);
            _slider.value = Mathf.Pow(10f, _volumeValue / _multiplier);
        }
    }

    private void HandleSliderValueChanged(float value)
    {
        _volumeValue = Mathf.Log10(value) * _multiplier;

        for (int i = 0; i < _volumeParameters.Length; i++) 
        {
            _audioMixer.SetFloat(_volumeParameters[i], _volumeValue);
        }
    }

    private void OnDisable()
    {
        for (int i = 0; i < _volumeParameters.Length; i++) 
        {
            PlayerPrefs.SetFloat(_volumeParameters[i], _volumeValue);
        }
    }
}
