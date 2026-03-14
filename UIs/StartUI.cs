using DG.Tweening;
using QFramework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Button = UnityEngine.UI.Button;

namespace QFramework.Example
{
    /// <summary>
    /// 简单的悬停检测组件，附加到按钮上用于检测鼠标悬停、按下、抬起等事件。
    /// </summary>
    public class ButtonHoverDetector : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        private System.Action onEnter;
        private System.Action onExit;
        private System.Action onDown;
        private System.Action onUp;
        private bool isPointerDown = false;

        /// <summary>
        /// 初始化事件回调。
        /// </summary>
        /// <param name="enterAction">鼠标进入回调</param>
        /// <param name="exitAction">鼠标退出回调</param>
        /// <param name="downAction">鼠标按下回调（可选）</param>
        /// <param name="upAction">鼠标抬起回调（可选）</param>
        public void Initialize(System.Action enterAction, System.Action exitAction,
                              System.Action downAction = null, System.Action upAction = null)
        {
            onEnter = enterAction;
            onExit = exitAction;
            onDown = downAction;
            onUp = upAction;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!isPointerDown)
            {
                onEnter?.Invoke();
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            onExit?.Invoke();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            isPointerDown = true;
            onDown?.Invoke();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            isPointerDown = false;
            onUp?.Invoke();
        }
    }

    /// <summary>
    /// StartUI 面板的数据类（如需传递数据可扩展）。
    /// </summary>
    public class StartUIData : UIPanelData { }

    /// <summary>
    /// 游戏主界面面板，包含按钮动画、登录状态显示、头像交互等功能。
    /// </summary>
    public partial class StartUI : UIPanel
    {
        #region 可配置字段（Inspector）
        [Header("动画设置")]
        public float slideDistance = 200f;
        public float slideDuration = 0.8f;
        public Ease slideEase = Ease.OutBack;

        [Header("悬停效果")]
        public Color hoverColor = new Color(1.2f, 1.2f, 1.2f);
        public float hoverDuration = 0.2f;

        [Header("点击效果")]
        public float clickScale = 0.98f;
        public float clickDuration = 0.1f;
        #endregion

        #region 私有字段
        // 存储每个按钮的动画数据
        private Dictionary<Button, ButtonData> buttonDataDict = new Dictionary<Button, ButtonData>();
        private AccountModel mAccountModel; // 玩家数据模型
        #endregion

        #region 内部类（按钮数据）
        /// <summary>
        /// 按钮动画状态数据类。
        /// </summary>
        private class ButtonData
        {
            public RectTransform rectTransform;      // 按钮位置
            public Image buttonImage;                // 按钮图片
            public Vector2 originalPosition;         // 原始位置
            public Color originalColor;              // 原始颜色
            public Vector3 originalScale;            // 原始缩放
            public bool isHovering = false;          // 是否正在悬停
            public bool isClicking = false;          // 是否正在点击
        }
        #endregion

        #region 生命周期
        protected override void OnInit(IUIData uiData = null)
        {
            // 手动加载预制体（绕过框架资源名强制小写的问题）
            if (transform.childCount == 0)
            {
                GameObject prefab = Resources.Load<GameObject>("StartUI");
                if (prefab != null)
                {
                    Instantiate(prefab, transform);
                    Debug.Log("手动加载 StartUI 预制体成功");
                }
                else
                {
                    Debug.LogError("无法加载 StartUI 预制体，请确认 Resources/StartUI.prefab 存在");
                }
            }

            Debug.Log("=== StartUI OnInit 开始 ===");
            Debug.Log($"当前场景: {SceneManager.GetActiveScene().name}");

            mData = uiData as StartUIData ?? new StartUIData();
            mAccountModel = LoginApp.AccountModel;
            if (mAccountModel == null)
            {
                Debug.LogError("mAccountModel 为 null，请检查 LoginApp 初始化");
                return;  // 直接返回，避免后续访问报错
            }

            Debug.Log($"mAccountModel.IsLoggedIn: {mAccountModel.IsLoggedIn}");
            Debug.Log($"mAccountModel.CurrentUserName: {mAccountModel.CurrentUserName}");

            InitPlayerUI(); // 初始化玩家UI（登录按钮/头像）

            // 检查按钮引用是否有效
            Debug.Log($"playgame: {playgame != null}");
            Debug.Log($"introduce: {introduce != null}");
            Debug.Log($"teamfile: {teamfile != null}");
            Debug.Log($"login: {login != null}");

            // 为按钮设置动画
            if (playgame != null)
            {
                SetupButtonAnimation(playgame, -slideDistance, 0);
                SetupButtonAnimation(introduce, -slideDistance, 0);
                SetupButtonAnimation(teamfile, -slideDistance, 0);
                SetupButtonAnimation(login, -slideDistance, 0);
            }
        }

        protected override void OnOpen(IUIData uiData = null) { }
        protected override void OnShow() { }
        protected override void OnHide() { }
        protected override void OnClose() { }
        #endregion

        #region 公共方法
        /// <summary>
        /// 刷新UI（例如登录状态变化时调用，重新初始化玩家头像/登录按钮）。
        /// </summary>
        public void RefreshUI()
        {
            InitPlayerUI();
        }
        #endregion

        #region 玩家UI初始化
        /// <summary>
        /// 根据登录状态初始化玩家头像、登录按钮的显隐及事件。
        /// </summary>
        private void InitPlayerUI()
        {
            // 默认隐藏头像和名称
            playerHead.gameObject.SetActive(false);
            playerNameTxt.gameObject.SetActive(false);

            Debug.Log("判断登录是否成功");
            if (mAccountModel.IsLoggedIn)
            {
                // 先移除旧的头像点击事件，避免重复绑定
                playerHeadBtn.onClick.RemoveAllListeners();
                playerHeadBtn.onClick.AddListener(() =>
                {
                    UIKit.OpenPanel<PlayerInfoPanel>();
                });

                Debug.Log("登录成功，头像显示");
                login.gameObject.SetActive(false);          // 隐藏登录按钮
                playerHead.gameObject.SetActive(true);      // 显示头像
                playerNameTxt.gameObject.SetActive(true);   // 显示玩家名
                playerHeadBtn.gameObject.SetActive(true);   // 确保头像按钮激活

                // 获取当前玩家数据并显示名称
                var player = mAccountModel.GetCurrentAccount();
                playerNameTxt.text = player.Name;

                // 再次绑定头像点击事件（注意：原代码绑定了两次，可能导致事件触发两次）
                // 为保持原功能，保留此重复绑定，建议后续优化为只绑定一次。
                playerHeadBtn.onClick.AddListener(() =>
                {
                    UIKit.OpenPanel<PlayerInfoPanel>();
                });
            }
            else
            {
                // 未登录 → 显示登录按钮
                Debug.Log("未登录");
                login.gameObject.SetActive(true);
            }
        }
        #endregion

        #region 按钮动画设置
        /// <summary>
        /// 为指定按钮设置滑入动画，并在动画完成后添加交互事件监听。
        /// </summary>
        /// <param name="button">目标按钮</param>
        /// <param name="startX">起始 X 偏移量</param>
        /// <param name="startY">起始 Y 偏移量</param>
        private void SetupButtonAnimation(Button button, float startX, float startY)
        {
            if (button == null) return;

            ButtonData buttonData = new ButtonData();
            InitializeComponents(button, buttonData);
            if (buttonData.rectTransform == null) return;

            // 保存原始位置
            buttonData.originalPosition = buttonData.rectTransform.anchoredPosition;

            // 设置起始位置
            buttonData.rectTransform.anchoredPosition = new Vector2(
                buttonData.originalPosition.x + startX,
                buttonData.originalPosition.y + startY
            );

            buttonDataDict[button] = buttonData;

            // 播放动画回到原始位置
            buttonData.rectTransform.DOAnchorPos(buttonData.originalPosition, slideDuration)
                .SetEase(slideEase)
                .OnComplete(() =>
                {
                    Debug.Log($"{button.name} 动画完成");
                    SetupEventTriggers(button, buttonData);
                });
        }

        /// <summary>
        /// 初始化按钮的组件数据（RectTransform、Image、原始颜色和缩放）。
        /// </summary>
        private void InitializeComponents(Button button, ButtonData buttonData)
        {
            buttonData.rectTransform = button.GetComponent<RectTransform>();
            buttonData.buttonImage = button.GetComponent<Image>();
            buttonData.originalScale = button.transform.localScale;
            if (buttonData.buttonImage != null)
            {
                buttonData.originalColor = buttonData.buttonImage.color;
            }
        }

        /// <summary>
        /// 为按钮添加悬停、点击等事件监听。
        /// </summary>
        private void SetupEventTriggers(Button button, ButtonData buttonData)
        {
            // 按钮点击事件（实际功能）
            button.onClick.AddListener(() => OnPointerClick(button));

            // 添加自定义悬停检测组件，并绑定事件
            var hoverDetector = button.gameObject.AddComponent<ButtonHoverDetector>();
            hoverDetector.Initialize(
                () => OnPointerEnter(button),
                () => OnPointerExit(button),
                () => OnPointerDown(button),
                () => OnPointerUp(button)
            );
        }
        #endregion

        #region 按钮交互事件处理（悬停、按下、抬起、点击）
        /// <summary>
        /// 鼠标进入按钮时的处理（变亮 + 放大）。
        /// </summary>
        public void OnPointerEnter(Button button)
        {
            if (buttonDataDict.TryGetValue(button, out ButtonData buttonData))
            {
                buttonData.isHovering = true;
                if (!buttonData.isClicking)
                {
                    if (buttonData.buttonImage != null)
                    {
                        buttonData.buttonImage.DOColor(hoverColor, hoverDuration);
                        buttonData.rectTransform.DOScale(1.3f, hoverDuration).SetEase(Ease.OutBack);
                    }
                }
            }
        }

        /// <summary>
        /// 鼠标退出按钮时的处理（恢复原色、原缩放）。
        /// </summary>
        public void OnPointerExit(Button button)
        {
            if (buttonDataDict.TryGetValue(button, out ButtonData buttonData))
            {
                buttonData.isHovering = false;
                if (!buttonData.isClicking)
                {
                    if (buttonData.buttonImage != null)
                    {
                        buttonData.buttonImage.DOColor(buttonData.originalColor, hoverDuration);
                        buttonData.rectTransform.DOScale(buttonData.originalScale, hoverDuration).SetEase(Ease.OutBack);
                    }
                }
            }
        }

        /// <summary>
        /// 鼠标按下时的处理（缩放 + 变色）。
        /// </summary>
        public void OnPointerDown(Button button)
        {
            if (buttonDataDict.TryGetValue(button, out ButtonData buttonData))
            {
                buttonData.isClicking = true;
                if (buttonData.rectTransform != null)
                {
                    buttonData.rectTransform.DOScale(clickScale, clickDuration).SetEase(Ease.OutQuad);
                }
                if (buttonData.buttonImage != null)
                {
                    buttonData.buttonImage.DOColor(Color.white, clickDuration);
                }
                Debug.Log($"{button.name} 按下");
            }
        }

        /// <summary>
        /// 鼠标抬起时的处理（恢复状态）。
        /// </summary>
        public void OnPointerUp(Button button)
        {
            if (buttonDataDict.TryGetValue(button, out ButtonData buttonData))
            {
                buttonData.isClicking = false;

                if (buttonData.rectTransform != null)
                {
                    float targetScale = buttonData.isHovering ? 1.3f : buttonData.originalScale.x;
                    buttonData.rectTransform.DOScale(targetScale, clickDuration).SetEase(Ease.OutQuad);
                }

                if (buttonData.buttonImage != null)
                {
                    Color targetColor = buttonData.isHovering ? hoverColor : buttonData.originalColor;
                    buttonData.buttonImage.DOColor(targetColor, clickDuration);
                }
                Debug.Log($"{button.name} 抬起");
            }
        }

        /// <summary>
        /// 按钮点击时的具体功能逻辑。
        /// </summary>
        public void OnPointerClick(Button button)
        {
            Debug.Log($"{button.name} 被点击！");
            if (button.name == "login")
            {
                Debug.Log("登录界面展开");
                UIKit.OpenPanel("LoginManager", assetBundleName: "loginmanager_prefab");
            }
            if (button.name == "playgame")
            {
                if (mAccountModel.IsLoggedIn)
                {
                    SceneManager.LoadScene(1); // 进入游戏场景
                }
                else
                {
                    Debug.Log("请先登录账号");
                }
            }
        }
        #endregion
    }
}
