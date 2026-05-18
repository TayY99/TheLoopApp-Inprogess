using UnityEngine;

public class DoorMovement : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactionDistance = 100f;
    public GameObject intText; // "Press E" prompt

    [Header("Animation Settings")]
    public Animator doorAnimator; // Assign in Inspector
    private bool isOpen = false;

    [Header("Optional Sound")]
    public AudioClip openSound;
    public AudioClip closeSound;
    private AudioSource audioSource;

    void Start()
    {
        // Assign Animator if not set
        if (doorAnimator == null)
            doorAnimator = GetComponent<Animator>();

        // Assign AudioSource or create one if needed
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null && (openSound != null || closeSound != null))
            audioSource = gameObject.AddComponent<AudioSource>();

        // Assign interaction text if not set
        if (intText == null)
            intText = GameObject.FindGameObjectWithTag("InteractText");

        if (intText != null)
            intText.SetActive(false);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("Mouse clicked");
            HandleTap(Input.mousePosition);
        }

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                Debug.Log("Screen tapped");
                HandleTap(touch.position);
            }
        }
    }
    void HandleTap(Vector3 screenPosition)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            Debug.Log("Hit: " + hit.collider.name);

            if (hit.collider.transform.IsChildOf(transform) || hit.collider.transform == transform)
            {
                Debug.Log("Tapped door: " + gameObject.name);

                DoorChoice choice = GetComponent<DoorChoice>();

                if (choice != null)
                {
                    GameManager gameManager = FindObjectOfType<GameManager>();

                    if (gameManager != null && choice != null)
                    {
                        gameManager.HandleDoorChoice(choice);
                    }
                }

            }
        }
        else
        {
            Debug.Log("Hit nothing");
        }
    }
    private void ToggleDoor()
    {
        Debug.Log("ToggleDoor called");
        Debug.Log("Toggle called by: " + gameObject.name);

        if (doorAnimator != null)
        {
            Debug.Log("Animator found");
            isOpen = !isOpen;
            Debug.Log("isOpen is now: " + isOpen);
            doorAnimator.SetBool("isOpen", isOpen);
        }

        else
        {
            Debug.Log("No Animator found");
        }

        // Play the correct sound
        if (audioSource != null)
        {
            if (isOpen && openSound != null)
                audioSource.PlayOneShot(openSound);
            else if (!isOpen && closeSound != null)
                audioSource.PlayOneShot(closeSound);
        }
    }

    public bool IsOpen => isOpen;

    public void CloseDoor()
    {
        isOpen = false;

        if (doorAnimator != null)
        {
            doorAnimator.SetBool("isOpen", false);
        }
    }

    public void OpenDoor()
    {
        isOpen = true;

        if (doorAnimator != null)
        {
            doorAnimator.SetBool("isOpen", true);
        }
    }
}

