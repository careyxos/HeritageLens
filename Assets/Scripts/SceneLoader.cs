using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneLoader
{
    // This variable will hold the name of the scene we want to load next.
    // 'static' means it can be accessed from any script without needing an object.
    private static string nextScene;

    // This is the function we will call from our buttons.
    public static void LoadScene(string sceneName)
    {
        // Store the name of the scene we want to go to.
        nextScene = sceneName;

        // Load our special "LoadingScene".
        SceneManager.LoadScene("LoadingScene");
    }

    // The LoadingScreen will call this function when it's ready.
    public static void LoadTheNextScene()
    {
        SceneManager.LoadScene(nextScene);
    }
}