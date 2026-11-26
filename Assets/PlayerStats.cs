
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Forest Adventure/Player Stats")]
public class PlayerStats : ScriptableObject
{
    
    public float speed = 7f;
    public float jumpForce = 12f;
    public int maxHP = 3;
}
