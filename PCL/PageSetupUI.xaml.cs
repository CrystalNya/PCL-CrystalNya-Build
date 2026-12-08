using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using CrystalNyaCore;
using CrystalNyaCore.Extensions;
using CrystalNyaCore.Wpf;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace PCL;

[DesignerGenerated]
public partial class PageSetupUI : MyPageRight, IComponentConnector
{
	private static bool _HiddenForceShow = false;

	private bool _0024STATIC_0024PageSetupUI_Loaded_002420211C128135_0024Reloaded;

	private StaticLocalInitFlag _0024STATIC_0024PageSetupUI_Loaded_002420211C128135_0024Reloaded_0024Init;

	public static bool HiddenForceShow
	{
		get
		{
			return _HiddenForceShow;
		}
		set
		{
			_HiddenForceShow = value;
			HiddenRefresh();
		}
	}







	public PageSetupUI()
	{
		Loaded += PageSetupUI_Loaded;
		Loaded += (object a0, RoutedEventArgs a1) =>
		{
			HiddenRefresh();
		};
		InitializeComponent();
		WireEvents();
	}

	private void PageSetupUI_Loaded(object sender, RoutedEventArgs e)
	{
		PanBack.ScrollToHome();

		checked
		{
			ModAnimation.AniControlEnabled++;
			Refresh();
			ModAnimation.AniControlEnabled--;
			if (_0024STATIC_0024PageSetupUI_Loaded_002420211C128135_0024Reloaded_0024Init == null)
			{
				Interlocked.CompareExchange(ref _0024STATIC_0024PageSetupUI_Loaded_002420211C128135_0024Reloaded_0024Init, new StaticLocalInitFlag(), null);
			}
			bool lockTaken = false;
			try
			{
				Monitor.Enter(_0024STATIC_0024PageSetupUI_Loaded_002420211C128135_0024Reloaded_0024Init, ref lockTaken);
				if (_0024STATIC_0024PageSetupUI_Loaded_002420211C128135_0024Reloaded_0024Init.State == 0)
				{
					_0024STATIC_0024PageSetupUI_Loaded_002420211C128135_0024Reloaded_0024Init.State = 2;
					_0024STATIC_0024PageSetupUI_Loaded_002420211C128135_0024Reloaded = false;
				}
				else if (_0024STATIC_0024PageSetupUI_Loaded_002420211C128135_0024Reloaded_0024Init.State == 2)
				{
					throw new IncompleteInitialization();
				}
			}
			finally
			{
				_0024STATIC_0024PageSetupUI_Loaded_002420211C128135_0024Reloaded_0024Init.State = 1;
				if (lockTaken)
				{
					Monitor.Exit(_0024STATIC_0024PageSetupUI_Loaded_002420211C128135_0024Reloaded_0024Init);
				}
			}
			if (!_0024STATIC_0024PageSetupUI_Loaded_002420211C128135_0024Reloaded)
			{
				_0024STATIC_0024PageSetupUI_Loaded_002420211C128135_0024Reloaded = true;
				SliderLoad();
			}
		}
	}

