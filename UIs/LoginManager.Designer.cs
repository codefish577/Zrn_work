using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace QFramework.Example
{
	// Generate Id:b2b99d2e-d791-4c5d-970f-b82716f14f08
	public partial class LoginManager
	{
		public const string Name = "LoginManager";
		
		[SerializeField]
		public UnityEngine.UI.Image registerpanel;
		[SerializeField]
		public UnityEngine.UI.InputField registerUsername;
		[SerializeField]
		public UnityEngine.UI.InputField registerPassword;
		[SerializeField]
		public UnityEngine.UI.InputField newmail;
		[SerializeField]
		public UnityEngine.UI.Button registerbtn;
		[SerializeField]
		public UnityEngine.UI.Button selectlogbtn;
		[SerializeField]
		public UnityEngine.UI.Button go_login;
		[SerializeField]
		public UnityEngine.UI.Image logingpanel;
		[SerializeField]
		public UnityEngine.UI.InputField loginUsername;
		[SerializeField]
		public UnityEngine.UI.InputField loginPassword;
		[SerializeField]
		public UnityEngine.UI.Button loginbtn;
		[SerializeField]
		public UnityEngine.UI.Button go_register;
		[SerializeField]
		public UnityEngine.UI.Button forgetbtn;
		[SerializeField]
		public UnityEngine.UI.Image mailManager;
		[SerializeField]
		public UnityEngine.UI.InputField mail;
		[SerializeField]
		public UnityEngine.UI.InputField yzm;
		[SerializeField]
		public UnityEngine.UI.Button sendbtn;
		[SerializeField]
		public UnityEngine.UI.Button yesbtn;
		[SerializeField]
		public UnityEngine.UI.Text jg;
		[SerializeField]
		public UnityEngine.UI.Image newworker;
		[SerializeField]
		public UnityEngine.UI.InputField username_q;
		[SerializeField]
		public UnityEngine.UI.InputField password_q;
		[SerializeField]
		public UnityEngine.UI.Button minibtn;
		
		private LoginManagerData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			registerpanel = null;
			registerUsername = null;
			registerPassword = null;
			newmail = null;
			registerbtn = null;
			selectlogbtn = null;
			go_login = null;
			logingpanel = null;
			loginUsername = null;
			loginPassword = null;
			loginbtn = null;
			go_register = null;
			forgetbtn = null;
			mailManager = null;
			mail = null;
			yzm = null;
			sendbtn = null;
			yesbtn = null;
			jg = null;
			newworker = null;
			username_q = null;
			password_q = null;
			minibtn = null;
			
			mData = null;
		}
		
		public LoginManagerData Data
		{
			get
			{
				return mData;
			}
		}
		
		LoginManagerData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new LoginManagerData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
