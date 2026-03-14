using QFramework;
using UnityEngine;
using UnityEngine.UI;

namespace QFramework.Example
{
    public class PlayerInfoPanelData : UIPanelData
    {
    }

    public partial class PlayerInfoPanel : UIPanel  // 加上 partial
    {
        private AccountModel mAccountModel;

        protected override void OnInit(IUIData uiData = null)
        {
            mData = uiData as PlayerInfoPanelData ?? new PlayerInfoPanelData();

            // 手动加载预制体（绕过框架大小写问题）
            if (transform.childCount == 0)
            {
                GameObject prefab = Resources.Load<GameObject>("PlayerInfoPanel");
                if (prefab != null)
                {
                    Instantiate(prefab, transform);
                    Debug.Log("手动加载 PlayerInfoPanel 预制体成功");
                }
                else
                {
                    Debug.LogError("无法加载 PlayerInfoPanel 预制体，请确认 Resources/PlayerInfoPanel.prefab 存在");
                    return;
                }
            }

            // 检查组件是否被正确绑定（这些字段由 Designer 文件定义）
            if (closeBtn == null) Debug.LogError("closeBtn 未找到，请检查预制体结构");
            if (idTxt == null) Debug.LogError("idTxt 未找到");
            if (nameTxt == null) Debug.LogError("nameTxt 未找到");
            if (emailTxt == null) Debug.LogError("emailTxt 未找到");
            if (progressTxt == null) Debug.LogError("progressTxt 未找到");

            mAccountModel = LoginApp.AccountModel;
            ShowPlayerInfo();

            // 绑定关闭按钮事件
            if (closeBtn != null)
                closeBtn.onClick.AddListener(() => UIKit.ClosePanel(this));
        }

        void ShowPlayerInfo()
        {
            var player = mAccountModel.GetCurrentAccount();
            if (player == null)
            {
                Debug.Log("玩家数据为空");
                return;
            }

            if (idTxt != null) idTxt.text = $"玩家ID：{player.Value}";
            if (nameTxt != null) nameTxt.text = $"玩家昵称：{player.Name}";
            if (emailTxt != null) emailTxt.text = $"绑定邮箱：{player.Email}";
            if (progressTxt != null) progressTxt.text = $"游戏进度：{player.GameProgress}";
        }

        protected override void OnOpen(IUIData uiData = null) { }
        protected override void OnShow() { }
        protected override void OnHide() { }
        protected override void OnClose() { }
    }
}
