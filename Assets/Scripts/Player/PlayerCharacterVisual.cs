
using UnityEngine;

public class PlayerCharacterVisual : MonoBehaviour
{
    [Header("Animator")]
    [SerializeField] private Animator animator;

    [Header("Character Animation")]
    [SerializeField] private AnimatorOverrideController honorStudentOverride;
    [SerializeField] private AnimatorOverrideController athleteOverride;
    [SerializeField] private AnimatorOverrideController perfectStudentOverride;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    private void Start()
    {
        ApplyCharacterVisual();
    }

    private void ApplyCharacterVisual()
    {
        if (animator == null)
        {
            Debug.LogError("[PlayerVisual] Animator를 찾을 수 없습니다.");
            return;
        }

        GameManager gm = GameManager.Instance;

        if (gm == null)
        {
            Debug.LogError("[PlayerVisual] GameManager가 없습니다.");
            return;
        }

        if (gm.CurrentPlayer == null)
        {
            Debug.LogError("[PlayerVisual] CurrentPlayer가 없습니다.");
            return;
        }

        string characterId = gm.CurrentPlayer.activeCharacterId;

        Debug.Log($"[PlayerVisual] 적용할 캐릭터 ID: {characterId}");

        AnimatorOverrideController selectedOverride = null;

        switch (characterId)
        {
            case "우등생":
                selectedOverride = honorStudentOverride;
                break;

            case "운동부":
                selectedOverride = athleteOverride;
                break;

            case "엄친아":
                selectedOverride = perfectStudentOverride;
                break;

            case "DEFAULT":
            case null:
            case "":
                break;

            default:
                Debug.LogWarning(
                    $"[PlayerVisual] 등록되지 않은 캐릭터 ID: {characterId}"
                );
                break;
        }

        if (selectedOverride != null)
        {
            animator.runtimeAnimatorController = selectedOverride;

            Debug.Log("[PlayerVisual] 캐릭터 애니메이션 적용 완료");
        }
        else if (characterId != "DEFAULT" &&
                 !string.IsNullOrEmpty(characterId))
        {
            Debug.LogError(
                "[PlayerVisual] 해당 캐릭터의 Override Controller가 연결되지 않았습니다."
            );
        }
    }
}
