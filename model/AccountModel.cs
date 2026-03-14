using QFramework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using UnityEngine;

/// <summary>
/// 账户数据模型，继承自 QFramework 的 AbstractModel。
/// 负责账户的注册、登录、数据持久化、邮箱验证等功能。
/// </summary>
public class AccountModel : AbstractModel
{
    #region 内部数据结构
    [System.Serializable]
    public class Account
    {
        public string Name;          // 用户名
        public string Password;       // 密码
        public int Value;             // 用户唯一ID
        public string Email;           // 邮箱
        public string GameProgress = "初始关卡"; // 游戏进度
    }

    [System.Serializable]
    public class AccountDataList
    {
        public List<Account> accountDataList = new List<Account>();
    }
    #endregion

    #region 字段与属性
    private static AccountModel instance;
    public static AccountModel Instance => instance;

    public AccountDataList list = new AccountDataList();
    public string CurrentUserName { get; set; }
    public bool IsLoggedIn => !string.IsNullOrEmpty(CurrentUserName);

    // 邮箱验证码缓存（邮箱 -> 验证码）
    private Dictionary<string, string> emailVerificationCodes = new Dictionary<string, string>();
    // 验证码过期时间（邮箱 -> 过期时间）
    private Dictionary<string, DateTime> codeExpiryTimes = new Dictionary<string, DateTime>();
    #endregion

    #region 生命周期
    /// <summary>
    /// 模型初始化，在架构注册后自动调用。
    /// </summary>
    protected override void OnInit()
    {
        instance = this;
        LoadAccountData();
    }
    #endregion

    #region 公共方法（账户操作）
    /// <summary>
    /// 注册新账户。
    /// </summary>
    /// <param name="username">用户名</param>
    /// <param name="password">密码</param>
    /// <param name="email">邮箱（可选）</param>
    /// <returns>注册是否成功</returns>
    public bool Register(string username, string password, string email = "")
    {
        Debug.Log($"=== 注册开始 ===");
        Debug.Log($"用户名: '{username}' (长度: {username?.Length})");
        Debug.Log($"密码: '{password}' (长度: {password?.Length})");
        Debug.Log($"邮箱: '{email}' (长度: {email?.Length})");

        // 基础验证
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            Debug.Log("用户名或密码不能为空");
            return false;
        }
        if (username.Length < 3 || password.Length < 6)
        {
            Debug.Log("用户名至少3位，密码至少6位");
            return false;
        }
        if (IsUsernameExists(username))
        {
            Debug.Log("用户名已存在");
            return false;
        }

        // 邮箱唯一性及格式验证
        if (!string.IsNullOrEmpty(email))
        {
            if (IsEmailExists(email))
            {
                Debug.Log("该邮箱已被注册");
                return false;
            }
            if (!IsValidEmail(email))
            {
                Debug.Log("邮箱格式不正确");
                return false;
            }
        }

        // 创建新账户
        Account newAccount = new Account
        {
            Value = GenerateUniqueId(),
            Email = email,
            Name = username,
            Password = password
        };
        list.accountDataList.Add(newAccount);

