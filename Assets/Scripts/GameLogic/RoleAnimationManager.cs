using UnityEngine;

public class RoleAnimationManager : MonoBehaviour 
{
    #region Public Fields
    [Header("動畫組件")]
    public Animator m_Animator;  // 動畫控制器組件
    #endregion
    
    #region Animation Control Methods


    
    
    /// <summary>
    /// 死亡動畫狀態
    /// </summary>
    public void Dead()
    {
        // 根據被捕獲狀態播放不同死亡動畫
        if (PlayerController.Instance.IsArrest)
        {
            IsSArrest();  // 被捕獲動畫
        }
        else 
        {
            m_Animator.PlayInFixedTime("Dead");
            m_Animator.SetBool("IsDead", true);
        }
        
        // 同步播放敵人的被捕獲動畫
        if (EnemyController.instance)
        { 
            EnemyController.instance.IsSArrest();
        }
    }

    /// <summary>
    /// 恢復運行動畫狀態
    /// </summary>
    public void isRum()
    {
        Debug.Log("[CarAnimationManager] isRum: Resuming run animation.");
        // 重置各種狀態標誌
        m_Animator.SetBool("IsHoverBoard", false);
        m_Animator.SetBool("IsDead", false);
        m_Animator.PlayInFixedTime("Rum");
        
    }
    

    /// <summary>
    /// 暫停動畫狀態（開啟）
    /// </summary>
    public void PauseOn()
    {
        Debug.Log("[CarAnimationManager] PauseOn: Pausing animation.");
        m_Animator.SetBool("IsPause", true);
        m_Animator.PlayInFixedTime("Idle");
    }

    /// <summary>
    /// 暫停動畫狀態（關閉）
    /// </summary>
    public void PauseOff()
    {
        Debug.Log("[CarAnimationManager] PauseOff: Resuming animation.");
        m_Animator.SetBool("IsPause", false);
        m_Animator.PlayInFixedTime("Rum");
    }

    /// <summary>
    /// 被捕獲動畫狀態
    /// </summary>
    public void IsSArrest()
    {
        m_Animator.SetBool("IsCatch", true);
        m_Animator.PlayInFixedTime("IsCatch");
    }
    #endregion
}
