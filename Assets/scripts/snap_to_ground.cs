using UnityEngine;

[ExecuteAlways]
public class SnapToGround : MonoBehaviour
{
    public LayerMask groundLayer;
    public float yOffset = 1f; 
    public bool updatePosition = true;

    void Update()
    {
        if (updatePosition && !Application.isPlaying)
        {
            Vector2 rayStartPos = new Vector2(transform.position.x, transform.position.y + 20f);
            RaycastHit2D hit = Physics2D.Raycast(rayStartPos, Vector2.down, 100f, groundLayer);

            if (hit.collider != null)
            {
                transform.position = new Vector3(transform.position.x, hit.point.y + yOffset, transform.position.z);
            }
        }
    }
}