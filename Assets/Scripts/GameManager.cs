using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [SerializeField] private BoardController boardController;
    private GameState gameState;

    private void Awake()
    {
        // The ??= operator assigns only if boardController is null
        boardController ??= Object.FindAnyObjectByType<BoardController>();
        if (!boardController) Debug.LogError("GameManager couldnt find BoardController.");

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameState = new GameState();
        gameState.stacks = RulesEngine.GetStartingPosition();
        List<PieceColor>[] pieces = RulesEngine.GetStartingPosition();
        boardController.InitBoard();
        boardController.Render(gameState);
        boardController.HighlightPiece(5);
    }

    public void SlotClicked(int index)
    {
        boardController.HighlightPiece(index);
    }

    
}
