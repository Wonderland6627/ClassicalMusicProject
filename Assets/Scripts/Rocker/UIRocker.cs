using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIRocker : MonoBehaviour
    , IDragHandler, IEndDragHandler
    , IPointerUpHandler
{
    public RectTransform rockerRect;
    public RectTransform rockerBG;

    public float rockerRadius;

    public bool isControl;

    public Vector3 resultDir;
    public delegate void OnRockerMoveDelegate(Vector3 dir);
    public event OnRockerMoveDelegate OnRockerMoveHandler;

    private void Start()
    {
        rockerRadius = (rockerBG.rect.width - rockerRect.rect.width) / 2;
        resultDir = Vector3.zero;
        isControl = false;
    }

    private void Update()
    {
        if (!isControl)
        {
            return;
        }

        if (OnRockerMoveHandler != null)
        {
            OnRockerMoveHandler.Invoke(resultDir);
        }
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
        Vector3 insideDir = mousePos - rockerBG.position;//bg中心与鼠标位置方向
        Vector3 outsideDir = insideDir.normalized * rockerRadius;//达到bg边缘半径
        isControl = true;

        if (IsInBGRange(mousePos))
        {
            resultDir = insideDir;
        }
        else
        {
            resultDir = outsideDir;
        }

        rockerRect.localPosition = resultDir; 
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        rockerRect.localPosition = Vector2.zero;
        isControl = false;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        rockerRect.localPosition = Vector2.zero;
        isControl = false;
    }
}
