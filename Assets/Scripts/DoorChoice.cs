using UnityEngine;

public class DoorChoice : MonoBehaviour
{
    public enum DoorType
    {
        Correct,
        Loop,
        Death
    }

    public DoorType doorType;
    public Transform cameraTarget;

    public void ChooseDoor()
    {
        GameManager gameManager = FindObjectOfType<GameManager>();

        if (gameManager == null)
        {
            Debug.Log("No GameManager found.");
            return;
        }

        switch (doorType)
        {
            case DoorType.Correct:
                gameManager.CorrectDoor();
                break;

            case DoorType.Loop:
                gameManager.LoopDoor();
                break;

            case DoorType.Death:
                gameManager.DeathDoor();
                break;
        }
        
    }
}