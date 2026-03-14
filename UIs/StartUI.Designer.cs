using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace QFramework.Example
{
	// Generate Id:7d946cfc-1450-42ec-984b-0d8278efeb06
	public partial class StartUI
	{
		public const string Name = "StartUI";
		
		[SerializeField]
		public UnityEngine.UI.Button playgame;
		[SerializeField]
		public UnityEngine.UI.Button login;
		[SerializeField]
		public UnityEngine.UI.Button introduce;
		[SerializeField]
		public UnityEngine.UI.Button playerHeadBtn;
		[SerializeField]
		public UnityEngine.UI.Image playerHead;
		[SerializeField]
		public UnityEngine.UI.Text playerNameTxt;
		[SerializeField]
		public UnityEngine.UI.Button teamfile;
		
		private StartUIData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			playgame = null;
			login = null;
			introduce = null;
			playerHeadBtn = null;
			playerHead = null;
			playerNameTxt = null;
			teamfile = null;
			
			mData = null;
		}
		
		public StartUIData Data
		{
			get
			{
				return mData;
			}
		}
		
		StartUIData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new StartUIData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
