using UnityEngine;

// run Awake before the other scripts, so a duplicate GameManager is turned off
// before its MusicManager and SceneList start doing things
[DefaultExecutionOrder(-100)]
public class GameManager : MonoBehaviour
{
    // Global reference so any script can access this via GameManager.Instance
    public static GameManager Instance { get; private set; }

    // Add child managers here (optional)
    // then call them like: GameManager.Instance.Music.Play(clip);
    [field: SerializeField]
    public MusicManager Music { get; private set; }

    [field: SerializeField]
    public SceneList SceneList { get; private set; }

    private void Awake()
    {
        // If another copy already exists, destroy this new prefab and stop
        if (Instance != null && Instance != this)
        {
            // Destroy only happens at the end of the frame, so turn it off first.
            // Otherwise its music, buttons and events would still run until then
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }

        // Set this copy as the active singleton
        Instance = this;

        // Detach from any parent object so DontDestroyOnLoad never fails
        transform.SetParent(null);

        // Keep this object alive when loading new scenes
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        // Clear the static reference if this active instance is ever destroyed
        // (Prevents stale references if Domain Reload is disabled or the object is manually destroyed)
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
