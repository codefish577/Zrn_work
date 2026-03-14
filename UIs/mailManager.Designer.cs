using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace QFramework.Example
{
	// Generate Id:5f21aa9f-48f6-4c12-97b1-0ea6c4507611
	public partial class mailManager
	{
		public const string Name = "mailManager";
		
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
		
		private mailManagerData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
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
		
		public mailManagerData Data
		{
			get
			{
				return mData;
			}
		}
		
		mailManagerData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new mailManagerData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
