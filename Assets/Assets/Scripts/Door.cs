using UnityEngine;

public class Door : MonoBehaviour
{
    public string sceneName;

    [SerializeField] private ScheneManager sceneManager;

    private void Awake()
    {
        if (sceneManager == null)
        {
            sceneManager = FindFirstObjectByType<ScheneManager>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (sceneManager != null)
            {
                sceneManager.ScheneChange(sceneName);
            }
        }
    }
}