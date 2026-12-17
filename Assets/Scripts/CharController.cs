using UnityEngine;

public class CharController : MonoBehaviour
{
    
    private CharacterMovement _movement;
    private WeaponAttack _weaponAttack;
    private Camera _mainCamera;
    private bool _moveUp, _moveRight, _moveLeft, _moveDown;

    void Awake()
    {
        _movement = GetComponent<CharacterMovement>();
        _mainCamera = FindAnyObjectByType<Camera>();
        _weaponAttack = GetComponent<WeaponAttack>();
    }

    void Update()
    {
        _moveUp = Input.GetKey(KeyCode.W);
        _moveRight = Input.GetKey(KeyCode.D);
        _moveLeft = Input.GetKey(KeyCode.A);
        _moveDown = Input.GetKey(KeyCode.S);

         if (Input.GetMouseButtonDown(0))
        {
            _weaponAttack.Attack();
        }

    }

    void FixedUpdate()
    {
        _movement.Move(DirectionInput());

        Vector3? mouseWorldPoint = GetMouseWorldPoint();
        if (mouseWorldPoint.HasValue)
        {
            _movement.RotateTowardsPoint(mouseWorldPoint.Value);
        }
    }

      private Vector3 DirectionInput()
    {
        float x = 0f;
        float z = 0f;

        if (_moveRight) x = 1f;
        if (_moveLeft) x = -1f;
        if (_moveUp) z = 1f;
        if (_moveDown) z = -1f;

        return new Vector3(x, 0f, z);
    }

    private Vector3? GetMouseWorldPoint()
    {
        Ray cameraRay = _mainCamera.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new Plane(Vector3.up, transform.position);

        if (groundPlane.Raycast(cameraRay, out float rayLength))
            return cameraRay.GetPoint(rayLength);

        return null;
    }
}