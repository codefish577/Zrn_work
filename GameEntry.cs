using QFramework;
using QFramework.Example;
using UnityEngine;

public class GameEntry : MonoBehaviour
{
    private static bool hasInitialized = false;

    private void Awake()
    {
        if (!hasInitialized)
        {
            hasInitialized = true;

            // 确保 ResKit 初始化
            ResMgr.Init();

            // 初始化游戏架构
            LoginApp.InitArchitecture();

            // 让 GameEntry 跨场景不被销毁
            DontDestroyOnLoad(gameObject);

            // 打开主界面 StartUI
            UIKit.OpenPanel<StartUI>();
            // 或者如果你之前用了字符串方式，也可以用：
            // UIKit.OpenPanel("startui");

            Debug.Log("游戏启动，打开 StartUI");
        }
        else
        {
            // 如果已经初始化过，直接销毁重复的实例
            Destroy(gameObject);
        }
    }
}