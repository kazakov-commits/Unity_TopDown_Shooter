using UnityEngine;
using UnityEngine.UI; // Обязательно для работы с UI (Slider)
using UnityEngine.SceneManagement;

public class Player : Character
{
    [Header("Стрельба (только для игрока)")]
    [SerializeField][Min(0f)] private float damage = 25f;
    [SerializeField][Min(0.05f)] private float fireRate = 0.3f;

    [Header("Интерфейс (UI)")]
    [SerializeField] private Slider healthBarSlider; // Ссылка на нашу полоску ХП

    public float Damage => damage;
    public float FireRate => fireRate;

    protected override void Awake()
    {
        base.Awake(); // Сначала устанавливаем максимальное ХП (из Character.cs)

        // Настраиваем слайдер
        if (healthBarSlider != null)
        {
            healthBarSlider.maxValue = maxHealth;
            healthBarSlider.value = CurrentHealth;
        }
    }

    public override void TakeDamage(float amount)
    {
        base.TakeDamage(amount); // Получаем урон

        // Обновляем полоску ХП после получения урона
        if (healthBarSlider != null)
        {
            healthBarSlider.value = CurrentHealth;
        }
    }

    protected override void Die()
    {
        Debug.Log("[Player] ИГРОК ПОГИБ! ПЕРЕЗАПУСК УРОВНЯ...");

        // Получаем ИМЯ текущей сцены
        string sceneName = SceneManager.GetActiveScene().name;

        // Загружаем её по имени
        SceneManager.LoadScene(sceneName);
    }

}
