using System.Collections;
using TMPro;
using UnityEngine;

public class TypingText : MonoBehaviour
{
    [SerializeField] public TMP_Text _tmpTextDialogs;
    [SerializeField] float _speedTyping = 0.1f;

    [SerializeField] AudioSource _audioSource;

    private string _fullText;
    public bool isTyping;
    private bool _isCororutineStopped = false;

    public void UpdateTextFields()
    {
        _fullText = _tmpTextDialogs.text;
        _tmpTextDialogs.text = "";

        isTyping = true;
        StartCoroutine(TypingTextCoroutine());

    }

    public IEnumerator TypingTextCoroutine()
    {
        for (int i = 0; i < _fullText.Length && !_isCororutineStopped; i++) 
        {
            _tmpTextDialogs.text += _fullText[i];
            yield return new WaitForSeconds(_speedTyping);
            _audioSource.Play();
        }

        isTyping = false;
        _audioSource.Stop();

    }

    
}
