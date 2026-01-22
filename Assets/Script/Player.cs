/*
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private GameInput gameInput;

    private Rigidbody rb;
    private bool isWalking;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        Vector2 inputVector = gameInput.GetMovementVectorNormalized();
        Vector3 moveDir = new Vector3(inputVector.x, 0f, inputVector.y);

        rb.MovePosition(
            rb.position + moveDir * moveSpeed * Time.fixedDeltaTime
        );

        isWalking = moveDir != Vector3.zero;

        if (moveDir != Vector3.zero)
        {
            rb.rotation = Quaternion.Slerp(
                rb.rotation,
                Quaternion.LookRotation(moveDir),
                Time.fixedDeltaTime * 10f
            );
        }
    }

    public bool IsWalking()
    {
        return isWalking;
    }
}

/*
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private GameInput gameInput;
    [SerializeField] private LayerMask collisionLayerMask;

    private bool isWalking;

    private void Update()
    {
        Vector2 inputVector = gameInput.GetMovementVectorNormalized();
        Vector3 moveDir = new Vector3(inputVector.x, 0f, inputVector.y);
        float moveDistance = moveSpeed * Time.deltaTime;

        float playerRadius = 0.5f;
        float playerHeight = 2f;

        Vector3 pontoBaixo = transform.position + Vector3.up * playerRadius;
        Vector3 pontoAlto = pontoBaixo + Vector3.up * (playerHeight - playerRadius * 2f);

        if (moveDir != Vector3.zero)
        {
            bool podeMover = !Physics.CapsuleCast(
                pontoBaixo,
                pontoAlto,
                playerRadius,
                moveDir,
                moveDistance,
                collisionLayerMask
            );

            if (podeMover)
            {
                transform.position += moveDir * moveDistance;
            }

            float rotateSpeed = 10f;
            transform.forward = Vector3.Slerp(
                transform.forward,
                moveDir,
                Time.deltaTime * rotateSpeed
            );
        }

        isWalking = moveDir != Vector3.zero;
    }

    public bool IsWalking()
    {
        return isWalking;
    }
}
*/
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float velocidade = 5f;
    [SerializeField] private GameInput gameInput;
    [SerializeField] private float distanciaInteracao = 2f;
    private Vector3 ultimaDirecaoMovimento;

    private Rigidbody rb;
    private ClearCounter clearCounterSelecionado;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        gameInput.OnInteractAction += GameInput_OnInteractAction;
    }
    private void GameInput_OnInteractAction()
    {
        if (clearCounterSelecionado != null)
        {
            Debug.Log("APERTEI E COM BALCÃO SELECIONADO");
            clearCounterSelecionado.Interagir();
        }
        else
        {
            Debug.Log("APERTEI E SEM BALCÃO");
        }
    }


    private void Update()
    {
        HandleInteracao();
    }

    private void FixedUpdate()
    {
        Vector2 input = gameInput.GetMovementVectorNormalized();
        Vector3 direcao = new Vector3(input.x, 0f, input.y);

        if (direcao != Vector3.zero)
        {
            ultimaDirecaoMovimento = direcao;

            rb.MoveRotation(
                Quaternion.Slerp(
                    rb.rotation,
                    Quaternion.LookRotation(direcao),
                    Time.fixedDeltaTime * 10f
                )
            );
        }

        rb.MovePosition(
            rb.position + direcao * velocidade * Time.fixedDeltaTime
        );

    }
    /*
    private void HandleInteracao()
    {
        Vector3 origem = transform.position + Vector3.up * 1f;
        Vector3 direcao = transform.forward;

        Debug.DrawRay(origem, direcao * distanciaInteracao, Color.red);

        if (Physics.Raycast(origem, direcao, out RaycastHit hit, distanciaInteracao))
        {
            Debug.Log("Raycast bateu em: " + hit.transform.name);

            if (hit.transform.TryGetComponent(out ClearCounter clearCounter))
            {
                Debug.Log("Cheguei perto do BALCÃO");
                clearCounterSelecionado = clearCounter;
                return;
            }
        }

        clearCounterSelecionado = null;
    }*/
    
        private void HandleInteracao()
    {
        if (ultimaDirecaoMovimento == Vector3.zero)
        {
            clearCounterSelecionado = null;
            return;
        }

        Vector3 origem = transform.position + Vector3.up * 0.5f;
        Vector3 direcao = ultimaDirecaoMovimento;

        Debug.DrawRay(origem, direcao * distanciaInteracao, Color.red, 0.1f);

        if (Physics.Raycast(origem, direcao, out RaycastHit hit, distanciaInteracao))
        {
            Debug.Log("Raycast bateu em: " + hit.transform.name);

            if (hit.transform.TryGetComponent(out ClearCounter clearCounter))
            {
                Debug.Log("BALCÃO SELECIONADO");
                clearCounterSelecionado = clearCounter;
                return;
            }
        }

        clearCounterSelecionado = null;
    }


}




