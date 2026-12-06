using UnityEngine;
using UnityEngine.SceneManagement;

namespace DS {
    public class MainMenu : MonoBehaviour
    {

        private WorldManager worldManager;

        private void Start()
        {
            worldManager = WorldManager.Instance;
            worldManager.Load();

            StartCoroutine(worldManager.LoadScene(worldManager.GameData.level, LoadSceneMode.Single));

        }

    }
}