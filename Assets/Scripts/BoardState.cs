using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Contracts;

public enum PieceColor
{
    White,
    Black
}


public class Dice
{
    public int die1;
    public int die2;
}

public class GameState
{
    public List<PieceColor>[] stacks;

    public int whiteCaptured;
    public int blackCaptured;

    public int whiteOff;
    public int blackOff;

    public PieceColor currentPlayer;
    public Dice dice;

    public GameState()
    {
        stacks = new List<PieceColor>[24];
        for(int i = 0; i < 24; i++)
        {
            stacks[i] = new List<PieceColor>();
        }

        whiteCaptured = 0;
        blackCaptured = 0;

        whiteOff = 0;
        blackOff = 0;

        currentPlayer = PieceColor.White;
        dice = new Dice();
    }
}