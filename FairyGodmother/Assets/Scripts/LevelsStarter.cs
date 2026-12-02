
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelsStarter : MonoBehaviour
{
    public GameObject level3Starter;
    public GameObject level1Starter;
    public GameObject level2Starter;

    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject == level3Starter)
        {
            Debug.Log("loading level 3");
            SceneManager.LoadScene("Level3_Khrys");
        }

        if (other.gameObject == level1Starter)
        {
            Debug.Log("loading level 1");
            SceneManager.LoadScene("work_Sofie");
        }

        if (other.gameObject == level2Starter)
        {
            Debug.Log("loading level 2");
            SceneManager.LoadScene("DaviLevel");
        }
    }
}

