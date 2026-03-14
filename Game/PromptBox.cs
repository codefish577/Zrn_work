using UnityEngine;
using QFramework;
using System.Collections;

// 1.请在菜单 编辑器扩展/Namespace Settings 里设置命名空间
// 2.命名空间更改后，生成代码之后，需要把逻辑代码文件（非 Designer）的命名空间手动更改
namespace QFramework.Example
{
	public partial class PromptBox : ViewController
	{
        [Header("显示时间")]
        public float showTime = 1.5f;

        private void Awake()
        {
            // 默认隐藏
            if (promptPanel != null)
                promptPanel.gameObject.SetActive(false);
        }

        /// <summary>
        /// 显示提示信息
        /// </summary>
        public void ShowBox(string message)
        {
            StopAllCoroutines();

            promptText.text = message;
            promptPanel.gameObject.SetActive(true);

            StartCoroutine(HideAfterDelay());
        }

        // 自动隐藏
        private IEnumerator HideAfterDelay()
        {
            yield return new WaitForSeconds(showTime);
            promptPanel.gameObject.SetActive(false);
        }
    }
}
