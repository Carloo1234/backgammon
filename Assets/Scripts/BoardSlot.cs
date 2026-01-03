using UnityEngine;

public class BoardSlot : MonoBehaviour
{
    [field: SerializeField, Range(0, 23)]
    public int slotIndex { get; private set; }

    public Vector2 AnchorPosition()
    {
        Vector3 pos = transform.GetChild(0).position;
        return new Vector2(pos.x, pos.y);
    }
}
