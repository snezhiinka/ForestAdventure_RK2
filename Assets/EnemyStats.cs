
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStats", menuName = "Forest Adventure/Enemy Stats")]
public class EnemyStats : ScriptableObject
{
    public float speed;
    public float chaseSpeed;
    public float moveDistance;
    public float chaseDistance;

    public float visionRange;
    public float visionAngle;

    public int maxHP;
    public int damage;

    public float attackRange;
    public float windUp;
    public float cooldown;

    public float detectionRange = 4f;
    public float dashSpeed = 8f;
    public float dashDuration = 0.5f;
    public float recoveryTime = 1.5f;
}

