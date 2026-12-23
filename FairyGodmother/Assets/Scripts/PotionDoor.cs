using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class PotionDoor : MonoBehaviour
{
    public GameObject textGuide;
    public string sceneName;
    private float loadDelay = 1f;
    private Color glowColor = Color.yellow;

    private Material mat;
    private Coroutine loadRoutine;
    private float glowIntensity = 2f;

    private void Awake()
    {
        mat = GetComponent<Renderer>().material; // per-object instance
        textGuide.SetActive(false);
    }

    // Update is called once per frame
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        textGuide.SetActive(true);

        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", glowColor * glowIntensity);

        loadRoutine = StartCoroutine(LoadSceneAfterDelay());
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        textGuide.SetActive(false);
        mat.SetColor("_EmissionColor", Color.black);

        if (loadRoutine != null)
        {
            StopCoroutine(loadRoutine);
            loadRoutine = null;
        }
    }

    private IEnumerator LoadSceneAfterDelay()
    {
        yield return new WaitForSeconds(loadDelay);
        SceneManager.LoadScene(sceneName);
    }

    private void OnDestroy() => Destroy(mat);
}
