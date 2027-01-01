using UnityEngine;

public enum PieceType{
    Pawn,
    Lance,
    Knight,
    Silver,
    Gold,
    Bishop,
    Rook,
    King,
    Unselected
}


public class koma_hontai : MonoBehaviour
{
    //move patterns for each piece type
    private static readonly Vector2Int[] pawnMoves =
    {
        new Vector2Int(0, 1)
    };
    private static readonly Vector2Int[] knightMoves =
    {
        new Vector2Int(-1, 2),
        new Vector2Int(1, 2)
    };
    private static readonly Vector2Int[] silverMoves =
    {
        new Vector2Int(0, 1),
        new Vector2Int(-1, 1),
        new Vector2Int(1, 1),
        new Vector2Int(-1, -1),
        new Vector2Int(1, -1)
    };
    private static readonly Vector2Int[] goldMoves =
    {
        new Vector2Int(0, 1),
        new Vector2Int(1, 1),
        new Vector2Int(-1, 1),
        new Vector2Int(1, 0),
        new Vector2Int(-1, 0),
        new Vector2Int(0, -1)
    };
    private static readonly Vector2Int[] kingMoves =
    {
        new Vector2Int(0, 1),
        new Vector2Int(1, 1),
        new Vector2Int(-1, 1),
        new Vector2Int(1, 0),
        new Vector2Int(-1, 0),
        new Vector2Int(0, -1),
        new Vector2Int(1, -1),
        new Vector2Int(-1, -1)
    };
    private static readonly Vector2Int[] addHorseSteps =
    {
        new Vector2Int(0, 1),
        new Vector2Int(0, -1),
        new Vector2Int(1, 0),
        new Vector2Int(-1, 0)
    };

    private static readonly Vector2Int[] addDragonSteps =
    {
        new Vector2Int(1, 1),
        new Vector2Int(1, -1),
        new Vector2Int(-1, 1),
        new Vector2Int(-1, -1)
    };
    private static readonly Vector2Int[] rookDirections =
    {
        new Vector2Int(1, 0),
        new Vector2Int(-1, 0),
        new Vector2Int(0, 1),
        new Vector2Int(0, -1)
    };
    private static readonly Vector2Int[] bishopDirections =
    {
        new Vector2Int(1, 1),
        new Vector2Int(1, -1),
        new Vector2Int(-1, 1),
        new Vector2Int(-1, -1)
    };
    private static readonly Vector2Int[] blackLanceDirections =
    {
        new Vector2Int(0, 1)
    };
    private static readonly Vector2Int[] whiteLanceDirections =
    {
        new Vector2Int(0, -1)
    };

    public int x;
    public int y;

    public bool isBlack;
    public bool isPromoted;

    public PieceType pieceType;
    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public bool ImageSet(int index)
    {
        if(sr == null)
        {
            sr = GetComponent<SpriteRenderer>();
        }
        if (sr == null)
        {
            Debug.LogError("SpriteRendererが見つかりません");
            return false;
        }
        if (KomaData.Images == null || index < 0 || index >= KomaData.Images.Length || KomaData.Images[index] == null)
        {
            Debug.LogWarning("駒画像を取得できません" + index);
            return false;
        }
        sr.sprite = KomaData.Images[index];
        return true;
    }
    
    public void Move(int newX, int newY)
    {
        BoardManager.board[x-1,y-1] = null;
        
        x = newX;
        y = newY;

        BoardManager.board[x-1,y-1] = this;
        transform.position = new Vector3(x-5, y-5, 0);
    }   

    bool MatchMove(Vector2Int[] moves, int dx, int dy)
    {
        foreach (Vector2Int move in moves)
        {
            if (move.x == dx && move.y == dy)
            {
            return true;
            }
        }

        return false;
    }

    bool CanSlide(Vector2Int[] directions, int newX, int newY)
    {
        foreach (Vector2Int dir in directions)
        {
            int nx = x + dir.x;
            int ny = y + dir.y;

            while (nx >= 1 && nx <= 9 &&
                ny >= 1 && ny <= 9)
            {
            // 目的地まで来た
                if (nx == newX && ny == newY)
                {
                    return true;
                }

            // 途中に駒があったら止まる
                if (BoardManager.board[nx - 1, ny - 1] != null)
                {
                    
                    break;
                }

                nx += dir.x;
                ny += dir.y;
            }
        }

    return false;
    }
    
