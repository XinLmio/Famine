using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 专门用来检测的碰撞物体
/// </summary>
public class CheckCollider : MonoBehaviour
{
    [SerializeField] ObjectBase owner;
    public int damage;
    public bool canAttack=false;
    //敌人的标签
    [SerializeField] List<string> enemyTags = new List<string>();
    public void Init(ObjectBase objectBase,int damage)
    {
        this.damage = damage;
        this.owner = objectBase;

    }
    public void StartHit()
    {
        canAttack = true;
    }
    public void StopHit()
    {
        canAttack = false;
    }
    public List<GameObject> targets = new List<GameObject>();
    public void OnTriggerEnter(Collider other)
    {
        //如果当前允许伤害检测
        if (canAttack)
        {
            //此次伤害还没有检测过当前物体&&包含在敌人列表中
            if (!targets.Contains(other.gameObject)&&enemyTags.Contains(other.tag))
            {
                targets.Add(other.gameObject);
                //具体的伤害逻辑
                other.GetComponent<ObjectBase>().Hurt(damage);
            }
        }
    }
}
