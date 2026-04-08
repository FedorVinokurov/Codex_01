using UnityEngine;

[ExecuteAlways]
public sealed class PostProcessMetaballSource : MonoBehaviour
{
    [Min(0.01f)]
    public float radius = 0.5f;

    private void OnEnable()
    {
        PostProcessMetaballsEffect.Register(this);
    }

    private void OnDisable()
    {
        PostProcessMetaballsEffect.Unregister(this);
    }

    private void OnValidate()
    {
        radius = Mathf.Max(0.01f, radius);
    }

    public Vector4 ToShaderData()
    {
        Vector3 position = transform.position;
        return new Vector4(position.x, position.y, position.z, radius);
    }
}
