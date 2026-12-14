using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
 //General Variables
    [SerializeField] private float _walkSpeed = 2.5f;
    [SerializeField] private float _runSpeed = 5.5f;

   
    //Specific Variables
    private float _turnSmoothVelocity = 10;
    [SerializeField] private float _smoothTime = 1; //Valor entre 0 (rota instantaneo ) y 1 (rota muy lento)

    //Components
    private CharacterController _characterController;
    private Animator _animator;


    //Inputs
    private InputAction _moveAction;
    private InputAction _sprintAction;
    private Vector2 _moveInput;


    //Camera
    private Transform _cameraTransform;


    void Awake()
    {
        _characterController = GetComponent <CharacterController>();
        _animator = GetComponentInChildren <Animator>();


        _moveAction = InputSystem.actions["Move"];
        _sprintAction = InputSystem.actions["Sprint"];


        _cameraTransform = Camera.main.transform;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {


        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        _moveInput = _moveAction.ReadValue<Vector2>();  

        TopDownMovement();

    }

    void TopDownMovement()
    {
        Vector2 clampedInput = Vector2.ClampMagnitude(_moveInput, 1f);
        float inputMagnitude = clampedInput.magnitude;

        // 1. SI MOVEMOS EL JOYSTICK (más allá de la zona muerta de 0.05)
        if (inputMagnitude > 0.05f)
        {
            Vector3 moveDirection = new Vector3(clampedInput.x, 0, clampedInput.y);

            // Rotación suave hacia donde apunta el stick
            float targetAngle = Mathf.Atan2(moveDirection.x, moveDirection.z) * Mathf.Rad2Deg + _cameraTransform.eulerAngles.y;
            float smoothAngle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref _turnSmoothVelocity, _smoothTime);
            transform.rotation = Quaternion.Euler(0, smoothAngle, 0);

            // Decidimos si ANDA o CORRE según cuánto inclines el stick
            if (inputMagnitude > 0.6f)
            {
                // Joystick a tope -> CORRE
                _characterController.Move(moveDirection.normalized * _runSpeed * Time.deltaTime);
                _animator.SetFloat("Vertical", 1f, 0.1f, Time.deltaTime);
            }
            else
            {
                // Joystick suave (entre 0.05 y 0.6) -> ANDA
                _characterController.Move(moveDirection.normalized * _walkSpeed * Time.deltaTime);
                _animator.SetFloat("Vertical", 0.5f, 0.1f, Time.deltaTime);
            }
        }
        // 2. SI SOLTAMOS EL JOYSTICK (no hay movimiento)
        else
        {
            // Volvemos a 0 para que el Blend Tree active la animación Idle
            _animator.SetFloat("Vertical", 0f, 0.1f, Time.deltaTime);
        }
    }



}

