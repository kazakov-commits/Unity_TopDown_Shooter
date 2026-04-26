using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Настройки спавна")]
    // Сюда мы положим наш шаблон врага из папки Prefabs
    [SerializeField] private GameObject enemyPrefab;

    // Как часто появляются враги (в секундах)
    [SerializeField] private float spawnInterval = 2f;

    // На каком расстоянии от спавнера они будут появляться
    [SerializeField] private float spawnRadius = 8f;

    private float _timer; // Таймер для отсчета времени

    private void Update()
    {
        // Time.deltaTime — это время, прошедшее с предыдущего кадра.
        // Прибавляя его, мы получаем реальное время в секундах.
        _timer += Time.deltaTime;

        // Если таймер превысил интервал — пора спавнить!
        if (_timer >= spawnInterval)
        {
            SpawnEnemy();
            _timer = 0f; // Сбрасываем таймер
        }
    }

    private void SpawnEnemy()
    {
        // 1. Выбираем случайную точку в круге (в 2D плоскости X, Y)
        Vector2 randomPoint = Random.insideUnitCircle * spawnRadius;

        // 2. Переводим её в 3D плоскость земли (X, Z). Y оставляем 0, чтобы враги не висели в воздухе.
        Vector3 spawnPosition = new Vector3(
            transform.position.x + randomPoint.x,
            0f,
            transform.position.z + randomPoint.y
        ); 

        // 3. Главная команда Unity: Создать (Что?, Где?, С каким поворотом?)
        // Quaternion.identity означает "без поворота" (по умолчанию).
        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);

        Debug.Log($"[Spawner] Враг появился на координатах: {spawnPosition}");
    }

    // Этот метод рисует красный круг в редакторе Unity, чтобы мы видели зону спавна
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        // Рисуем кольцо вокруг объекта
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}
