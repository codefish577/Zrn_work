using QFramework;
using UnityEngine;
using UnityEngine.UI;

namespace QFramework.Example
{
    /// <summary>
    /// 登录管理器面板数据（如需传递数据可扩展）
    /// </summary>
    public class LoginManagerData : UIPanelData { }

    /// <summary>
    /// 登录/注册主面板，负责用户登录、注册及面板切换
    /// </summary>
    public partial class LoginManager : UIPanel
    {
        [SerializeField] private PromptBox promptBox;          // 提示框组件
        private AccountModel accountModel;                      // 账户数据模型

        #region 生命周期
        protected override void OnInit(IUIData uiData = null)
        {
            mData = uiData as LoginManagerData ?? new LoginManagerData();

            // 注意：此处不重复初始化架构，由 GameEntry 负责
            Debug.Log("LoginManager OnInit");

            // 初始显示注册面板，隐藏其他
            registerpanel.gameObject.SetActive(true);
            logingpanel.gameObject.SetActive(false);
            mailManager.gameObject.SetActive(false);

            accountModel = LoginApp.AccountModel;

            // 绑定按钮事件
            registerbtn.onClick.AddListener(OnRegisterButtonClick);
            loginbtn.onClick.AddListener(OnLoginButtonClick);
            selectlogbtn.onClick.AddListener(SelectLogPanel);
            go_register.onClick.AddListener(() => ActImage(registerpanel, logingpanel));
            go_login.onClick.AddListener(SelectLogPanel);
        }

        protected override void OnOpen(IUIData uiData = null) { }
        protected override void OnShow() { }
        protected override void OnHide() { }
        protected override void OnClose() { }
        #endregion

        #region 按钮事件处理
        /// <summary>
        /// 注册按钮点击处理
        /// </summary>
        public void OnRegisterButtonClick()
        {
            
            var username = registerUsername.text;
            var password = registerPassword.text;
            var email = newmail.text;

            bool result = accountModel.Register(username, password, email);

            if (result)
            {
                // 注册成功后自动登录
                bool loginResult = accountModel.Login(username, password);
                if (loginResult)
                {
                    promptBox.ShowBox("注册成功，即将进入游戏！");
                    Invoke(nameof(EnterGame), 1.5f);
                }
                else
                {
                    promptBox.ShowBox("注册成功但自动登录失败，请手动登录");
                }
            }
            else
            {
                if (accountModel.IsEmailExists(email))
                    promptBox.ShowBox("该邮箱已注册，请直接登录！");
                else
                    promptBox.ShowBox("注册失败，请检查输入！");
            }
        }

        /// <summary>
        /// 登录按钮点击处理
        /// </summary>
        public void OnLoginButtonClick()
        {
            var username = loginUsername.text;
            var password = loginPassword.text;

            bool result = accountModel.Login(username, password);

            if (result)
            {
                promptBox.ShowBox("登录成功，即将进入游戏！");
                Invoke(nameof(EnterGame), 1.5f);
            }
            else
            {
                promptBox.ShowBox("用户名或密码错误！");
            }
        }
        #endregion

        #region 界面切换
        /// <summary>
        /// 切换到登录面板（隐藏注册，显示登录）
        /// </summary>
        public void SelectLogPanel()
        {
            registerpanel.gameObject.SetActive(false);
            logingpanel.gameObject.SetActive(true);

            // 重新绑定登录面板按钮事件（避免重复）
            loginbtn.onClick.RemoveAllListeners();
            loginbtn.onClick.AddListener(OnLoginButtonClick);

            forgetbtn.onClick.RemoveAllListeners();
            forgetbtn.onClick.AddListener(SelectForgetPanel);
        }

        /// <summary>
        /// 切换到忘记密码/邮箱验证面板
        /// </summary>
        public void SelectForgetPanel()
        {
            logingpanel.gameObject.SetActive(false);
            mailManager.gameObject.SetActive(true);
        }

        /// <summary>
        /// 切换两个图片（或面板）的显隐
        /// </summary>
        public void ActImage(Image image, Image image1)
        {
            image.gameObject.SetActive(true);
            image1.gameObject.SetActive(false);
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
                startUI.RefreshUI();   // 刷新现有界面（如更新头像状态）
            }
            else
            {
                UIKit.OpenPanel<StartUI>();
            }
        }
        #endregion
    }
}
