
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
            return;

        string characterId = "DEFAULT";

        GameManager gm = GameManager.Instance;

        if (gm != null && gm.CurrentPlayer != null)
        {
            characterId = gm.CurrentPlayer.activeCharacterId;
        }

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
            default:
                // 기본 캐릭터는 기존 Animator 그대로 사용
                break;
        }

        if (selectedOverride != null)
        {
            animator.runtimeAnimatorController = selectedOverride;
        }

        Debug.Log(
            $"[PlayerVisual] Character ID: {characterId}"
        );
    }
}
