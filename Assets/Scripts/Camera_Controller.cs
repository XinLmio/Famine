using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Camera_Controller : MonoBehaviour
{
    [SerializeField] Transform target;             //目标位置
    [SerializeField] Vector3 offset;               //和目标的偏移量
    [SerializeField] float transitionSpeed;        //过渡的速度
    private void LateUpdate()
    {
        if (target != null)
        {
            Vector3 targetPos = target.position+offset;
            transform.position = Vector3.Lerp(transform.position, targetPos, transitionSpeed+Time.deltaTime);
        }

    }
}
