using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    [SerializeField] private GameObject main_menu;

    public void StartButton()
    {
        //SceneManager.LoadScene("Scenes/The Levels/StartingFacility (Pierre)");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    public void ExitButton()
    {
        Application.Quit();
    }
}
