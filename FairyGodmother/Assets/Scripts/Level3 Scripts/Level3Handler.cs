using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class Level3Handler : MonoBehaviour
{
    public GameObject level3Object;
    private string level3ItemId = "level3finish";
    public GameObject level3End;
    public GameObject level3Text;
    public GameObject item1text;
    public GameObject item2text;
    private string item1id = "level3item1";
    private string item2id = "level3item2";

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        item1text.SetActive(false);
        item2text.SetActive(false);

        level3End.SetActive(false);
        level3Text.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (GameInventory.HasItem(item1id))
        {
            item1text.SetActive(true);
        }
        if (GameInventory.HasItem(item2id))
        {
            item2text.SetActive(true);
        }
        
        CheckLevel3();
    }

    void CheckLevel3()
    {
        if (SceneManager.GetActiveScene().name != "Level3_Khrys") return;

        if (GameInventory.HasItem(level3ItemId))
        {
            level3End.SetActive(true);
            level3Text.SetActive(true);
        }
    }
}
