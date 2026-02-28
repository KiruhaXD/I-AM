using System.Collections;
using UnityEngine;

public class UpdateText : MonoBehaviour
{
    [SerializeField] GameObject _panelDialog;
    [SerializeField] GameObject _buttonToReturnMenu;

    [SerializeField] TypingText _typingText;
    [SerializeField] GameObject _onObjectWallAfterTriggerEnter;

    [SerializeField] FinalWallActivator _abstractWallActivator;

    private void Start() // подписка
    {
        _abstractWallActivator.OnFinalRoomEntered += HadleGameEndEvent;
    }

    void HadleGameEndEvent() // сам метод с условием
    {
        if (_onObjectWallAfterTriggerEnter.activeSelf == true)
        {
            _panelDialog.SetActive(true);

            _typingText._tmpTextDialogs.gameObject.SetActive(true);

            _typingText.UpdateTextFields();

            StartCoroutine(ShowReturnToMenuButton());
        }   
    }

    private void OnDisable() // отписка
    {
        _abstractWallActivator.OnFinalRoomEntered -= HadleGameEndEvent;
    }

    IEnumerator ShowReturnToMenuButton() 
    {
        yield return new WaitForSeconds(3);
        _buttonToReturnMenu.SetActive(true);
    }

}
