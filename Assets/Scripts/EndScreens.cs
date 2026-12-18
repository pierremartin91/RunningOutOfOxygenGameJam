using UnityEngine;
using UnityEngine.SceneManagement;

public class EndScreens : MonoBehaviour
{
    [SerializeField] GameObject endGameMenu;

    public void Start()
    {
        AudioManager.Instance.PlayMusic(AudioManager.Instance.MainMenuMusic);
    }

    public void StartGame()
    {
        AudioManager.Instance.PlayerOneShot(AudioManager.Instance.ButtonPressSFX);
        SceneManager.LoadSceneAsync("FrantzLevel(Prototype)");
        Debug.Log("START GAME");
    }
    public void PlayGame()
    {
        AudioManager.Instance.PlayerOneShot(AudioManager.Instance.ButtonPressSFX);
        SceneManager.LoadSceneAsync("MainMenu");
        Debug.Log("PLAY GAME");
    }

    public void QuitGame()
    {
        AudioManager.Instance.PlayerOneShot(AudioManager.Instance.ButtonPressSFX);
        Application.Quit();
        Debug.Log("QUIT GAME");
    }
}
