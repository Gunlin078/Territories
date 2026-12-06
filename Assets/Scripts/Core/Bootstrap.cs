using UnityEngine;

[DefaultExecutionOrder(-1000)]
public class Bootstrap : MonoBehaviour
{
    [SerializeField] private string mainMenuScene = "MainMenu";

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        Services.Register<ISceneLoader>(new SceneLoader());
        Services.Register<IEventBus>(new EventBus());
    }

    private void Start()
    {
        Services.Get<ISceneLoader>().LoadScene(mainMenuScene);
    }
}