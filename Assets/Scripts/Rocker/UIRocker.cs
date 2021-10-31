using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIRocker : MonoBehaviour
    , IDragHandler, IEndDragHandler
    , IPointerUpHandler
{
    public RectTransform rockerRect;
    public RectTransform rockerBG;

    public float rockerRadius;

    private void Start()
    {
        rockerRadius = (rockerBG.rect.width - rockerRect.rect.width) / 2;
    }

    private bool IsInBGRange(Vector2 mousePos)
    {
        Vector3 delta = mousePos - (Vector2)rockerBG.position;
        float deltaX = Mathf.Abs(delta.x);
        float deltaY = Mathf.Abs(delta.y);

        return deltaX < rockerRadius && deltaY < rockerRadius;
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector3 mousePos = eventData.position;
        if (IsInBGRange(mousePos))
        {
            rockerRect.position = mousePos;

            return;
        }

        Vector3 dir = mousePos - rockerBG.position;
        Vector3 edgeDir = dir.normalized * rockerRadius;
        rockerRect.localPosition = edgeDir;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        rockerRect.localPosition = Vector2.zero;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        rockerRect.localPosition = Vector2.zero;
    }
}
