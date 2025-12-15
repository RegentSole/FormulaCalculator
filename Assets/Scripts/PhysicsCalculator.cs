using UnityEngine;

public static class PhysicsCalculator
{
    private static PhysicsConstants constants;

    static PhysicsCalculator()
    {
        constants = Resources.Load<PhysicsConstants>("PhysicsConstants");
        if (constants == null)
        {
            Debug.LogError("PhysicsConstants not found in Resources!");
        }
    }

    // 1. Law of Universal Gravitation: F = G * (m1 * m2) / r^2
    public static float CalculateGravitationalForce(float mass1, float mass2, float distance)
    {
        return constants.gravitationalConstant * (mass1 * mass2) / (distance * distance);
    }

    // 2. Potential Energy: Ep = m * g * h
    public static float CalculatePotentialEnergy(float mass, float height)
    {
        return mass * constants.accelerationDueToGravity * height;
    }

    // 3. Momentum: p = m * v
    public static float CalculateMomentum(float mass, float velocity)
    {
        return mass * velocity;
    }

    // 4. Work: A = F * s * cos(alpha)
    public static float CalculateWork(float force, float distance, float angleDegrees)
    {
        float angleRadians = angleDegrees * Mathf.Deg2Rad;
        return force * distance * Mathf.Cos(angleRadians);
    }

    // 5. Archimedes Force: F = ρ * g * V
    public static float CalculateArchimedesForce(float density, float volume)
    {
        return density * constants.accelerationDueToGravity * volume;
    }
}