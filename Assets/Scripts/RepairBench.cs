using UnityEngine;
using UnityEngine.SceneManagement;

public class RepairBench : MonoBehaviour, IInteractable
{
    public void OnInteract(Player player)
    {
        Debug.Log("RepairBench interacted");
        if (player.HasItem("glue") && player.HasItem("patch") && player.HasItem("samophlange"))
        {
            Debug.Log("Has all items");
            SceneManager.LoadScene("Scenes/WinScreen");
        }
            
    }
}
