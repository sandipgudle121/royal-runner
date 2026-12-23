using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

[RequireComponent(typeof(CinemachineCamera))]
public class CameraController : MonoBehaviour
{
    [SerializeField] ParticleSystem speedUpParticleSystem;

    [Header("FOV Settings")]
    [SerializeField, Min(10f)] float minFOV = 45f;
    [SerializeField, Min(10f)] float maxFOV = 90f;
    [SerializeField, Min(0.01f)] float zoomDuration = 0.5f;
    [SerializeField] float zoomSpeedModifier = 5f;

    CinemachineCamera cinemachineCamera;
    Coroutine fovRoutine;
    float baseFOV;
    float speedOffset;

    void Awake()
    {
        cinemachineCamera = GetComponent<CinemachineCamera>();
        baseFOV = cinemachineCamera != null
            ? Mathf.Clamp(cinemachineCamera.Lens.FieldOfView, minFOV, maxFOV)
            : 60f;
    }

    public void ChangeCameraFOV(float speedAmount)
    {
        if (cinemachineCamera == null || zoomSpeedModifier <= 0f)
        {
            return;
        }

        float minOffset = (minFOV - baseFOV) / zoomSpeedModifier;
        float maxOffset = (maxFOV - baseFOV) / zoomSpeedModifier;
        speedOffset = Mathf.Clamp(speedOffset + speedAmount, minOffset, maxOffset);

        float targetFOV = Mathf.Clamp(baseFOV + speedOffset * zoomSpeedModifier, minFOV, maxFOV);

        if (fovRoutine != null)
        {
            StopCoroutine(fovRoutine);
        }

        fovRoutine = StartCoroutine(AnimateFOV(targetFOV));

        if (speedAmount > 0f && speedUpParticleSystem != null && !speedUpParticleSystem.isPlaying)
        {
            speedUpParticleSystem.Play();
        }
    }

    IEnumerator AnimateFOV(float targetFOV)
    {
        float startFOV = cinemachineCamera.Lens.FieldOfView;
        float duration = Mathf.Max(0.01f, zoomDuration);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float smoothT = t * t * (3f - 2f * t);
            cinemachineCamera.Lens.FieldOfView = Mathf.Lerp(startFOV, targetFOV, smoothT);
            yield return null;
        }

        cinemachineCamera.Lens.FieldOfView = targetFOV;
        fovRoutine = null;
    }
}
