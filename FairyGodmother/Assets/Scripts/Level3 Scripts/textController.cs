using UnityEngine;
using TMPro;

public class textController : MonoBehaviour
{

    private TMP_Text text;
    public GameObject trigger;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        text = GetComponent<TMP_Text>();
    }

    // Update is called once per frame
    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.T))
        {
            text.text = "To speed up during your jump press Shift while holding Space for jumping";
        }

        // When Space + Left Shift are pressed together
        if (Input.GetKey(KeyCode.Space) && Input.GetKey(KeyCode.LeftShift) ||
        Input.GetKey(KeyCode.LeftShift) && Input.GetKey(KeyCode.Space))
        {
            text.text = "Great! Now continue practicing and use the ability in this level";
        }
    }
}
