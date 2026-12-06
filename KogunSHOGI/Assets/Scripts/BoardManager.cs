using UnityEngine;
using UnityEngine.InputSystem;

public class BoardManager : MonoBehaviour
{
    public static PieceType selectedHandPiece = PieceType.Unselected;
    public static bool selectedHandBlack;
    public static koma_hontai[,] board = new koma_hontai[9, 9];
    public static koma_hontai selectedKoma;
    public static bool isWaitingForMoveClick;
    public HandManager handManager;
    public static bool isBlackTurn = true;
    Camera mainCamera;

    void Awake()
    {
        mainCamera = Camera.main;
    }
    void Start()
    {
        if (handManager == null)
            handManager = HandManager.instance;

        if (handManager == null)
            handManager = FindAnyObjectByType<HandManager>();

        if (handManager == null)
            Debug.LogError("HandManagerが見つかりません");
    }
    void Update()
    {
        if (mainCamera == null)
        {
            Debug.LogError("MainCameraが見つかりません");
            return;
        }
        if (Mouse.current == null) return;

        if (!Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Vector2 screenPos = Mouse.current.position.ReadValue();

        Vector3 mousePos = new Vector3(
            screenPos.x,
            screenPos.y,
            -mainCamera.transform.position.z
        );

        Vector3 worldPos = mainCamera.ScreenToWorldPoint(mousePos);

        Collider2D hit = Physics2D.OverlapPoint(worldPos);

        // 持ち駒アイコンをクリックした場合
        if (hit != null &&
            handManager != null)
        {
            return;
        }
    
        int x = Mathf.RoundToInt(worldPos.x + 5);
        int y = Mathf.RoundToInt(worldPos.y + 5);

        // 盤外なら終了
        if (x < 1 || x > 9 || y < 1 || y > 9)
            return;
        
        // 持ち駒を打つ場合
        if (selectedHandPiece != PieceType.Unselected)
        {
            DropHandPiece(x, y);
            return;
        }
        // 盤上の駒を選択する場合
        if (selectedKoma == null)
        {
            if (hit != null)
            {
                koma_hontai clickedKoma = hit.GetComponent<koma_hontai>();

                if(clickedKoma != null && clickedKoma.isBlack == isBlackTurn)
                {
                    selectedKoma = clickedKoma;
                    Debug.Log(selectedKoma.pieceType + "を選択");
                }
            }

            return;
        }
        // 盤上の駒を移動する場合
        if (selectedKoma.CanMove(x, y))
        {
            if (hit != null)
            {
                koma_hontai clickedKoma = hit.GetComponent<koma_hontai>();

                if(clickedKoma != null && clickedKoma.isBlack == isBlackTurn)
                {
                    selectedKoma = clickedKoma;
                    Debug.Log(selectedKoma.pieceType + "を再選択");
                    return;
                }
            }
            koma_hontai target = board[x - 1, y - 1];

            if (target != null)
            {
                if (!selectedKoma.Capture(target))
                {
                    selectedKoma = null;
                    Debug.Log("王を取りました");
                    return;
                }
                Debug.Log("駒を取りました: " + target.pieceType);
            }

            selectedKoma.Move(x, y);
            Debug.Log("移動成功: " + x + "," + y);
            isBlackTurn = !isBlackTurn;
        }
        else
        {
            Debug.Log("CanMove = false");
        }
        selectedKoma = null;
    }
    void DropHandPiece(int x, int y)
    {
        // すでに駒がある場所には打てない
        if (board[x - 1, y - 1] != null)
        {
            Debug.Log("その場所には駒を打てません");
            return;
        }

        koma_hontai koma = HandManager.GetHandPiece(
            selectedHandPiece,
            selectedHandBlack
        );

        if (koma == null)
        {
            Debug.LogWarning("持ち駒が見つかりません");
            selectedHandPiece = PieceType.Unselected;
            return;
        }

        if (HandManager.Release(koma, x, y))
        {
            selectedHandPiece = PieceType.Unselected;

            isBlackTurn = !isBlackTurn;

            Debug.Log($"持ち駒を配置: {koma.pieceType} ({x},{y})");
        }
    }
}
