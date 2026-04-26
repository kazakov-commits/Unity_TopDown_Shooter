using UnityEngine;
using UnityEngine.AI;
using System.Collections; // Обязательно для Корутин (таймеров)

[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : Character
{
    [Header("Настройки атаки")]
    [SerializeField] private int scoreValue = 10;
    [SerializeField] private float attackDamage = 15f; // Урон от укуса
    [SerializeField] private float attackRange = 1.5f; // Дальность укуса
    [SerializeField] private float attackCooldown = 1f; // Раз в сколько секунд кусает

    private NavMeshAgent _agent;
    private Transform _playerTransform;
    private IDamageable _playerDamageable; // Ссылка на здоровье Игрока
    private bool _isAttacking = false;

    protected override void Awake()
    {
        base.Awake();
        _agent = GetComponent<NavMeshAgent>();
        _agent.speed = moveSpeed;
        _agent.stoppingDistance = attackRange; // Враг будет останавливаться перед игроком, а не толкать его
    }

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            _playerTransform = player.transform;
            _playerDamageable = player.GetComponent<IDamageable>();
        }
    }

    private void Update()
    {
        if (!IsAlive || _playerTransform == null) return;

        // Измеряем дистанцию до игрока
        float distanceToPlayer = Vector3.Distance(transform.position, _playerTransform.position);

        if (distanceToPlayer <= attackRange)
        {
            // Мы подошли вплотную - атакуем!
            if (!_isAttacking)
            {
                StartCoroutine(AttackRoutine());
            }
        }
        else
        {
            // Игрок далеко - бежим за ним
            _agent.SetDestination(_playerTransform.position);
        }
    }

    // Корутина (таймер) для периодических атак
    private IEnumerator AttackRoutine()
    {
        _isAttacking = true;

        if (_playerDamageable != null)
        {
            Debug.Log("[Enemy] Враг кусает Игрока!");
            _playerDamageable.TakeDamage(attackDamage);
        }

        // Ждем 'attackCooldown' секунд перед следующим укусом
        yield return new WaitForSeconds(attackCooldown);

        _isAttacking = false;
    }

    protected override void Die()
    {
        Debug.Log($"[Enemy] Враг умер! +{scoreValue} очков.");
        Destroy(gameObject);
    }
}
