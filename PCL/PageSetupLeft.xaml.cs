using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using CrystalNyaCore;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace PCL;

[DesignerGenerated]
public partial class PageSetupLeft : MyPageLeft, IComponentConnector
{
	private bool IsLoad;

	private bool IsPageSwitched;

	private PageSetupModPresets _modPresets;
	private PageSetupAccounts _accounts;

	public FormMain.PageSubType PageID;

	private void PageSetupLeft_Loaded(object sender, RoutedEventArgs e)
	{
		bool flag = false;
		if (ItemLaunch.Checked && Settings.Get<bool>("UiHiddenSetupLaunch"))
		{
			flag = true;
		}
		if (ItemUI.Checked && Settings.Get<bool>("UiHiddenSetupUi"))
		{
			flag = true;
		}
		if (ItemSystem.Checked && Settings.Get<bool>("UiHiddenSetupSystem"))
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
			GetFirstVisiblePage().Item.SetChecked(value: true, user: false, anime: false);
		}
	}

	private void PageOtherLeft_Unloaded(object sender, RoutedEventArgs e)
	{
		IsPageSwitched = false;
	}

	public PageSetupLeft()
	{
		Loaded += PageSetupLeft_Loaded;
		Unloaded += PageOtherLeft_Unloaded;
		IsLoad = false;
		IsPageSwitched = false;
		InitializeComponent();
		var preferred = GetFirstVisiblePage();
		PageID = preferred.Id;
		preferred.Item.SetChecked(value: true, user: false, anime: false);
		WireEvents();
	}

	private (MyListItem Item, FormMain.PageSubType Id) GetFirstVisiblePage()
	{
		if (PageSetupUI.HiddenForceShow || !Settings.Get<bool>("UiHiddenSetupLaunch"))
		{
			return (ItemLaunch, FormMain.PageSubType.SetupLaunch);
		}
		if (!Settings.Get<bool>("UiHiddenSetupUi"))
		{
			return (ItemUI, FormMain.PageSubType.SetupUI);
		}
		if (!Settings.Get<bool>("UiHiddenSetupSystem"))
		{
			return (ItemSystem, FormMain.PageSubType.SetupSystem);
		}
		return (ItemModPresets, FormMain.PageSubType.SetupModPresets);
	}

	private void PageCheck(MyListItem sender, EventArgs e)
	{
		if (sender.Tag != null)
		{
			var id = (FormMain.PageSubType)checked((int)Math.Round(ModBase.Val(RuntimeHelpers.GetObjectValue(sender.Tag))));
			if (ModMain.FrmMain?.PageCurrent?.Page != FormMain.PageType.Setup)
			{
				// FormMain will attach both pages after selecting the requested sidebar item.
				PageID = id;
				IsPageSwitched = true;
				return;
			}
			PageChange(id);
		}
	}

	public object PageGet(FormMain.PageSubType ID = (FormMain.PageSubType)(-1))
	{
		if (ID == (FormMain.PageSubType)(-1))
		{
			ID = PageID;
		}
		switch (ID)
		{
		case FormMain.PageSubType.Default:
			if (ModMain.FrmSetupLaunch == null)
			{
				ModMain.FrmSetupLaunch = new PageSetupLaunch();
			}
			return ModMain.FrmSetupLaunch;
		case FormMain.PageSubType.DownloadMod:
			if (ModMain.FrmSetupUI == null)
			{
				ModMain.FrmSetupUI = new PageSetupUI();
			}
			return ModMain.FrmSetupUI;
		case FormMain.PageSubType.DownloadPack:
			if (ModMain.FrmSetupSystem == null)
			{
				ModMain.FrmSetupSystem = new PageSetupSystem();
			}
			return ModMain.FrmSetupSystem;
		case FormMain.PageSubType.SetupModPresets:
			return _modPresets ??= new PageSetupModPresets();
		case FormMain.PageSubType.SetupAccounts:
			return _accounts ??= new PageSetupAccounts();
		default:
			throw new Exception("未知的设置子页面种类：" + Conversions.ToString((int)ID));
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
				Logger.Error(ex2, $"切换分页面失败（ID {ID}）", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageSetup\\PageSetupLeft.xaml.vb");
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

	public void Reset(object sender, EventArgs e)
	{
		double num = ModBase.Val(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(sender, null, "Tag", new object[0], null, null, null)));
		if (num == 0.0)
		{
			if (ModMain.MyMsgBox("是否要初始化 启动 页面的所有设置？该操作不可撤销。", "初始化确认", "确定", "取消", "", IsWarn: true) == 1)
			{
				if (Information.IsNothing(ModMain.FrmSetupLaunch))
				{
					ModMain.FrmSetupLaunch = new PageSetupLaunch();
				}
				ModMain.FrmSetupLaunch.Reset();
				ItemLaunch.Checked = true;
			}
		}
		else if (num == 2.0)
		{
			if (ModMain.MyMsgBox("是否要初始化 个性化 页面的所有设置？该操作不可撤销。\r\n（背景图片与音乐、主页等外部文件不会被删除）", "初始化确认", "确定", "取消", "", IsWarn: true) == 1)
			{
				if (Information.IsNothing(ModMain.FrmSetupUI))
				{
					ModMain.FrmSetupUI = new PageSetupUI();
				}
				ModMain.FrmSetupUI.Reset();
				ItemUI.Checked = true;
			}
		}
		else if (num == 3.0)
		{
			if (ModMain.MyMsgBox("是否要初始化 其他 页面的所有设置？该操作不可撤销。", "初始化确认", "确定", "取消", "", IsWarn: true) == 1)
			{
				if (Information.IsNothing(ModMain.FrmSetupSystem))
				{
					ModMain.FrmSetupSystem = new PageSetupSystem();
				}
				ModMain.FrmSetupSystem.Reset();
				ItemSystem.Checked = true;
			}
		}
	}
	[CompilerGenerated]
	private void WireEvents()
	{
		if (ItemLaunch != null)
		{
			IMyRadio.CheckEventHandler obj = (object a0, ModBase.RouteEventArgs a1) =>
			{
				PageCheck((MyListItem)a0, a1);
			};
			ItemLaunch.Check += obj;
		}
		if (ItemUI != null)
		{
			IMyRadio.CheckEventHandler obj = (object a0, ModBase.RouteEventArgs a1) =>
			{
				PageCheck((MyListItem)a0, a1);
			};
			ItemUI.Check += obj;
		}
		if (ItemSystem != null)
		{
			IMyRadio.CheckEventHandler obj = (object a0, ModBase.RouteEventArgs a1) =>
			{
				PageCheck((MyListItem)a0, a1);
			};
			ItemSystem.Check += obj;
		}
		ItemModPresets.Check += (sender, args) => PageCheck((MyListItem)sender, args);
		ItemAccounts.Check += (sender, args) => PageCheck((MyListItem)sender, args);
	}
}
