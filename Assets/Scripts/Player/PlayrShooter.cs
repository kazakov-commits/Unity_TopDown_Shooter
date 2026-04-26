using UnityEngine;
using UnityEngine.Pool; // Подключаем библиотеку пулов от Unity

public class PlayerShooter : MonoBehaviour
{
    [Header("Настройки оружия")]
    [SerializeField] private GameObject bulletPrefab; // Сюда положим префаб пули
    [SerializeField] private Transform firePoint;     // Сюда положим точку дула
    [SerializeField] private float bulletSpeed = 20f; // Скорость полета пули

    private Player _playerStats;
    private float _fireTimer;

    // Тот самый Пул объектов (Object Pool)
    private ObjectPool<GameObject> _bulletPool;

    private void Awake()
    {
        _playerStats = GetComponent<Player>();

        // Настраиваем правила для пула пуль
        _bulletPool = new ObjectPool<GameObject>(
            createFunc: () => Instantiate(bulletPrefab),        // Как создать новую пулю, если не хватает
            actionOnGet: obj => obj.SetActive(true),            // Что делать при взятии из пула (включить)
            actionOnRelease: obj => obj.SetActive(false),       // Что делать при возврате (выключить)
            actionOnDestroy: obj => Destroy(obj),               // Что делать, если пул переполнен
            defaultCapacity: 20,                                // Заранее создаем 20 штук
            maxSize: 50                                         // Максимум храним 50 штук
        );
    }

    private void Update()
    {
        _fireTimer += Time.deltaTime;

        // Если нажата Левая Кнопка Мыши (0) И прошло время перезарядки (FireRate из Player.cs)
        if (Input.GetMouseButton(0) && _fireTimer >= _playerStats.FireRate)
        {
            Shoot();
            _fireTimer = 0f; // Сбрасываем таймер перезарядки
        }
    }

    private void Shoot()
    {
        // Берем выключенную пулю из пула (или создаем новую, если все 20 уже летят)
        GameObject bulletObj = _bulletPool.Get();

        // Ставим пулю ровно на точку FirePoint и поворачиваем туда, куда смотрит FirePoint
        bulletObj.transform.position = firePoint.position;
        bulletObj.transform.rotation = firePoint.rotation;

        // Достаем скрипт Bullet и передаем ему скорость и урон игрока
        Bullet bulletScript = bulletObj.GetComponent<Bullet>();
        bulletScript.Initialize(bulletSpeed, _playerStats.Damage);
    }
}