        Debug.Log($"注册后账户数量: {list.accountDataList.Count}");
        SaveAccountData();
        Debug.Log($"注册成功: {username}");
        return true;
    }

    /// <summary>
    /// 使用邮箱和验证码登录。
    /// </summary>
    /// <param name="email">邮箱</param>
    /// <param name="verificationCode">验证码</param>
    /// <returns>登录结果状态码：1-验证码错误，2-邮箱未注册，3-成功</returns>
    public int LoginWithEmail(string email, string verificationCode)
    {
        // 验证验证码
        if (!VerifyCode(email, verificationCode))
            return 1;

        var account = FindAccountByEmail(email);
        if (account == null)
        {
            Debug.Log(email + "不存在");
            return 2;
        }

        // 执行登录
        Login(account.Name, account.Password);
        return 3;
    }

    /// <summary>
    /// 用户名密码登录。
    /// </summary>
    /// <param name="username">用户名</param>
    /// <param name="password">密码</param>
    /// <returns>登录是否成功</returns>
    public bool Login(string username, string password)
    {
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            Debug.Log("用户名或密码不能为空");
            return false;
        }

        Account account = FindAccountByUsername(username);
        if (account != null && account.Password == password)
        {
            CurrentUserName = username;
            Debug.Log($"登录成功: {username}");
            return true;
        }
        else
        {
            Debug.Log("用户名或密码错误");
            return false;
        }
    }

    /// <summary>
    /// 获取当前登录的账户信息。
    /// </summary>
    /// <returns>当前账户对象，若未登录则返回 null</returns>
    public Account GetCurrentAccount()
    {
        if (string.IsNullOrEmpty(CurrentUserName)) return null;
        return FindAccountByUsername(CurrentUserName);
    }
    #endregion

    #region 公共方法（邮箱验证码）
    /// <summary>
    /// 发送邮箱验证码。
    /// </summary>
    /// <param name="email">目标邮箱</param>
    /// <returns>是否发送成功</returns>
    public bool SendVerificationCode(string email)
    {
        if (string.IsNullOrEmpty(email) || !IsValidEmail(email))
        {
            Debug.Log("邮箱格式不正确");
            return false;
        }

        // 生成6位验证码
        string code = UnityEngine.Random.Range(100000, 999999).ToString();
        Debug.Log("生成的验证码: " + code);

        // 保存验证码及过期时间（5分钟）
        emailVerificationCodes[email] = code;
        codeExpiryTimes[email] = DateTime.Now.AddMinutes(5);

        bool sendSuccess = SendEmail(email, "邮箱验证码", $"您的验证码是: {code}，有效期5分钟");
        if (sendSuccess)
        {
            Debug.Log($"验证码已发送到: {email}");
            return true;
        }
        else
        {
            Debug.Log("邮件发送失败，清除验证码记录");
            emailVerificationCodes.Remove(email);
            codeExpiryTimes.Remove(email);
            return false;
        }
    }

    /// <summary>
    /// 验证邮箱验证码是否正确且未过期。
    /// </summary>
    /// <param name="email">邮箱</param>
    /// <param name="code">验证码</param>
    /// <returns>验证是否通过</returns>
    public bool VerifyCode(string email, string code)
    {
        if (!emailVerificationCodes.ContainsKey(email) || !codeExpiryTimes.ContainsKey(email))
        {
            Debug.Log("请先获取验证码");
            return false;
        }

        if (DateTime.Now > codeExpiryTimes[email])
        {
            emailVerificationCodes.Remove(email);
            codeExpiryTimes.Remove(email);
            Debug.Log("验证码已过期，请重新获取");
            return false;
        }

        if (emailVerificationCodes[email] == code)
        {
            // 验证成功，清除已使用的验证码
            emailVerificationCodes.Remove(email);
            codeExpiryTimes.Remove(email);
            return true;
        }
        else
        {
            Debug.Log("验证码错误");
            return false;
        }
    }
    #endregion

    #region 私有辅助方法
    /// <summary>
    /// 生成一个唯一的六位随机ID（100000-999999）。
    /// </summary>
    /// <returns>唯一ID</returns>
    private int GenerateUniqueId()
    {
        const int min = 100000;
        const int max = 999999;
        int newId;
        bool isUnique;
        do
        {
            newId = UnityEngine.Random.Range(min, max + 1);
            isUnique = !list.accountDataList.Any(a => a.Value == newId);
        } while (!isUnique);
        return newId;
    }

    /// <summary>
    /// 通过用户名查找账户。
    /// </summary>
    /// <param name="username">用户名</param>
    /// <returns>账户对象，未找到返回 null</returns>
    private Account FindAccountByUsername(string username)
    {
        return list.accountDataList.FirstOrDefault(a => a.Name == username);
    }

    /// <summary>
    /// 通过邮箱查找账户（不区分大小写）。
    /// </summary>
    /// <param name="email">邮箱</param>
    /// <returns>账户对象，未找到返回 null</returns>
    private Account FindAccountByEmail(string email)
    {
        if (string.IsNullOrEmpty(email)) return null;
        return list.accountDataList.FirstOrDefault(a => string.Equals(a.Email, email, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// 检查用户名是否已存在。
    /// </summary>
    /// <param name="username">用户名</param>
    /// <returns>存在返回 true</returns>
    public bool IsUsernameExists(string username)
    {
        return FindAccountByUsername(username) != null;
    }

    /// <summary>
    /// 检查邮箱是否已被注册。
    /// </summary>
    /// <param name="email">邮箱</param>
    /// <returns>已注册返回 true</returns>
    public bool IsEmailExists(string email)
    {
        return FindAccountByEmail(email) != null;
    }

    /// <summary>
    /// 验证邮箱格式是否有效。
    /// </summary>
    /// <param name="email">邮箱</param>
    /// <returns>有效返回 true</returns>
    public bool IsValidEmail(string email)
    {
        try
        {
            var addr = new MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 发送邮件（使用QQ邮箱SMTP）。
    /// </summary>
    /// <param name="toEmail">收件人邮箱</param>
    /// <param name="title">邮件标题</param>
    /// <param name="body">邮件正文</param>
    /// <returns>发送是否成功</returns>
    private bool SendEmail(string toEmail, string title, string body)
    {
        const string smtpServer = "smtp.qq.com";
        const int smtpPort = 587;
        const string smtpUser = "3446560248@qq.com";
        const string smtpPassword = "yrdkzytrpfhrchig";

        MailMessage mail = new MailMessage();
        mail.From = new MailAddress(smtpUser);
        mail.To.Add(toEmail);
        mail.Subject = title;
        mail.Body = body;

        SmtpClient client = new SmtpClient
        {
            Host = smtpServer,
            Port = smtpPort,
            EnableSsl = true,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(smtpUser, smtpPassword),
            Timeout = 20000
        };

        try
        {
            client.Send(mail);
            Debug.Log("邮件发送成功！");
            return true;
        }
        catch (SmtpException ex) when (ex.Message.Contains("Response format is wrong"))
        {
            // 某些情况下响应格式错误但邮件已发送，视为成功
            Debug.LogWarning("SMTP响应格式异常，但邮件可能已发送成功。验证码: " + body);
            Debug.Log("实际测试：邮件已成功发送到邮箱，此错误可忽略");
            return true;
        }
        catch (SmtpException ex)
        {
            Debug.LogError("邮件发送失败: " + ex.Message);
            return false;
        }
        catch (Exception ex)
        {
            Debug.LogError("邮件发送出现异常: " + ex.Message);
            return false;
        }
    }
    #endregion

    #region 数据持久化
    /// <summary>
    /// 从 StreamingAssets 加载账户数据。
    /// </summary>
    private void LoadAccountData()
    {
        string filepath = Application.streamingAssetsPath + "/playermanager.json";
        if (File.Exists(filepath))
        {
            string jsonData = File.ReadAllText(filepath);
            list = JsonUtility.FromJson<AccountDataList>(jsonData);
            Debug.Log($"从文件加载账户数据: {filepath}");
            Debug.Log($"已存在的JSON数据: {jsonData}");
        }
        else
        {
            Debug.Log("未找到保存的数据，使用空列表");
        }
    }

    /// <summary>
    /// 保存账户数据到 StreamingAssets。
    /// </summary>
    private void SaveAccountData()
    {
        Debug.Log("执行保存数据操作");
        string jsonData = JsonUtility.ToJson(list, true);
        Debug.Log($"要保存的JSON数据: {jsonData}");
        string filepath = Application.streamingAssetsPath + "/playermanager.json";
        if (!Directory.Exists(Application.streamingAssetsPath))
        {
            Directory.CreateDirectory(Application.streamingAssetsPath);
        }
        File.WriteAllText(filepath, jsonData);
    }
    #endregion

    // 以下方法为兼容旧代码保留，内部实现已使用新方法
    [Obsolete("请使用 FindAccountByUsername 或 FindAccountByEmail")]
    private Account FindAccount(string username) => FindAccountByUsername(username);

    [Obsolete("请使用 FindAccountByEmail")]
    private Account FindAccount_qq(string mail) => FindAccountByEmail(mail);

    [Obsolete("请使用 IsEmailExists")]
    public bool IsqqExists(string mail) => IsEmailExists(mail);
}
