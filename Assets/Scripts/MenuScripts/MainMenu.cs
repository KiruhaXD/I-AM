using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] GameObject[] menuButtons;
    [SerializeField] Animator _animationsSettings;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && _animationsSettings.GetBool("isShow") == true) 
        {
            menuButtons[0].SetActive(true);
            menuButtons[1].SetActive(true);
            _animationsSettings.SetBool("isShow", false);
        }

        else if (Input.GetKeyDown(KeyCode.Escape) && menuButtons[2].activeSelf == true)
        {
            menuButtons[0].SetActive(true);
            menuButtons[1].SetActive(true);
            menuButtons[2].SetActive(false);
        }
        else if (Input.GetKeyDown(KeyCode.Escape) && menuButtons[3].activeSelf == true)
        {
            menuButtons[0].SetActive(true);
            menuButtons[1].SetActive(true);
            menuButtons[3].SetActive(false);
        }
    }

    public void StartGameButton() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);

    public void TutorialButton() 
    {
        menuButtons[0].SetActive(false);
        menuButtons[1].SetActive(false);
        menuButtons[2].SetActive(true);
    }

    public void AuthorButton() 
    {
        menuButtons[0].SetActive(false);
        menuButtons[1].SetActive(false);
        menuButtons[3].SetActive(true);
    }

    public void SettingButton() 
    {
        menuButtons[0].SetActive(false);
        menuButtons[1].SetActive(false);
        _animationsSettings.SetBool("isShow", true);
    }

    public void ExitButton() => Application.Quit();
}
