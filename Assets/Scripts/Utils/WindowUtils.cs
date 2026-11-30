using UnityEngine;

namespace Utils
{
    public static class WindowUtils
    {
        public static void CreateWindow(string resourcePath)
        {
            var window = Resources.Load<GameObject>(resourcePath);
            var canvas = GameObject.FindWithTag("MainUICanvas").GetComponent<Canvas>();

            if (window == null || canvas == null)
            {
                Debug.LogError($"Cannot create window from Resources/{resourcePath}.");
                return;
            }

            Object.Instantiate(window, canvas.transform);
        }
    }
}
