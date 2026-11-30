using UI.LevelsLoader;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Components.LevelManagement
{
    public class ExitLevelComponent : MonoBehaviour
    {
        [SerializeField]  private string sceneName;
        
        public void ExitLevel()
        {
            Time.timeScale = 1f;
            var loader = FindObjectOfType<LevelLoader>();
            loader.LoadLevel(sceneName);
        }
    }
}