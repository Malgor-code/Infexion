using UnityEngine.SceneManagement;

public static class SceneLoader
{
    public const string MainMenu = "MainMenu";
    public const string Game = "Game";
    public const string Loading = "Loading";

    public static string Target { get; private set; }

    public static void Load(string scene)
    {
        Target = scene;
        SceneManager.LoadScene(Loading);
    }
}