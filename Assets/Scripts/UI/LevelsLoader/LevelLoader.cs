using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UI.LevelsLoader
{
    public class LevelLoader : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private float tranditionTime;
        
        private static readonly int Enabled = Animator.StringToHash("Enabled");

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void OnAfterSceneLoad()
        {
            InitLoader();
        }
        

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        private static void InitLoader()
        {
            SceneManager.LoadScene("LevelLoader", LoadSceneMode.Additive);
        }

        public void LoadLevel(string sceneName)
        {
            StartCoroutine(StartAnimation(sceneName));
        }

        private IEnumerator StartAnimation(string sceneName)
        {
            animator.SetBool(Enabled, true);
            yield return new WaitForSeconds(tranditionTime);
            SceneManager.LoadScene(sceneName);
            animator.SetBool(Enabled, false);
        }
    }
}