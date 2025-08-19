using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Player_Controller : ObjectBase
{
    //玩家这边后面会有很多人访问，所以用单例
    public static Player_Controller instance;
    [SerializeField] CheckCollider checkCollider;
    [SerializeField] Animator animator;                         //动画资源
    [SerializeField] CharacterController characterController;   //角色控制器
    [SerializeField] float transSpeed=10f;
    [SerializeField] float moveSpeed = 1f;  //转向速度
    [SerializeField] Image hpImage;
    [SerializeField] Image hungryImage;
    private Quaternion targetDirQuaternion;

    private bool isAttacking=false;
    public float hungry = 100f;
    public float hungrySpeed = 3f;
    public float hpSpeed = 0.5f;
    /// <summary>
    /// 当 饥饿值变化时自动更新UI，以及Hp的处理
    /// </summary>
    public float Hungry { get => hungry; 
        set
        {
            hungry = value;
            if (hungry <= 0)
            {
                hungry = 0;
                //衰减HP
                Hp -= Time.deltaTime * hpSpeed;
            }
            //更新饥饿值填充物
            hungryImage.fillAmount = hungry / 100;
        }
    }
    
    private void Awake()
    {
        instance = this;
        checkCollider.Init(this, 30);
    }
    private void Update()
    {
        UpdateHungry();
        if (!isAttacking)
        {
            Move();
            Attack();
        }
        else
        {
            transform.localRotation = Quaternion.Slerp(transform.localRotation, targetDirQuaternion, Time.deltaTime * transSpeed);
        }
        
    }

    private void Move()
    {
        //横向
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        if(h == 0 && v == 0)
        {
            animator.SetBool("Walk", false);
        }
        else
        {
            animator.SetBool("Walk", true);
            //四元数的插值方式：获取一个最终方向并且过渡过去
            targetDirQuaternion = Quaternion.LookRotation(new Vector3(h, 0, v));
            transform.localRotation = Quaternion.Slerp(transform.localRotation,targetDirQuaternion,Time.deltaTime*transSpeed);
            //处理实际移动
            characterController.SimpleMove(new Vector3(h, 0, v).normalized * moveSpeed);
        }
    }
    private void Attack()
    {
        //检测攻击按键
        if (Input.GetMouseButton(0))
        {
            if(Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition),out RaycastHit hitInfo, 100, LayerMask.GetMask("Ground"))){
                //如果判断成功说明碰到地面
                animator.SetTrigger("Attack");
                //进入攻击状态
                isAttacking = true;
                //转向到攻击点
                targetDirQuaternion= Quaternion.LookRotation(hitInfo.point - transform.position);
            }
        }
    }
    /// <summary>
    /// 计算饥饿值
    /// </summary>
    public void UpdateHungry()
    {
        //衰减饥饿值
        Hungry-= Time.deltaTime * hungrySpeed;
       
    }
    protected override void OnUpdateHp()
    {
        //更新血条
        hpImage.fillAmount = Hp/100;
    }
    #region 动画事件
    public void StartHit()
    {
        //播放音效
        PlayAudio(0);
        //攻击检测
        checkCollider.StartHit();
    }
    public void StopHit()
    {
        //停止攻击检测
        isAttacking = false;
        checkCollider.StopHit();
    }
    #endregion
}