    public bool CanMove(int newX, int newY)
    {
        Debug.Log(
            $"CanMove呼び出し: {pieceType} " +
            $"現在({x},{y}) → 移動先({newX},{newY})"
        );
        int dx = newX - x;
        int dy = newY - y;
        int direction = isBlack ? 1 : -1;
        dy *= direction;
        
        if (newX < 1 || newX > 9 || newY < 1 || newY > 9)
        {
            //no Flame Surinuke
            return false;
        }

        koma_hontai target = BoardManager.board[newX - 1, newY - 1];

        if (target != null && target != this)
        {
            if (target.isBlack == isBlack)
            {
                return false;
            }
        }
        Debug.Log($"dx={dx}, dy={dy}");
        if (isPromoted)
        {
            switch (pieceType){
                case PieceType.Pawn:
                case PieceType.Lance:
                case PieceType.Knight:
                case PieceType.Silver:
                    return MatchMove(goldMoves, dx, dy);

                case PieceType.Bishop:
                    return CanSlide(bishopDirections, newX, newY) 
                    || MatchMove(addHorseSteps, dx, dy);
            
                case PieceType.Rook:
                    return CanSlide(rookDirections, newX, newY)
                    || MatchMove(addDragonSteps, dx, dy);
            }
            
        }
        switch (pieceType)
        {
            case PieceType.Pawn:
                return MatchMove(pawnMoves, dx, dy);

            case PieceType.Knight:
                return MatchMove(knightMoves, dx, dy);

            case PieceType.Silver:
                return MatchMove(silverMoves, dx, dy);

            case PieceType.Gold:
                return MatchMove(goldMoves, dx, dy);

            case PieceType.King:
                return MatchMove(kingMoves, dx, dy);

            case PieceType.Rook:
                return CanSlide(rookDirections, newX, newY);

            case PieceType.Bishop:
                return CanSlide(bishopDirections, newX, newY);

            case PieceType.Lance:
                return CanSlide(
                    isBlack ? blackLanceDirections : whiteLanceDirections,
                    newX, newY);
            default:
                return false;
        }
        
    }
    // 敵陣にいるかどうか
    bool IsEnemyCamp(int rank)
    {
        return isBlack ? rank >= 7 : rank <= 3;
    }

    // 成ることができる駒か
    bool CanPromotePiece()
    {
        return pieceType == PieceType.Pawn ||
               pieceType == PieceType.Lance ||
               pieceType == PieceType.Knight ||
               pieceType == PieceType.Silver ||
               pieceType == PieceType.Bishop ||
               pieceType == PieceType.Rook;
    }

    // 移動前または移動後に敵陣にいれば成れる
    public bool CanPromoteFrom(int oldY, int newY)
    {
        if (isPromoted || !CanPromotePiece())
            return false;

        return IsEnemyCamp(oldY) || IsEnemyCamp(newY);
    }

    // 成らなければ動けなくなるか
    public bool MustPromoteAt(int newY)
    {
        if (pieceType == PieceType.Pawn ||
            pieceType == PieceType.Lance)
        {
            return isBlack ? newY == 9 : newY == 1;
        }

        if (pieceType == PieceType.Knight)
        {
            return isBlack ? newY >= 8 : newY <= 2;
        }

        return false;
    }
    public bool Capture(koma_hontai target)
    {
        if (target == null || target == this)
            return false;
        if(target.pieceType == PieceType.King)
        {
            Debug.Log("王を取ることはできません");
            return false;
        }
        if(target.x<1 || target.x>9 || target.y<1 || target.y>9)
        {
            Debug.Log("盤外の駒は取れません");
            return false;
        }
        if (!HandManager.Add(target, isBlack))
        {
            Debug.LogError("持ち駒の登録に失敗");
            return false;
        }
        // 盤から消す
        BoardManager.board[target.x - 1, target.y - 1] = null;
        
        target.gameObject.SetActive(false);

        return true;
    }
    public bool Promote()
    {
        if (isPromoted || !CanPromotePiece())
            return false;

        int index = -1;

        if (isBlack)
        {
            switch (pieceType)
            {
                case PieceType.Pawn:
                    index = (int)KomaData.PieceImage.BlackPromPawn;
                    break;
                case PieceType.Lance:
                    index = (int)KomaData.PieceImage.BlackPromLance;
                    break;
                case PieceType.Knight:
                    index = (int)KomaData.PieceImage.BlackPromKnight;
                    break;
                case PieceType.Silver:
                    index = (int)KomaData.PieceImage.BlackPromSilver;
                    break;
                case PieceType.Bishop:
                    index = (int)KomaData.PieceImage.BlackHorse;
                    break;
                case PieceType.Rook:
                    index = (int)KomaData.PieceImage.BlackDragon;
                    break;
            }
        }
        else
        {
            switch (pieceType)
            {
                case PieceType.Pawn:
                    index = (int)KomaData.PieceImage.WhitePromPawn;
                    break;
                case PieceType.Lance:
                    index = (int)KomaData.PieceImage.WhitePromLance;
                    break;
                case PieceType.Knight:
                    index = (int)KomaData.PieceImage.WhitePromKnight;
                    break;
                case PieceType.Silver:
                    index = (int)KomaData.PieceImage.WhitePromSilver;
                    break;
                case PieceType.Bishop:
                    index = (int)KomaData.PieceImage.WhiteHorse;
                    break;
                case PieceType.Rook:
                    index = (int)KomaData.PieceImage.WhiteDragon;
                    break;
            }
        }

        if (index < 0)
            return false;

        if (!ImageSet(index))
            return false;
        isPromoted = true;

        Debug.Log(pieceType + "が成りました");
        return true;
    }
    public bool Demote()
    {
        int index = isBlack ? (int)pieceType : 15 + (int)pieceType;
        
        if (!ImageSet(index))
        {
            Debug.LogError("駒の画像設定に失敗");
            return false;
        }
        
        isPromoted = false;
        return true;
    }
}
