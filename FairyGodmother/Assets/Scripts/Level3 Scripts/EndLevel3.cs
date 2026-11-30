using UnityEngine;
using UnityEngine.SceneManagement;

//attached to the teleportation door to exit back to the garden
public class EndLevel3 : MonoBehaviour
{
    public string sceneToLoad = "PotionRoom3";   
    public int levelIndex; // which level this platformer belongs to

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log($"[EndLevel3] hit by '{collision.gameObject.name}' (tag: {collision.gameObject.tag})");

        if (!collision.gameObject.CompareTag("Player")) return;
        GameHandler.platformerCompleted[levelIndex] = true;
        Debug.Log("loading");
        SceneManager.LoadScene(sceneToLoad);

    }
}
