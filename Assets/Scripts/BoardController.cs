using System.Collections.Generic;
using UnityEngine;

public class BoardController : MonoBehaviour
{
    [SerializeField] private Board boardPrefab;
    [SerializeField] private Piece whitePiecePrefab, blackPiecePrefab;
    private Board board;
    private BoardConfig config;

    private List<Piece>[] spawnedPieces;

    private void Awake()
    {
        if (!boardPrefab) Debug.LogError("No board prefab asigned to BoardController");
        if (!whitePiecePrefab) Debug.LogError("No white piece prefab asigned to BoardController");
        if (!blackPiecePrefab) Debug.LogError("No black piece prefab asigned to BoardController");

        spawnedPieces = new List<Piece>[24];
        for (int i = 0; i < 24; i++)
        {
            spawnedPieces[i] = new List<Piece>();
        }
    }

    public void InitBoard()
    {
        board = Instantiate(boardPrefab, Vector3.zero, Quaternion.identity);
        config = board.config;
        board.transform.localScale = Vector3.one * config.boardScale;

    }
    public void Render(GameState state)
    {
        if (!board)
        {
            Debug.LogError("Board not initialized before Render()");
            return;
        }
        ClearPieces();

        for (int stackIndex = 0; stackIndex < 24; stackIndex++)
        {
            foreach (PieceColor color in state.stacks[stackIndex])
            {
                SpawnPiece(color, stackIndex);
                UpdateStackVisual(stackIndex);
            }
        }
    }

    private void SpawnPiece(PieceColor color, int stackIndex)
    {
        Piece prefab = color == PieceColor.White ? whitePiecePrefab : blackPiecePrefab;

        Piece piece = Instantiate(prefab);
        piece.transform.localScale = Vector3.one * config.pieceScale;

        Vector2 anchorPos = board.GetSlotAnchorPosition(stackIndex);
        float yPos;
        if (stackIndex < 12)
        {
            yPos = anchorPos.y + ((piece.GetHeight() / 2f) + piece.GetHeight() * spawnedPieces[stackIndex].Count);
        }
        else
        {
            yPos = anchorPos.y - ((piece.GetHeight() / 2f) + piece.GetHeight() * spawnedPieces[stackIndex].Count);
        }
        piece.transform.position = new Vector3(anchorPos.x, yPos, 1);

        
        spawnedPieces[stackIndex].Add(piece);
    }

    public void HighlightPiece(int stackIndex)
    {
        List<Piece> stack = spawnedPieces[stackIndex];
        Piece piece = stack[stack.Count - 1];
        Vector3 originalPos = piece.transform.position;
        piece.transform.position = new Vector3(originalPos.x, originalPos.y + config.pieceScale);
        piece.transform.localScale = Vector3.one * (config.pieceScale + 0.2f);

    }

    private void UpdateStackVisual(int stackIndex, bool animate = false)
    {
        List<Piece> stack = spawnedPieces[stackIndex];
        if (stack.Count == 0) return;

        Vector2 anchorPos = board.GetSlotAnchorPosition(stackIndex);

        int maxVisible = 5;
        float pieceHeight = stack[0].GetHeight();

        // Calculate spacing between pieces
        float spacing;
        if (stack.Count <= maxVisible)
        {
            // Normal spacing - pieces don't overlap
            spacing = pieceHeight;
        }
        else
        {
            // Compressed spacing - distribute pieces across fixed height
            // Total height should be 4 pieces worth
            // spacing = total_height / (count - 1) to distribute evenly
            spacing = (4f * pieceHeight) / (stack.Count - 1);
        }

        for (int i = 0; i < stack.Count; i++)
        {
            float yPos;
            if (stackIndex < 12)
            {
                yPos = anchorPos.y + (pieceHeight / 2f) + spacing * i;
            }
            else
            {
                yPos = anchorPos.y - (pieceHeight / 2f) - spacing * i;
            }

            Vector3 targetPos = new Vector3(anchorPos.x, yPos, 1);

            if (animate)
            {
                // using DOTween
                //stack[i].transform.DOMove(targetPos, 0.25f);
            }
            else
            {
                stack[i].transform.position = targetPos;
            }

            SpriteRenderer sr = stack[i].GetComponent<SpriteRenderer>();
            if (sr != null)
                sr.sortingOrder = i + 2;
        }
    }

    private void ClearPieces()
    {
        Debug.Log("Cleared Pieces");
        for (int i = 0; i < 24; i++)
        {
            foreach (Piece piece in spawnedPieces[i])
                Destroy(piece.gameObject);
        }

        for (int i = 0; i < 24; i++)
        {
            spawnedPieces[i].Clear();
        }
    }
}