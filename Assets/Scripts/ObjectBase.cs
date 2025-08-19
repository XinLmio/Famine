using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 所有物体的基类
/// </summary>
public class ObjectBase : MonoBehaviour
{
    [SerializeField] float hp;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip[] audioClips;
    public GameObject lootObject;//掉落的物品

    //Hp的核心价值是，当HP属性变化时自动判断死亡/更新hp
    public float Hp
    {
        get => hp; // 读取时，返回字段 hp 的值
        set
        {
            hp = value; // 给 Hp 赋值时，先把值存到字段 hp 中

            if (hp < 0) // 如果 hp 低于 0
            {
                hp = 0;  // 保证血量不为负数
                Dead();  // 调用死亡方法
            }

            OnUpdateHp(); // 每次血量变化，调用更新方法（比如更新 UI）
        }
    }
    /// <summary>
    /// 播放音效
    /// </summary>
    /// <param name="index"></param>
    protected void PlayAudio(int index)
    {
        audioSource.PlayOneShot(audioClips[index]);
    }
    //hp变化
    protected virtual void OnUpdateHp()
    {

    }
    //死亡
    protected virtual void Dead()
    {
        
    }
    public virtual void Hurt(int damage)
    {
        Hp-=damage;
    }
}
