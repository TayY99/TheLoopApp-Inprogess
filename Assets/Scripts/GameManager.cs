using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public DoorChoice[] doors;
    public TMP_Text messageText;
    public int currentRoom = 1;
    public int loopCount = 0;
    public GameObject deathPanel;
    public Light roomLight;
    public int roomsToWin = 5;
    public GameObject winPanel;
    public TMP_Text roomText;
    public bool choosingDoor = false;
    public Camera mainCamera;
    public float cameraMoveSpeed = 1f;
    //public float loopMoveSpeed = 1f;
    private Vector3 startingCameraPosition;
    private Quaternion startingCameraRotation;
    public Transform cameraStartPoint;
    private bool gameWon = false;

    void Start()
    {
        currentRoom = PlayerPrefs.GetInt("CurrentRoom", 1);
        loopCount = PlayerPrefs.GetInt("LoopCount", 0);

        RandomizeDoors();
        UpdateRoomText();

        startingCameraPosition = mainCamera.transform.position;
        startingCameraRotation = mainCamera.transform.rotation;

    }

    public void RandomizeDoors()
    {
        int correctDoorIndex = Random.Range(0, doors.Length);
        int deathDoorIndex;

        do
        {
            deathDoorIndex = Random.Range(0, doors.Length);
        }
        while (deathDoorIndex == correctDoorIndex);

        for (int i = 0; i < doors.Length; i++)
        {
            if (i == correctDoorIndex)
            {
                doors[i].doorType = DoorChoice.DoorType.Correct;
            }
            else if (i == deathDoorIndex)
            {
                doors[i].doorType = DoorChoice.DoorType.Death;
            }
            else
            {
                doors[i].doorType = DoorChoice.DoorType.Loop;
            }
        }

        Debug.Log("Doors randomized.");
        RevealDoorsForTesting();
    }

    public void CorrectDoor()
    {
        currentRoom++;

        PlayerPrefs.SetInt("CurrentRoom", currentRoom);
        PlayerPrefs.Save();

        UpdateRoomText();

        if (currentRoom == roomsToWin)
        {
            gameWon = true;
            
            if (winPanel != null)
            {
                winPanel.SetActive(true);
                ResetProgress();
                //currentRoom = PlayerPrefs.GetInt("CurrentRoom", 1);
                //loopCount = PlayerPrefs.GetInt("LoopCount", 0);

                //SceneManager.LoadScene("MainMenu");
            }

            return;
        }

        messageText.text = "Correct door...\nRoom: " + currentRoom;
        Debug.Log("Correct! Room: " + currentRoom);
    }

    public void LoopDoor()
    {
        loopCount++;

        PlayerPrefs.SetInt("LoopCount", loopCount);
        PlayerPrefs.Save();

        messageText.text = "Wrong door...\nYou feel like you've been here before.";
        StartCoroutine(HideMessageAfterDelay(2f));

        if (roomLight != null)
        {
            roomLight.intensity = Random.Range(0.5f, 2f);

            roomLight.color = new Color(
                Random.Range(0.7f, 1f),
                Random.Range(0.7f, 1f),
                Random.Range(0.7f, 1f)
            );
        }

        Debug.Log("Looped... Loop count: " + loopCount);
    }

    public void DeathDoor()
    {
        //messageText.text = "Death door...\nSomething is behind you.";

        if (deathPanel != null)
        {
            deathPanel.SetActive(true);
        }

        Debug.Log("Death door chosen. Game Over.");
    }

    public void RevealDoorsForTesting()
    {
        foreach (DoorChoice door in doors)
        {
            Debug.Log(door.gameObject.name + " is " + door.doorType);
        }
    }

    public void RestartGame()
    {
        PlayerPrefs.SetInt("CurrentRoom", 1);
        PlayerPrefs.SetInt("LoopCount", 0);
        PlayerPrefs.Save();

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void UpdateRoomText()
    {
        if (roomText != null)
        {
            roomText.text = "Room: " + currentRoom + " / " + roomsToWin;
        }
    }

    public IEnumerator MoveCameraToDoor(Transform target)
    {
        choosingDoor = true;

        Vector3 startPos = mainCamera.transform.position;

        float timer = 0f;

        while (timer < 1f)
        {
            timer += Time.deltaTime * cameraMoveSpeed;

            mainCamera.transform.position =
                Vector3.Lerp(startPos, target.position, timer);

            yield return null;
        }
    }

    public void HandleDoorChoice(DoorChoice door)
    {
        if (choosingDoor)
        {
            return;
        }

        StartCoroutine(DoorChoiceSequence(door));
    }

    private IEnumerator DoorChoiceSequence(DoorChoice door)
    {
        choosingDoor = true;

        DoorMovement movement = door.GetComponent<DoorMovement>();

        if (movement != null)
        {
            movement.OpenDoor();
        }

        yield return new WaitForSeconds(0.5f);

        if (door.cameraTarget != null)
        {
            yield return StartCoroutine(MoveCameraToDoor(door.cameraTarget));
        }

        door.ChooseDoor();

        if (gameWon)
        {
            choosingDoor = false;
            yield break;
        }

        if (door.doorType == DoorChoice.DoorType.Loop)
        {
            yield return StartCoroutine(PushCameraBack());

            if (movement != null)
            {
                movement.CloseDoor();
            }

            yield return new WaitForSeconds(0.5f);
            RandomizeDoors();
        }
        else if (door.doorType == DoorChoice.DoorType.Correct)
        {
            yield return new WaitForSeconds(1.5f);
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        choosingDoor = false;
    }
    private IEnumerator PushCameraBack()
    {
        Vector3 currentPos = mainCamera.transform.position;
        float timer = 0f;

        while (timer < 1f)
        {
            timer += Time.deltaTime * cameraMoveSpeed;

            mainCamera.transform.position =
                Vector3.Lerp(currentPos, startingCameraPosition, timer);

            yield return null;
        }

        mainCamera.transform.position = startingCameraPosition;
    }

    public void ResetCameraPosition()
    {
        if (cameraStartPoint != null)
        {
            mainCamera.transform.position = cameraStartPoint.position;
            mainCamera.transform.rotation = cameraStartPoint.rotation;
        }
        
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }

    public void ResetProgress()
    {
        PlayerPrefs.SetInt("CurrentRoom", 1);
        PlayerPrefs.SetInt("LoopCount", 0);
        PlayerPrefs.Save();

        currentRoom = 1;
        loopCount = 0;
    }
    
    public void WinToMainMenu()
    {
        ResetProgress();
        SceneManager.LoadScene("MainMenu");
    }

    public void WinRestartGame()
    {
        ResetProgress();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private IEnumerator HideMessageAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (messageText != null)
        {
            messageText.text = "";
        }
    }
}