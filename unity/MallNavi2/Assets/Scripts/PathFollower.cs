using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathFollower : MonoBehaviour
{
    public float moveSpeed = 1.5f;
    public float rotationSpeed = 5f;
    public float stopDistance = 0.2f;
    public float cameraFollowDistance = 3f; // 与摄像机保持距离
    public Transform cameraTransform;
    public Animator animator;

    private List<Vector3> pathPoints;
    private int currentIndex = 0;
    private bool isStopped = false;
    private bool isWaving = false;

    private Vector3 lastCamPos;
    private float camStillTimer = 0f;
    private float camStillThreshold = 2f; // 摄像机静止 2 秒触发招手

    void Start()
    {
        lastCamPos = cameraTransform.position;
    }

    public void SetPath(List<Vector3> path)
    {
        transform.position = cameraTransform.position;
        Vector3 pos = transform.localPosition;
        pos.y = -1;
        transform.localPosition = pos;

        if (path == null || path.Count == 0) return;
        pathPoints = path;
        currentIndex = 0;
        isStopped = false;
        animator.SetBool("isWalking", true);
    }

    void Update()
    {
        if (pathPoints == null || pathPoints.Count == 0) return;

        ////摄像机是否静止
        //float camMove = Vector3.Distance(cameraTransform.position, lastCamPos);
        //if (camMove < 0.05f)
        //{
        //    camStillTimer += Time.deltaTime;
        //}
        //else
        //{
        //    camStillTimer = 0f;
        //}
        //lastCamPos = cameraTransform.position;


        if (Input.GetKeyDown(KeyCode.A))
        {
            StartCoroutine(StopAndWave());
        }
        MoveAlongPath();

        // 维持距离：如果太远离摄像机则停下
        float distToCam = Vector3.Distance(transform.position, cameraTransform.position);
        if ((distToCam > cameraFollowDistance )&&!isStopped)
        {
            animator.SetBool("isWalking", false);
            StartCoroutine(StopAndWave());
        }
        if ((distToCam < cameraFollowDistance-0.2) && isStopped && !isWaving)
        {
            animator.SetBool("isWalking", true);
            isStopped = false;
        }
    }

    void MoveAlongPath()
    {
        if (isStopped || currentIndex >= pathPoints.Count) return;

        Vector3 target = pathPoints[currentIndex];
        Vector3 dir = target - transform.localPosition;
        dir.y = 0;

        if (dir.magnitude < stopDistance)
        {
            currentIndex++;
            if (currentIndex >= pathPoints.Count)
            {
                animator.SetBool("isWalking", false);
                return;
            }
            target = pathPoints[currentIndex];
            dir = target - transform.localPosition;
        }

        // 朝向目标旋转
        if (dir.sqrMagnitude > 0.01f)
        {
            Quaternion lookRot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, Time.deltaTime * rotationSpeed);
        }

        // 移动
        transform.localPosition += transform.forward * moveSpeed * Time.deltaTime;
    }


    IEnumerator StopAndWave()
    {
        if (isStopped) yield break;
        isStopped = true;
        isWaving = true;
        animator.SetBool("isWalking", false);

        // 1️⃣ 计算摄像机方向
        Vector3 dirToCamWorld = cameraTransform.position - transform.position;
        dirToCamWorld.y = 0;
        if (dirToCamWorld.sqrMagnitude < 0.001f)
            yield break;

        // 2️⃣ 计算目标旋转（世界→父节点本地）
        Quaternion targetRotWorld = Quaternion.LookRotation(dirToCamWorld.normalized, Vector3.up);
        Quaternion targetRotLocal = Quaternion.Inverse(transform.parent.rotation) * targetRotWorld;

        // 3️⃣ 平滑旋转到摄像机方向（持续 1 秒）
        Quaternion startRot = transform.localRotation;
        float t = 0f;
        float turnDuration = 1f; // 转身时间（可调）
        while (t < 1f)
        {
            t += Time.deltaTime / turnDuration;
            transform.localRotation = Quaternion.Slerp(startRot, targetRotLocal, t);
            yield return null;
        }

        // 4️⃣ 等一小会儿再招手
        yield return new WaitForSeconds(0.2f);
        animator.SetTrigger("WaveTrigger");

        // 5️⃣ 等待招手动画完成（根据动画长度改）
        yield return new WaitForSeconds(3f);

        // 6️⃣ 状态恢复
        animator.ResetTrigger("WaveTrigger");
        camStillTimer = 0f;

        isWaving = false;
    }

}

