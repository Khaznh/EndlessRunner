using UnityEngine;

[CreateAssetMenu(fileName = "PowerUpStats", menuName = "ScriptableObjects/PowerUpStats")]
public class PowerUpStats : ScriptableObject
{
    public float duration;
    public GameObject powerUpPrefaps;
}
