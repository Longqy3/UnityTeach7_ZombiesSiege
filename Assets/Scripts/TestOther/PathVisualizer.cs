using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;


[RequireComponent(typeof(LineRenderer))]
public class PathVisualizer : MonoBehaviour
{
    private LineRenderer lineRenderer;
    //  查找这个范围内的在网格上的点
    public float navMeshProjectionDistance = 2.0f;
    //  存储协程, 方便中断
    private Coroutine blinkingCoroutine;
    //  核心区半径,用来除去进入核心区的线段
    public float safeZoneRadius;


    #region Lifecycle Methods/Event Functions
    void Awake()
    {
        // 获取LineRenderer组件的引用
        lineRenderer = GetComponent<LineRenderer>();
        // 默认隐藏
        lineRenderer.positionCount = 0;
    }
    #endregion

    //-------------------------Other Methods-------------------------

    /// <summary>
    /// 将一个点投射到最近的NavMesh表面
    /// </summary>
    private bool ProjectToNavMesh(Vector3 point, out Vector3 projectedPoint)
    {
        NavMeshHit hit;
        // NavMesh.SamplePosition会在navMeshProjectionDistance范围内搜索
        if (NavMesh.SamplePosition(point, out hit, navMeshProjectionDistance, NavMesh.AllAreas))
        {
            projectedPoint = hit.position;
            return true;
        }

        projectedPoint = Vector3.zero;
        return false;
    }


    public void ShowPath(Vector3 startPoint, Vector3 endPoint)
    {
        Vector3 projectedStartPoint;
        Vector3 projectedEndPoint;
        NavMeshPath path = new NavMeshPath();

        if (!ProjectToNavMesh(startPoint, out projectedStartPoint) || !ProjectToNavMesh(endPoint, out projectedEndPoint))
        {
            Debug.LogError($"起点 {startPoint} 无法投射到NavMesh上！");
            HidePath();
            return;
        }


        // 使用NavMesh.CalculatePath进行路径计算
        // NavMesh.AllAreas表示所有导航区域都可通行
        if (NavMesh.CalculatePath(projectedStartPoint, projectedEndPoint, NavMesh.AllAreas, path) && path.status == NavMeshPathStatus.PathComplete)
        {
            List<Vector3> visibleCorners = new List<Vector3>();
            // 1. 起点总是可见的，先加进去
            visibleCorners.Add(path.corners[0]); 

            // 遍历所有计算出的路径拐点
            for (int i = 1; i < path.corners.Length; i++)
            {
                Vector3 prevCorner = path.corners[i - 1]; // 上一个点
                Vector3 currCorner = path.corners[i]; // 当前点

                // 2. 计算当前点到圆心的距离
                float distanceToCenter = Vector3.Distance(currCorner, projectedEndPoint);

                if (distanceToCenter > safeZoneRadius)
                {
                    // 3. 如果当前点仍在安全区外，直接添加，继续下一次循环
                    visibleCorners.Add(currCorner);
                }
                else
                {
                    // 4. 当前点已经进入了安全区，说明边界就在 prevCorner 和 currCorner 之间
                    float prevDistance = Vector3.Distance(prevCorner, projectedEndPoint);

                    // 避免起点就在圈内的情况
                    if (prevDistance > safeZoneRadius)
                    {
                        // 5. 计算交点
                        // t 是一个0到1之间的比例值，代表交点在线段上的位置, 对于最后一个点来说这个distanceToCent基本都是0的
                        float t = (prevDistance - safeZoneRadius) / (prevDistance - distanceToCenter);

                        // Vector3.Lerp 就是用这个比例 t 来找到 prev 和 curr 之间的那个点
                        Vector3 intersectionPoint = Vector3.Lerp(prevCorner, currCorner, t);

                        // 将精确的交点作为最后一个可见点添加
                        visibleCorners.Add(intersectionPoint);
                    }

                    // 6. 任务完成，中断循环
                    break;
                }
            }

            lineRenderer.positionCount = visibleCorners.Count;
            lineRenderer.SetPositions(visibleCorners.ToArray());
        }
        else
        {
            Debug.LogError("路径计算失败！请检查起点和终点是否在NavMesh上。");
            HidePath();
        }
    }

    /// <summary>
    /// 隐藏路径
    /// </summary>
    public void HidePath()
    {
        // 将点数量设为0，即可清空并隐藏LineRenderer
        lineRenderer.positionCount = 0;
    }

    /// <summary>
    /// 提示路径协程启动入口
    /// </summary>
    /// <param name="startPoint">路径起点</param>
    /// <param name="endPoint">路径终点</param>
    /// <param name="duration">闪烁持续的总时间</param>
    /// <param name="blinkInterval">每次闪烁的间隔（亮/暗的时间）</param>
    public void ShowBlinkingPath(Vector3 startPoint, Vector3 endPoint, float duration, float appearsTime, float blinkInterval = 1f)
    {
        if (GameManager.Instance.TimeInScene < appearsTime)
            return;

        // 如果上一个闪烁协程还在运行，先停止它
        if (blinkingCoroutine != null)
        {
            StopCoroutine(blinkingCoroutine);
        }

        // 启动新的协程，并把它的引用存起来
        blinkingCoroutine = StartCoroutine(BlinkPathCoroutine(startPoint, endPoint, duration, blinkInterval));
    }



    private IEnumerator BlinkPathCoroutine(Vector3 startPoint, Vector3 endPoint, float duration, float blinkInterval)
    {
        float elapsedTime = 0f;

        // 在总持续时间内循环
        while (elapsedTime < duration)
        {
            // 1. 显示路径
            ShowPath(startPoint, endPoint);

            // 2. 等待 blinkInterval 秒
            yield return new WaitForSeconds(blinkInterval);

            // 3. 隐藏路径
            HidePath();

            // 4. 再等待 blinkInterval 秒
            yield return new WaitForSeconds(blinkInterval);

            // 5. 更新已过时间
            elapsedTime += blinkInterval * 2;
        }

        // 循环结束后，确保路径是隐藏状态
        HidePath();
    }
}
