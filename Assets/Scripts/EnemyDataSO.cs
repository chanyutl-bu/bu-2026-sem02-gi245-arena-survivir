using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "Enemies/Enemy Data")]
public class EnemyDataSO : ScriptableObject
{
    [Header("Movement & Health")]
    [SerializeField] private float moveSpeed = 3.2f;
    [SerializeField] private int maxHp = 30;

    [Header("Combat & Reward")]
    [SerializeField] private int damage = 10;
    [SerializeField] private int scoreReward = 10;
    [SerializeField] private float attackRange = 1.6f;
    [SerializeField] private float attackWindup = 0.4f;

    public float MoveSpeed => moveSpeed;
    public int MaxHp => maxHp;
    public int Damage => damage;
    public int ScoreReward => scoreReward;
    public float AttackRange => attackRange;
    public float AttackWindup => attackWindup;
}
