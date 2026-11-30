using System.Collections;
using UnityEngine;

public class FlickeringSpotlight : MonoBehaviour
{
    [Header("References (leave empty to auto-find)")]
    [SerializeField] private Light spotLight;
    [SerializeField] private Renderer bulbRenderer;
    [SerializeField] private int materialIndex = 0;

    [Header("Timing (seconds)")]
    [SerializeField] private float minOnTime = 0.1f;
    [SerializeField] private float maxOnTime = 2.0f;
    [SerializeField] private float minOffTime = 0.05f;
    [SerializeField] private float maxOffTime = 0.5f;

    // URP Lit uses _EmissionColor. Change to _EmissiveColor for HDRP.
    private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

    private Material bulbMaterial;
    private Color onColor;

    private void Awake()
    {
        if (spotLight == null)
            spotLight = GetComponentInChildren<Light>();

        if (bulbRenderer == null)
            bulbRenderer = GetComponentInChildren<Renderer>();

        if (bulbRenderer != null)
        {
            // Accessing .materials creates per-object instances so each copy flickers independently.
            Material[] mats = bulbRenderer.materials;
            if (materialIndex >= 0 && materialIndex < mats.Length)
            {
                bulbMaterial = mats[materialIndex];
                onColor = bulbMaterial.GetColor(EmissionId);
            }
        }
    }

    private void OnEnable()
    {
        StartCoroutine(FlickerRoutine());
    }

    private void OnDestroy()
    {
        if (bulbMaterial != null)
            Destroy(bulbMaterial);
    }

    private IEnumerator FlickerRoutine()
    {
        while (true)
        {
            SetState(true);
            yield return new WaitForSeconds(Random.Range(minOnTime, maxOnTime));

            SetState(false);
            yield return new WaitForSeconds(Random.Range(minOffTime, maxOffTime));
        }
    }

    private void SetState(bool on)
    {
        if (spotLight != null)
            spotLight.enabled = on;

        if (bulbMaterial != null)
            bulbMaterial.SetColor(EmissionId, on ? onColor : Color.black);
    }
}