using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StudyMemoryGameController : MonoBehaviour
{
    [Header("Board")]
    [SerializeField] private int gridSize = 10;
    [SerializeField] private float cellSize = 135f;
    [SerializeField] private Transform boardRoot;
    [SerializeField] private GridLayoutGroup gridLayoutGroup;
    [SerializeField] private StudyGridCell cellPrefab;

    [Header("Sprites")]
    [SerializeField] private Sprite baseTileSprite;
    [SerializeField] private Sprite playerSprite; // 출발지/플레이어 이미지 A
    [SerializeField] private Sprite goalSprite;   // 목표 이미지

    [Header("UI")]
   
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private CanvasGroup fadeOverlay;

    [Header("Timing")]
    [SerializeField] private float memorizeDuration = 2f;
    [SerializeField] private float resultDuration = 1f;
    [SerializeField] private float fadeDuration = 0.5f;

    [Header("Colors")]
    [SerializeField] private Color defaultTileColor = Color.white;
    [SerializeField] private Color pathColor = new Color32(0x4F, 0x8A, 0xFF, 0xFF);

    private StudyGridCell[,] cells;
    private List<Vector2Int> path = new List<Vector2Int>();

    private Vector2Int startPos;
    private Vector2Int goalPos;
    private Vector2Int currentPos;

    // 현재까지 정답으로 이동한 path 인덱스
    private int currentPathIndex = 0;

    private bool inputEnabled = false;
    private bool finished = false;


    private RectTransform canvasRect;
    private RectTransform boardRect;
    private Vector2 lastCanvasSize = Vector2.zero;
    private void Start()
    {
        startPos = new Vector2Int(0, 0);
        goalPos = new Vector2Int(gridSize - 1, gridSize - 1);

        BuildBoard();
        GenerateRandomPath();

        currentPos = startPos;
        currentPathIndex = 0;

        if (resultText != null)
            resultText.text = string.Empty;

        if (fadeOverlay != null)
            fadeOverlay.alpha = 0f;

        StartCoroutine(GameRoutine());
    }


    private void BuildBoard()
    {
        Canvas canvas = boardRoot.GetComponentInParent<Canvas>();

        if (canvas == null || gridLayoutGroup == null)
        {
            Debug.LogError("[Study] Canvas 또는 GridLayoutGroup이 없습니다.");
            return;
        }

        canvasRect = canvas.rootCanvas.GetComponent<RectTransform>();
        boardRect = boardRoot.GetComponent<RectTransform>();

        Canvas.ForceUpdateCanvases();

        // 처음 한 번 크기 계산
        ResizeBoard();

        cells = new StudyGridCell[gridSize, gridSize];

        // 기존 자식 제거
        for (int i = boardRoot.childCount - 1; i >= 0; i--)
        {
            Destroy(boardRoot.GetChild(i).gameObject);
        }

        // 10x10 타일 생성
        for (int y = gridSize - 1; y >= 0; y--)
        {
            for (int x = 0; x < gridSize; x++)
            {
                StudyGridCell cell =
                    Instantiate(cellPrefab, boardRoot);

                cell.Setup(
                    new Vector2Int(x, y),
                    baseTileSprite
                );

                cells[x, y] = cell;
            }
        }
    }


    private void LateUpdate()
    {
        if (canvasRect == null || boardRect == null)
            return;

        Vector2 currentSize = canvasRect.rect.size;

        // Canvas 크기가 바뀌었을 때만 다시 계산
        if (Vector2.Distance(currentSize, lastCanvasSize) > 0.5f)
        {
            ResizeBoard();
        }
    }

    private void ResizeBoard()
    {
        if (canvasRect == null ||
            boardRect == null ||
            gridLayoutGroup == null)
            return;

        Vector2 canvasSize = canvasRect.rect.size;

        // 좌우 여백
        float availableWidth = canvasSize.x - 80f;

        // 상하 UI 영역 확보
        float availableHeight = canvasSize.y - 220f;

        // 가용 영역에 맞는 타일 크기 계산
        float actualCellSize = Mathf.Max(
            1f,
            Mathf.Floor(
                Mathf.Min(availableWidth, availableHeight) / gridSize
            )
        );

        float boardSize = actualCellSize * gridSize;

        // 보드 크기 변경
        boardRect.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            boardSize
        );

        boardRect.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Vertical,
            boardSize
        );

        // Grid 크기 변경
        gridLayoutGroup.constraint =
            GridLayoutGroup.Constraint.FixedColumnCount;

        gridLayoutGroup.constraintCount = gridSize;

        gridLayoutGroup.cellSize =
            new Vector2(actualCellSize, actualCellSize);

        gridLayoutGroup.spacing = Vector2.zero;

        // UI 레이아웃 즉시 갱신
        LayoutRebuilder.ForceRebuildLayoutImmediate(boardRect);

        lastCanvasSize = canvasSize;

        Debug.Log(
            $"[Study] 해상도 대응: " +
            $"Board={boardSize}, Cell={actualCellSize}"
        );
    }

    private void GenerateRandomPath()
    {
        path.Clear();

        Vector2Int current = startPos;
        path.Add(current);

        while (current != goalPos)
        {
            bool canGoRight = current.x < goalPos.x;
            bool canGoUp = current.y < goalPos.y;

            if (canGoRight && canGoUp)
            {
                if (Random.value < 0.5f)
                    current += Vector2Int.right;
                else
                    current += Vector2Int.up;
            }
            else if (canGoRight)
            {
                current += Vector2Int.right;
            }
            else if (canGoUp)
            {
                current += Vector2Int.up;
            }

            path.Add(current);
        }
    }

    private IEnumerator GameRoutine()
    {
        ShowMemorizeBoard();

        yield return new WaitForSeconds(memorizeDuration);

        ShowPlayBoard();
        inputEnabled = true;
    }

    private void Update()
    {
        if (!inputEnabled || finished)
            return;

        Vector2Int move = Vector2Int.zero;

        if (Input.GetKeyDown(KeyCode.W))
            move = Vector2Int.up;
        else if (Input.GetKeyDown(KeyCode.D))
            move = Vector2Int.right;

        if (move != Vector2Int.zero)
            TryMove(move);
    }

    private void TryMove(Vector2Int move)
    {
        Vector2Int next = currentPos + move;

        // 보드 밖으로 나가면 실패
        if (!IsInside(next))
        {
            StartCoroutine(FinishRoutine(false));
            return;
        }

        int nextIndex = currentPathIndex + 1;

        // 정답 경로의 "다음 칸"인지 검사
        if (nextIndex < path.Count && next == path[nextIndex])
        {
            currentPos = next;
            currentPathIndex = nextIndex;

            ShowPlayBoard();

            if (currentPos == goalPos)
            {
                StartCoroutine(FinishRoutine(true));
            }
        }
        else
        {
            // 경로에서 벗어나면 실패
            StartCoroutine(FinishRoutine(false));
        }
    }

    private bool IsInside(Vector2Int p)
    {
        return p.x >= 0 && p.x < gridSize && p.y >= 0 && p.y < gridSize;
    }

    private void ResetBoardVisual()
    {
        for (int x = 0; x < gridSize; x++)
        {
            for (int y = 0; y < gridSize; y++)
            {
                cells[x, y].SetTileSprite(baseTileSprite);
                cells[x, y].SetTileColor(defaultTileColor);
                cells[x, y].ClearIcon();
            }
        }
    }

    private void ShowMemorizeBoard()
    {
        ResetBoardVisual();

        // 경로 전부 표시
        for (int i = 0; i < path.Count; i++)
        {
            Vector2Int p = path[i];
            cells[p.x, p.y].SetTileColor(pathColor);
        }

        // 출발 / 목표 아이콘
        cells[startPos.x, startPos.y].SetIcon(playerSprite);
        cells[goalPos.x, goalPos.y].SetIcon(goalSprite);
    }

    private void ShowPlayBoard()
    {
        ResetBoardVisual();

        // 지나온 길만 파란색으로 표시
        for (int i = 0; i <= currentPathIndex; i++)
        {
            Vector2Int p = path[i];
            cells[p.x, p.y].SetTileColor(pathColor);
        }

        // 목표 아이콘은 항상 유지
        cells[goalPos.x, goalPos.y].SetIcon(goalSprite);

        // 현재 플레이어 위치에 플레이어 아이콘 표시
        cells[currentPos.x, currentPos.y].SetIcon(playerSprite);
    }


    private IEnumerator FinishRoutine(bool success)
    {
        if (finished)
            yield break;

        finished = true;
        inputEnabled = false;

        // 실제로 맞게 이동한 칸 수
        int correctStepCount = Mathf.Max(0, currentPathIndex);

        GameManager gm = GameManager.Instance;

        // 캐릭터 배율이 적용된 실제 지능 증가량
        int actualIntelligenceGain = gm != null
            ? gm.CalculateIntelligenceGain(correctStepCount)
            : correctStepCount;

        if (resultText != null)
        {
            resultText.text =
                $"{correctStepCount}개 성공\n" +
                $"지능 +{actualIntelligenceGain} 증가";
        }

        yield return new WaitForSeconds(resultDuration);
        yield return StartCoroutine(FadeToBlack());

        if (gm != null)
        {
            // 기본 점수를 전달
            // 실제 증가량 계산은 AddIntelligence에서 한 번만 수행
            gm.FinishStudyMinigame(correctStepCount);
        }
    }

    private IEnumerator FadeToBlack()
    {
        if (fadeOverlay == null)
            yield break;

        float time = 0f;
        fadeOverlay.alpha = 0f;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            float t = Mathf.Clamp01(time / fadeDuration);
            fadeOverlay.alpha = Mathf.Lerp(0f, 1f, t);
            yield return null;
        }

        fadeOverlay.alpha = 1f;
    }
}