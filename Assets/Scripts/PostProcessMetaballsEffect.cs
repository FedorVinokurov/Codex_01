using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(Camera))]
[ImageEffectAllowedInSceneView]
public sealed class PostProcessMetaballsEffect : MonoBehaviour
{
    private const int MaxMetaballs = 32;
    private static readonly List<PostProcessMetaballSource> Sources = new();
    private static readonly int MetaballsId = Shader.PropertyToID("_Metaballs");
    private static readonly int MetaballCountId = Shader.PropertyToID("_MetaballCount");
    private static readonly int SmoothnessId = Shader.PropertyToID("_Smoothness");
    private static readonly int MaxDistanceId = Shader.PropertyToID("_MaxDistance");
    private static readonly int HitThresholdId = Shader.PropertyToID("_HitThreshold");
    private static readonly int StepScaleId = Shader.PropertyToID("_StepScale");
    private static readonly int MaxStepsId = Shader.PropertyToID("_MaxSteps");
    private static readonly int SurfaceColorId = Shader.PropertyToID("_SurfaceColor");
    private static readonly int RimColorId = Shader.PropertyToID("_RimColor");
    private static readonly int LightDirectionId = Shader.PropertyToID("_LightDirection");

    [SerializeField] private Shader effectShader;
    [SerializeField] private Color surfaceColor = new(0.35f, 0.85f, 1f, 0.92f);
    [SerializeField] private Color rimColor = new(0.85f, 0.95f, 1f, 1f);
    [SerializeField, Min(0.01f)] private float smoothness = 1.1f;
    [SerializeField, Min(0.0001f)] private float hitThreshold = 0.002f;
    [SerializeField, Range(0.2f, 1f)] private float stepScale = 0.9f;
    [SerializeField, Range(8, 256)] private int maxSteps = 96;
    [SerializeField, Min(0.5f)] private float maxDistance = 100f;
    [SerializeField] private Vector3 lightDirection = new(-0.4f, 0.8f, 0.3f);

    private readonly Vector4[] metaballBuffer = new Vector4[MaxMetaballs];
    private Material effectMaterial;
    private Camera cachedCamera;

    public static void Register(PostProcessMetaballSource source)
    {
        if (source == null || Sources.Contains(source))
        {
            return;
        }

        Sources.Add(source);
    }

    public static void Unregister(PostProcessMetaballSource source)
    {
        Sources.Remove(source);
    }

    private void OnEnable()
    {
        cachedCamera = GetComponent<Camera>();
        cachedCamera.depthTextureMode |= DepthTextureMode.Depth;

        if (effectShader == null)
        {
            effectShader = Shader.Find("Hidden/Custom/PostProcessMetaballs");
        }

        EnsureMaterial();
    }

    private void OnDisable()
    {
        if (effectMaterial != null)
        {
            if (Application.isPlaying)
            {
                Destroy(effectMaterial);
            }
            else
            {
                DestroyImmediate(effectMaterial);
            }
        }
    }

    private void OnValidate()
    {
        smoothness = Mathf.Max(0.01f, smoothness);
        hitThreshold = Mathf.Max(0.0001f, hitThreshold);
        maxDistance = Mathf.Max(0.5f, maxDistance);
        lightDirection = lightDirection.sqrMagnitude > 0.0001f ? lightDirection.normalized : Vector3.up;

        if (cachedCamera == null)
        {
            cachedCamera = GetComponent<Camera>();
        }

        if (cachedCamera != null)
        {
            cachedCamera.depthTextureMode |= DepthTextureMode.Depth;
        }
    }

    private void EnsureMaterial()
    {
        if (effectMaterial == null && effectShader != null)
        {
            effectMaterial = new Material(effectShader)
            {
                hideFlags = HideFlags.HideAndDontSave
            };
        }
    }

    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        EnsureMaterial();
        if (effectMaterial == null)
        {
            Graphics.Blit(source, destination);
            return;
        }

        cachedCamera.depthTextureMode |= DepthTextureMode.Depth;

        int count = FillMetaballBuffer();
        effectMaterial.SetInt(MetaballCountId, count);
        effectMaterial.SetVectorArray(MetaballsId, metaballBuffer);
        effectMaterial.SetFloat(SmoothnessId, smoothness);
        effectMaterial.SetFloat(MaxDistanceId, maxDistance);
        effectMaterial.SetFloat(HitThresholdId, hitThreshold);
        effectMaterial.SetFloat(StepScaleId, stepScale);
        effectMaterial.SetInt(MaxStepsId, maxSteps);
        effectMaterial.SetColor(SurfaceColorId, surfaceColor);
        effectMaterial.SetColor(RimColorId, rimColor);
        effectMaterial.SetVector(LightDirectionId, lightDirection.normalized);
        Graphics.Blit(source, destination, effectMaterial, 0);
    }

    private int FillMetaballBuffer()
    {
        CleanupSources();

        int count = 0;
        for (int i = 0; i < Sources.Count && count < MaxMetaballs; i++)
        {
            PostProcessMetaballSource source = Sources[i];
            if (source == null || !source.isActiveAndEnabled)
            {
                continue;
            }

            metaballBuffer[count] = source.ToShaderData();
            count++;
        }

        for (int i = count; i < MaxMetaballs; i++)
        {
            metaballBuffer[i] = Vector4.zero;
        }

        return count;
    }

    private static void CleanupSources()
    {
        for (int i = Sources.Count - 1; i >= 0; i--)
        {
            if (Sources[i] == null)
            {
                Sources.RemoveAt(i);
            }
        }
    }
}
