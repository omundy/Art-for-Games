using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class SceneList : MonoBehaviour, ISerializationCallbackReceiver
{
    public TMP_Text textAsset;

    [Tooltip("The buttons are added here, one for each scene")]
    public RectTransform menu;

    [Tooltip("The button to copy for each scene (it's hidden). Leave empty to use the first button in the menu")]
    public Button buttonTemplate;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
    }

    // the EventSystem this script made, if the scene didn't have one
    EventSystem eventSystem;

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // a scene added on top (like the Crossword) isn't the current scene, so keep the name
        // the canvas can be turned off or deleted, so check the text is still there
        if (mode != LoadSceneMode.Additive && textAsset != null) textAsset.text = scene.name;
        CheckEventSystem();
    }

    // when a scene added on top closes, its EventSystem goes with it, so ours may be needed again
    void OnSceneUnloaded(Scene scene)
    {
        CheckEventSystem();
    }

    void Start()
    {
        CheckEventSystem();
        MakeSceneButtons();
    }

    // buttons need an EventSystem to be clicked. Make one if the scene doesn't have one,
    // and turn ours off when a loaded scene brings its own (two would cause warnings)
    void CheckEventSystem()
    {
        bool otherFound = false;
        // Unity 6.6 changed this method, so pick the version that matches the editor
#if UNITY_6000_6_OR_NEWER
        EventSystem[] all = FindObjectsByType<EventSystem>();
#else
        EventSystem[] all = FindObjectsByType<EventSystem>(FindObjectsSortMode.None);
#endif
        foreach (EventSystem other in all)
        {
            if (other != eventSystem) otherFound = true;
        }

        if (otherFound)
        {
            if (eventSystem != null) eventSystem.gameObject.SetActive(false);
            return;
        }

        if (eventSystem == null)
        {
            // a child of this object, so it stays when new scenes load
            GameObject eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.transform.SetParent(transform, false);
            eventSystem = eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<InputSystemUIInputModule>();
        }
        eventSystem.gameObject.SetActive(true);
    }

    // copy the template button once for each scene in sceneNames
    void MakeSceneButtons()
    {
        if (menu == null)
        {
            Debug.LogWarning("SceneList: assign the Menu so the scene buttons have somewhere to go");
            return;
        }
        if (buttonTemplate == null) buttonTemplate = menu.GetComponentInChildren<Button>(true);
        if (buttonTemplate == null)
        {
            Debug.LogWarning("SceneList: put a Button in the Menu, or assign the Button Template, to copy for each scene");
            return;
        }

        // line the buttons up in a row (unless the menu already has a layout)
        if (menu.GetComponent<LayoutGroup>() == null)
        {
            HorizontalLayoutGroup layout = menu.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 10;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
        }

        // hide the original, we only want to see the copies
        buttonTemplate.gameObject.SetActive(false);

        foreach (string sceneName in sceneNames)
        {
            // LoadScene only works for scenes in the build list, so skip the others
            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogWarning("SceneList: \"" + sceneName + "\" can't be loaded. " +
                    "Add it to File > Build Profiles > Scene List to get its button");
                continue;
            }

            Button button = Instantiate(buttonTemplate, menu);
            button.gameObject.SetActive(true);
            button.name = sceneName + "_Btn";

            TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
            if (label != null) label.text = sceneName;

            // remember this button's scene name, so each button loads its own scene
            string sceneToLoad = sceneName;
            button.onClick.AddListener(() => SceneBtn(sceneToLoad));
        }
    }

    public void SceneBtn(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    // Add all scenes here

#if UNITY_EDITOR
    [Tooltip("Add scenes to test with buttons")]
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
