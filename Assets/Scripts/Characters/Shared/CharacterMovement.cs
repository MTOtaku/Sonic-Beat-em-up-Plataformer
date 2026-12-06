using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CharacterController))]
public class CharacterMovement : MonoBehaviour {
    
    [Header("Basic Settings")] //As configs em baixo devem ser publicas? e os valores são templates pra nao ter erro no codigo por hora
    [SerializeField] public float moveSpeed = 10.0f;
    [SerializeField] public float jumpHeight  = 1.0f;
    [SerializeField] public float gravity = 1.0f; // Talvez seja preciso? ou eu conecto com a do rigidbody ou quem sabe alterno para habilitar voo em alguns personagens?

    public bool IsGrounded { get; set; }
    
    private CharacterController controller;
    // As 2 seguintes linhas eu não sei se são necessarias mesmo
    private Vector3 moveDirection; // Posso usar o Vector3 Direto ou teria que pegar o Vector2 e converter pro 3?
    private float verticalVelocity;

    private void Awake(){
        GetComponent<CharacterController>();
    }
    
    
    public void Move(Vector3 direction){
        direction.y = 0f; // Pelo visto isso garante que não se mova no Y sem ser pulo
        moveDirection = direction;
    }

    public void Jump(){
        if (IsGrounded) {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity); // Provavelmente posso fazer de outra forma se for melhor, também mudar para double jump que com certeza terá
        }
    }

    public void Stop(){
        moveDirection = Vector3.zero;
    }
    
    void Update(){
        IsGrounded = controller.isGrounded;

        if (IsGrounded && verticalVelocity < 0f) { 
            verticalVelocity = -2f; // Não sei o porque disso, quero entender se pode remover ou tem que mudar isso
        }
        
        Vector3 horizontal = new Vector3(moveDirection.x, 0f, moveDirection.y);
        if (horizontal.sqrMagnitude > 1f){ // Preciso entender o que é este sqrMagnitude
            horizontal.Normalize();
        }
        
        verticalVelocity += gravity * Time.deltaTime; // Posso usar deltatime sem ferrar com a logica? isso não atrapalha baseado no framerate não?
        Vector3 finalMove = (horizontal * moveSpeed) + (Vector3.up * verticalVelocity);
        controller.Move(finalMove * Time.deltaTime);
    }
    
    
}
