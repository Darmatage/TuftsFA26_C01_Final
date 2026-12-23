
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;
using System.Collections;

public class Level3Order : MonoBehaviour
{
     [Header("UI")]
    public GameObject textObject;
    public TMP_Text dialogueText;
    public GameObject guideText;
    public GameObject pressTtext;
    public GameObject doorGuide;
    public TMP_Text clickIngT;
    public GameObject clickIngGO;

    public int levelIndex;
    public GameObject loadingText;

    [Header("Mixing")]
    public GameInventory inventory;  
    public GameObject potionObject;                    
    public string[] requiredItems = { "coffee", "sword", "final pixie dust" }; 
    public string winSceneName = "WinScene";
    public string nextSceneName;      //set in the Inspector for levels 1 and 2
    bool finishing = false;

    [Header("Dialogue")]
    public string[] orderDialogue =
    {
        "Is the Fairy Godmother home? I need her help! Oh, it is just you. Well, I do not have much time, I need to find a way to get to the ball tonight! My sisters have ripped up my dress and I have nothing to wear and no way to get there! Can you help me?",
        "ITEMS: Dress, pumpkin, glass slipper",
        "Hurry, I don't have all day!"
    };
    public string finishDialogue = "The potion is ready! Thank you so much! Press T to continue.";

    [Header("Testing")]
    public bool skipToMixing = false;

    Phase phase;
    enum Phase { TakeOrder, WaitingForItems, Mixing, Done }

    bool playerNearby = false;
    bool mixingActive = false;
    int dialogueIndex = 0;
    readonly HashSet<string> added = new HashSet<string>();

    void OnEnable()  { GameInventory.ItemClicked += OnItemClicked; }
    void OnDisable() { GameInventory.ItemClicked -= OnItemClicked; }

    void Start()
    {
        //***for testing***
        if (skipToMixing)
        {
            GameHandler.orderReceived[levelIndex] = true;
            GameHandler.platformerCompleted[levelIndex] = true;
            StartCoroutine(GiveTestItems());
        }

        if (GameHandler.platformerCompleted[levelIndex])
        {
            phase = Phase.Mixing;
            guideText.GetComponentInChildren<TMP_Text>().text = "Approach the princess and the mixing table to mix.";
        }

        textObject.SetActive(false);
        guideText.SetActive(true);
        pressTtext.SetActive(false);
        doorGuide.SetActive(false);
        clickIngGO.SetActive(false);
        if (loadingText) loadingText.SetActive(false);

        if (potionObject) potionObject.SetActive(false);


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

    IEnumerator GiveTestItems()
    {
        yield return null;   // wait one frame so the inventory has initialized

        foreach (var id in requiredItems)
        {
            bool ok = inventory.AddItem(id, 1);
            Debug.Log("Added " + id + ": " + ok);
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
                dialogueText.text = orderDialogue[0];
                pressTtext.SetActive(true);
                break;
            case Phase.WaitingForItems:
                dialogueText.text = "Come back once you've found everything!";
                pressTtext.SetActive(true);
                break;
            case Phase.Mixing:
                dialogueText.text = "Let's mix the potion! Press T.";
                pressTtext.SetActive(true);
                break;
            case Phase.Done:
                dialogueText.text = finishDialogue;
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
            case Phase.WaitingForItems:
                textObject.SetActive(false);
                pressTtext.SetActive(false);
                break;
            case Phase.Mixing:
                if (!mixingActive) StartMixing();
                break;
            case Phase.Done:
                if (!finishing) StartCoroutine(FinishAfterDelay());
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

    void HandleOrderDialogue()
    {
        dialogueIndex++;

        if (dialogueIndex < orderDialogue.Length)
        {
            dialogueText.text = orderDialogue[dialogueIndex];
        }
        else
        {
            textObject.SetActive(false);
            pressTtext.SetActive(false);
            doorGuide.SetActive(true);
            GameHandler.orderReceived[levelIndex] = true;
            phase = Phase.WaitingForItems;
        }
    }

    void StartMixing()
    {
        mixingActive = true;
        pressTtext.SetActive(false);
        textObject.SetActive(false);
        clickIngGO.SetActive(true);
        guideText.SetActive(true);
        guideText.GetComponentInChildren<TMP_Text>().text = "Left click on the item to use it!";
        //dialogueText.text = "Click the ingredients in your inventory to add them!";
        //UpdateMixStatus();

        if (!inventory.InvIsOpen) inventory.OpenCloseInventory();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void OnItemClicked(string id)
    {
        if (!mixingActive || !playerNearby) return;

        if (System.Array.IndexOf(requiredItems, id) < 0)
        {
            clickIngT.text = "That doesn't belong in this potion!";
            return;
        }
        if (added.Contains(id))
        {
            clickIngT.text = "Already added that one.";
            return;
        }
        if (!inventory.TryRemove(id, 1)) return;

        added.Add(id);
        //UpdateMixStatus();

        if (added.Count >= requiredItems.Length)
            FinishMixing();
    }

    void FinishMixing()
    {
        mixingActive = false;
        guideText.SetActive(false);
        phase = Phase.Done;

        if (potionObject) potionObject.SetActive(true);

        //close the mixing UI and give control back
        clickIngGO.SetActive(false);
        if (inventory.InvIsOpen) inventory.OpenCloseInventory();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        //bring the dialogue box back with the new text
        textObject.SetActive(true);
        dialogueText.text = finishDialogue;
        pressTtext.SetActive(true);
    }

    IEnumerator FinishAfterDelay()
    {
        finishing = true;

        textObject.SetActive(false);
        pressTtext.SetActive(false);

        //levelIndex is 0-based, so level 3 = index 2
        if (levelIndex >= GameHandler.LevelCount - 1)
        {
            // last level: go straight to the win scene
            SceneManager.LoadScene(winSceneName);
        }
        else
        {
            if (loadingText) loadingText.SetActive(true);
            yield return new WaitForSeconds(1f);   // let the player read it
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
