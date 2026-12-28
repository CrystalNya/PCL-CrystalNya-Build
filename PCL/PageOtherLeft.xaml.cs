using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using CrystalNyaCore;
using Microsoft.VisualBasic.CompilerServices;

namespace PCL;

[DesignerGenerated]
public partial class PageOtherLeft : MyPageLeft, IComponentConnector
{
	private bool IsLoad;

	private bool IsPageSwitched;

	public FormMain.PageSubType PageID;







	private void PageOtherLeft_Loaded(object sender, RoutedEventArgs e)
	{
		bool flag = false;

		if (ItemAbout.Checked && Settings.Get<bool>("UiHiddenOtherAbout"))
		{
			flag = true;
		}
		if (ItemTest.Checked && Settings.Get<bool>("UiHiddenOtherTest"))
		{
			flag = true;
		}
		if (PageSetupUI.HiddenForceShow)
		{
			flag = false;
		}
		if (IsLoad && !flag)
		{
			return;
		}
		IsLoad = true;
		PageSetupUI.HiddenRefresh();
		if (!IsPageSwitched)
		{

			if (!Settings.Get<bool>("UiHiddenOtherAbout"))
			{
				ItemAbout.SetChecked(value: true, user: false, anime: false);
			}
			else
			{
				ItemTest.SetChecked(value: true, user: false, anime: false);
			}
		}
	}

	private void PageOtherLeft_Unloaded(object sender, RoutedEventArgs e)
	{
		IsPageSwitched = false;
	}

	public PageOtherLeft()
	{
		Loaded += PageOtherLeft_Loaded;
		Unloaded += PageOtherLeft_Unloaded;
		IsLoad = false;
		IsPageSwitched = false;
		InitializeComponent();
		WireEvents();
		if (!Settings.Get<bool>("UiHiddenOtherAbout"))
		{
			PageID = FormMain.PageSubType.SetupLink;
		}
		else
		{
			PageID = FormMain.PageSubType.DownloadMod;
		}
	}

	private void PageCheck(FrameworkElement sender, ModBase.RouteEventArgs e)
	{
		if (sender.Tag != null)
		{
			PageChange((FormMain.PageSubType)checked((int)Math.Round(ModBase.Val(RuntimeHelpers.GetObjectValue(sender.Tag)))));
		}
	}

	public object PageGet(FormMain.PageSubType ID = (FormMain.PageSubType)(-1))
	{
		if (ID == (FormMain.PageSubType)(-1) || ID == FormMain.PageSubType.Default)
		{
			ID = PageID;
		}
		switch (ID)
		{

		case FormMain.PageSubType.SetupLink:
			if (ModMain.FrmOtherAbout == null)
			{
				ModMain.FrmOtherAbout = new PageOtherAbout();
			}
			return ModMain.FrmOtherAbout;
		case FormMain.PageSubType.DownloadMod:
			if (ModMain.FrmOtherTest == null)
			{
				ModMain.FrmOtherTest = new PageOtherTest();
			}
			return ModMain.FrmOtherTest;
		default:
			throw new Exception("未知的更多子页面种类：" + Conversions.ToString((int)ID));
		}
	}

	public void PageChange(FormMain.PageSubType ID)
	{
		if (PageID == ID)
		{
			return;
		}
		checked
		{
			ModAnimation.AniControlEnabled++;
			IsPageSwitched = true;
			try
			{
				PageChangeRun((MyPageRight)PageGet(ID));
				PageID = ID;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Logger.Error(ex2, $"切换分页面失败（ID {ID}）", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageOther\\PageOtherLeft.xaml.vb");
				ProjectData.ClearProjectError();
			}
			finally
			{
				ModAnimation.AniControlEnabled--;
			}
		}
	}

	private static void PageChangeRun(MyPageRight Target)
	{
		ModMain.FrmMain.ChangeRightPage(Target);
	}












	[CompilerGenerated]
	private void WireEvents()
	{
		if (ItemAbout != null)
		{
			IMyRadio.CheckEventHandler obj = (object a0, ModBase.RouteEventArgs a1) =>
			{
				PageCheck((FrameworkElement)a0, a1);
			};
			ItemAbout.Check += obj;
		}
		if (ItemTest != null)
		{
			IMyRadio.CheckEventHandler obj = (object a0, ModBase.RouteEventArgs a1) =>
			{
				PageCheck((FrameworkElement)a0, a1);
			};
			ItemTest.Check += obj;
		}
	}
}
