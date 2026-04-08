using UnityEngine;

public class CubeArrowMover : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private void Update()
    {
        var horizontal = Input.GetAxisRaw("Horizontal");
        var vertical = Input.GetAxisRaw("Vertical");
        var movement = new Vector3(horizontal, 0f, vertical).normalized;

        if (movement.sqrMagnitude > 0f)
        {
            transform.Translate(movement * moveSpeed * Time.deltaTime, Space.World);
        }
    }
}
