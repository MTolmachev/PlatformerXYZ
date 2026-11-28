using System;
using System.Collections;
using Cinemachine;
using UnityEngine;

namespace Effects.CameraRelated
{
    [RequireComponent(typeof(CinemachineVirtualCamera))]
    public class CameraShakeEffect : MonoBehaviour
    {
        [SerializeField] private float shakeTime = 0.3f;
        [SerializeField] private float shakeIntensity = 3f;
        private CinemachineBasicMultiChannelPerlin cameraNoise;
        
        private Coroutine coroutine;

        private void Awake()
        {
            var virtualCamera = GetComponent<CinemachineVirtualCamera>();
            cameraNoise = virtualCamera.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
        }

        public void Shake()
        {
            if (coroutine != null)
                StopAnimation();
            coroutine = StartCoroutine(StartAnimation());
        }
        private IEnumerator StartAnimation()
        {
            cameraNoise.m_FrequencyGain = shakeIntensity;
            yield return new WaitForSeconds(shakeTime);
            StopAnimation();
        }

        private void StopAnimation()
        {
            cameraNoise.m_FrequencyGain = 0f;
            StopCoroutine(coroutine);
            coroutine = null;
        }

    }
}