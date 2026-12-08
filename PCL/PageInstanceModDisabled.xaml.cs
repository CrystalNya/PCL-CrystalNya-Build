using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using Microsoft.VisualBasic.CompilerServices;

namespace PCL;

[DesignerGenerated]
public partial class PageInstanceModDisabled : MyPageRight, IComponentConnector
{

	public PageInstanceModDisabled()
	{
		InitializeComponent();
		WireEvents();
	}

	private void BtnDownload_Click(object sender, EventArgs e)
	{
		// 2.14：改为跳转到「版本设置 → 设置」里的组件管理，而不是下载页面
		if (ModMain.FrmInstanceLeft != null)
		{
			if (ModMain.FrmInstanceLeft.ItemMod != null)
			{
				ModMain.FrmInstanceLeft.ItemMod.Checked = false;
			}
			if (ModMain.FrmInstanceLeft.ItemSetup != null)
			{
				ModMain.FrmInstanceLeft.ItemSetup.Checked = true;
			}
		}
		ModMain.FrmMain.PageChange(FormMain.PageType.InstanceSetup, FormMain.PageSubType.SetupLink);
	}

	private void BtnVersion_Click(object sender, EventArgs e)
	{
		ModMain.FrmMain.PageChange(FormMain.PageType.Launch);
		ModMain.FrmMain.PageChange(FormMain.PageType.InstanceSelect);
	}

	public void BtnDownload_Loaded()
	{
		// 2.14：按钮现在指向组件管理，始终显示
		if (BtnDownload.Visibility != Visibility.Visible)
		{
			BtnDownload.Visibility = Visibility.Visible;
			PanMain.TriggerForceResize();
		}
	}
	[CompilerGenerated]
	private void WireEvents()
	{
		if (BtnDownload != null)
		{
			MyButton.ClickEventHandler obj = BtnDownload_Click;
			RoutedEventHandler value2 = (object a0, RoutedEventArgs a1) =>
			{
				BtnDownload_Loaded();
			};
			BtnDownload.Click += obj;
			BtnDownload.Loaded += value2;
		}
		if (BtnVersion != null)
		{
			MyButton.ClickEventHandler obj = BtnVersion_Click;
			BtnVersion.Click += obj;
		}
	}
}
