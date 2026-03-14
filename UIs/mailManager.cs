using QFramework;
using UnityEngine;
using UnityEngine.UI;

namespace QFramework.Example
{
    /// <summary>
    /// 邮箱验证面板数据（如需传递数据可扩展）
    /// </summary>
    public class mailManagerData : UIPanelData { }

    /// <summary>
    /// 邮箱验证登录/注册面板，处理通过邮箱验证码登录或注册新用户
    /// </summary>
    public partial class mailManager : UIPanel
    {
        private AccountModel mAccountModel;

           // 新用户注册确认按钮
        [SerializeField] private PromptBox promptBox;              // 提示框组件

        #region 生命周期
        protected override void OnInit(IUIData uiData = null)
        {
            mData = uiData as mailManagerData ?? new mailManagerData();
            // 注意：此处初始化架构（保留原逻辑，可能已在 GameEntry 初始化，但为了独立运行保留）
        }

        public void Start()
        {
            Debug.Log("mailManager Start - 初始化架构");
            LoginApp.InitArchitecture();           // 原代码保留，可能存在重复初始化，但功能不变
            mAccountModel = LoginApp.AccountModel;

            // 绑定按钮事件
            sendbtn.onClick.AddListener(GetYzm);
            yesbtn.onClick.AddListener(IsYzm);
        }

        protected override void OnOpen(IUIData uiData = null) { }
        protected override void OnShow() { }
        protected override void OnHide() { }
        protected override void OnClose() { }
        #endregion

        #region 验证码相关
        /// <summary>
        /// 获取验证码按钮点击处理
        /// </summary>
        public void GetYzm()
        {
            Debug.Log("开始发送验证码");
            string email = mail.text;

            if (string.IsNullOrEmpty(email) || !mAccountModel.IsValidEmail(email))
            {
                jg.text = "请输入有效的邮箱地址";
                return;
            }

            bool success = mAccountModel.SendVerificationCode(email);
            jg.text = success ? "验证码已发送" : "发送失败，请重试";
        }

        /// <summary>
        /// 验证验证码按钮点击处理
        /// </summary>
        public void IsYzm()
        {
            string email = mail.text;
            string code = yzm.text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(code))
            {
                jg.text = "请完善信息";
                return;
            }

            int result = mAccountModel.LoginWithEmail(email, code);
            switch (result)
            {
                case 1:
                    jg.text = "验证码错误或已过期";
                    break;

                case 2: // 新用户：显示完善信息面板
                    newworker.gameObject.SetActive(true);
                    // 绑定注册确认按钮（先移除之前的监听避免重复）
                    minibtn.onClick.RemoveAllListeners();
                    minibtn.onClick.AddListener(() =>
                    {
                        var username = username_q.text;
                        var password = password_q.text;
                        if (mAccountModel.Register(username, password, email))
                        {
                            promptBox.ShowBox("注册成功，即将进入游戏！");
                            // 注册成功后自动登录已在 Register 中完成，直接进入游戏
                            // 注意：原代码中注释了 Invoke(nameof(EnterGame), 1.5f)，但为了与登录保持一致，此处可补充
                            Invoke(nameof(EnterGame), 1.5f);
                        }
                        else
                        {
                            promptBox.ShowBox("信息不完善，请重试！");
                        }
                    });
                    break;

                case 3: // 老用户：直接登录
                    if (promptBox == null)
                    {
                        Debug.LogError("promptBox 未绑定");
                    }
                    else
                    {
                        promptBox.ShowBox("验证成功，即将进入游戏！");
                    }
                    Invoke(nameof(EnterGame), 1.5f);
                    break;
            }
        }
        #endregion

        #region 进入游戏
        /// <summary>
        /// 进入游戏主界面（关闭登录面板，打开/刷新 StartUI）
        /// </summary>
        private void EnterGame()
        {
            UIKit.ClosePanel<LoginManager>();

            var startUI = UIKit.GetPanel<StartUI>();
            if (startUI != null)
            {
                startUI.RefreshUI();
            }
            else
            {
                UIKit.OpenPanel<StartUI>();
            }
        }
        #endregion
    }
}
