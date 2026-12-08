using System;
using System.CodeDom.Compiler;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Markup;
using CrystalNyaCore;
using Microsoft.VisualBasic.CompilerServices;

namespace PCL;

[DesignerGenerated]
public partial class PageSetupSystem : MyPageRight, IComponentConnector
{
	private bool _0024STATIC_0024PageSetupSystem_Loaded_002420211C128135_0024IsLoaded;

	private StaticLocalInitFlag _0024STATIC_0024PageSetupSystem_Loaded_002420211C128135_0024IsLoaded_0024Init;

	public PageSetupSystem()
	{
		Loaded += PageSetupSystem_Loaded;
		InitializeComponent();
		WireEvents();
	}

	private void PageSetupSystem_Loaded(object sender, RoutedEventArgs e)
	{
		PanBack.ScrollToHome();
		if (_0024STATIC_0024PageSetupSystem_Loaded_002420211C128135_0024IsLoaded_0024Init == null)
		{
			Interlocked.CompareExchange(ref _0024STATIC_0024PageSetupSystem_Loaded_002420211C128135_0024IsLoaded_0024Init, new StaticLocalInitFlag(), null);
		}
		bool lockTaken = false;
		try
		{
			Monitor.Enter(_0024STATIC_0024PageSetupSystem_Loaded_002420211C128135_0024IsLoaded_0024Init, ref lockTaken);
			if (_0024STATIC_0024PageSetupSystem_Loaded_002420211C128135_0024IsLoaded_0024Init.State == 0)
			{
				_0024STATIC_0024PageSetupSystem_Loaded_002420211C128135_0024IsLoaded_0024Init.State = 2;
				_0024STATIC_0024PageSetupSystem_Loaded_002420211C128135_0024IsLoaded = false;
			}
			else if (_0024STATIC_0024PageSetupSystem_Loaded_002420211C128135_0024IsLoaded_0024Init.State == 2)
			{
				throw new IncompleteInitialization();
			}
		}
		finally
		{
			_0024STATIC_0024PageSetupSystem_Loaded_002420211C128135_0024IsLoaded_0024Init.State = 1;
			if (lockTaken)
			{
				Monitor.Exit(_0024STATIC_0024PageSetupSystem_Loaded_002420211C128135_0024IsLoaded_0024Init);
			}
		}
		checked
		{
			if (!_0024STATIC_0024PageSetupSystem_Loaded_002420211C128135_0024IsLoaded)
			{
				_0024STATIC_0024PageSetupSystem_Loaded_002420211C128135_0024IsLoaded = true;
				ModAnimation.AniControlEnabled++;
				Reload();
				SliderLoad();
				ModAnimation.AniControlEnabled--;
			}
		}
	}

	public void Reload()
	{
		SettingService.RefreshSettings(this);
	}

	public void Reset()
	{
		try
		{
			SettingService.ResetSettings(this);
			Logger.Info("已初始化启动器页设置", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageSetup\\PageSetupSystem.xaml.vb");
			ModMain.Hint("已初始化启动器页设置！", ModMain.HintType.Green, Log: false);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Error(ex2, "初始化启动器页设置失败", (LogBehavior)3, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageSetup\\PageSetupSystem.xaml.vb");
			ProjectData.ClearProjectError();
		}
		Reload();
	}

	private void SliderLoad()
	{
		SliderDownloadThread.GetHintText = (VB_0024AnonymousDelegate_25<object, object>)((object v) => Operators.AddObject(v, 1));
		SliderDownloadSpeed.GetHintText = (VB_0024AnonymousDelegate_25<object, object>)((object v) =>
		{
			if (Operators.ConditionalCompareObjectLessEqual(v, 14, TextCompare: false))
			{
				return Operators.ConcatenateObject(Operators.MultiplyObject(Operators.AddObject(v, 1), 0.1), " M/s");
			}
			if (Operators.ConditionalCompareObjectLessEqual(v, 31, TextCompare: false))
			{
				return Operators.ConcatenateObject(Operators.MultiplyObject(Operators.SubtractObject(v, 11), 0.5), " M/s");
			}
			return Operators.ConditionalCompareObjectLessEqual(v, 41, TextCompare: false) ? Operators.ConcatenateObject(Operators.SubtractObject(v, 21), " M/s") : "无限制";
		});
		SliderDebugAnim.GetHintText = (VB_0024AnonymousDelegate_25<object, object>)((object v) => (!Operators.ConditionalCompareObjectGreater(v, 29, TextCompare: false)) ? Operators.ConcatenateObject(Operators.AddObject(Operators.DivideObject(v, 10), 0.1), "x") : "关闭");
	}

	private void SliderDownloadThread_PreviewChange(object sender, ModBase.RouteEventArgs e)
	{
		if (SliderDownloadThread.Value >= 100 && !Settings.Get<bool>("HintDownloadThread"))
		{
			Settings.Set("HintDownloadThread", true);
			ModMain.MyMsgBox("如果设置过多的下载线程，可能会导致下载时出现非常严重的卡顿。\r\n一般设置 64 线程即可满足大多数下载需求，除非你知道你在干什么，否则不建议设置更多的线程数！", "警告", "我知道了", "", "", IsWarn: true);
		}
	}

	private void CheckDebugMode_Change()
	{
		if (ModAnimation.AniControlEnabled == 0)
		{
			ModMain.Hint("部分调试信息将在刷新或启动器重启后切换显示！", ModMain.HintType.Blue, Log: false);
		}
	}

	[CompilerGenerated]
	private void WireEvents()
	{
		if (SliderDownloadThread != null)
		{
			MySlider.PreviewChangeEventHandler obj = SliderDownloadThread_PreviewChange;
			SliderDownloadThread.PreviewChange += obj;
		}
		if (CheckDebugMode != null)
		{
			MyCheckBox.ChangeEventHandler obj = (object a0, bool a1) =>
			{
				CheckDebugMode_Change();
			};
			CheckDebugMode.Change += obj;
		}
	}
}
