using UnityEngine;

public class RepairBench : MonoBehaviour, IInteractable
{
    public void OnInteract(Player player)
    {
        if (player.HasItem("glue") && player.HasItem("patch") && player.HasItem("samophlange"))
            ;// switch scene to win game
    }
}
