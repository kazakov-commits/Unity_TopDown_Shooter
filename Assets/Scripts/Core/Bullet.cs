using UnityEngine;

// Требуем Rigidbody, чтобы скрипт точно знал, что он есть на пуле
[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    private float _speed;
    private float _damage;
    private float _lifeTimer;
    private Rigidbody _rb;

    private void Awake()
    {
        // Получаем ссылку на физическое тело пули один раз при рождении
        _rb = GetComponent<Rigidbody>();
    }

    // Игрок вызывает этот метод в момент выстрела
    public void Initialize(float speed, float damage)
    {
        _speed = speed;
        _damage = damage;
        _lifeTimer = 2f; // Время жизни пули - 2 секунды

        Debug.Log($"[Bullet] Выстрел! Скорость: {_speed}, Урон: {_damage}");
    }

    // Вся физика (включая движение) должна работать в FixedUpdate
    private void FixedUpdate()
    {
        // Двигаем пулю вперед с помощью физического движка (чтобы работали столкновения)
        Vector3 moveAmount = transform.forward * _speed * Time.fixedDeltaTime;
        _rb.MovePosition(_rb.position + moveAmount);

        // Таймер жизни пули
        _lifeTimer -= Time.fixedDeltaTime;
        if (_lifeTimer <= 0f)
        {
            gameObject.SetActive(false); // Прячем пулю обратно в пул
        }
    }

    // Вызывается, когда пуля (IsTrigger = true) касается другого коллайдера
    private void OnTriggerEnter(Collider other)
    {
        // 1. Игнорируем попадание в Игрока
        if (other.CompareTag("Player")) return;

        // 2. Ищем скрипт урона у того, в кого попали
        IDamageable target = other.GetComponent<IDamageable>();

        // Если не нашли на самом объекте, ищем на его Родителе (вдруг попали в капсулу)
        if (target == null)
        {
            target = other.GetComponentInParent<IDamageable>();
        }

        // 3. Если враг найден — бьем его!
        if (target != null)
        {
            Debug.Log($"[Bullet] Наношу урон врагу!");
            target.TakeDamage(_damage);
            gameObject.SetActive(false); // Прячем пулю
        }
        else
        {
            // Попали в стену или пол
            gameObject.SetActive(false);
        }
    }


}
