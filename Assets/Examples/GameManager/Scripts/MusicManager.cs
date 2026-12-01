using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class MusicManager : MonoBehaviour
{
    [Header("Music and their associated scenes")]
    [SerializeField]
    public List<Theme> themes;

    [MonospaceTextArea(10)]
    public string info;

    // https://www.kodeco.com/532-audio-tutorial-for-unity-the-audio-mixer
    // https://blog.studica.com/how-to-use-audio-mixers-in-unity-guide
    public AudioSource audioSource;
    public AudioMixerSnapshot musicUp;
    public AudioMixerSnapshot musicDown;

    public bool volumeDown;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        EventManager.StartListening("TurnMusicDown", TurnMusicDown);
        EventManager.StartListening("TurnMusicUp", TurnMusicUp);
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        EventManager.StopListening("TurnMusicDown", TurnMusicDown);
        EventManager.StopListening("TurnMusicUp", TurnMusicUp);
    }

    private void Awake()
    {
        // a scene's own GameManager copy is destroyed when one is already playing music,
        // so only the GameManager that stays (GameManager.Instance) should play
        GameManager owner = GetComponentInParent<GameManager>();
        if (GameManager.Instance != null && owner != null && owner != GameManager.Instance) return;

        if (audioSource != null && audioSource.isActiveAndEnabled)
            audioSource.Play(0);
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // a scene added on top (like the Crossword) keeps the music that's already playing
        if (mode == LoadSceneMode.Additive) return;

        UpdateTheme(scene);
    }

    void UpdateTheme(Scene scene)
    {
        string newScene = "";
        foreach (Theme theme in themes)
        {
            if (theme.sceneNames.Contains(scene.name))
            {
                newScene = scene.name;
                StartCoroutine(SwapAudioClip(theme.clip));
                break;
            }
        }
        if (newScene == "")
        {
            StartCoroutine(SwapAudioClip());
        }
    }

    IEnumerator SwapAudioClip(AudioClip clip = null)
    {
        if (audioSource == null)
        {
            Debug.LogWarning("MusicManager: assign the Audio Source to play music");
            yield break;
        }
        // don't restart same clip
        if (audioSource.clip == clip)
            yield break;
        audioSource.Stop();
        // exit early if null
        if (clip == null)
            yield break;
        Debug.Log("MusicManager.SwapAudioClip() clip = " + clip.name);
        audioSource.clip = clip;
        audioSource.Play(0);
    }

    public void TurnMusicDown()
    {
        Debug.Log("MusicManager.TurnMusicDown() - Transition to 'Down' snapshot");
        if (musicDown != null) musicDown.TransitionTo(.1f);
        else Debug.LogWarning("MusicManager: assign the Music Down snapshot to turn the music down");
        volumeDown = true;
    }

    public void TurnMusicUp()
    {
        Debug.Log("MusicManager.TurnMusicUp() - Transition to 'Up' snapshot");
        if (musicUp != null) musicUp.TransitionTo(.1f);
        else Debug.LogWarning("MusicManager: assign the Music Up snapshot to turn the music up");
        volumeDown = false;
    }
}

/// <summary>
/// Theme for each scene
/// </summary>
[System.Serializable]
public class Theme : ISerializationCallbackReceiver
{
    [Tooltip("Add clip here")]
    public AudioClip clip;

#if UNITY_EDITOR
    [Tooltip("Add scenes where this clip should play (either start or continue)")]
    public List<SceneAsset> sceneAssets = new List<SceneAsset>();
#endif

    // This list of strings is what actually gets saved and used at runtime
    [HideInInspector]
    public List<string> sceneNames = new List<string>();

    public void OnBeforeSerialize()
    {
#if UNITY_EDITOR
        sceneNames.Clear();
        foreach (var scene in sceneAssets)
        {
            if (scene != null)
            {
                sceneNames.Add(scene.name);
            }
        }
#endif
    }

    public void OnAfterDeserialize() { }
}
