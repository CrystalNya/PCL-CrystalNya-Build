using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using CrystalNyaCore;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using PCLCS;

namespace PCL;

[DesignerGenerated]
public partial class PageInstanceLeft : MyPageLeft, IRefreshable, IComponentConnector
{
	public static ModMinecraft.McInstance Instance = null;

	public FormMain.PageSubType PageID;

	public static RedoableWorker<Java> CurrentJavaWorker = new RedoableWorker<Java>((Func<CancellationToken?, ProgressProvider, Java>)((CancellationToken? c, ProgressProvider p) =>
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return ModJava.SelectOrDownloadJava((OneOf<ValueRange<Version>, ModMinecraft.McInstance>)(Instance), TryFixOrHint: false, c.Value, p);
	}), "CurrentJavaWorker");

	public PageInstanceLeft()
	{
		Loaded += (object a0, RoutedEventArgs a1) =>
		{
			RefreshModDisabled();
		};
		Loaded += (object a0, RoutedEventArgs a1) =>
		{
			ReloadCurrentJava();
		};
		PageID = FormMain.PageSubType.Default;
		InitializeComponent();
		WireEvents();
	}

	public void RefreshModDisabled()
	{
		if ((object)Instance != null && Instance.Modable)
		{
			ItemMod.Visibility = Visibility.Visible;
			ItemModDisabled.Visibility = Visibility.Collapsed;
		}
		else
		{
			ItemMod.Visibility = Visibility.Collapsed;
			ItemModDisabled.Visibility = Visibility.Visible;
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
		if (ID == (FormMain.PageSubType)(-1))
		{
			ID = PageID;
		}
		switch (ID)
		{
		case FormMain.PageSubType.Default:
			if (ModMain.FrmInstanceOverall == null)
			{
				ModMain.FrmInstanceOverall = new PageInstanceOverall();
			}
			return ModMain.FrmInstanceOverall;
		case FormMain.PageSubType.DownloadMod:
			if (ModMain.FrmInstanceMod == null)
			{
				ModMain.FrmInstanceMod = new PageInstanceMod();
			}
			return ModMain.FrmInstanceMod;
		case FormMain.PageSubType.DownloadPack:
			if (ModMain.FrmInstanceModDisabled == null)
			{
				ModMain.FrmInstanceModDisabled = new PageInstanceModDisabled();
			}
			return ModMain.FrmInstanceModDisabled;
		case FormMain.PageSubType.SetupLink:
			if (Information.IsNothing(ModMain.FrmInstanceSetup))
			{
				ModMain.FrmInstanceSetup = new PageInstanceSetup();
			}
			return ModMain.FrmInstanceSetup;
		case FormMain.PageSubType.DownloadDataPack:
			if (ModMain.FrmInstanceExport == null)
			{
				ModMain.FrmInstanceExport = new PageInstanceExport();
			}
			return ModMain.FrmInstanceExport;
		default:
			throw new Exception("未知的版本设置子页面种类：" + Conversions.ToString((int)ID));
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
			try
			{
				PageChangeRun((MyPageRight)PageGet(ID));
				PageID = ID;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Logger.Error(ex2, $"切换分页面失败（ID {ID}）", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceLeft.xaml.vb");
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

	public void Refresh_Click(object sender, EventArgs e)
	{
		Refresh((FormMain.PageSubType)checked((int)Math.Round(ModBase.Val(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(sender, null, "Tag", new object[0], null, null, null))))));
	}

	public void Refresh()
	{
		Refresh(ModMain.FrmMain.PageCurrentSub);
	}

	void IRefreshable.Refresh()
	{
		//ILSpy generated this explicit interface implementation from .override directive in Refresh
		this.Refresh();
	}

	public void Refresh(FormMain.PageSubType SubType)
	{
		switch (SubType)
		{
		case FormMain.PageSubType.DownloadMod:
			PageInstanceMod.Refresh();
			ItemMod.Checked = true;
			break;
		case FormMain.PageSubType.DownloadDataPack:
			if (ModMain.FrmInstanceExport != null)
			{
				ModMain.FrmInstanceExport.RefreshAll();
			}
			ItemExport.Checked = true;
			break;
		}
	}

	public void Reset(object sender, EventArgs e)
	{
		if (ModMain.MyMsgBox("是否要初始化该版本的版本独立设置？该操作不可撤销。", "初始化确认", "确定", "取消", "", IsWarn: true) == 1)
		{
			if (Information.IsNothing(ModMain.FrmInstanceSetup))
			{
				ModMain.FrmInstanceSetup = new PageInstanceSetup();
			}
			ModMain.FrmInstanceSetup.Reset();
			ItemSetup.Checked = true;
		}
	}

	public static void ReloadCurrentJava()
	{
		if (ModAnimation.AniControlEnabled == 0 && (object)Instance != null)
		{
			((RedoableWorkerBase<Java>)(object)CurrentJavaWorker).Start(default(CancellationToken), (ProgressProvider)null);
		}
	}
	[CompilerGenerated]
	private void WireEvents()
	{
		if (ItemOverall != null)
		{
			IMyRadio.CheckEventHandler obj = (object a0, ModBase.RouteEventArgs a1) =>
			{
				PageCheck((FrameworkElement)a0, a1);
			};
			ItemOverall.Check += obj;
		}
		if (ItemSetup != null)
		{
			IMyRadio.CheckEventHandler obj = (object a0, ModBase.RouteEventArgs a1) =>
			{
				PageCheck((FrameworkElement)a0, a1);
			};
			ItemSetup.Check += obj;
		}
		if (ItemMod != null)
		{
			IMyRadio.CheckEventHandler obj = (object a0, ModBase.RouteEventArgs a1) =>
			{
				PageCheck((FrameworkElement)a0, a1);
			};
			ItemMod.Check += obj;
		}
		if (ItemModDisabled != null)
		{
			IMyRadio.CheckEventHandler obj = (object a0, ModBase.RouteEventArgs a1) =>
			{
				PageCheck((FrameworkElement)a0, a1);
			};
			ItemModDisabled.Check += obj;
		}
		if (ItemExport != null)
		{
			IMyRadio.CheckEventHandler obj = (object a0, ModBase.RouteEventArgs a1) =>
			{
				PageCheck((FrameworkElement)a0, a1);
			};
			ItemExport.Check += obj;
		}
	}
}
