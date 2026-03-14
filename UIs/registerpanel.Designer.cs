using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace QFramework.Example
{
	// Generate Id:39cb59fe-96bf-4ec2-96e4-e4b5d4881f6e
	public partial class registerpanel
	{
		public const string Name = "registerpanel";
		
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
		
		private registerpanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			registerUsername = null;
			registerPassword = null;
			newmail = null;
			registerbtn = null;
			selectlogbtn = null;
			go_login = null;
			
			mData = null;
		}
		
		public registerpanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		registerpanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new registerpanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
