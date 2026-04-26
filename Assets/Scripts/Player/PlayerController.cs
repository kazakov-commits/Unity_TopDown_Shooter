using UnityEngine;

// RequireComponent гарантирует, что если мы повесим этот скрипт,
// Unity автоматически добавит Rigidbody и Player, если их нет.
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Player))]
public class PlayerController : MonoBehaviour
{
    private Rigidbody _rb;
    private Player _playerStats; // Ссылка на характеристики игрока (скорость)
    private Camera _mainCamera;

    private Vector3 _movementInput;

    private void Awake()
    {
        // Получаем ссылки на компоненты, висящие на ЭТОМ ЖЕ объекте
        _rb = GetComponent<Rigidbody>();
        _playerStats = GetComponent<Player>();
        _mainCamera = Camera.main; // Ищем главную камеру на сцене
    }

    private void Update()
    {
        // 1. Читаем ввод с клавиатуры (WASD или Стрелочки)
        float moveX = Input.GetAxisRaw("Horizontal"); // A/D = -1/1
        float moveZ = Input.GetAxisRaw("Vertical");   // W/S = 1/-1

        // Сохраняем направление (Y = 0, так как мы не летаем)
        // .normalized гарантирует, что движение по диагонали (W+A) не будет быстрее обычного
        _movementInput = new Vector3(moveX, 0f, moveZ).normalized;

        // 2. Поворот за мышкой
        AimAtMouse();
    }

    // Вся физика (перемещение) должна происходить СТРОГО в FixedUpdate
    private void FixedUpdate()
    {
        // MovePosition двигает Rigidbody с учетом столкновений (коллайдеров)
        Vector3 moveVelocity = _movementInput * _playerStats.MoveSpeed * Time.fixedDeltaTime;
        _rb.MovePosition(_rb.position + moveVelocity);
    }

    private void AimAtMouse()
    {
        // Пускаем невидимый луч от камеры в ту точку экрана, где находится курсор мыши
        Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);

        // Создаем невидимую математическую плоскость на уровне земли (Y = 0)
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);

        // Если луч пересек землю...
        if (groundPlane.Raycast(ray, out float rayDistance))
        {
            // Получаем точные 3D координаты точки, куда указывает мышка
            Vector3 point = ray.GetPoint(rayDistance);

            // Заставляем игрока смотреть на эту точку (оставляя его стоять ровно)
            Vector3 lookTarget = new Vector3(point.x, transform.position.y, point.z);
            transform.LookAt(lookTarget);
        }
    }
}
