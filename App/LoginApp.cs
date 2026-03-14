using QFramework;

public class LoginApp : Architecture<LoginApp>
{
    // 方式1：如果基类中有静态 Interface 属性（推荐，请确认后使用）
    // public static AccountModel AccountModel => Interface.GetModel<AccountModel>();

    // 方式2：手动保存实例（如果基类没有 Interface 属性，使用此方式）
    private static LoginApp _instance;
    public static AccountModel AccountModel => _instance?.GetModel<AccountModel>();

    protected override void Init()
    {
        _instance = this;                     // 保存当前实例
        RegisterModel(new AccountModel());    // 注册模型
    }
}