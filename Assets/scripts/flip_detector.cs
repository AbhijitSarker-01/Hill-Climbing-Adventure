using UnityEngine;

public class FlipDetector : MonoBehaviour
{
    public Player_controller player;
    private float rotationSum = 0f;
    private float lastRotation = 0f;

    void Start()
    {
        if (player == null) player = GetComponent<Player_controller>();
        lastRotation = transform.eulerAngles.z;
    }

    void FixedUpdate()
    {
        if (player == null || !player.cancontrolplayer) return;

        if (!GetGroundedStatus())
        {
            float deltaRotation = transform.eulerAngles.z - lastRotation;

            if (deltaRotation > 180) deltaRotation -= 360;
            else if (deltaRotation < -180) deltaRotation += 360;

            rotationSum += deltaRotation;

            if (rotationSum >= 360f)
            {
                ScoreManager.instance.AddPoints(10);
                rotationSum -= 360f;
                Debug.Log("Back Flip!");
            }
            else if (rotationSum <= -360f)
            {
                ScoreManager.instance.AddPoints(5);
                rotationSum += 360f;
                Debug.Log("Front Flip!");
            }
        }
        else
        {
            rotationSum = 0f;
        }

        lastRotation = transform.eulerAngles.z;
    }

    bool GetGroundedStatus()
    {
        return Physics2D.OverlapCircle(player.backWheel.connectedBody.position, player.groundCheckRadius, player.groundLayer) ||
               Physics2D.OverlapCircle(player.frontWheel.connectedBody.position, player.groundCheckRadius, player.groundLayer);
    }
}