	public void Refresh()
	{
		try
		{
			SettingService.RefreshSettings(this);
			BackgroundRefresh(IsHint: false, Refresh: false);
			CheckLogoLeft.Visibility = ((!RadioLogoType0.Checked) ? Visibility.Collapsed : Visibility.Visible);
			PanLogoText.Visibility = ((!RadioLogoType2.Checked) ? Visibility.Collapsed : Visibility.Visible);
			PanLogoChange.Visibility = ((!RadioLogoType3.Checked) ? Visibility.Collapsed : Visibility.Visible);
			MusicRefreshUI();
			OnMainPageTypeChanged();
		}
		catch (NullReferenceException ex)
		{
			ProjectData.SetProjectError(ex);
			NullReferenceException ex2 = ex;
			Logger.Error((Exception)ex2, "个性化设置项存在异常，已被自动重置", (LogBehavior)3, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageSetup\\PageSetupUI.xaml.vb");
			Reset();
			ProjectData.ClearProjectError();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			Logger.Error(ex4, "重载个性化设置时出错", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageSetup\\PageSetupUI.xaml.vb");
			ProjectData.ClearProjectError();
		}
	}

	public void Reset()
	{
		try
		{
			SettingService.ResetSettings(this);
			Logger.Info("已初始化个性化设置！", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageSetup\\PageSetupUI.xaml.vb");
			ModMain.Hint("已初始化个性化设置", ModMain.HintType.Green, Log: false);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Error(ex2, "初始化个性化设置失败", (LogBehavior)3, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageSetup\\PageSetupUI.xaml.vb");
			ProjectData.ClearProjectError();
		}
		Refresh();
	}

	private void BtnUIBgOpen_Click(object sender, EventArgs e)
	{
		ModBase.OpenExplorer(Paths.Base + "PCL\\Pictures\\");
	}

	private void BtnBackgroundRefresh_Click(object sender, EventArgs e)
	{
		BackgroundRefresh(IsHint: true, Refresh: true);
	}

	public void BackgroundRefreshUI(bool Show, int Count)
	{
		if (!Information.IsNothing(PanBackgroundOpacity))
		{
			if (Show)
			{
				PanBackgroundOpacity.Visibility = Visibility.Visible;
				PanBackgroundBlur.Visibility = Visibility.Visible;
				PanBackgroundSuit.Visibility = Visibility.Visible;
				BtnBackgroundClear.Visibility = Visibility.Visible;
				CardBackground.Title = "背景图片（" + Conversions.ToString(Count) + " 张）";
			}
			else
			{
				PanBackgroundOpacity.Visibility = Visibility.Collapsed;
				PanBackgroundBlur.Visibility = Visibility.Collapsed;
				PanBackgroundSuit.Visibility = Visibility.Collapsed;
				BtnBackgroundClear.Visibility = Visibility.Collapsed;
				CardBackground.Title = "背景图片";
			}
			CardBackground.TriggerForceResize();
		}
	}

	private void BtnBackgroundClear_Click(object sender, EventArgs e)
	{
		if (ModMain.MyMsgBox("即将删除背景图片文件夹中的所有文件。\r\n此操作不可撤销，是否确定？", "警告", "确定", "取消", "", IsWarn: true) == 1)
		{
			DirectoryUtils.Delete(Paths.Base + "PCL\\Pictures", false);
			BackgroundRefresh(IsHint: false, Refresh: true);
			ModMain.Hint("背景图片已清空！", ModMain.HintType.Green);
		}
	}

	public static void BackgroundRefresh(bool IsHint, bool Refresh)
	{
		try
		{
			DirectoryUtils.Create(Paths.Base + "PCL\\Pictures\\");
			List<string> list = new List<string>();
			foreach (string item in DirectoryUtils.EnumerateFiles(Paths.Base + "PCL\\Pictures\\", true, "*"))
			{
				string extension = PathUtils.GetExtension(item);
				if (Operators.CompareString(extension, "ini", TextCompare: false) != 0 && Operators.CompareString(extension, "db", TextCompare: false) != 0)
				{
					list.Add(item);
				}
			}
			if (!list.Any())
			{
				if (Refresh)
				{
					if (ModMain.FrmMain.ImgBack.Visibility == Visibility.Collapsed)
					{
						if (IsHint)
						{
							ModMain.Hint("未检测到可用背景图片！", ModMain.HintType.Red);
						}
					}
					else
					{
						ModMain.FrmMain.ImgBack.Visibility = Visibility.Collapsed;
						if (IsHint)
						{
							ModMain.Hint("背景图片已清除！", ModMain.HintType.Green);
						}
					}
				}
				if (!Information.IsNothing(ModMain.FrmSetupUI))
				{
					ModMain.FrmSetupUI.BackgroundRefreshUI(Show: false, 0);
				}
				return;
			}
			if (Refresh)
			{
				string text = ModBase.RandomOne(list);
				try
				{
					Logger.Info($"加载背景图片：{text}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageSetup\\PageSetupUI.xaml.vb");
					ModMain.FrmMain.ImgBack.Background = (ImageBrush)new MyBitmap(text);
					ModMain.FrmMain.ImgBack.Visibility = Visibility.Visible;
					ModMain.FrmMain.UpdateBackgroundAndTitleBar();
					if (IsHint)
					{
						ModMain.Hint("背景图片已刷新：" + PathUtils.GetLastPart(text), ModMain.HintType.Green, Log: false);
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					if (ex2.Message.Contains("参数无效"))
					{
						Logger.Error(string.Format("刷新背景图片失败，该图片文件可能并非标准格式。{0}你可以尝试使用画图打开该文件并重新保存，这会让图片变为标准格式。{1}文件：{2}", "\r\n", "\r\n", text), (LogBehavior)3, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageSetup\\PageSetupUI.xaml.vb");
					}
					else
					{
						Logger.Error(ex2, $"刷新背景图片失败（{text}）", (LogBehavior)3, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageSetup\\PageSetupUI.xaml.vb");
					}
					ProjectData.ClearProjectError();
				}
			}
			if (!Information.IsNothing(ModMain.FrmSetupUI))
			{
				ModMain.FrmSetupUI.BackgroundRefreshUI(Show: true, list.Count);
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			Logger.Error(ex4, "刷新背景图片时出现未知错误", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageSetup\\PageSetupUI.xaml.vb");
			ProjectData.ClearProjectError();
		}
	}

	private void BtnLogoChange_Click(object sender, EventArgs e)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		string text = Dialogs.SelectFile("选择图片", false, (string)null, (OneOf<IEnumerable<ValueTuple<string[], string>>, string>?)OneOf<IEnumerable<(string[], string)>, string>.FromT1((IEnumerable<(string[], string)>)new (string[], string)[1] { (new string[5] { "png", "jpg", "jpeg", "gif", "webp" }, "常用图片文件") })).FirstOrDefault();
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string text2 = Paths.Base + "PCL\\Logo.png";
		try
		{
			FileUtils.Copy(text, text2);
			ModMain.FrmMain.ImageTitleLogo.Source = null;
			ModMain.FrmMain.ImageTitleLogo.Source = text2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (ex2.Message.Contains("参数无效"))
			{
				Logger.Error(string.Format("改变标题栏图片失败，该图片文件可能并非标准格式。{0}你可以尝试使用画图打开该文件并重新保存，这会让图片变为标准格式。{1}文件：{2}", "\r\n", "\r\n", text2), (LogBehavior)3, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageSetup\\PageSetupUI.xaml.vb");
			}
			else
			{
				Logger.Error(ex2, "设置标题栏图片失败", (LogBehavior)3, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageSetup\\PageSetupUI.xaml.vb");
			}
			ModMain.FrmMain.ImageTitleLogo.Source = null;
			ProjectData.ClearProjectError();
		}
	}

	private void RadioLogoType3_Check(object sender, ModBase.RouteEventArgs e)
	{
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		if (ModAnimation.AniControlEnabled != 0 || !e.RaiseByMouse)
		{
			return;
		}
		while (true)
		{
			string text = Paths.Base + "PCL\\Logo.png";
			if (FileUtils.Exists(text))
			{
				try
				{
					ModMain.FrmMain.ImageTitleLogo.Source = null;
					ModMain.FrmMain.ImageTitleLogo.Source = text;
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					if (ex2.Message.Contains("参数无效"))
					{
						Logger.Error(string.Format("改变标题栏图片失败，该图片文件可能并非标准格式。{0}你可以尝试使用画图打开该文件并重新保存，这会让图片变为标准格式。{1}文件：{2}", "\r\n", "\r\n", text), (LogBehavior)3, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageSetup\\PageSetupUI.xaml.vb");
					}
					else
					{
						Logger.Error(ex2, "调整标题栏图片失败", (LogBehavior)3, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageSetup\\PageSetupUI.xaml.vb");
					}
					ModMain.FrmMain.ImageTitleLogo.Source = null;
					e.Handled = true;
					try
					{
						FileUtils.Delete(text, false);
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						Logger.Error(ex4, "清理错误的标题栏图片失败", (LogBehavior)3, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageSetup\\PageSetupUI.xaml.vb");
						ProjectData.ClearProjectError();
					}
					ProjectData.ClearProjectError();
					return;
				}
			}
			string text2 = Dialogs.SelectFile("选择图片", false, (string)null, (OneOf<IEnumerable<ValueTuple<string[], string>>, string>?)OneOf<IEnumerable<(string[], string)>, string>.FromT1((IEnumerable<(string[], string)>)new (string[], string)[1] { (new string[5] { "png", "jpeg", "jpg", "gif", "webp" }, "常用图片文件") })).FirstOrDefault();
			if (string.IsNullOrEmpty(text2))
			{
				break;
			}
			try
			{
				FileUtils.Copy(text2, text);
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				Logger.Error(ex6, "复制标题栏图片失败", (LogBehavior)3, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageSetup\\PageSetupUI.xaml.vb");
				ProjectData.ClearProjectError();
				return;
			}
		}
		ModMain.FrmMain.ImageTitleLogo.Source = null;
		e.Handled = true;
	}

	private void BtnLogoDelete_Click(object sender, EventArgs e)
	{
		try
		{
			FileUtils.Delete(Paths.Base + "PCL\\Logo.png", false);
			RadioLogoType1.SetChecked(value: true, user: true);
			ModMain.Hint("标题栏图片已清空！", ModMain.HintType.Green);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Error(ex2, "清空标题栏图片失败", (LogBehavior)3, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageSetup\\PageSetupUI.xaml.vb");
			ProjectData.ClearProjectError();
		}
	}

	private void BtnMusicOpen_Click(object sender, EventArgs e)
	{
		ModBase.OpenExplorer(Paths.Base + "PCL\\Musics\\");
	}

	private void BtnMusicRefresh_Click(object sender, EventArgs e)
	{
		ModMusic.MusicRefreshPlay(ShowHint: true);
	}

	public void MusicRefreshUI()
	{
		if (PanBackgroundOpacity == null)
		{
			return;
		}
		if (ModMusic.MusicAllList.Any())
		{
			PanMusicVolume.Visibility = Visibility.Visible;
			PanMusicDetail.Visibility = Visibility.Visible;
			BtnMusicClear.Visibility = Visibility.Visible;
			CardMusic.Title = "背景音乐（" + Conversions.ToString(DirectoryUtils.EnumerateFiles(Paths.Base + "PCL\\Musics\\", true, "*").Count((string f) => !new string[7] { "ini", "jpg", "txt", "cfg", "lrc", "db", "png" }.Contains(PathUtils.GetExtension(f)))) + " 首）";
		}
		else
		{
			PanMusicVolume.Visibility = Visibility.Collapsed;
			PanMusicDetail.Visibility = Visibility.Collapsed;
			BtnMusicClear.Visibility = Visibility.Collapsed;
			CardMusic.Title = "背景音乐";
		}
		CardMusic.TriggerForceResize();
	}

	private void BtnMusicClear_Click(object sender, EventArgs e)
	{
		if (ModMain.MyMsgBox("即将删除背景音乐文件夹中的所有文件。\r\n此操作不可撤销，是否确定？", "警告", "确定", "取消", "", IsWarn: true) != 1)
		{
			return;
		}
		ModBase.RunInThread(() =>
		{
			ModMain.Hint("正在删除背景音乐……");
			ModMusic.MusicNAudio = null;
			ModMusic.MusicWaitingList = new List<string>();
			ModMusic.MusicAllList = new List<string>();
			Thread.Sleep(200);
			try
			{
				DirectoryUtils.Delete(Paths.Base + "PCL\\Musics", false);
				ModMain.Hint("背景音乐已删除！", ModMain.HintType.Green);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Logger.Error(ex2, "删除背景音乐失败", (LogBehavior)3, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageSetup\\PageSetupUI.xaml.vb");
				ProjectData.ClearProjectError();
			}
			try
			{
				DirectoryUtils.Create(Paths.Base + "PCL\\Musics\\");
				ModBase.RunInUi(() =>
				{
					ModMusic.MusicRefreshPlay(ShowHint: false);
				});
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				Logger.Error(ex4, "重建背景音乐文件夹失败", (LogBehavior)3, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageSetup\\PageSetupUI.xaml.vb");
				ProjectData.ClearProjectError();
			}
		});
	}

	private void CheckMusicStart_Change()
	{
		if (ModAnimation.AniControlEnabled == 0 && CheckMusicStart.Checked)
		{
			CheckMusicStop.Checked = false;
		}
	}

	private void CheckMusicStop_Change()
	{
		if (ModAnimation.AniControlEnabled == 0 && CheckMusicStop.Checked)
		{
			CheckMusicStart.Checked = false;
		}
	}

	private void BtnCustomFile_Click(object sender, EventArgs e)
	{
		try
		{
			if (!FileUtils.Exists(Paths.Base + "PCL\\Custom.xaml") || ModMain.MyMsgBox("当前已存在布局文件，继续生成教学文件将会覆盖现有布局文件！", "覆盖确认", "继续", "取消", "", IsWarn: true) != 2)
			{
				ModBase.ExtractResources(Paths.Base + "PCL\\Custom.xaml", "Custom");
				ModMain.Hint("教学文件已生成！", ModMain.HintType.Green);
				ModBase.OpenExplorer(Paths.Base + "PCL\\Custom.xaml");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Error(ex2, "生成教学文件失败", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageSetup\\PageSetupUI.xaml.vb");
			ProjectData.ClearProjectError();
		}
	}

	private void BtnCustomRefresh_Click()
	{
		ModMain.FrmLaunchRight.ForceRefresh();
		ModMain.Hint("已刷新主页！", ModMain.HintType.Green);
	}

	private void BtnCustomTutorial_Click(object sender, EventArgs e)
	{
		ModMain.MyMsgBox("1. 点击 生成教学文件 按钮，这会在 PCL 文件夹下生成 Custom.xaml 布局文件。\r\n2. 使用记事本等工具打开这个文件并进行修改，修改完记得保存。\r\n3. 点击 刷新主页 按钮，查看主页现在长啥样了。\r\n\r\n你可以在生成教学文件后直接刷新主页，对照着进行修改，更有助于理解。\r\n直接将主页文件拖进 PCL 窗口也可以快捷加载。", "主页自定义教程");
	}

	public static void OnMainPageTypeChanged()
	{
		if (ModMain.FrmSetupUI != null)
		{
			switch (Settings.Get<int>("UiCustomType"))
			{
			case 0:
				ModMain.FrmSetupUI.PanCustomPreset.Visibility = Visibility.Collapsed;
				ModMain.FrmSetupUI.PanCustomLocal.Visibility = Visibility.Collapsed;
				ModMain.FrmSetupUI.PanCustomNet.Visibility = Visibility.Collapsed;
				ModMain.FrmSetupUI.HintCustom.Visibility = Visibility.Collapsed;
				ModMain.FrmSetupUI.HintCustomWarn.Visibility = Visibility.Collapsed;
				break;
			case 1:
				ModMain.FrmSetupUI.PanCustomPreset.Visibility = Visibility.Collapsed;
				ModMain.FrmSetupUI.PanCustomLocal.Visibility = Visibility.Visible;
				ModMain.FrmSetupUI.PanCustomNet.Visibility = Visibility.Collapsed;
				ModMain.FrmSetupUI.HintCustom.Visibility = Visibility.Visible;
				ModMain.FrmSetupUI.HintCustomWarn.Visibility = (Settings.Get<bool>("HintCustomWarn") ? Visibility.Collapsed : Visibility.Visible);
				ModMain.FrmSetupUI.HintCustom.Text = string.Format("从 PCL 文件夹下的 Custom.xaml 读取主页内容。{0}你可以手动编辑该文件，向主页添加文本、图片、常用网站、快捷启动等功能。", "\r\n");
				CustomEventService.SetEventType(ModMain.FrmSetupUI.HintCustom, CustomEvent.EventType.None);
				break;
			case 2:
				ModMain.FrmSetupUI.PanCustomPreset.Visibility = Visibility.Collapsed;
				ModMain.FrmSetupUI.PanCustomLocal.Visibility = Visibility.Collapsed;
				ModMain.FrmSetupUI.PanCustomNet.Visibility = Visibility.Visible;
				ModMain.FrmSetupUI.HintCustom.Visibility = Visibility.Visible;
				ModMain.FrmSetupUI.HintCustomWarn.Visibility = (Settings.Get<bool>("HintCustomWarn") ? Visibility.Collapsed : Visibility.Visible);
				ModMain.FrmSetupUI.HintCustom.Text = string.Format("从指定网址联网获取主页内容。服主也可以用于动态更新服务器公告。", "\r\n");
				// 2.14：按需求去掉这条提示上跳到原作者仓库（GitHub Discussions 投稿页）的链接，提示条不再可点击
				break;
			case 3:
				ModMain.FrmSetupUI.PanCustomPreset.Visibility = Visibility.Visible;
				ModMain.FrmSetupUI.PanCustomLocal.Visibility = Visibility.Collapsed;
				ModMain.FrmSetupUI.PanCustomNet.Visibility = Visibility.Collapsed;
				ModMain.FrmSetupUI.HintCustom.Visibility = Visibility.Collapsed;
				ModMain.FrmSetupUI.HintCustomWarn.Visibility = Visibility.Collapsed;
				break;
			}
			ModMain.FrmSetupUI.CardCustom.TriggerForceResize();
		}
	}


	private void HSL_Change()
	{
		if (ModAnimation.AniControlEnabled == 0 && SliderLauncherSat != null && SliderLauncherSat.IsLoaded)
		{
			ModSecret.ThemeRefresh();
		}
	}

	public static void HiddenRefresh()
	{
		if (ModMain.FrmMain.PanTitleSelect == null || !ModMain.FrmMain.PanTitleSelect.IsLoaded)
		{
			return;
		}
		checked
		{
			try
			{
				if (!HiddenForceShow && Settings.Get<bool>("UiHiddenPageDownload") && Settings.Get<bool>("UiHiddenPageSetup") && Settings.Get<bool>("UiHiddenPageOther"))
				{
					ModMain.FrmMain.PanTitleSelect.Visibility = Visibility.Collapsed;
				}
				else
				{
					ModMain.FrmMain.PanTitleSelect.Visibility = Visibility.Visible;
					ModMain.FrmMain.BtnTitleSelect1.Visibility = ((!HiddenForceShow && Settings.Get<bool>("UiHiddenPageDownload")) ? Visibility.Collapsed : Visibility.Visible);
					ModMain.FrmMain.BtnTitleSelect3.Visibility = ((!HiddenForceShow && Settings.Get<bool>("UiHiddenPageSetup")) ? Visibility.Collapsed : Visibility.Visible);
					ModMain.FrmMain.BtnTitleSelect4.Visibility = ((!HiddenForceShow && Settings.Get<bool>("UiHiddenPageOther")) ? Visibility.Collapsed : Visibility.Visible);
				}
				ModMain.FrmLaunchLeft.RefreshButtonsUI();
				if (ModMain.FrmSetupUI != null)
				{
					ModMain.FrmSetupUI.CardSwitch.Visibility = ((!HiddenForceShow && Settings.Get<bool>("UiHiddenFunctionHidden")) ? Visibility.Collapsed : Visibility.Visible);
				}
				if (ModMain.FrmSetupLeft != null)
				{
					ModMain.FrmSetupLeft.ItemLaunch.Visibility = ((!HiddenForceShow && Settings.Get<bool>("UiHiddenSetupLaunch")) ? Visibility.Collapsed : Visibility.Visible);
					ModMain.FrmSetupLeft.ItemUI.Visibility = ((!HiddenForceShow && Settings.Get<bool>("UiHiddenSetupUi")) ? Visibility.Collapsed : Visibility.Visible);
					ModMain.FrmSetupLeft.ItemSystem.Visibility = ((!HiddenForceShow && Settings.Get<bool>("UiHiddenSetupSystem")) ? Visibility.Collapsed : Visibility.Visible);
				}
				int num2 = 0;

				if (!Settings.Get<bool>("UiHiddenOtherAbout"))
				{
					num2++;
				}
				if (!Settings.Get<bool>("UiHiddenOtherTest"))
				{
					num2++;
				}


				if (ModMain.FrmOtherLeft != null)
				{



					ModMain.FrmOtherLeft.ItemAbout.Visibility = ((!HiddenForceShow && Settings.Get<bool>("UiHiddenOtherAbout")) ? Visibility.Collapsed : Visibility.Visible);
					ModMain.FrmOtherLeft.ItemTest.Visibility = ((!HiddenForceShow && Settings.Get<bool>("UiHiddenOtherTest")) ? Visibility.Collapsed : Visibility.Visible);
					ModMain.FrmOtherLeft.PanItem.Visibility = ((num2 < 2 && !HiddenForceShow) ? Visibility.Collapsed : Visibility.Visible);
				}
				if (num2 == 1 && !HiddenForceShow)
				{
					if (!Settings.Get<bool>("UiHiddenOtherAbout"))
					{
						ModMain.FrmMain.BtnTitleSelect4.Text = "关于";
					}
					else
					{
						ModMain.FrmMain.BtnTitleSelect4.Text = "百宝箱";
					}
				}
				else
				{
					ModMain.FrmMain.BtnTitleSelect4.Text = "更多";
				}
				if (ModMain.FrmMain.PageCurrent == FormMain.PageType.InstanceSelect)
				{
					ModMain.FrmSelectRight.BtnEmptyDownload_Loaded();
				}
				if (ModMain.FrmMain.PageCurrent == FormMain.PageType.Launch)
				{
					ModMain.FrmLaunchLeft.RefreshButtonsUI();
				}
				if (ModMain.FrmMain.PageCurrent == FormMain.PageType.InstanceSetup && ModMain.FrmInstanceModDisabled != null)
				{
					ModMain.FrmInstanceModDisabled.BtnDownload_Loaded();
				}
				if (ModMain.FrmSetupUI != null)
				{
					ModMain.FrmSetupUI.CardSwitch.Title = (HiddenForceShow ? "功能隐藏（已暂时关闭，按 F12 以重新启用）" : "功能隐藏");
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Logger.Error(ex2, "刷新功能隐藏项目失败", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageSetup\\PageSetupUI.xaml.vb");
				ProjectData.ClearProjectError();
			}
		}
	}

	private void HiddenSetupMain()
	{
		if (CheckHiddenPageSetup.Checked)
		{
			CheckHiddenSetupLaunch.Checked = true;
			CheckHiddenSetupSystem.Checked = true;
			CheckHiddenSetupUI.Checked = true;
		}
		else if (Settings.Get<bool>("UiHiddenSetupLaunch") && Settings.Get<bool>("UiHiddenSetupUi") && Settings.Get<bool>("UiHiddenSetupSystem"))
		{
			CheckHiddenSetupLaunch.Checked = false;
			CheckHiddenSetupSystem.Checked = false;
			CheckHiddenSetupUI.Checked = false;
		}
	}

	private void HiddenOtherMain()
	{
		if (CheckHiddenPageOther.Checked)
		{
			CheckHiddenOtherAbout.Checked = true;
			CheckHiddenOtherTest.Checked = true;



		}
		else if (Settings.Get<bool>("UiHiddenOtherAbout") && Settings.Get<bool>("UiHiddenOtherTest"))
		{
			CheckHiddenOtherAbout.Checked = false;
			CheckHiddenOtherTest.Checked = false;



		}
	}

	private void HiddenOtherSub(object sender, bool user)
	{
		if (Settings.Get<bool>("UiHiddenOtherAbout") && Settings.Get<bool>("UiHiddenOtherTest"))
		{
			CheckHiddenPageOther.Checked = true;
		}
		else
		{
			CheckHiddenPageOther.Checked = false;
		}

	}

	private void HiddenOtherNet(object sender, bool user)
	{
		if (user && Settings.Get<bool>("UiHiddenOtherAbout") && Settings.Get<bool>("UiHiddenOtherTest"))
		{
			CheckHiddenOtherAbout.Checked = false;
			CheckHiddenOtherTest.Checked = false;

		}
	}

	private void HiddenHint(object sender, bool user)
	{
		if (Conversions.ToBoolean(ModAnimation.AniControlEnabled == 0 && Conversions.ToBoolean(NewLateBinding.LateGet(sender, null, "Checked", new object[0], null, null, null))))
		{
			ModMain.Hint("按 F12 即可暂时关闭功能隐藏设置。千万别忘了，要不然设置就改不回来了……");
		}
	}

	private void SliderLoad()
	{
		SliderMusicVolume.GetHintText = (VB_0024AnonymousDelegate_25<object, object>)((object v) => Operators.ConcatenateObject(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Operators.MultiplyObject(v, 0.1) }, null, null, null), "%"));
		SliderLauncherTransparent.GetHintText = (VB_0024AnonymousDelegate_25<object, object>)((object v) => Operators.ConcatenateObject(NewLateBinding.LateGet(null, typeof(Math), "Round", new object[1] { Operators.AddObject(40, Operators.MultiplyObject(v, 0.1)) }, null, null, null), "%"));
		SliderLauncherHue.GetHintText = (VB_0024AnonymousDelegate_25<object, object>)((object v) => Operators.ConcatenateObject(v, "°"));
		SliderLauncherSat.GetHintText = (VB_0024AnonymousDelegate_25<object, object>)((object v) => Operators.ConcatenateObject(v, "%"));
		checked
		{
			SliderLauncherDelta.GetHintText = (VB_0024AnonymousDelegate_26<int, string>)((int Value) =>
			{
				if (Value > 90)
				{
					return "+" + Conversions.ToString(Value - 90);
				}
				return (Value == 90) ? Conversions.ToString(0) : Conversions.ToString(Value - 90);
			});
			SliderLauncherLight.GetHintText = (VB_0024AnonymousDelegate_26<int, string>)((int Value) =>
			{
				if (Value > 20)
				{
					return "+" + Conversions.ToString(Value - 20);
				}
				return (Value == 20) ? Conversions.ToString(0) : Conversions.ToString(Value - 20);
			});
			SliderBackgroundOpacity.GetHintText = (VB_0024AnonymousDelegate_25<object, object>)((object v) => Operators.ConcatenateObject(NewLateBinding.LateGet(null, typeof(Math), "Round", new object[1] { Operators.MultiplyObject(v, 0.1) }, null, null, null), "%"));
			SliderBackgroundBlur.GetHintText = (VB_0024AnonymousDelegate_25<object, object>)((object v) => Operators.ConcatenateObject(v, " 像素"));
		}
	}
	[CompilerGenerated]
	private void WireEvents()
	{
		if (SliderLauncherHue != null)
		{
			MySlider.ChangeEventHandler obj = (object a0, bool a1) =>
			{
				HSL_Change();
			};
			SliderLauncherHue.Change += obj;
		}
		if (SliderLauncherDelta != null)
		{
			MySlider.ChangeEventHandler obj = (object a0, bool a1) =>
			{
				HSL_Change();
			};
			SliderLauncherDelta.Change += obj;
		}
		if (SliderLauncherSat != null)
		{
			MySlider.ChangeEventHandler obj = (object a0, bool a1) =>
			{
				HSL_Change();
			};
			SliderLauncherSat.Change += obj;
		}
		if (SliderLauncherLight != null)
		{
			MySlider.ChangeEventHandler obj = (object a0, bool a1) =>
			{
				HSL_Change();
			};
			SliderLauncherLight.Change += obj;
		}
		if (BtnBackgroundOpen != null)
		{
			MyButton.ClickEventHandler obj = BtnUIBgOpen_Click;
			BtnBackgroundOpen.Click += obj;
		}
		if (BtnBackgroundRefresh != null)
		{
			MyButton.ClickEventHandler obj = BtnBackgroundRefresh_Click;
			BtnBackgroundRefresh.Click += obj;
		}
		if (BtnBackgroundClear != null)
		{
			MyButton.ClickEventHandler obj = BtnBackgroundClear_Click;
			BtnBackgroundClear.Click += obj;
		}
		if (CheckMusicStart != null)
		{
			MyCheckBox.ChangeEventHandler obj = (object a0, bool a1) =>
			{
				CheckMusicStart_Change();
			};
			CheckMusicStart.Change += obj;
		}
		if (CheckMusicStop != null)
		{
			MyCheckBox.ChangeEventHandler obj = (object a0, bool a1) =>
			{
				CheckMusicStop_Change();
			};
			CheckMusicStop.Change += obj;
		}
		if (BtnMusicOpen != null)
		{
			MyButton.ClickEventHandler obj = BtnMusicOpen_Click;
			BtnMusicOpen.Click += obj;
		}
		if (BtnMusicRefresh != null)
		{
			MyButton.ClickEventHandler obj = BtnMusicRefresh_Click;
			BtnMusicRefresh.Click += obj;
		}
		if (BtnMusicClear != null)
		{
			MyButton.ClickEventHandler obj = BtnMusicClear_Click;
			BtnMusicClear.Click += obj;
		}
		if (RadioLogoType3 != null)
		{
			MyRadioBox.PreviewCheckEventHandler obj = RadioLogoType3_Check;
			RadioLogoType3.PreviewCheck += obj;
		}
		if (BtnLogoChange != null)
		{
			MyButton.ClickEventHandler obj = BtnLogoChange_Click;
			BtnLogoChange.Click += obj;
		}
		if (BtnLogoDelete != null)
		{
			MyButton.ClickEventHandler obj = BtnLogoDelete_Click;
			BtnLogoDelete.Click += obj;
		}
		if (BtnCustomRefresh != null)
		{
			MyButton.ClickEventHandler obj = (object a0, MouseButtonEventArgs a1) =>
			{
				BtnCustomRefresh_Click();
			};
			BtnCustomRefresh.Click += obj;
		}
		if (BtnCustomFile != null)
		{
			MyButton.ClickEventHandler obj = BtnCustomFile_Click;
			BtnCustomFile.Click += obj;
		}
		if (BtnCustomTutorial != null)
		{
			MyButton.ClickEventHandler obj = BtnCustomTutorial_Click;
			BtnCustomTutorial.Click += obj;
		}
		if (CheckHiddenPageSetup != null)
		{
			MyCheckBox.ChangeEventHandler obj = (object a0, bool a1) =>
			{
				HiddenSetupMain();
			};
			CheckHiddenPageSetup.Change += obj;
			MyCheckBox.ChangeEventHandler obj2 = HiddenHint;
			CheckHiddenPageSetup.Change += obj2;
		}
		if (CheckHiddenPageOther != null)
		{
			MyCheckBox.ChangeEventHandler obj = (object a0, bool a1) =>
			{
				HiddenOtherMain();
			};
			CheckHiddenPageOther.Change += obj;
		}
		if (CheckHiddenSetupUI != null)
		{
			CheckHiddenSetupUI.Change += HiddenHint;
		}
		if (CheckHiddenOtherAbout != null)
		{
			MyCheckBox.ChangeEventHandler obj = HiddenOtherSub;
			CheckHiddenOtherAbout.Change += obj;
		}
		if (CheckHiddenOtherTest != null)
		{
			MyCheckBox.ChangeEventHandler obj = HiddenOtherSub;
			CheckHiddenOtherTest.Change += obj;
		}
		if (CheckHiddenFunctionHidden != null)
		{
			MyCheckBox.ChangeEventHandler obj = HiddenHint;
			CheckHiddenFunctionHidden.Change += obj;
		}
	}
}
