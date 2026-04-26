using UnityEngine;

public abstract class Character : MonoBehaviour, IDamageable
{
    [Header("Áàçîâûå õàðàêòåðèñòèêè")]
    [SerializeField] protected float maxHealth = 100f;
    [SerializeField] protected float moveSpeed = 5f;

    public float CurrentHealth { get; protected set; }
    public bool IsAlive => CurrentHealth > 0f;

    // ÂÎÒ ÝÒÀ ÑÒÐÎ×ÊÀ ÈÑÏÐÀÂËßÅÒ ÒÂÎÞ ÎØÈÁÊÓ:
    public float MoveSpeed => moveSpeed;

    protected virtual void Awake()
    {
        CurrentHealth = maxHealth;
    }

    public virtual void TakeDamage(float amount)
    {
        if (!IsAlive) return;

        CurrentHealth -= amount;
        CurrentHealth = Mathf.Clamp(CurrentHealth, 0f, maxHealth);

        if (!IsAlive)
        {
            Die();
        }
    }

    protected abstract void Die();
}
