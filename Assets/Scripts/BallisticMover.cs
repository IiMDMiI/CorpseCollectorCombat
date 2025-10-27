using UnityEngine;

public class BallisticCalculator
{
    public static Vector3 CalculateBallisticVelocity(Vector3 startPos, Vector3 endPos, float angle)
    {
        // Convert angle to radians
        float angleRad = angle * Mathf.Deg2Rad;

        // Calculate horizontal and vertical distances
        Vector3 horizontalVector = new Vector3(endPos.x - startPos.x, 0, endPos.z - startPos.z);
        float horizontalDistance = horizontalVector.magnitude;
        float verticalDistance = endPos.y - startPos.y;

        // Calculate initial velocity using ballistic trajectory formula
        float gravity = Physics.gravity.magnitude;

        // v = sqrt( (g * d^2) / (2 * cos^2(θ) * (d * tan(θ) - h)) )
        float cosAngle = Mathf.Cos(angleRad);
        float tanAngle = Mathf.Tan(angleRad);

        float numerator = gravity * horizontalDistance * horizontalDistance;
        float denominator = 2 * cosAngle * cosAngle * (horizontalDistance * tanAngle - verticalDistance);

        // Avoid division by zero and negative values
        if (denominator <= 0)
        {
            Debug.LogWarning("Invalid trajectory parameters. Adjust angle or target position.");
            // Fallback: use a reasonable default velocity
            return horizontalVector.normalized * 10f + Vector3.up * 5f;
        }

        float initialSpeed = Mathf.Sqrt(numerator / denominator);

        // Calculate velocity vector
        Vector3 direction = horizontalVector.normalized;
        Vector3 velocity = (direction * cosAngle + Vector3.up * Mathf.Sin(angleRad)) * initialSpeed;

        return velocity;
    }
}