using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UIElements;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMove : MonoBehaviour
{
    [Tooltip("플레이어 이동 속도")]
    public float moveSpeed = 5f;

    [Tooltip("플레이어 회전 속도 (높을수록 빠름)")]
    public float rotationSpeed = 10f;

    private Rigidbody2D rb;
    private Vector2 movement;
    public GameObject explosionEffect;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsGameRunning)
        {
            movement = Vector2.zero;
            return;
        }

        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        HandleRotation();
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsGameRunning)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 target = movement.sqrMagnitude > 1f ? movement.normalized : movement;
        rb.MovePosition(rb.position + target * moveSpeed * Time.fixedDeltaTime);
    }

    
    private void HandleRotation()
    {
        // 1. 플레이어가 움직이는 방향(movement 벡터)이 있는지 확인합니다.
        // (0.01f보다 작으면 멈춘 것으로 간주)
        if (movement.magnitude > 0.01f)
        {
            // 2. 움직이는 방향(movement.y, movement.x)을 기반으로 각도를 계산합니다.
            // Atan2는 라디안 값을 반환하므로 Rad2Deg를 곱해 각도(degree)로 변환합니다.
            //
            // (중요!) 기본 스프라이트가 위(Up)를 바라보고 있으므로,
            // Atan2의 기본값(오른쪽이 0도)에서 90도를 빼서 보정합니다.
            float angle = Mathf.Atan2(movement.y, movement.x) * Mathf.Rad2Deg + 90f;

            // 3. 계산된 각도를 Quaternion(회전값)으로 변환합니다.
            Quaternion targetRotation = Quaternion.Euler(0, 0, angle);

            // 4. 현재 회전값에서 목표 회전값으로 부드럽게(Slerp) 회전시킵니다.
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }
}
