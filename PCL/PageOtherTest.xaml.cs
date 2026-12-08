using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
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
using PCL.My;

namespace PCL;

[DesignerGenerated]
public partial class PageOtherTest : MyPageRight, IComponentConnector
{
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	private struct PrivilegeToken
	{
		public int PrivilegeCount;

		public long Luid;

		public int Attributes;
	}

	[Serializable]
	[CompilerGenerated]
	internal new sealed class _Closure_0024__
	{
		public static readonly _Closure_0024__ _0024I;

		public static Action<ModLoader.LoaderBase> _0024IR9_002D2;

		public static Action _0024I13_002D1;

		public static Action _0024I13_002D0;

		public static Action _0024I15_002D0;

		public static Action<string> _0024I15_002D2;

		public static Action _0024I15_002D3;

		public static Action _0024I15_002D1;

		public static Action _0024I16_002D0;

		public static Func<string, bool> _0024I29_002D0;

		public static MyButton.ClickEventHandler _0024IR37_002D3;

		public static MyButton.ClickEventHandler _0024IR45_002D5;

		static _Closure_0024__()
		{
			_0024I = new _Closure_0024__();
		}

		internal void _Lambda_0024__R9_002D2(ModLoader.LoaderBase a0)
		{
			DownloadState((ModLoader.LoaderCombo<int>)a0);
		}

		internal void _Lambda_0024__13_002D0()
		{
			while (true)
			{
				ModBase.RunInUi((_0024I13_002D1 == null) ? (_0024I13_002D1 = checked(() =>
				{
					if (ModMain.FrmMain.Top < 0.0 - ModMain.FrmMain.Height)
					{
						ModMain.FrmMain.Top = MyWpfExtension.Computer.Screen.Bounds.Height + 49;
					}
					if (ModMain.FrmMain.Top > (double)(MyWpfExtension.Computer.Screen.Bounds.Height + 50))
					{
						ModMain.FrmMain.Top = 0.0 - ModMain.FrmMain.Height + 1.0;
					}
					if (ModMain.FrmMain.Left < 0.0 - ModMain.FrmMain.Width)
					{
						ModMain.FrmMain.Left = MyWpfExtension.Computer.Screen.Bounds.Width + 49;
					}
					if (ModMain.FrmMain.Left > (double)(MyWpfExtension.Computer.Screen.Bounds.Width + 50))
					{
						ModMain.FrmMain.Left = 0.0 - ModMain.FrmMain.Width + 1.0;
					}
				})) : _0024I13_002D1);
				Thread.Sleep(10);
			}
		}

		internal void _Lambda_0024__13_002D1()
		{
			checked
			{
				if (ModMain.FrmMain.Top < 0.0 - ModMain.FrmMain.Height)
				{
					ModMain.FrmMain.Top = MyWpfExtension.Computer.Screen.Bounds.Height + 49;
				}
				if (ModMain.FrmMain.Top > (double)(MyWpfExtension.Computer.Screen.Bounds.Height + 50))
				{
					ModMain.FrmMain.Top = 0.0 - ModMain.FrmMain.Height + 1.0;
				}
				if (ModMain.FrmMain.Left < 0.0 - ModMain.FrmMain.Width)
				{
					ModMain.FrmMain.Left = MyWpfExtension.Computer.Screen.Bounds.Width + 49;
				}
				if (ModMain.FrmMain.Left > (double)(MyWpfExtension.Computer.Screen.Bounds.Width + 50))
				{
					ModMain.FrmMain.Left = 0.0 - ModMain.FrmMain.Width + 1.0;
				}
			}
		}

		internal void _Lambda_0024__15_002D0()
		{
			PageOtherTest frmOtherTest = ModMain.FrmOtherTest;
			if (frmOtherTest != null)
			{
				MyButton btnClear = frmOtherTest.BtnClear;
				if (btnClear != null && btnClear.IsLoaded)
				{
					ModMain.FrmOtherTest.BtnClear.IsEnabled = false;
				}
			}
		}

		internal void _Lambda_0024__15_002D1()
		{
			try
			{
				if (ModWatcher.HasRunningMinecraft || ModLaunch.McLaunchLoader.State == ModBase.LoadState.Loading)
				{
					ModMain.Hint("请先关闭所有运行中的游戏！");
					return;
				}
				if (ModNet.HasDownloadingTask())
				{
					ModMain.Hint("请在所有下载任务完成后再来清理吧！");
					return;
				}
				if (!ModMinecraft.McFolderList.Any())
				{
					ModMinecraft.McFolderListLoader.Start();
				}
				if (Operators.CompareString(ModBase.PathTemp, Path.GetTempPath() + "PCL\\", TextCompare: false) == 0)
				{
					if (Settings.Get<int>("HintClearRubbish") <= 2)
					{
						if (ModMain.MyMsgBox("即将清理游戏日志、错误报告、缓存等文件。\r\n虽然应该没人往这些地方放重要文件，但还是问一下，是否确认继续？\r\n\r\n在完成清理后，需要重启 PCL。", "清理确认", "确定", "取消") == 2)
						{
							return;
						}
						Settings.Set("HintClearRubbish", checked(Settings.Get<int>("HintClearRubbish") + 1));
					}
				}
				else if (ModMain.MyMsgBox("即将清理游戏日志、错误报告、缓存等文件。\r\n\r\n你已将缓存文件夹手动修改为：" + ModBase.PathTemp + "\r\n清理过程中，将删除该文件夹中的所有内容，且无法恢复。请确认其中没有除了 PCL 缓存以外的重要文件！\r\n\r\n在完成清理后，需要重启 PCL。", "清理确认", "确定", "取消") == 2)
				{
					return;
				}
				List<string> list = new List<string>();
				if (!ModMinecraft.McFolderList.Any())
				{
					ModMinecraft.McFolderListLoader.WaitForExit();
				}
				foreach (ModMinecraft.McFolder mcFolder in ModMinecraft.McFolderList)
				{
					list.Add(mcFolder.Location);
					list.AddRange(DirectoryUtils.EnumerateDirectories(mcFolder.Location + "versions", false, "*"));
				}
				Action<string> action = (string Dir) =>
				{
					try
					{
						DirectoryUtils.Delete(Dir, false);
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						Logger.Warn(ex4, $"清理文件夹失败（{Dir}）", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageOther\\PageOtherTest.xaml.vb");
						ProjectData.ClearProjectError();
					}
				};
				foreach (string item in list)
				{
					action(Path.Combine(item, ".mixin.out"));
					action(Path.Combine(item, "crash-reports"));
					action(Path.Combine(item, "debug"));
					action(Path.Combine(item, "logs"));
					foreach (string item2 in DirectoryUtils.EnumerateFiles(item, false, "*"))
					{
						string lastPart = PathUtils.GetLastPart(item2);
						if (StringExtensions.StartsWithF(lastPart, "hs_err_pid", false) || StringExtensions.EndsWithF(lastPart, ".log", false) || Operators.CompareString(lastPart, "WailaErrorOutput.txt", TextCompare: false) == 0)
						{
							FileUtils.Delete(item2, false);
						}
					}
					foreach (string item3 in DirectoryUtils.EnumerateDirectories(item, false, "*"))
					{
						if (Operators.CompareString(PathUtils.GetLastPart(item3), PathUtils.GetLastPart(item) + "-natives", TextCompare: false) == 0 || Operators.CompareString(PathUtils.GetLastPart(item3), "natives-windows-x86_64", TextCompare: false) == 0)
						{
							action(item3);
						}
					}
				}
				action(ModBase.PathTemp);
				action(ModBase.OsDrive + "ProgramData\\PCL\\");
				if (ModMain.MyMsgBox("垃圾已经清理好啦！", "清理完成", "关闭 PCL", "重启 PCL", "", IsWarn: false, HighLight: true, ForceWait: true) == 2)
				{
					ModBase.StartProcess(new ProcessStartInfo(ModBase.PathExe, "--wait"));
				}
				FormMain.EndProgramForce();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Logger.Error(ex2, "清理垃圾失败", (LogBehavior)2, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageOther\\PageOtherTest.xaml.vb");
				ProjectData.ClearProjectError();
			}
			finally
			{
				ModBase.RunInUiWait(() =>
				{
					PageOtherTest frmOtherTest = ModMain.FrmOtherTest;
					if (frmOtherTest != null)
					{
						MyButton btnClear = frmOtherTest.BtnClear;
						if (btnClear != null && btnClear.IsLoaded)
						{
							ModMain.FrmOtherTest.BtnClear.IsEnabled = true;
						}
					}
				});
			}
		}

		internal void _Lambda_0024__15_002D2(string Dir)
		{
			try
			{
				DirectoryUtils.Delete(Dir, false);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Logger.Warn(ex2, $"清理文件夹失败（{Dir}）", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageOther\\PageOtherTest.xaml.vb");
				ProjectData.ClearProjectError();
			}
		}

		internal void _Lambda_0024__15_002D3()
		{
			PageOtherTest frmOtherTest = ModMain.FrmOtherTest;
			if (frmOtherTest != null)
			{
				MyButton btnClear = frmOtherTest.BtnClear;
				if (btnClear != null && btnClear.IsLoaded)
				{
					ModMain.FrmOtherTest.BtnClear.IsEnabled = true;
				}
			}
		}

		internal void _Lambda_0024__16_002D0()
		{
			MemoryOptimize(ShowHint: true);
		}

		internal bool _Lambda_0024__29_002D0(string s)
		{
			return !string.IsNullOrWhiteSpace(s);
		}

		internal void _Lambda_0024__R37_002D3(object a0, MouseButtonEventArgs a1)
		{
			Jrrp();
		}

		internal void _Lambda_0024__R45_002D5(object a0, MouseButtonEventArgs a1)
		{
			RubbishClear();
		}
	}

	private bool IsLoad;

	private static bool IsMemoryOptimizeRunning = false;


	public PageOtherTest()
	{
		Loaded += (object a0, RoutedEventArgs a1) =>
		{
			MeLoaded();
		};
		IsLoad = false;
		InitializeComponent();
		WireEvents();
	}

	private void MeLoaded()
	{
		if (!IsLoad)
		{
			IsLoad = true;
			TextDownloadFolder.Text = Settings.Get<string>("CacheDownloadFolder");
			TextDownloadFolder.Validate();
			if (!TextDownloadFolder.IsValidated || Operators.CompareString(TextDownloadFolder.Text, "", TextCompare: false) == 0)
			{
				TextDownloadFolder.Text = Paths.Base + "PCL\\MyDownload\\";
			}
			TextDownloadFolder.Validate();
			TextDownloadName.Validate();
		}
	}

	private void SaveCacheDownloadFolder()
	{
		Settings.Set("CacheDownloadFolder", TextDownloadFolder.Text);
		((ValidateFileName)TextDownloadName.ValidateRules.First()).ParentFolder = TextDownloadFolder.Text;
		TextDownloadName.Validate();
	}

	private void StartButtonRefresh()
	{
		BtnDownloadStart.IsEnabled = TextDownloadFolder.IsValidated && TextDownloadUrl.IsValidated && TextDownloadName.IsValidated;
		BtnDownloadOpen.IsEnabled = TextDownloadFolder.IsValidated;
	}

	private void TextDownloadUrl_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return && BtnDownloadStart.IsEnabled)
		{
			BtnDownloadStart_Click();
		}
	}

	private void TextDownloadUrl_TextChanged(object sender, TextChangedEventArgs e)
	{
		int try0000_dispatch = -1;
		int num3 = default;
		int num = default;
		int num2 = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0000_dispatch)
				{
				default:
					ProjectData.ClearProjectError();
					num3 = 1;
					goto IL_0007;
				case 125:
					{
						num = num2;
						switch (num3)
						{
						case 1:
							break;
						default:
							goto end_IL_0000;
						}
						int num4 = num + 1;
						num = 0;
						switch (num4)
						{
						case 1:
							break;
						case 2:
							goto IL_0007;
						case 3:
							goto end_IL_0000_2;
						default:
							goto end_IL_0000;
						case 4:
							goto end_IL_0000_3;
						}
						goto default;
					}
					IL_0007:
					num2 = 2;
					if (Operators.CompareString(TextDownloadName.Text, "", TextCompare: false) == 0 && Operators.CompareString(TextDownloadUrl.Text, "", TextCompare: false) != 0)
					{
						break;
					}
					goto end_IL_0000_3;
					end_IL_0000_2:
					break;
				}
				num2 = 3;
				TextDownloadName.Text = PathUtils.GetLastPart(WebUtility.UrlDecode(TextDownloadUrl.Text));
				break;
				end_IL_0000:;
			}
			catch (Exception ex) when ((num3 != 0) & (num == 0))
			{
				ProjectData.SetProjectError(ex);
				try0000_dispatch = 125;
				continue;
			}
			throw ProjectData.CreateProjectError(-2146828237);
			continue;
			end_IL_0000_3:
			break;
		}
		if (num != 0)
		{
			ProjectData.ClearProjectError();
		}
	}

	private void BtnDownloadStart_Click()
	{
		StartCustomDownload(TextDownloadUrl.Text, TextDownloadName.Text, TextDownloadFolder.Text);
		TextDownloadUrl.Text = "";
		TextDownloadUrl.Validate();
		TextDownloadUrl.ForceShowAsSuccess();
		TextDownloadName.Text = "";
		TextDownloadName.Validate();
		TextDownloadName.ForceShowAsSuccess();
		StartButtonRefresh();
	}

	public static void StartCustomDownload(string Url, string FileName, string Folder = null)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(Folder))
			{
				Folder = Dialogs.SaveFile("选择文件保存位置", FileName, (string)null, (IEnumerable<ValueTuple<string, string>>)null);
				if (Folder == null)
				{
					return;
				}
				if (StringExtensions.EndsWithF(Folder, FileName, false))
				{
					Folder = Folder.Substring(0, checked(Folder.Length - FileName.Length));
				}
			}
			Folder = Folder.Replace("/", "\\").TrimEnd('\\') + "\\";
			try
			{
				DirectoryUtils.Create(Folder);
				ModBase.CheckPermissionWithException(Folder);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Logger.Error(ex2, $"访问文件夹失败（{Folder}）", (LogBehavior)2, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageOther\\PageOtherTest.xaml.vb");
				ProjectData.ClearProjectError();
				return;
			}
			Logger.Info($"自定义下载文件名：{FileName}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageOther\\PageOtherTest.xaml.vb");
			Logger.Info($"自定义下载文件目标：{Folder}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageOther\\PageOtherTest.xaml.vb");
			int uuid = ModBase.GetUuid();
			ModNet.LoaderDownload loaderDownload = new ModNet.LoaderDownload("自定义下载文件：" + FileName + " ", new List<ModNet.NetFile>
			{
				new ModNet.NetFile(new string[1] { Url }, Folder + FileName, null, SimulateBrowserHeaders: true)
			});
			ModLoader.LoaderCombo<int> loaderCombo = new ModLoader.LoaderCombo<int>("自定义下载 (" + Conversions.ToString(uuid) + ") ", new ModLoader.LoaderBase[1] { loaderDownload });
			loaderCombo.OnStateChanged = (ModLoader.LoaderBase a0) =>
			{
				DownloadState((ModLoader.LoaderCombo<int>)a0);
			};
			loaderCombo.Start();
			ModLoader.LoaderTaskbarAdd(loaderCombo);
			ModMain.FrmMain.BtnExtraDownload.ShowRefresh();
			ModMain.FrmMain.BtnExtraDownload.Ribble();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			Logger.Error(ex4, "开始自定义下载失败", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageOther\\PageOtherTest.xaml.vb");
			ProjectData.ClearProjectError();
		}
	}

	private void BtnDownloadSelect_Click(object sender, EventArgs e)
	{
		string text = Dialogs.SelectFolder("选择目标文件夹", false, (string)null).FirstOrDefault();
		if (text != null)
		{
			TextDownloadFolder.Text = text;
		}
	}

	private void BtnDownloadOpen_Click()
	{
		try
		{
			string text = TextDownloadFolder.Text;
			DirectoryUtils.Create(text);
			ModBase.StartProcess(text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Warn(ex2, "打开下载文件夹失败", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageOther\\PageOtherTest.xaml.vb");
			ProjectData.ClearProjectError();
		}
	}

	private static void DownloadState(ModLoader.LoaderCombo<int> Loader)
	{
		int try0000_dispatch = -1;
		int num3 = default;
		int num = default;
		int num2 = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0000_dispatch)
				{
				default:
					ProjectData.ClearProjectError();
					num3 = 1;
					goto IL_0007;
				case 208:
					{
						num = num2;
						switch (num3)
						{
						case 1:
							break;
						default:
							goto end_IL_0000;
						}
						int num4 = num + 1;
						num = 0;
						switch (num4)
						{
						case 1:
							break;
						case 2:
							goto IL_0007;
						case 4:
							goto IL_0026;
						case 5:
							goto IL_003f;
						case 7:
							goto IL_0048;
						case 8:
							goto IL_006b;
						case 10:
							goto end_IL_0000_2;
						default:
							goto end_IL_0000;
						case 3:
						case 6:
						case 9:
						case 11:
						case 12:
							goto end_IL_0000_3;
						}
						goto default;
					}
					IL_003f:
					num2 = 5;
					Interaction.Beep();
					goto end_IL_0000_3;
					IL_0007:
					num2 = 2;
					switch (Loader.State)
					{
					case ModBase.LoadState.Finished:
						break;
					case ModBase.LoadState.Failed:
						goto IL_0048;
					case ModBase.LoadState.Canceled:
						goto end_IL_0000_2;
					default:
						goto end_IL_0000_3;
					}
					goto IL_0026;
					IL_0048:
					num2 = 7;
					Logger.Error(Loader.Error, $"{Loader.Name}失败", (LogBehavior)3, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageOther\\PageOtherTest.xaml.vb");
					goto IL_006b;
					IL_006b:
					num2 = 8;
					Interaction.Beep();
					goto end_IL_0000_3;
					IL_0026:
					num2 = 4;
					ModMain.Hint(Loader.Name + "完成！", ModMain.HintType.Green);
					goto IL_003f;
					end_IL_0000_2:
					break;
				}
				num2 = 10;
				ModMain.Hint(Loader.Name + "已取消！");
				break;
				end_IL_0000:;
			}
			catch (Exception ex) when ((num3 != 0) & (num == 0))
			{
				ProjectData.SetProjectError(ex);
				try0000_dispatch = 208;
				continue;
			}
			throw ProjectData.CreateProjectError(-2146828237);
			continue;
			end_IL_0000_3:
			break;
		}
		if (num != 0)
		{
			ProjectData.ClearProjectError();
		}
	}

	public static void Jrrp()
	{
		checked
		{
			int num = (int)Math.Round(Math.Abs(((double)StringExtensions.GetStableHashCode($"asdfgbn{DateTime.Now.DayOfYear}12#3$45{DateTime.Now.Year}IUY") / 3.0 + (double)StringExtensions.GetStableHashCode($"QWERTY{ModBase.Identify}0*8&6{DateTime.Now.Day}kjhg") / 3.0) / 527.0) % 1001.0);
			int num2 = ((num < 970) ? ((int)Math.Round((double)num / 969.0 * 99.0)) : 100);
			string text;
			if (num2 == 100)
			{
				text = "！100！100！！！！！";
			}
			else if (num2 >= 98)
			{
				text = "！差点就到 100 了呢……";
			}
			else if (num2 >= 90)
			{
				text = "！好评如潮！";
			}
			else if (num2 >= 65)
			{
				text = "！今天运气不错呢！";
			}
			else if (num2 > 50)
			{
				text = "！还行啦，还行啦。";
			}
			else if (num2 == 50)
			{
				text = "！五五开……";
			}
			else if (num2 >= 40)
			{
				text = "！勉强还行吧……？";
			}
			else if (num2 >= 20)
			{
				text = "！呜……";
			}
			else if (num2 >= 11)
			{
				text = "？！不会吧……";
			}
			else if (num2 >= 1)
			{
				text = "……（是百分制哦）";
			}
			else
			{
				text = "？！";
				if (ModMain.MyMsgBox("在查看结果前，请先同意以下附加使用条款：\r\n\r\n1. 我知晓并了解 PCL 的今日人品功能完全没有出 Bug。\r\n2. PCL 不对使用本软件所间接造成的一切财产损失（如砸电脑等）等负责。", "今日人品 - 附加使用条款", "同意并查看结果", "再见", "", IsWarn: true) == 2)
				{
					return;
				}
			}
			ModMain.MyMsgBox((ModMain.FrmMain.IsSystemTimeChanged ? "在这个时候，你的人品值会是：" : "你今天的人品值是：") + Conversions.ToString(num2) + text, (ModMain.FrmMain.IsSystemTimeChanged ? "今日人品? - " : "今日人品 - ") + DateTime.Now.ToString("yyyy'/'M'/'d"), "我知道了", "", "", num2 < 20);
		}
	}

	public static void RubbishClear()
	{
		ModBase.RunInUi(() =>
		{
			PageOtherTest frmOtherTest = ModMain.FrmOtherTest;
			if (frmOtherTest != null)
			{
				MyButton btnClear = frmOtherTest.BtnClear;
				if (btnClear != null && btnClear.IsLoaded)
				{
					ModMain.FrmOtherTest.BtnClear.IsEnabled = false;
				}
			}
		});
		ModBase.RunInNewThread(() =>
		{
			try
			{
				if (ModWatcher.HasRunningMinecraft || ModLaunch.McLaunchLoader.State == ModBase.LoadState.Loading)
				{
					ModMain.Hint("请先关闭所有运行中的游戏！");
				}
				else if (ModNet.HasDownloadingTask())
				{
					ModMain.Hint("请在所有下载任务完成后再来清理吧！");
				}
				else
				{
					if (!ModMinecraft.McFolderList.Any())
					{
						ModMinecraft.McFolderListLoader.Start();
					}
					if (Operators.CompareString(ModBase.PathTemp, Path.GetTempPath() + "PCL\\", TextCompare: false) == 0)
					{
						if (Settings.Get<int>("HintClearRubbish") <= 2)
						{
							if (ModMain.MyMsgBox("即将清理游戏日志、错误报告、缓存等文件。\r\n虽然应该没人往这些地方放重要文件，但还是问一下，是否确认继续？\r\n\r\n在完成清理后，需要重启 PCL。", "清理确认", "确定", "取消") == 2)
							{
								return;
							}
							Settings.Set("HintClearRubbish", checked(Settings.Get<int>("HintClearRubbish") + 1));
						}
					}
					else if (ModMain.MyMsgBox("即将清理游戏日志、错误报告、缓存等文件。\r\n\r\n你已将缓存文件夹手动修改为：" + ModBase.PathTemp + "\r\n清理过程中，将删除该文件夹中的所有内容，且无法恢复。请确认其中没有除了 PCL 缓存以外的重要文件！\r\n\r\n在完成清理后，需要重启 PCL。", "清理确认", "确定", "取消") == 2)
					{
						return;
					}
					List<string> list = new List<string>();
					if (!ModMinecraft.McFolderList.Any())
					{
						ModMinecraft.McFolderListLoader.WaitForExit();
					}
					foreach (ModMinecraft.McFolder mcFolder in ModMinecraft.McFolderList)
					{
						list.Add(mcFolder.Location);
						list.AddRange(DirectoryUtils.EnumerateDirectories(mcFolder.Location + "versions", false, "*"));
					}
					Action<string> action = (string Dir) =>
					{
						try
						{
							DirectoryUtils.Delete(Dir, false);
						}
						catch (Exception ex3)
						{
							ProjectData.SetProjectError(ex3);
							Exception ex4 = ex3;
							Logger.Warn(ex4, $"清理文件夹失败（{Dir}）", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageOther\\PageOtherTest.xaml.vb");
							ProjectData.ClearProjectError();
						}
					};
					foreach (string item in list)
					{
						action(Path.Combine(item, ".mixin.out"));
						action(Path.Combine(item, "crash-reports"));
						action(Path.Combine(item, "debug"));
						action(Path.Combine(item, "logs"));
						foreach (string item2 in DirectoryUtils.EnumerateFiles(item, false, "*"))
						{
							string lastPart = PathUtils.GetLastPart(item2);
							if (StringExtensions.StartsWithF(lastPart, "hs_err_pid", false) || StringExtensions.EndsWithF(lastPart, ".log", false) || Operators.CompareString(lastPart, "WailaErrorOutput.txt", TextCompare: false) == 0)
							{
								FileUtils.Delete(item2, false);
							}
						}
						foreach (string item3 in DirectoryUtils.EnumerateDirectories(item, false, "*"))
						{
							if (Operators.CompareString(PathUtils.GetLastPart(item3), PathUtils.GetLastPart(item) + "-natives", TextCompare: false) == 0 || Operators.CompareString(PathUtils.GetLastPart(item3), "natives-windows-x86_64", TextCompare: false) == 0)
							{
								action(item3);
							}
						}
					}
					action(ModBase.PathTemp);
					action(ModBase.OsDrive + "ProgramData\\PCL\\");
					if (ModMain.MyMsgBox("垃圾已经清理好啦！", "清理完成", "关闭 PCL", "重启 PCL", "", IsWarn: false, HighLight: true, ForceWait: true) == 2)
					{
						ModBase.StartProcess(new ProcessStartInfo(ModBase.PathExe, "--wait"));
					}
					FormMain.EndProgramForce();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Logger.Error(ex2, "清理垃圾失败", (LogBehavior)2, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageOther\\PageOtherTest.xaml.vb");
				ProjectData.ClearProjectError();
			}
			finally
			{
				ModBase.RunInUiWait(() =>
				{
					PageOtherTest frmOtherTest = ModMain.FrmOtherTest;
					if (frmOtherTest != null)
					{
						MyButton btnClear = frmOtherTest.BtnClear;
						if (btnClear != null && btnClear.IsLoaded)
						{
							ModMain.FrmOtherTest.BtnClear.IsEnabled = true;
						}
					}
				});
			}
		}, "Rubbish Clear");
	}

	private void BtnMemory_Click()
	{
		ModBase.RunInThread(() =>
		{
			MemoryOptimize(ShowHint: true);
		});
	}

	public static void MemoryOptimize(bool ShowHint)
	{
		if (IsMemoryOptimizeRunning)
		{
			if (ShowHint)
			{
				ModMain.Hint("内存优化尚未结束，请稍等！");
			}
			return;
		}
		IsMemoryOptimizeRunning = true;
		if (ShowHint)
		{
			ModMain.Hint("正在进行内存优化……");
		}
		checked
		{
			long value;
			if (WindowsUtils.HasAdminRole())
			{
				value = (long)MyWpfExtension.Computer.Info.AvailablePhysicalMemory;
				try
				{
					MemoryOptimizeInternal(ShowHint);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					Logger.Warn(ex2, "内存优化失败", (LogBehavior)((!ShowHint) ? 1 : 2), "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageOther\\PageOtherTest.xaml.vb");
					ProjectData.ClearProjectError();
					return;
				}
				finally
				{
					IsMemoryOptimizeRunning = false;
				}
				value = Convert.ToInt64(decimal.Subtract(new decimal(MyWpfExtension.Computer.Info.AvailablePhysicalMemory), new decimal(value)));
			}
			else
			{
				Logger.Info("没有管理员权限，将以命令行方式进行内存优化", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageOther\\PageOtherTest.xaml.vb");
				try
				{
					value = unchecked((long)ModBase.RunAsAdmin("--memory")) * 1024L;
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					Logger.Warn(ex4, "命令行形式内存优化失败", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageOther\\PageOtherTest.xaml.vb");
					if (ShowHint)
					{
						ModMain.Hint("获取管理员权限失败，请尝试右键 PCL，选择 " + Conversions.ToString(ModBase.vbLQ) + "以管理员身份运行" + Conversions.ToString(ModBase.vbRQ) + "！", ModMain.HintType.Red);
					}
					ProjectData.ClearProjectError();
					return;
				}
				finally
				{
					IsMemoryOptimizeRunning = false;
				}
				if (value < 0)
				{
					return;
				}
			}
			string text = StringUtils.FormatByteSize((long)MyWpfExtension.Computer.Info.AvailablePhysicalMemory);
			Logger.Info($"内存优化完成，可用内存改变量：{StringUtils.FormatByteSize(value)}，大致剩余内存：{text}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageOther\\PageOtherTest.xaml.vb");
			if (value > 0)
			{
				if (ShowHint)
				{
					ModMain.Hint($"内存优化完成，可用内存增加了 {StringUtils.FormatByteSize((long)Math.Round((double)value * 0.8))}，目前剩余内存 {text}！", ModMain.HintType.Green);
				}
			}
			else if (ShowHint)
			{
				ModMain.Hint($"内存优化完成，已经优化到了最佳状态，目前剩余内存 {text}！");
			}
		}
	}

	public static void MemoryOptimizeInternal(bool ShowHint)
	{
		if (!WindowsUtils.HasAdminRole())
		{
			throw new Exception("内存优化功能需要管理员权限！\r\n如果需要自动以管理员身份启动 PCL，可以右键 PCL，打开 属性 → 兼容性 → 以管理员身份运行此程序。");
		}
		Logger.Info("获取内存优化权限", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageOther\\PageOtherTest.xaml.vb");
		using (WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent(TokenAccessLevels.Query | TokenAccessLevels.AdjustPrivileges))
		{
			PrivilegeToken NewState = new PrivilegeToken
			{
				PrivilegeCount = 1,
				Luid = 0L,
				Attributes = 2
			};
			string lpSystemName = null;
			string lpName = "SeProfileSingleProcessPrivilege";
			if (!LookupPrivilegeValue(ref lpSystemName, ref lpName, ref NewState.Luid))
			{
				goto IL_0090;
			}
			IntPtr token = windowsIdentity.Token;
			int bufferLength = Marshal.SizeOf(NewState);
			IntPtr PreviousState = IntPtr.Zero;
			int ReturnLength = 0;
			if (!AdjustTokenPrivileges(token, DisableAllPrivileges: false, ref NewState, bufferLength, ref PreviousState, ref ReturnLength) || Marshal.GetLastWin32Error() != 0)
			{
				goto IL_0090;
			}
			goto end_IL_002a;
			IL_0090:
			throw new Exception($"获取内存优化权限失败（错误代码：{Marshal.GetLastWin32Error()}）");
			end_IL_002a:;
		}
		int num = 2;
		checked
		{
			do
			{
				Logger.Info($"内存优化操作 {num} 开始", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageOther\\PageOtherTest.xaml.vb");
				GCHandle gCHandle = GCHandle.Alloc(num, GCHandleType.Pinned);
				int num2 = (int)NtSetSystemInformation(80, gCHandle.AddrOfPinnedObject(), Marshal.SizeOf(num));
				gCHandle.Free();
				if (num2 != 0)
				{
					throw new Exception($"内存优化操作 {num} 失败（错误代码：{num2}）");
				}
				num++;
			}
			while (num <= 4);
		}
	}

	[DllImport("ntdll.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern uint NtSetSystemInformation(int SystemInformationClass, IntPtr SystemInformation, int SystemInformationLength);

	[DllImport("advapi32.dll", CharSet = CharSet.Ansi, EntryPoint = "LookupPrivilegeValueA", ExactSpelling = true, SetLastError = true)]
	private static extern bool LookupPrivilegeValue([MarshalAs(UnmanagedType.VBByRefStr)] ref string lpSystemName, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpName, ref long lpLuid);

	[DllImport("advapi32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern bool AdjustTokenPrivileges(IntPtr TokenHandle, bool DisableAllPrivileges, ref PrivilegeToken NewState, int BufferLength, ref IntPtr PreviousState, ref int ReturnLength);

	public static string GetRandomHint()
	{
		try
		{
			if (FileUtils.Exists(Paths.Base + "PCL\\hints.txt"))
			{
				List<string> list = (from s in FileUtils.ReadAsLines(Paths.Base + "PCL\\hints.txt", false, (Encoding)null, (Type)null)
					where !string.IsNullOrWhiteSpace(s)
					select s).ToList();
				if (list.Any())
				{
					return ModBase.RandomOne(list);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Error(ex2, "获取自定义 你知道吗 提示失败", (LogBehavior)2, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageOther\\PageOtherTest.xaml.vb");
			ProjectData.ClearProjectError();
		}
		return GetRandomPresetHint();
	}

	public static string GetRandomPresetHint()
	{
		return ModBase.RandomOne(new string[31]
		{
			"在版本选择页面，右键某个版本也能进入版本设置页面！",
			"你可以在版本设置中调整分类，以将特定版本隐藏！",
			"使用 --memory 参数启动 PCL 可以静默进行内存优化！",
			"在第一次启动游戏时，PCL 会自动将语言设置为中文！",
			"在版本设置中可以开启第三方登录验证，例如 Little Skin 登录！",
			"自动配置游戏内存时，PCL 将会根据剩余内存与 Mod 数量动态决定分配的内存！",
			"主页可以使用特定的预设，在设置中看看吧！",
			"在高级启动选项中，可以设置在游戏启动前运行特定程序！",
			"将鼠标悬浮在设置页的左边栏，可以找到重置设置按钮！",
			"版本设置只对当前版本生效，而设置页面的设置对所有版本生效！",
			$"要将已有的 MC 文件夹加入 PCL，可以在版本选择页的左侧选择 {ModBase.vbLQ}添加已有文件夹{ModBase.vbRQ}！",
			"如果同时安装了 OptiFine 与对应的原版，PCL 会展示 OptiFine 版本，折叠原版！",
			"版本选择的 常规版本 分类中，只会列出最新的一个快照或预发布版。",
			"在版本选择页面，右键游戏文件夹可以进行打开、重命名、删除等操作！",
			$"如果你在其他地方修改了皮肤，需要手动选择 {ModBase.vbLQ}刷新皮肤{ModBase.vbRQ} 才能更新登录页面的头像……",
			"下载 Mod 时，PCL 会自动定位对应版本的 Mod 文件夹！",
			"如果缺少 Java，PCL 也能自动下载，不必自己安装啦！",
			"如果你打开了调试模式，启动页右侧就会显示启动日志！",
			"将鼠标悬浮在下载页的左边栏，可以找到刷新按钮！",
			$"将鼠标指向下载页的 MC 版本，可以在右侧找到 {ModBase.vbLQ}更新日志{ModBase.vbRQ} 选项！",
			"直接把 Mod 或整合包拖进 PCL 窗口就能安装了！",
			$"在 PCL 文件夹下新建 hints.txt，可以自定义 {ModBase.vbLQ}你知道吗{ModBase.vbRQ} 的内容！",
			"设置中可以自定义离线皮肤，但这只对单人游戏有效！",
			"如果不想用某项功能，可以在个性化设置中把它隐藏掉！",
			$"如果打开了 {ModBase.vbLQ}游戏更新提示{ModBase.vbRQ} 功能，当 MC 更新时 PCL 会弹窗进行提醒！",
			"你可以使用主页来自定义快捷方式！",
			"点击版本右侧的心形就能将该版本加入收藏夹，便于查找。",
			"PCL 的第一个内部版本制作于 2018 年 8 月 13 日！",
			"据调查，有 90.3% 的用户点击了百宝箱中的千万别点按钮！",
			"PCL 的绝大多数代码都在 GitHub 开源了！",
			"PCL 的开发者龙腾猫跃经常被简称为龙猫，但和那只龙猫没有任何关系！"
		});
	}
	[CompilerGenerated]
	private void WireEvents()
	{
		if (BtnMemory != null)
		{
			MyButton.ClickEventHandler obj = (object a0, MouseButtonEventArgs a1) =>
			{
				BtnMemory_Click();
			};
			BtnMemory.Click += obj;
		}
		if (BtnClear != null)
		{
			MyButton.ClickEventHandler obj = (object a0, MouseButtonEventArgs a1) =>
			{
				RubbishClear();
			};
			BtnClear.Click += obj;
		}
		if (TextDownloadUrl != null)
		{
			MyTextBox.ValidateChangedEventHandler obj = (object a0, EventArgs a1) =>
			{
				StartButtonRefresh();
			};
			KeyEventHandler value2 = TextDownloadUrl_KeyDown;
			RoutedEventHandler value3 = (object a0, RoutedEventArgs a1) =>
			{
				TextDownloadUrl_TextChanged(RuntimeHelpers.GetObjectValue(a0), (TextChangedEventArgs)a1);
			};
			MyTextBox.ValidateChanged += obj;
			TextDownloadUrl.KeyDown += value2;
			TextDownloadUrl.ValidatedTextChanged += value3;
		}
		if (TextDownloadFolder != null)
		{
			RoutedEventHandler value2 = (object a0, RoutedEventArgs a1) =>
			{
				SaveCacheDownloadFolder();
			};
			MyTextBox.ValidateChangedEventHandler obj = (object a0, EventArgs a1) =>
			{
				StartButtonRefresh();
			};
			KeyEventHandler value3 = TextDownloadUrl_KeyDown;
			TextDownloadFolder.ValidatedTextChanged += value2;
			MyTextBox.ValidateChanged += obj;
			TextDownloadFolder.KeyDown += value3;
		}
		if (TextDownloadName != null)
		{
			MyTextBox.ValidateChangedEventHandler obj = (object a0, EventArgs a1) =>
			{
				StartButtonRefresh();
			};
			KeyEventHandler value2 = TextDownloadUrl_KeyDown;
			MyTextBox.ValidateChanged += obj;
			TextDownloadName.KeyDown += value2;
		}
		if (BtnDownloadSelect != null)
		{
			MyTextButton.ClickEventHandler obj = BtnDownloadSelect_Click;
			BtnDownloadSelect.Click += obj;
		}
		if (BtnDownloadStart != null)
		{
			MyButton.ClickEventHandler obj = (object a0, MouseButtonEventArgs a1) =>
			{
				BtnDownloadStart_Click();
			};
			BtnDownloadStart.Click += obj;
		}
		if (BtnDownloadOpen != null)
		{
			MyButton.ClickEventHandler obj = (object a0, MouseButtonEventArgs a1) =>
			{
				BtnDownloadOpen_Click();
			};
			BtnDownloadOpen.Click += obj;
		}
	}
}
