using UnityEngine;
using System.Collections.Generic;

public class HandManager : MonoBehaviour
{
    public static HandManager instance;
    // 持ち駒の枚数    // [0, 駒の種類] = 白   // [1, 駒の種類] = 黒
    public static int[,] Mochigoma = new int[2, 7];

    public static List<koma_hontai> blackHand = new List<koma_hontai>();
    public static List<koma_hontai> whiteHand = new List<koma_hontai>();

    [SerializeField] private GameObject[] AllHandIcons = new GameObject[14];
    
    
    void Awake()
    {
        if (instance != null && instance != this)
        {
            Debug.LogError("HandManagerが複数存在します");
            return;
        }

        instance = this;

        foreach (GameObject icon in AllHandIcons)
        {
            if (icon != null)
            icon.SetActive(false);
        }
    }
    private static int GetSideIndex(bool isBlack)
    {
        return isBlack ? 1 : 0;
    }

    public void SetHandIconActive(PieceType pieceType, bool isBlack, bool active)
    {
        int index = (isBlack ? 7 : 0) + (int)pieceType;
        if (index < 0 || index >= AllHandIcons.Length)
        {
            Debug.LogWarning("持ち駒アイコンの番号が範囲外です: " + index);
            return;
        }

        if (AllHandIcons[index] == null)
        {
            Debug.LogWarning("持ち駒アイコンが設定されていません: " + index);
            return;
        }
        AllHandIcons[index].SetActive(active);
    }
    void RefreshHandIcon(PieceType type, bool isBlack)
    {
        int typeIndex = (int)type;

        if (typeIndex < 0 || typeIndex >= 7)
        {
            Debug.LogWarning("不正な駒の種類です: " + type);
            return;
        }

        int index = (isBlack ? 7 : 0) + typeIndex;
        if (index >= AllHandIcons.Length || AllHandIcons[index] == null)
        {
            Debug.LogWarning("持ち駒アイコンがあいrません: " + index);
            return;
        }

        int side = isBlack ? 1 : 0;
        int count = Mochigoma[side, (int)type];

        AllHandIcons[index].SetActive(count > 0);

        Debug.Log(
            $"[HandIcon] {type} / " +
            $"{(isBlack ? "先手" : "後手")} / " +
            $"枚数:{count} / " +
            $"表示:{AllHandIcons[index].activeSelf}"
        );
    }
    public static bool Add(koma_hontai koma, bool isBlack)
    {
        if (koma == null)   return false;

        koma.isBlack = isBlack;
        koma.Demote();

        int side = GetSideIndex(isBlack);
        int type = (int)koma.pieceType;

        if (type < 0 || type >= 7)
        {
            Debug.LogWarning("持ち駒にできない駒です: " + koma.pieceType);
            return false;
        }
        if (instance == null)
        {
            Debug.LogError("HandManager.instance がありません");
            return false;
        }

        List<koma_hontai> hand = isBlack ? blackHand : whiteHand;
        if (hand.Contains(koma))
        {
            Debug.LogWarning("すでに持ち駒リストに存在します: " + koma.pieceType);
            return false;
        }
        int side = GetSideIndex(isBlack);
        
        koma.isBlack = isBlack;
        koma.Demote();

        hand.Add(koma);
        Mochigoma[side, type]++;

        instance.RefreshHandIcon(koma.pieceType, isBlack);
        Debug.Log(
            $"[HandAdd] {koma.pieceType} / " +
            $"{(isBlack ? "先手" : "後手")} / " +
            $"合計:{Mochigoma[side, type]}"
        );

        return true;    
    }

    public static bool Release(koma_hontai koma, int x, int y)
    {
        if (koma == null)
            return false;

        if(x<1 || x>9 || y<1 || y>9)
        {
            Debug.LogWarning("配置位置が盤外です");
            return false;
        }

        if(BoardManager.board[x - 1, y - 1] != null)
        {
            Debug.LogWarning("配置先には駒があります");
            return false;
        }

        int side = GetSideIndex(koma.isBlack);
        int type = (int)koma.pieceType;

        if (type < 0 || type >= 7)
        {
            Debug.LogWarning("持ち駒にできない駒です: " + koma.pieceType);
            return false;
        }

        // 枚数が0なら打てない
        if (Mochigoma[side, type] <= 0)
        {
            Debug.LogWarning("持ち駒がありません: " + koma.pieceType);
            return false;
        }

        List<koma_hontai> hand = koma.isBlack
            ? blackHand
            : whiteHand;
        
        if (!hand.Remove(koma))
        {
            Debug.LogWarning("持ち駒リストに駒が見つかりません");
            return false;
        }
        Mochigoma[side, type]--;

        if (instance != null)
        {
            instance.SetHandIconActive(
                koma.pieceType,
                koma.isBlack,
                Mochigoma[side, type] > 0
            );
        }
        else
        {
        Debug.LogError("HandManager.instance がありません");
        }
        // 盤上に戻す
        koma.x = x;
        koma.y = y;
        BoardManager.board[x - 1, y - 1] = koma;
        // 表示する
        koma.gameObject.SetActive(true);

        // 位置を更新
        koma.transform.position = new Vector3(x - 5, y - 5, 0);

        return true;
    }
    public GameObject GetHandIcon(PieceType type, bool black)
    {
        int index = (black ? 7 : 0) + (int)type;
        if (index < 0 || index >= AllHandIcons.Length)
        {
            Debug.LogWarning("アイコン番号が範囲外です");
            return null;
        }

        return AllHandIcons[index];
    }
    public static koma_hontai GetHandPiece(PieceType type, bool isBlack)
    {
        List<koma_hontai> hand = isBlack ? blackHand : whiteHand;

        return hand.Find(koma =>
            koma != null &&
            koma.pieceType == type &&
            koma.isBlack == isBlack
        );
    }
    public bool TrySelectHandIcon(GameObject clickedObject)
    {
        for (int i = 0; i < AllHandIcons.Length; i++)
        {
            GameObject icon = AllHandIcons[i];

            if (icon == null) continue;

            if (clickedObject == icon ||
                clickedObject.transform.IsChildOf(icon.transform))
            {
                int typeIndex = i % 7;
                bool isBlack = i >= 7;

                PieceType type = (PieceType)typeIndex;

                if (GetHandPiece(type, isBlack) == null)
                {
                    Debug.LogWarning("持ち駒がありません: " + type);
                    return true;
                }

                BoardManager.selectedHandPiece = type;
                BoardManager.selectedHandBlack = isBlack;

                BoardManager.selectedKoma = null;

                Debug.Log($"{type}を選択（先手：{isBlack}）");

                return true;
            }
        }
        return false;
    }
    public static void ResetHands()
    {
        System.Array.Clear(Mochigoma, 0, Mochigoma.Length);

        blackHand.Clear();
        whiteHand.Clear();

        if (instance != null)
        {
            foreach (GameObject icon in instance.AllHandIcons)
            {
                if (icon != null)
                    icon.SetActive(false);
            }
        }
    }
}
