using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class RulesEngine
{
    public static List<PieceColor>[] GetStartingPosition()
    {
        List<PieceColor>[] pieces = new List<PieceColor>[24];

        for (int i = 0; i < 24; i++)
        {

            pieces[i] = new List<PieceColor>();
        }

        // Helper method to add multiple pieces at once
        void AddPieces(int point, PieceColor color, int count)
        {
            // Subtract 1 because points are 1-24, but array is 0-23
            for (int i = 0; i < count; i++) pieces[point - 1].Add(color);
        }

        // Default Starting Position
        // 2 on point 24, 5 on 13, 3 on 8, 5 on 6
        AddPieces(24, PieceColor.White, 2);
        AddPieces(13, PieceColor.White, 5);
        AddPieces(8, PieceColor.White, 3);

        AddPieces(6, PieceColor.White, 5);

        // Opponent (Black) is mirrored
        AddPieces(1, PieceColor.Black, 2);
        AddPieces(12, PieceColor.Black, 5);
        AddPieces(17, PieceColor.Black, 3);
        AddPieces(19, PieceColor.Black, 5);
        return pieces;
    }

}