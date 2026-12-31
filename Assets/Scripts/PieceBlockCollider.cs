using UnityEngine;

public class PieceBlockCollider : MonoBehaviour
{
    private PieceDrag pieceDrag;

    void Awake()
    {
        pieceDrag = GetComponentInParent<PieceDrag>();
    }

    void OnMouseDown()
    {
        if (pieceDrag != null)
            pieceDrag.HandleMouseDown();
    }

    void OnMouseDrag()
    {
        if (pieceDrag != null)
            pieceDrag.HandleMouseDrag();
    }

    void OnMouseUp()
    {
        if (pieceDrag != null)
            pieceDrag.HandleMouseUp();
    }
}
