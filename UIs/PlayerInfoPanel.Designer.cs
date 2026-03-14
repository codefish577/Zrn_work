using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace QFramework.Example
{
	// Generate Id:7c69d2d2-de6c-4b6d-8b7f-9c53fea85b95
	public partial class PlayerInfoPanel
	{
		public const string Name = "PlayerInfoPanel";
		
		[SerializeField]
		public UnityEngine.UI.Text idTxt;
		[SerializeField]
		public UnityEngine.UI.Text nameTxt;
		[SerializeField]
		public UnityEngine.UI.Text emailTxt;
		[SerializeField]
		public UnityEngine.UI.Text progressTxt;
		[SerializeField]
		public UnityEngine.UI.Button closeBtn;
		
		private PlayerInfoPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			idTxt = null;
			nameTxt = null;
			emailTxt = null;
			progressTxt = null;
			closeBtn = null;
			
			mData = null;
		}
		
		public PlayerInfoPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		PlayerInfoPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new PlayerInfoPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
