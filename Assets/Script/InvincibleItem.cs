using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))] // 충돌 감지를 위해 콜라이더 필요
public class InvincibleItem : MonoBehaviour
{
    [Tooltip("아이템이 자동으로 사라지는 시간")]
    public float lifetime = 10f;

    [Tooltip("아이템 습득 시 부여되는 무적 시간 (초)")]
    public float invincibleDuration = 3f;

    // 아이템이 플레이어와 부딪혔을 때 호출됩니다.
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 1. 충돌한 오브젝트가 'Player' 태그를 가지고 있는지 확인
        if (other.CompareTag("Player"))
        {
            // 2. GameManager에 무적 아이템을 획득했음을 알리고 무적 시간을 요청
            GameManager.Instance?.ActivateInvincibility(invincibleDuration);

            // 3. 아이템 자신은 플레이어가 습득했으므로 파괴
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // 일정 시간 후 아이템이 자동으로 사라지도록 설정
        Destroy(gameObject, lifetime);
    }

    // 시각적인 요소 (스프라이트)가 없으면 기본 스프라이트라도 할당 시도
    // 이 코드는 이전 HeartItem 오류와 유사하게, 스프라이트가 없을 때 보조적으로 사용
    private void EnsureVisual()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        }
        if (spriteRenderer.sprite == null)
        {
            // Unity 내장 UI 스프라이트를 불러오려 시도 (이전 오류의 원인)
            // 직접 스프라이트를 할당하는 것이 가장 좋습니다.
            spriteRenderer.sprite = Resources.GetBuiltinResource<Sprite>("UI/Skin/UISprite.psd");
            spriteRenderer.color = Color.yellow; // 기본으로 노란색으로 표시 (임시)
        }
    }

    private void Awake()
    {
        // EnsureVisual(); // 이 코드는 실제 스프라이트를 할당했다면 호출할 필요 없습니다.
        // Item 오브젝트 생성 시 SpriteRenderer에 직접 스프라이트를 할당해주세요.
        // 그리고 CircleCollider2D의 Is Trigger를 체크해주세요.
    }
}