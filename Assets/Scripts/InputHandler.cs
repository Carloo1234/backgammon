using UnityEngine;

public class InputHandler : MonoBehaviour
{

    [SerializeField] GameManager gameManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        gameManager ??= Object.FindAnyObjectByType<GameManager>();
        if (!gameManager) Debug.LogError("InputHandler couldnt find gameManager.");
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            OnClick();
        }

    }

    private void OnClick()
    {
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);

        if (!hit.collider) return;
        BoardSlot boardSlot = hit.collider.gameObject.GetComponent<BoardSlot>();
        if (boardSlot != null)
        {
            gameManager.SlotClicked(boardSlot.slotIndex);
        }

        Debug.Log("Clicked " + hit.collider.gameObject);
    }
}
