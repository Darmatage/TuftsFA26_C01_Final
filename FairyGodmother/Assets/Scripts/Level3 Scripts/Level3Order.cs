
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Level3Order : MonoBehaviour
{
     [Header("UI")]
    public GameObject textObject;
    public TMP_Text dialogueText;
    public GameObject guideText;
    public GameObject pressTtext;
    public GameObject doorGuide;

    private bool playerNearby = false;
    private int dialogueIndex = 0;

    public int levelIndex;

    [Header("Mixing")]
    public GameInventory inventory;                      
    public string[] requiredItems = { "level3item1", "level3item2", "level3finish" }; 
    public string winSceneName = "WinScene";

    void Start()
    {
        textObject.SetActive(false);
        guideText.SetActive(true);
        pressTtext.SetActive(false);
        doorGuide.SetActive(false);

        if (GameHandler.platformerCompleted[levelIndex])
        {
            phase = Phase.Mixing;
        }
        else if (GameHandler.orderReceived[levelIndex])
        {
            phase = Phase.WaitingForItems;
            doorGuide.SetActive(true);
        }
        else
        {
            phase = Phase.TakeOrder;
            guideText.SetActive(true);
        }
    }

    void OnCollisionEnter(Collision other)
    {
        if (!other.gameObject.CompareTag("Player")) return;

        playerNearby = true;
        dialogueIndex = 0;
        guideText.SetActive(false);
        textObject.SetActive(true);

        switch (phase)
        {
            case Phase.TakeOrder:
                dialogueText.text = "I want to order something and for that you need to find item 1, item 2 and item 3";
                pressTtext.SetActive(true);
                break;
            case Phase.WaitingForItems:
                dialogueText.text = "Come back once you've found everything!";
                pressTtext.SetActive(false);
                break;
            case Phase.Mixing:
                dialogueText.text = "Let's mix the potion! Press T.";
                pressTtext.SetActive(true);
                break;
            case Phase.Done:
                dialogueText.text = "The potion is ready! Press T.";
                pressTtext.SetActive(true);
                break;
        }
    }

    void Update()
    {
        if (!playerNearby || !Input.GetKeyDown(KeyCode.T)) return;

        switch (phase)
        {
            case Phase.TakeOrder:
                HandleOrderDialogue();
                break;
            case Phase.Mixing:
                TryMix();
                break;
            case Phase.Done:
                SceneManager.LoadScene(winSceneName);
                break;
        }
    }

    void OnCollisionExit(Collision other)
    {
        if (!other.gameObject.CompareTag("Player")) return;

        playerNearby = false;
        textObject.SetActive(false);

        if (phase == Phase.TakeOrder) guideText.SetActive(true);
    }
}
