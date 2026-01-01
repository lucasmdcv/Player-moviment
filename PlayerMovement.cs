using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;

    public float speed = 12f;         // Velocidade de movimento
    public float gravity = -19.62f;   // Força da gravidade
    public float jumpHeight = 3f;     // Altura do pulo

    public Transform groundCheck;     // Um objeto vazio nos pés do jogador
    public float groundDistance = 0.4f; 
    public LayerMask groundMask;      // Filtro para saber o que é "chão"

    Vector3 velocity;
    bool isGrounded;

    void Update()
    {
        // Verifica se o jogador está tocando o chão
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // Mantém o jogador colado ao chão
        }

        // Pega os inputs do teclado (WASD / Setas)
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // Calcula a direção baseada na rotação do jogador
        Vector3 move = transform.right * x + transform.forward * z;

        // Move o personagem
        controller.Move(move * speed * Time.deltaTime);

        // Comando de Pulo
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            // Fórmula física para pulo: v = sqrt(h * -2 * g)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // Aplica a gravidade ao longo do tempo
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
