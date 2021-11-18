using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 结构:UnitCamera
///         -> Pivot
///             -> MainCamera
/// </summary>
public class UnitCamera : MonoBehaviour
{
    public bool useRightButton;//是否右键拖拽模式 测试用

    public GameObject target;
    public Transform pivot;
    public Transform mainCameraTrans;

    [Header("Rotate")]
    public float speedX = 5f;
    public float speedY = 5f;
    public float rotateSpeed = 10f;

    public float maxAngle = 60f;
    public float minAngle = -60f;

    public bool filpX;
    public bool filpY;
    public float inputX;
    public float inputY;

    [Header("Move")]
    public Vector3 movePos;

    public float moveSpeed = 5f;

    public Vector3 offset;
    public float checkRadius;
    public float checkDistanceMax;
    public LayerMask obstacleLayer;

    public float x;
    public float y;

    private float followTimer = 0;

    public bool isDrag = false;

    private void Start()
    {
        InitCamera();
    }

    private void InitCamera()
    {
        if (target == null)
        {
            target = GameObject.FindWithTag("Player");
        }

        if (pivot == null)
        {
            pivot = transform.GetChild(0);
        }

        if (mainCameraTrans == null)
        {
            mainCameraTrans = Camera.main.transform;
        }
    }

    private void Update()
    {
        SetCameraFov();

        CheckObstacles();

        if (useRightButton && !Input.GetMouseButton(1))
        {
            return;
        }

        if (!isDrag)
        {
            return;
        }

        CameraRotate();

        //LateFollow();
    }

    private void LateUpdate()
    {
        FollowTarget();
    }

    private void LateFollow()
    {
        followTimer += Time.deltaTime;
        if (followTimer >= 0.02f)
        {
            FollowTarget();
            followTimer = 0;
        }
    }

    private void SetCameraFov()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        float fov = Camera.main.fieldOfView;
        fov = Mathf.Clamp(fov -= 15f * scroll, 45, 90);
        Camera.main.fieldOfView = fov;
    }

    private void CameraRotate()
    {
        inputX = Input.GetAxis("Mouse X");
        inputY = Input.GetAxis("Mouse Y");

        x += inputX * speedX * (filpX ? 1 : -1);
        y += inputY * speedY * (filpY ? 1 : -1);

        x %= 360f;
        y = Mathf.Clamp(y, minAngle, maxAngle);

        Vector3 euler = new Vector3(-y, x);
        Quaternion rotation = Quaternion.Slerp(pivot.localRotation, Quaternion.Euler(euler), rotateSpeed * Time.deltaTime);
        pivot.localRotation = rotation;
    }

    public void FollowTarget()
    {
        transform.position = Vector3.Lerp(transform.position, target.transform.position, moveSpeed * Time.deltaTime);
    }

    /// <summary>
    /// 检测相机障碍物
    /// </summary>
    private void CheckObstacles()
    {
        Vector3 dir = mainCameraTrans.position - pivot.position;
        RaycastHit hit;

        if (Physics.SphereCast(pivot.position, checkRadius, dir, out hit, checkDistanceMax, obstacleLayer))
        {
            CameraAvoid(hit, pivot.position, dir);
            //AlphaRenderer(hit, pivot.position);
        }
        else
        {
            CameraOffset(offset);
        }
    }

    /// <summary>
    /// 相机躲避
    /// </summary>
    private void CameraAvoid(RaycastHit hit, Vector3 pivotPos, Vector3 dir)
    {
        float hitDistance = hit.distance;
        Vector3 center = pivotPos + (dir.normalized * hitDistance);
        mainCameraTrans.position = Vector3.Lerp(mainCameraTrans.position, center, moveSpeed * Time.deltaTime);
    }

    private void AlphaRenderer(RaycastHit hit, Vector3 pivotPos)
    {
        float distance = Vector3.Distance(hit.point, pivotPos);
        float alpha = distance / checkDistanceMax;
        var cols = Physics.OverlapSphere(mainCameraTrans.position, distance);
        if (cols.Length == 0)
        {
            return;
        }

        for (int i = 0; i < cols.Length; i++)
        {
            MeshRenderer renderer = cols[i].GetComponent<MeshRenderer>();
            if (renderer)
            {

            }
        }
    }

    /// <summary>
    /// 相机偏移
    /// </summary>
    private void CameraOffset(Vector3 offset)
    {
        mainCameraTrans.localPosition = Vector3.Lerp(mainCameraTrans.localPosition, offset, moveSpeed * Time.deltaTime);
    }

    private void OnDrawGizmos()
    {
        if (mainCameraTrans == null)
        {
            mainCameraTrans = Camera.main.transform;
        }

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(mainCameraTrans.position, checkRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(mainCameraTrans.position, checkDistanceMax);
    }
}
