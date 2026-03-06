using UnityEngine;
using StarterAssets;

public class PlayerChair : MonoBehaviour, IInteractable
{
    public float seatHeight = 0.5f;

    private bool isOccupied = false;
    private GameObject currentPlayer;

    public void Interact()
    {
        if (!isOccupied)
        {
            Sit();
        }
        else
        {
            StandUp();
        }
    }

    void Sit()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        currentPlayer = player;

        var controller = player.GetComponent<CharacterController>();
        var fps = player.GetComponent<FirstPersonController>();

        player.transform.position = transform.position + Vector3.up * seatHeight;
        player.transform.rotation = transform.rotation;

        fps.enabled = false;
        controller.enabled = false;

        isOccupied = true;
    }

    void StandUp()
    {
        if (currentPlayer == null) return;

        var controller = currentPlayer.GetComponent<CharacterController>();
        var fps = currentPlayer.GetComponent<FirstPersonController>();

        controller.enabled = true;
        fps.enabled = true;

        isOccupied = false;
        currentPlayer = null;
    }
}