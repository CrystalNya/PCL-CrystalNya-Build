using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using CrystalNyaCore;
using Microsoft.VisualBasic.CompilerServices;

namespace PCL;

[DesignerGenerated]
public partial class PageDownloadLeft : MyPageLeft, IRefreshable, IComponentConnector
{
	public FormMain.PageSubType PageID;

	public PageDownloadLeft()
	{
		PageID = FormMain.PageSubType.Default;
		InitializeComponent();
		WireEvents();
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
			if (ModMain.FrmDownloadInstall == null)
			{
				ModMain.FrmDownloadInstall = new PageDownloadInstall();
			}
			return ModMain.FrmDownloadInstall;
		case FormMain.PageSubType.DownloadMod:
			if (ModMain.FrmDownloadMod == null)
			{
				ModMain.FrmDownloadMod = new PageDownloadMod();
			}
			return ModMain.FrmDownloadMod;
		case FormMain.PageSubType.DownloadPack:
			if (ModMain.FrmDownloadPack == null)
			{
				ModMain.FrmDownloadPack = new PageDownloadPack();
			}
			return ModMain.FrmDownloadPack;
		case FormMain.PageSubType.DownloadResourcePack:
			if (ModMain.FrmDownloadResourcePack == null)
			{
				ModMain.FrmDownloadResourcePack = new PageDownloadResourcePack();
			}
			return ModMain.FrmDownloadResourcePack;
		case FormMain.PageSubType.DownloadShader:
			if (ModMain.FrmDownloadShader == null)
			{
				ModMain.FrmDownloadShader = new PageDownloadShader();
			}
			return ModMain.FrmDownloadShader;
		case FormMain.PageSubType.DownloadDataPack:
			if (ModMain.FrmDownloadDataPack == null)
			{
				ModMain.FrmDownloadDataPack = new PageDownloadDataPack();
			}
			return ModMain.FrmDownloadDataPack;
		default:
			throw new Exception("未知的下载子页面种类：" + Conversions.ToString((int)ID));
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
				Logger.Error(ex2, $"切换分页面失败（ID {ID}）", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageDownload\\PageDownloadLeft.xaml.vb");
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
		// 2.14 特性：左侧列表回到顶部，避免首项「原版游戏 / 社区资源」被滚动切掉
		if (PanScroll != null)
		{
			PanScroll.ScrollToVerticalOffset(0.0);
		}
			Logger.Info($"[左栏偏移] Offset={PanScroll.VerticalOffset:0.##} 内容高={PanScroll.ScrollableHeight:0.##} 视口={PanScroll.ViewportHeight:0.##}", (LogBehavior)0, "PageDownloadLeft");
		ResourceProject.Cache.Clear();
		ResourceVersion.ProjectFilesCache.Clear();
		switch (SubType)
		{
		case FormMain.PageSubType.Default:
			ModDownload.DlClientListLoader.Start(null, IsForceRestart: true);
			ModDownload.DlOptiFineListLoader.Start(null, IsForceRestart: true);
			ModDownload.DlForgeListLoader.Start(null, IsForceRestart: true);
			ModDownload.DlNeoForgeListLoader.Start(null, IsForceRestart: true);
			ModDownload.DlLiteLoaderListLoader.Start(null, IsForceRestart: true);
			ModDownload.DlFabricListLoader.Start(null, IsForceRestart: true);
			ModDownload.DlFabricApiLoader.Start(null, IsForceRestart: true);
			ModDownload.DlOptiFabricLoader.Start(null, IsForceRestart: true);
			ItemInstall.Checked = true;
			break;
		case FormMain.PageSubType.DownloadMod:
			if (ModMain.FrmDownloadMod != null)
			{
				ModMain.FrmDownloadMod.Content.Storage = new ResourceSearcher.SearchResult();
				ModMain.FrmDownloadMod.Content.Page = 0;
				ModMain.FrmDownloadMod.PageLoaderRestart();
			}
			ItemMod.Checked = true;
			break;
		case FormMain.PageSubType.DownloadPack:
			if (ModMain.FrmDownloadPack != null)
			{
				ModMain.FrmDownloadPack.Content.Storage = new ResourceSearcher.SearchResult();
				ModMain.FrmDownloadPack.Content.Page = 0;
				ModMain.FrmDownloadPack.PageLoaderRestart();
			}
			ItemPack.Checked = true;
			break;
		case FormMain.PageSubType.DownloadResourcePack:
			if (ModMain.FrmDownloadResourcePack != null)
			{
				ModMain.FrmDownloadResourcePack.Content.Storage = new ResourceSearcher.SearchResult();
				ModMain.FrmDownloadResourcePack.Content.Page = 0;
				ModMain.FrmDownloadResourcePack.PageLoaderRestart();
			}
			ItemResourcePack.Checked = true;
			break;
		case FormMain.PageSubType.DownloadShader:
			if (ModMain.FrmDownloadShader != null)
			{
				ModMain.FrmDownloadShader.Content.Storage = new ResourceSearcher.SearchResult();
				ModMain.FrmDownloadShader.Content.Page = 0;
				ModMain.FrmDownloadShader.PageLoaderRestart();
			}
			ItemShader.Checked = true;
			break;
		case FormMain.PageSubType.DownloadDataPack:
			if (ModMain.FrmDownloadDataPack != null)
			{
				ModMain.FrmDownloadDataPack.Content.Storage = new ResourceSearcher.SearchResult();
				ModMain.FrmDownloadDataPack.Content.Page = 0;
				ModMain.FrmDownloadDataPack.PageLoaderRestart();
			}
			ItemDataPack.Checked = true;
			break;
		}
		ModMain.Hint("正在刷新……", ModMain.HintType.Blue, Log: false);
	}

	private void ItemInstall_Click(object sender, MouseButtonEventArgs e)
	{
		if (ItemInstall.Checked)
		{
			ModMain.FrmDownloadInstall.ExitSelectPage();
		}
	}
	[CompilerGenerated]
	private void WireEvents()
	{
		if (ItemInstall != null)
		{
			IMyRadio.CheckEventHandler obj = (object a0, ModBase.RouteEventArgs a1) =>
			{
				PageCheck((FrameworkElement)a0, a1);
			};
			ItemInstall.Check += obj;
			MyListItem.ClickEventHandler obj2 = ItemInstall_Click;
			ItemInstall.Click += obj2;
		}
		if (ItemMod != null)
		{
			IMyRadio.CheckEventHandler obj = (object a0, ModBase.RouteEventArgs a1) =>
			{
				PageCheck((FrameworkElement)a0, a1);
			};
			ItemMod.Check += obj;
		}
		if (ItemPack != null)
		{
			IMyRadio.CheckEventHandler obj = (object a0, ModBase.RouteEventArgs a1) =>
			{
				PageCheck((FrameworkElement)a0, a1);
			};
			ItemPack.Check += obj;
		}
		if (ItemDataPack != null)
		{
			IMyRadio.CheckEventHandler obj = (object a0, ModBase.RouteEventArgs a1) =>
			{
				PageCheck((FrameworkElement)a0, a1);
			};
			ItemDataPack.Check += obj;
		}
		if (ItemResourcePack != null)
		{
			IMyRadio.CheckEventHandler obj = (object a0, ModBase.RouteEventArgs a1) =>
			{
				PageCheck((FrameworkElement)a0, a1);
			};
			ItemResourcePack.Check += obj;
		}
		if (ItemShader != null)
		{
			IMyRadio.CheckEventHandler obj = (object a0, ModBase.RouteEventArgs a1) =>
			{
				PageCheck((FrameworkElement)a0, a1);
			};
			ItemShader.Check += obj;
		}
	}
}
