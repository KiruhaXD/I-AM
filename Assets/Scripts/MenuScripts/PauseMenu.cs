using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] Animator _pauseMenuAnimations;
    int isPressKey = 0;

    [SerializeField] GameObject _panelSettings;

    [SerializeField] RotateBody _rotateBody;
    [SerializeField] AudioSource[] _audioSources;
    [SerializeField] PlayerMove _playerMove;
    [SerializeField] PlayerInteraction _playerInteraction;
    private void Update()
    {
        ShowOrHidePauseMenu();
    }

    public void ShowOrHidePauseMenu() 
    {
        if (Input.GetKeyDown(KeyCode.Escape)) 
        {
            switch (isPressKey)
            {
                case 0:
                    _pauseMenuAnimations.SetBool("isShow", true);
                    DisablesScriptsAndAudio();

                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;


                    isPressKey = 1;
                    break;

                case 1:
                    _pauseMenuAnimations.SetBool("isShow", false);
                    _panelSettings.SetActive(false);
                    EnablesScriptsAndAudio();

                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;

                    isPressKey = 0;
                    break;
            }
        }
    }

    public void Settings() 
    {
        _panelSettings.SetActive(true);
    }

    public void ExitToTheMenu() 
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }

    public void EnablesScriptsAndAudio()
    {
        _rotateBody.enabled = true;
        _playerInteraction.enabled = true;

        foreach (AudioSource audio in _audioSources)
            audio.enabled = true;

        _playerMove.enabled = true;
    }

    public void DisablesScriptsAndAudio() 
    {
        _rotateBody.enabled = false;
        _playerInteraction.enabled = false;

        foreach (AudioSource audio in _audioSources)
            audio.enabled = false;

        _playerMove.enabled = false;
    }
}
