using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

/// <summary>
/// Opens a 2D chapter scene (a computer or phone screen, e.g. ProfileSetup or Phishing) on top of the 3D world,
/// and closes it again when the chapter's Continue button calls <see cref="Close"/>.
/// The chapter scenes still work on their own: when nothing opened them, Close returns false and they load their next scene.
/// </summary>
public static class AppScreen
{
    static Action closed;
    static string openScene;

    public static bool IsOpen => openScene != null;

    /// <summary>Raised with true when a screen opens and false when it closes (the HUD hides itself meanwhile).</summary>
    public static event Action<bool> OpenChanged;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        closed = null;
        openScene = null;
        OpenChanged = null;
    }

    public static void Open(string sceneName, Action onClosed)
    {
        if (IsOpen) return;
        openScene = sceneName;
        closed = onClosed;
        GameInput.Locked = true;
        OpenChanged?.Invoke(true);

        var loading = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        loading.completed += _ => Prepare(SceneManager.GetSceneByName(sceneName));
    }

    /// <summary>Closes the open screen. Returns false when no 3D scene opened it.</summary>
    public static bool Close()
    {
        if (!IsOpen) return false;
        SceneManager.UnloadSceneAsync(openScene);
        openScene = null;
        GameInput.Locked = false;
        OpenChanged?.Invoke(false);

        var callback = closed;
        closed = null;
        callback?.Invoke();
        return true;
    }

    /// <summary>The 3D scene keeps its own event system and audio listener; the screen's camera paints a backdrop on top.</summary>
    static void Prepare(Scene scene)
    {
        foreach (var root in scene.GetRootGameObjects())
        {
            foreach (var eventSystem in root.GetComponentsInChildren<EventSystem>(true)) eventSystem.gameObject.SetActive(false);
            foreach (var listener in root.GetComponentsInChildren<AudioListener>(true)) listener.enabled = false;
            foreach (var camera in root.GetComponentsInChildren<Camera>(true))
            {
                // Draw after the world camera, and only its background colour: the 3D scene shares the same space.
                camera.depth = 50f;
                camera.cullingMask = 0;
                camera.tag = "Untagged";
            }
        }
    }
}
