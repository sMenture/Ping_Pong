using UnityEngine;

public static class Thrower
{
    public static Vector3 CalculateVelocityByHeight(Vector3 start, Vector3 end, float height)
    {
        float timeToRise = CalculateTimeByHeight(height);
        float timeToFall = CalculateTimeByHeight(height + (start - end).y);

        Vector3 horizontalVelocity = end - start;
        horizontalVelocity.y = 0;
        horizontalVelocity /= (timeToRise + timeToFall);

        Vector3 verticalVelocity = -Gravity() * timeToRise;

        return horizontalVelocity + verticalVelocity;
    }

    private static float CalculateTimeByHeight(float height)
    {
        var g = Mathf.Abs(Gravity().y);

        return Mathf.Sqrt(height * 2 / g);
    }

    private static Vector3 Gravity()
    {
        return Physics.gravity;
    }
}
