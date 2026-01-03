using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class BoardConfig
{
    public float boardScale;
    public float pieceScale;
}

public class Board : MonoBehaviour
{
    private Dictionary<int, BoardSlot> slotMap;

    [Header("Configs")]
    [field: SerializeField] public BoardConfig config { get; private set; }


    private void Awake()
    {
        slotMap = new Dictionary<int, BoardSlot>();

        foreach (BoardSlot slot in GetComponentsInChildren<BoardSlot>())
        {
            slotMap[slot.slotIndex] = slot;
        }
    }

    public BoardSlot GetSlot(int index)
    {
        return slotMap[index];
    }

    public Vector2 GetSlotAnchorPosition(int index)
    {
        return slotMap[index].AnchorPosition();
    }

}
