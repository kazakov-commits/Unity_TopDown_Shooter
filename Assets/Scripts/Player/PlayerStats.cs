// Scripts/Player/PlayerStats.cs
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Здоровье")]
    [SerializeField] private float _maxHealth = 100f;

    [Header("Движение")]
    [SerializeField][Range(1f, 15f)] private float _moveSpeed = 5f;

    [Header("Стрельба")]
    [SerializeField][Min(0f)] private float _damage = 25f;
    [SerializeField][Min(0.05f)] private float _fireRate = 0.3f;

    // Свойства — читать можно снаружи, менять только внутри класса
    public float CurrentHealth { get; private set; }
    public float MoveSpeed => _moveSpeed;
    public float Damage => _damage;
    public float FireRate => _fireRate;
    public bool IsAlive => CurrentHealth > 0f;

    private void Awake()
    {
        // Устанавливаем HP = максимальному при старте
        CurrentHealth = _maxHealth;
        Debug.Log($"[PlayerStats] Инициализация. HP: {CurrentHealth}");
    }

    /// <summary>
    /// Нанести урон игроку
    /// </summary>
    public void TakeDamage(float amount)
    {
        if (!IsAlive) return; // Если уже мёртв — игнорируем

        CurrentHealth -= amount;
        // Clamp — зажимаем значение между 0 и максимумом
        CurrentHealth = Mathf.Clamp(CurrentHealth, 0f, _maxHealth);

        Debug.Log($"[PlayerStats] Получен урон: {amount}. HP: {CurrentHealth}/{_maxHealth}");

        if (!IsAlive)
            Die();
    }

    /// <summary>
    /// Восстановить здоровье
    /// </summary>
    public void Heal(float amount)
    {
        if (!IsAlive) return;
        CurrentHealth = Mathf.Clamp(CurrentHealth + amount, 0f, _maxHealth);
        Debug.Log($"[PlayerStats] Лечение: +{amount}. HP: {CurrentHealth}/{_maxHealth}");
    }

    private void Die()
    {
        Debug.Log("[PlayerStats] Игрок погиб!");
        // Позже здесь будет: загрузка сцены Game Over, эффекты смерти
    }
}
