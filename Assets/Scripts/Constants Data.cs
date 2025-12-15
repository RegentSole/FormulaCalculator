using UnityEngine;

[CreateAssetMenu(fileName = "PhysicsConstants", menuName = "Physics/Constants")]
public class PhysicsConstants : ScriptableObject
{
    [Header("Fundamental Constants")]
    public float gravitationalConstant = 6.67430e-11f;    // G
    public float accelerationDueToGravity = 9.81f;        // g
    public float speedOfLight = 299792458f;               // c
    public float boltzmannConstant = 1.380649e-23f;       // k
    public float elementaryCharge = 1.602176634e-19f;     // e
}