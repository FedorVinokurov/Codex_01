using UnityEngine;

[ExecuteAlways]
public sealed class MetaballOrbiter : MonoBehaviour
{
    public Vector3 center = Vector3.zero;
    public Vector3 axis = Vector3.up;
    [Min(0f)] public float orbitRadius = 2f;
    public float angularSpeed = 30f;
    public float heightAmplitude = 0.35f;
    public float heightFrequency = 1.5f;
    public float phaseOffset;

    private void Update()
    {
        float time = GetTime();
        Vector3 normalizedAxis = axis.sqrMagnitude > 0.0001f ? axis.normalized : Vector3.up;
        Quaternion rotation = Quaternion.AngleAxis(time * angularSpeed + phaseOffset, normalizedAxis);
        Vector3 tangent = Vector3.Cross(normalizedAxis, Vector3.right);
        if (tangent.sqrMagnitude < 0.0001f)
        {
            tangent = Vector3.Cross(normalizedAxis, Vector3.forward);
        }

        tangent.Normalize();
        Vector3 orbitOffset = rotation * tangent * orbitRadius;
        float height = Mathf.Sin((time * heightFrequency) + phaseOffset * Mathf.Deg2Rad) * heightAmplitude;
        transform.position = center + orbitOffset + normalizedAxis * height;
    }

    private static float GetTime()
    {
        if (Application.isPlaying)
        {
            return Time.time;
        }

#if UNITY_EDITOR
        return (float)UnityEditor.EditorApplication.timeSinceStartup;
#else
        return Time.realtimeSinceStartup;
#endif
    }
}
