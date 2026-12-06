using UnityEngine.SceneManagement;

public class SceneLoader : ISceneLoader
{
    public void LoadScene(string name) => SceneManager.LoadScene(name);
}