using UnityEngine;

// The block enemies are trying to destroy. Put this on your core object.
[RequireComponent(typeof(Health))]
public class Core : MonoBehaviour
{
    public static Core Instance { get; private set; }

    [Tooltip("Optional UI shown when the core dies.")]
    public GameObject gameOverUI;

    public Health Health { get; private set; }

    void Awake()
    {
        Instance = this;
        Health = GetComponent<Health>();
        Health.destroyOnDeath = false;
        Health.OnDeath += HandleDeath;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void HandleDeath(Health h)
    {
        Debug.Log("Core destroyed - game over!");
        if (gameOverUI != null) gameOverUI.SetActive(true);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 0f;
    }
}
