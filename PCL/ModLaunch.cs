using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using CrystalNyaCore;
using CrystalNyaCore.Extensions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PCL.My;
using PCLCS;

namespace PCL;

[StandardModule]
public sealed class ModLaunch
{
	public class McLaunchOptions
	{
		public string ServerIp;

		public string SaveBatch;

		public ModMinecraft.McInstance Instance;

		public List<string> ExtraGameArgs;

		public McLaunchOptions()
		{
			ServerIp = null;
			SaveBatch = null;
			Instance = null;
			ExtraGameArgs = new List<string>();
		}
	}

	public enum McLoginType
	{
		Legacy = 0,
		Nide = 2,
		Auth = 3,
		Ms = 5
	}

	public abstract class McLoginData
	{
		public McLoginType Type;

		public override bool Equals(object obj)
		{
			if (obj != null)
			{
				return obj.GetHashCode() == GetHashCode();
			}
			return false;
		}
	}

	public class McLoginServer : McLoginData
	{
		public string UserName;

		public string Password;

		public string BaseUrl;

		public string Token;

		public string Description;

		public bool ForceReselectProfile;

		internal AccountSessions.Session SavedSession;

		public McLoginServer(McLoginType Type)
		{
			ForceReselectProfile = false;
			base.Type = Type;
		}

		public override int GetHashCode()
		{
			return Convert.ToInt32(decimal.Remainder(new decimal(StringExtensions.GetStableHashCode(UserName + Password + BaseUrl + Token + Conversions.ToString((int)Type) + SavedSession?.Id)), 2147483647m));
		}
	}

	public class McLoginMs : McLoginData
	{
		internal string SessionId;

		public string OAuthRefreshToken;

		public string AccessToken;

		public string Uuid;

		public string UserName;

		public string ProfileJson;

		public McLoginMs()
		{
			OAuthRefreshToken = "";
			AccessToken = "";
			Uuid = "";
			UserName = "";
			ProfileJson = "";
			Type = McLoginType.Ms;
		}

		public override int GetHashCode()
		{
			return Convert.ToInt32(decimal.Remainder(new decimal(StringExtensions.GetStableHashCode(OAuthRefreshToken + UserName)), 2147483647m));
		}
	}

	public class McLoginLegacy : McLoginData
	{
		public string UserName;

		public int SkinType;

		public string SkinName;

		public McLoginLegacy()
		{
			Type = McLoginType.Legacy;
		}

		public override int GetHashCode()
		{
			return Convert.ToInt32(decimal.Remainder(new decimal(StringExtensions.GetStableHashCode(UserName + Conversions.ToString(SkinType) + SkinName + Conversions.ToString((int)Type))), 2147483647m));
		}
	}

	public struct McLoginResult
	{
		public string Name;

		public string Uuid;

		public string AccessToken;

		public string Type;

		public string ClientToken;

		public string ProfileJson;
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__12_002D0
	{
		public bool _0024VB_0024Local_Finished;

		public _Closure_0024__12_002D0(_Closure_0024__12_002D0 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_Finished = arg0._0024VB_0024Local_Finished;
			}
		}

		internal void _Lambda_0024__0()
		{
			PageOtherTest.MemoryOptimize(ShowHint: false);
			_0024VB_0024Local_Finished = true;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__35_002D0
	{
		public JObject _0024VB_0024Local_LoginJson;

		public string _0024VB_0024Local_SelectedName;

		public string _0024VB_0024Local_SelectedId;

		public _Closure_0024__35_002D0(_Closure_0024__35_002D0 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_LoginJson = arg0._0024VB_0024Local_LoginJson;
				_0024VB_0024Local_SelectedName = arg0._0024VB_0024Local_SelectedName;
				_0024VB_0024Local_SelectedId = arg0._0024VB_0024Local_SelectedId;
			}
		}

		internal void _Lambda_0024__0()
		{
			List<IMyRadio> list = new List<IMyRadio>();
			List<JToken> list2 = new List<JToken>();
			foreach (JToken item in (IEnumerable<JToken>)_0024VB_0024Local_LoginJson["availableProfiles"])
			{
				list.Add(new MyRadioBox
				{
					Text = item[(object)"name"].ToString()
				});
				list2.Add(item);
			}
			int value = ModMain.MyMsgBoxSelect(list, "选择使用的角色").Value;
			_0024VB_0024Local_SelectedName = list2[value][(object)"name"].ToString();
			_0024VB_0024Local_SelectedId = list2[value][(object)"id"].ToString();
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__51_002D0
	{
		public string _0024VB_0024Local_StdoutArgName;

		public string _0024VB_0024Local_StderrArgName;

		public _Closure_0024__51_002D0(_Closure_0024__51_002D0 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_StdoutArgName = arg0._0024VB_0024Local_StdoutArgName;
				_0024VB_0024Local_StderrArgName = arg0._0024VB_0024Local_StderrArgName;
			}
		}

		internal bool _Lambda_0024__3(string a)
		{
			return StringExtensions.StartsWithF(a, $"-D{_0024VB_0024Local_StdoutArgName}=", false);
		}

		internal bool _Lambda_0024__4(string a)
		{
			return StringExtensions.StartsWithF(a, $"-D{_0024VB_0024Local_StderrArgName}=", false);
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__52_002D0
	{
		public string _0024VB_0024Local_Arg;

		public _Closure_0024__52_002D0(_Closure_0024__52_002D0 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_Arg = arg0._0024VB_0024Local_Arg;
			}
		}

		internal void _Lambda_0024__0(string a)
		{
			_0024VB_0024Local_Arg = _0024VB_0024Local_Arg + " " + ((a.Contains(" ") && !StringExtensions.StartsWithF(a, "\"", false) && !StringExtensions.EndsWithF(a, "\"", false)) ? string.Format("\"{0}\"", a.Replace("\"", "\\\"")) : a);
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__53_002D0
	{
		public Size _0024VB_0024Local_Result;

		public _Closure_0024__53_002D0(_Closure_0024__53_002D0 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_Result = arg0._0024VB_0024Local_Result;
			}
		}

		internal void _Lambda_0024__0()
		{
			_0024VB_0024Local_Result = new Size(ModBase.GetPixelSize(ModMain.FrmMain.PanForm.ActualWidth), ModBase.GetPixelSize(ModMain.FrmMain.PanForm.ActualHeight));
		}
	}

	public static McLaunchOptions CurrentLaunchOptions = null;

	public static ModLoader.LoaderTask<McLaunchOptions, object> McLaunchLoader = new ModLoader.LoaderTask<McLaunchOptions, object>("Loader Launch", McLaunchStart)
	{
		OnStateChanged = (ModLoader.LoaderBase a0) =>
		{
			McLaunchState((ModLoader.LoaderTask<McLaunchOptions, object>)a0);
		}
	};

	public static ModLoader.LoaderCombo<object> McLaunchLoaderReal;

	public static Process McLaunchProcess;

	public static ModWatcher.Watcher McLaunchWatcher;

	private static string CanceledHint = null;

	public static ModLoader.LoaderTask<McLoginData, McLoginResult> McLoginLoader = new ModLoader.LoaderTask<McLoginData, McLoginResult>("登录", McLoginStart, McLoginInput, ThreadPriority.BelowNormal)
	{
		ReloadTimeout = 1,
		ProgressWeight = 15.0,
		Block = false
	};

	public static ModLoader.LoaderTask<McLoginMs, McLoginResult> McLoginMsLoader = new ModLoader.LoaderTask<McLoginMs, McLoginResult>("Loader Login Ms", McLoginMsStart)
	{
		ReloadTimeout = 1
	};

	public static ModLoader.LoaderTask<McLoginLegacy, McLoginResult> McLoginLegacyLoader = new ModLoader.LoaderTask<McLoginLegacy, McLoginResult>("Loader Login Legacy", McLoginLegacyStart);

	public static ModLoader.LoaderTask<McLoginServer, McLoginResult> McLoginNideLoader = new ModLoader.LoaderTask<McLoginServer, McLoginResult>("Loader Login Nide", McLoginServerStart)
	{
		ReloadTimeout = 600000
	};

	public static ModLoader.LoaderTask<McLoginServer, McLoginResult> McLoginAuthLoader = new ModLoader.LoaderTask<McLoginServer, McLoginResult>("Loader Login Auth", McLoginServerStart)
	{
		ReloadTimeout = 600000
	};

	public static Java McLaunchJavaSelected = null;

	private static string McLaunchArgument;

	private static Encoding McLaunchEncoding;

	public static bool McLaunchStart(McLaunchOptions Options = null)
	{
		CurrentLaunchOptions = Options ?? new McLaunchOptions();
		if (!ModBase.RunInUi())
		{
			throw new Exception("McLaunchStart 必须在 UI 线程调用！");
		}
		if (McLoginMsLoader.State == ModBase.LoadState.Loading || McLoginNideLoader.State == ModBase.LoadState.Loading ||
		    McLoginAuthLoader.State == ModBase.LoadState.Loading)
		{
			ModMain.Hint("请等待当前账号登录结束后再启动游戏。");
			return false;
		}
		bool result;
		if (McLaunchLoader.State == ModBase.LoadState.Loading)
		{
			ModMain.Hint("已有游戏正在启动中！", ModMain.HintType.Red);
			result = false;
		}
		else
		{
			if ((object)CurrentLaunchOptions.Instance != null && ModMinecraft.McInstanceSelected != CurrentLaunchOptions.Instance)
			{
				McLaunchLog("在启动前切换到版本 " + CurrentLaunchOptions.Instance.Name, (LogLevel)1);
				try
				{
					CurrentLaunchOptions.Instance.GetJsonPath();
				}
				catch (Exception projectError)
				{
					ProjectData.SetProjectError(projectError);
					ModMain.Hint($"无法启动 {CurrentLaunchOptions.Instance.Name}：当前 Minecraft 文件夹中尚未安装该版本！", ModMain.HintType.Red);
					result = false;
					ProjectData.ClearProjectError();
					goto IL_019e;
				}
				CurrentLaunchOptions.Instance.Load();
				if (CurrentLaunchOptions.Instance.State == ModMinecraft.McInstanceState.Error)
				{
					ModMain.Hint($"无法启动 {CurrentLaunchOptions.Instance.Name}：{CurrentLaunchOptions.Instance.Info}", ModMain.HintType.Red);
					result = false;
					goto IL_019e;
				}
				ModMinecraft.McInstanceSelected = CurrentLaunchOptions.Instance;
				ModMain.FrmLaunchLeft.RefreshButtonsUI();
				ModMain.FrmLaunchLeft.RefreshPage(KeepInput: false, Anim: false);
			}
			ModMain.FrmMain.AprilGiveup();
			ModMain.FrmMain.PageStack = ModMain.FrmMain.PageStack.Where((FormMain.PageStackData p) => p.Page != FormMain.PageType.InstanceSelect).ToList();
			McLaunchLoader.Start(Options, IsForceRestart: true);
			result = true;
		}
		goto IL_019e;
		IL_019e:
		return result;
	}

	public static void McLaunchLog(string Text, LogLevel Level = (LogLevel)1)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		Text = ModMinecraft.FilterUserName(ModMinecraft.FilterAccessToken(Text, '*'), '*');
		if (ModBase.ModeDebug)
		{
			ModBase.RunInUi(() =>
			{
				ModMain.FrmLaunchRight.LabLog.Text += string.Format("{0}[{1:HH':'mm':'ss'.'fff}] {2}", "\r\n", DateTime.Now, Text);
			});
		}
		Logger.Log(Text, Level, (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
	}

	private static void McLaunchState(ModLoader.LoaderTask<McLaunchOptions, object> Loader)
	{
		switch (McLaunchLoader.State)
		{
		case ModBase.LoadState.Waiting:
		case ModBase.LoadState.Finished:
		case ModBase.LoadState.Failed:
		case ModBase.LoadState.Canceled:
			ModMain.FrmLaunchLeft.PageChangeToLogin();
			break;
		case ModBase.LoadState.Loading:
			ModMain.FrmLaunchRight.LabLog.Text = "";
			break;
		}
	}

	private static void McLaunchStart(ModLoader.LoaderTask<McLaunchOptions, object> Loader)
	{
		ModBase.RunInUiWait(ModMain.FrmLaunchLeft.PageChangeToLaunching);
		try
		{
			McLaunchPrecheck();
			McLaunchLog("预检测已通过", (LogLevel)1);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (!ExceptionExtensions.IsCanceled(ex2))
			{
				ModMain.Hint(ex2.Message, ModMain.HintType.Red);
			}
			throw;
		}
		bool flag = CurrentLaunchOptions?.SaveBatch != null;
		try
		{
			List<ModLoader.LoaderBase> list = new List<ModLoader.LoaderBase>
			{
				new ModLoader.LoaderTask<int, int>("获取 Java", McLaunchJava)
				{
					ProgressWeight = 4.0,
					Block = false
				},
				McLoginLoader,
				new ModLoader.LoaderCombo<string>("补全文件", ModDownload.DlClientFix(ModMinecraft.McInstanceSelected, CheckAssetsHash: false, DownloadAssetIndexInBackground: true))
				{
					ProgressWeight = 15.0,
					Show = false
				},
				new ModLoader.LoaderTask<string, int>("获取启动参数", McLaunchArgumentMain)
				{
					ProgressWeight = 2.0
				},
				new ModLoader.LoaderTask<int, int>("解压文件", McLaunchNatives)
				{
					ProgressWeight = 2.0
				},
				new ModLoader.LoaderTask<int, int>("预启动处理", (ModLoader.LoaderTask<int, int> a0) =>
				{
					McLaunchPrerun();
				})
				{
					ProgressWeight = 1.0
				},
				new ModLoader.LoaderTask<int, int>("执行自定义命令", McLaunchCustom)
				{
					ProgressWeight = 1.0
				},
				new ModLoader.LoaderTask<int, Process>("启动进程", McLaunchRun)
				{
					ProgressWeight = 2.0
				},
				new ModLoader.LoaderTask<Process, int>("等待游戏窗口出现", McLaunchWait)
				{
					ProgressWeight = 1.0
				},
				new ModLoader.LoaderTask<int, int>("结束处理", (ModLoader.LoaderTask<int, int> a0) =>
				{
					McLaunchEnd();
				})
				{
					ProgressWeight = 1.0
				}
			};
			switch (Settings.Get<int>("VersionRamOptimize", ModMinecraft.McInstanceSelected))
			{
			case 0:
				if (Settings.Get<bool>("LaunchArgumentRam"))
				{
					((ModLoader.LoaderCombo<string>)list[2]).Block = false;
					list.Insert(3, new ModLoader.LoaderTask<int, int>("内存优化", McLaunchMemoryOptimize)
					{
						ProgressWeight = 30.0
					});
				}
				break;
			case 1:
				((ModLoader.LoaderCombo<string>)list[2]).Block = false;
				list.Insert(3, new ModLoader.LoaderTask<int, int>("内存优化", McLaunchMemoryOptimize)
				{
					ProgressWeight = 30.0
				});
				break;
			}
			ModLoader.LoaderCombo<object> loaderCombo = new ModLoader.LoaderCombo<object>("Minecraft 启动", list)
			{
				Show = false
			};
			if (McLoginLoader.State == ModBase.LoadState.Finished)
			{
				McLoginLoader.State = ModBase.LoadState.Waiting;
			}
			McLaunchLoaderReal = loaderCombo;
			CanceledHint = null;
			loaderCombo.Start();
			ModLoader.LoaderTaskbarAdd(loaderCombo);
			while (loaderCombo.State == ModBase.LoadState.Loading)
			{
				ModMain.FrmLaunchLeft.Dispatcher.Invoke(ModMain.FrmLaunchLeft.LaunchingRefresh);
				Thread.Sleep(100);
			}
			ModMain.FrmLaunchLeft.Dispatcher.Invoke(ModMain.FrmLaunchLeft.LaunchingRefresh);
			switch (loaderCombo.State)
			{
			case ModBase.LoadState.Finished:
				ModMain.Hint(ModMinecraft.McInstanceSelected.Name + " 启动成功！", ModMain.HintType.Green);
				break;
			case ModBase.LoadState.Canceled:
				if (CanceledHint == null)
				{
					ModMain.Hint(flag ? "已取消导出启动脚本！" : "已取消启动！");
				}
				else
				{
					ModMain.Hint(CanceledHint, ModMain.HintType.Green);
				}
				break;
			case ModBase.LoadState.Failed:
				throw loaderCombo.Error;
			default:
				throw new Exception("错误的状态改变：" + loaderCombo.State);
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ExceptionExtensions.ThrowIfCanceled(ex4);
			Exception ex5 = ex4;
			while (true)
			{
				if (StringExtensions.StartsWithF(ex5.Message, "$", false))
				{
					ModMain.MyMsgBox(ex5.Message.TrimStart('$'), flag ? "导出启动脚本失败" : "启动失败");
					throw;
				}
				if (ex5.InnerException == null)
				{
					break;
				}
				ex5 = ex5.InnerException;
			}
			McLaunchLog("错误：" + ExceptionExtensions.GetDisplay(ex4, true), (LogLevel)1);
			Logger.Error(ex4, flag ? "导出启动脚本失败" : "Minecraft 启动失败", (LogBehavior)3, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
			throw;
		}
	}

	private static void McLaunchMemoryOptimize(ModLoader.LoaderTask<int, int> Loader)
	{
		_Closure_0024__12_002D0 arg = default;
		_Closure_0024__12_002D0 CS_0024_003C_003E8__locals3 = default(_Closure_0024__12_002D0);
		CS_0024_003C_003E8__locals3 = new _Closure_0024__12_002D0(arg);
		McLaunchLog("内存优化开始", (LogLevel)1);
		CS_0024_003C_003E8__locals3._0024VB_0024Local_Finished = false;
		ModBase.RunInNewThread(() =>
		{
			PageOtherTest.MemoryOptimize(ShowHint: false);
			CS_0024_003C_003E8__locals3._0024VB_0024Local_Finished = true;
		}, "Launch Memory Optimize");
		while (!CS_0024_003C_003E8__locals3._0024VB_0024Local_Finished && !Loader.IsCanceled)
		{
			if (Loader.Progress < 0.7)
			{
				Loader.Progress += 0.007;
			}
			else
			{
				Loader.Progress += (0.95 - Loader.Progress) * 0.02;
			}
			Thread.Sleep(100);
		}
	}

	private static void McLaunchPrecheck()
	{
		if (Settings.Get<bool>("SystemDebugDelay"))
		{
			Thread.Sleep(ModBase.RandomInteger(100, 2000));
		}
		if (ModMinecraft.McInstanceSelected.PathIndie.Contains("!") || ModMinecraft.McInstanceSelected.PathIndie.Contains(";"))
		{
			throw new Exception("游戏路径中不可包含 ! 或 ;（" + ModMinecraft.McInstanceSelected.PathIndie + "）");
		}
		if (ModMinecraft.McInstanceSelected.PathVersion.Contains("!") || ModMinecraft.McInstanceSelected.PathVersion.Contains(";"))
		{
			throw new Exception("游戏路径中不可包含 ! 或 ;（" + ModMinecraft.McInstanceSelected.PathVersion + "）");
		}
		if ((object)ModMinecraft.McInstanceSelected == null)
		{
			throw new Exception("未选择 Minecraft 版本！");
		}
		ModMinecraft.McInstanceSelected.Load();
		if (ModMinecraft.McInstanceSelected.State == ModMinecraft.McInstanceState.Error)
		{
			throw new Exception("Minecraft 存在问题：" + ModMinecraft.McInstanceSelected.Info);
		}
		string text = "";
		ModBase.RunInUiWait(() =>
		{
			text = McLoginAble(McLoginInput());
		});
		if (Operators.CompareString(text, "", TextCompare: false) != 0)
		{
			throw new ArgumentException(text);
		}
		if (CurrentLaunchOptions?.SaveBatch != null || Settings.Get<bool>("HintBuy") || Settings.Get<McLoginType>("LoginType") == McLoginType.Ms)
		{
			return;
		}
		// 2.14 特性：去掉「考虑一下正版？」的启动次数提示弹窗，只保留非中文环境的离线登录正版验证
		if (!(StringExtensions.StartsWithF(CultureInfo.CurrentCulture.Name, "zh", false) || StringExtensions.StartsWithF(CultureInfo.CurrentUICulture.Name, "zh", false)))
		{
			if (Settings.Get<McLoginType>("LoginType") != McLoginType.Legacy)
			{
				return;
			}
			switch (ModMain.MyMsgBox("你必须先登录正版账号，才能进行离线登录！", "正版验证", "购买正版", "试玩", "返回", IsWarn: false, HighLight: true, ForceWait: false, () =>
			{
				ModBase.OpenWebsite("https://www.xbox.com/zh-cn/games/store/minecraft-java-bedrock-edition-for-pc/9nxp44l49shj");
			}))
			{
			case 2:
				ModMain.Hint("游戏将以试玩模式启动！", ModMain.HintType.Red);
				CurrentLaunchOptions.ExtraGameArgs.Add("--demo");
				break;
			case 3:
				throw new OperationCanceledException();
			}
		}
	}

	public static string McLoginName()
	{
		switch (Settings.Get<McLoginType>("LoginType"))
		{
		case McLoginType.Ms:
			if (Operators.CompareString(Settings.Get<string>("CacheMsV2Name"), "", TextCompare: false) != 0)
			{
				return Settings.Get<string>("CacheMsV2Name");
			}
			break;
		case McLoginType.Legacy:
			if (Operators.CompareString(Settings.Get<string>("LoginLegacyName"), "", TextCompare: false) != 0)
			{
				return StringExtensions.BeforeFirst(Settings.Get<string>("LoginLegacyName").ToString(), "\u00a8", false);
			}
			break;
		case McLoginType.Nide:
			if (Operators.CompareString(Settings.Get<string>("CacheNideName"), "", TextCompare: false) != 0)
			{
				return Settings.Get<string>("CacheNideName");
			}
			break;
		case McLoginType.Auth:
			if (Operators.CompareString(Settings.Get<string>("CacheAuthName"), "", TextCompare: false) != 0)
			{
				return Settings.Get<string>("CacheAuthName");
			}
			break;
		}
		if (Operators.CompareString(Settings.Get<string>("CacheMsV2Name"), "", TextCompare: false) != 0)
		{
			return Settings.Get<string>("CacheMsV2Name");
		}
		if (Operators.CompareString(Settings.Get<string>("CacheNideName"), "", TextCompare: false) != 0)
		{
			return Settings.Get<string>("CacheNideName");
		}
		if (Operators.CompareString(Settings.Get<string>("CacheAuthName"), "", TextCompare: false) != 0)
		{
			return Settings.Get<string>("CacheAuthName");
		}
		if (Operators.CompareString(Settings.Get<string>("LoginLegacyName"), "", TextCompare: false) != 0)
		{
			return StringExtensions.BeforeFirst(Settings.Get<string>("LoginLegacyName").ToString(), "\u00a8", false);
		}
		return null;
	}

	public static string McLoginAble()
	{
		switch (Settings.Get<McLoginType>("LoginType"))
		{
		case McLoginType.Ms:
			if (Operators.CompareString(Settings.Get<string>("CacheMsV2OAuthRefresh"), "", TextCompare: false) == 0)
			{
				return ModMain.FrmLoginMs.IsVaild();
			}
			return "";
		case McLoginType.Legacy:
			return ModMain.FrmLoginLegacy.IsVaild();
		case McLoginType.Nide:
			if (Operators.CompareString(Settings.Get<string>("CacheNideAccess"), "", TextCompare: false) == 0)
			{
				return ModMain.FrmLoginNide.IsVaild();
			}
			return "";
		case McLoginType.Auth:
			if (Operators.CompareString(Settings.Get<string>("CacheAuthAccess"), "", TextCompare: false) == 0)
			{
				return ModMain.FrmLoginAuth.IsVaild();
			}
			return "";
		default:
			return "未知的登录方式";
		}
	}

	public static string McLoginAble(McLoginData LoginData)
	{
		return LoginData.Type switch
		{
			McLoginType.Ms => PageLoginMs.IsVaild((McLoginMs)LoginData), 
			McLoginType.Legacy => PageLoginLegacy.IsVaild((McLoginLegacy)LoginData), 
			McLoginType.Nide => PageLoginNide.IsVaild((McLoginServer)LoginData), 
			McLoginType.Auth => PageLoginAuth.IsVaild((McLoginServer)LoginData), 
			_ => "未知的登录方式", 
		};
	}

	public static McLoginData McLoginInput()
	{
		McLoginData result = null;
		McLoginType mcLoginType = Settings.Get<McLoginType>("LoginType");
		try
		{
			switch (mcLoginType)
			{
			case McLoginType.Legacy:
				result = PageLoginLegacy.GetLoginData();
				break;
			case McLoginType.Ms:
				result = ((Operators.CompareString(Settings.Get<string>("CacheMsV2OAuthRefresh"), "", TextCompare: false) != 0) ? PageLoginMsSkin.GetLoginData() : PageLoginMs.GetLoginData());
				break;
			case McLoginType.Nide:
				result = ((Operators.CompareString(Settings.Get<string>("CacheNideAccess"), "", TextCompare: false) != 0) ? PageLoginNideSkin.GetLoginData() : PageLoginNide.GetLoginData());
				break;
			case McLoginType.Auth:
				result = ((Operators.CompareString(Settings.Get<string>("CacheAuthAccess"), "", TextCompare: false) != 0) ? PageLoginAuthSkin.GetLoginData() : PageLoginAuth.GetLoginData());
				break;
			}
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception innerException = ex;
			throw new Exception($"获取登录输入信息失败（{mcLoginType}）", innerException);
		}
	}

	private static void McLoginStart(ModLoader.LoaderTask<McLoginData, McLoginResult> Data)
	{
		McLaunchLog("登录加载已开始", (LogLevel)1);
		string text = McLoginAble(Data.Input);
		if (Operators.CompareString(text, "", TextCompare: false) != 0)
		{
			throw new ArgumentException(text);
		}
		ModLoader.LoaderBase loaderBase = null;
		switch (Data.Input.Type)
		{
		case McLoginType.Ms:
			loaderBase = McLoginMsLoader;
			break;
		case McLoginType.Legacy:
			loaderBase = McLoginLegacyLoader;
			break;
		case McLoginType.Nide:
			loaderBase = McLoginNideLoader;
			break;
		case McLoginType.Auth:
			loaderBase = McLoginAuthLoader;
			break;
		}
		loaderBase.WaitForExit(Data.Input, McLoginLoader, Data.IsForceRestarting);
		object obj = NewLateBinding.LateGet(loaderBase, null, "Output", new object[0], null, null, null);
		Data.Output = ((obj != null) ? ((McLoginResult)obj) : default(McLoginResult));
		ModBase.RunInUi(() =>
		{
			ModMain.FrmLaunchLeft.RefreshPage(KeepInput: true, Anim: false);
		});
		McLaunchLog("登录加载已结束", (LogLevel)1);
	}

	private static void McLoginMsStart(ModLoader.LoaderTask<McLoginMs, McLoginResult> Data)
	{
		if (!string.IsNullOrEmpty(Data.Input.SessionId))
		{
			lock (AccountSessions.MicrosoftSessionLock(Data.Input.SessionId))
				LoginMicrosoft(Data);
		}
		else
		{
			LoginMicrosoft(Data);
		}
	}

	private static void LoginMicrosoft(ModLoader.LoaderTask<McLoginMs, McLoginResult> Data)
	{
		McLoginMs input = Data.Input;
		if (Data.IsCanceled) throw new OperationCanceledException();
		var saved = string.IsNullOrEmpty(input.SessionId) ? null :
			AccountSessions.Get(input.SessionId, "Ms") ?? throw new InvalidOperationException("$这个账号的会话已被删除，请重新添加。");
		string userName = saved?.Name ?? input.UserName;
		string refresh = saved?.Get("OAuthRefresh") ?? input.OAuthRefreshToken;
		McLaunchLog("登录方式：正版（" + (string.IsNullOrEmpty(userName) ? "尚未登录" : userName) + "）", (LogLevel)1);
		Data.Progress = 0.05;
		long expires = Settings.Get<long>("CacheMsV2Expires");
		string activeUuid = Settings.Get<string>("CacheMsV2Uuid");
		if (!Data.IsForceRestarting && expires > ModBase.GetUnixTimestampUtc() &&
		    !string.IsNullOrEmpty(refresh) && refresh == Settings.Get<string>("CacheMsV2OAuthRefresh") &&
		    Guid.TryParse(activeUuid, out _) && !string.IsNullOrEmpty(Settings.Get<string>("CacheMsV2Access")))
		{
			Data.Output = new McLoginResult
			{
				Name = userName, Type = "Microsoft", AccessToken = Settings.Get<string>("CacheMsV2Access"),
				Uuid = activeUuid, ClientToken = activeUuid, ProfileJson = Settings.Get<string>("CacheMsV2ProfileJson")
			};
			McLaunchLog("无需登录，AccessToken 尚未过期", (LogLevel)1);
			Settings.Set("HintBuy", true);
			return;
		}

		var oauth = !string.IsNullOrEmpty(refresh) ? MsLoginStep1Refresh(refresh) : ("Relogin", "");
		bool refreshed = oauth.Item1 != "Relogin";
		if (!refreshed)
		{
			oauth = MsLoginStep1New(Data);
		}
		else if (saved?.IsLegacy == true)
		{
			saved = AccountSessions.UpdateLegacyRefresh(saved, oauth.Item2) ??
				throw new InvalidOperationException("$这个账号的会话已被删除，请重新添加。");
		}
		if (Data.IsCanceled) throw new OperationCanceledException();
		Data.Progress = 0.25;
		string xbox = MsLoginStep2(oauth.Item1);
		if (Data.IsCanceled) throw new OperationCanceledException();
		Data.Progress = 0.4;
		var xsts = MsLoginStep3(xbox);
		if (Data.IsCanceled) throw new OperationCanceledException();
		Data.Progress = 0.55;
		var minecraft = MsLoginStep4(xsts);
		if (Data.IsCanceled) throw new OperationCanceledException();
		Data.Progress = 0.7;
		MsLoginStep5(minecraft.AccessToken);
		if (Data.IsCanceled) throw new OperationCanceledException();
		Data.Progress = 0.85;
		var profile = MsLoginStep6(minecraft.AccessToken);
		if (Data.IsCanceled) throw new OperationCanceledException();

		if (saved != null && !saved.IsLegacy && Guid.TryParse(saved.Id, out Guid expected) &&
		    (!Guid.TryParse(profile.UUID, out Guid actual) || expected != actual))
			throw new InvalidOperationException("$登录的微软账号与选中的玩家不同，请使用对应的微软账号。");
		// With an expired token, only replace a name-only entry if reauthentication returned that player.
		var legacy = saved?.IsLegacy == true && (refreshed || string.Equals(saved.Name, profile.UserName, StringComparison.OrdinalIgnoreCase))
			? saved : null;
		Data.Progress = 0.98;
		AccountSessions.SaveMicrosoft(profile.UUID, profile.UserName, oauth.Item2, minecraft.AccessToken,
			profile.ProfileJson, minecraft.ExpiresAt, legacy);
		Data.Output = new McLoginResult
		{
			AccessToken = minecraft.AccessToken, Name = profile.UserName, Uuid = profile.UUID,
			Type = "Microsoft", ClientToken = profile.UUID, ProfileJson = profile.ProfileJson
		};
		McLaunchLog($"微软登录结束，AccessToken 将在 {DateTimeOffset.FromUnixTimeSeconds(minecraft.ExpiresAt).LocalDateTime} 过期", (LogLevel)1);
		Settings.Set("HintBuy", true);
	}

	internal static bool MigrateMicrosoftSession(AccountSessions.Session legacy)
	{
		var oauth = MsLoginStep1Refresh(legacy.Get("OAuthRefresh"), interactive: false);
		if (oauth.OAuthAccessToken == "Relogin") return false;
		// Save a rotated refresh token even when the later Xbox or Minecraft requests fail.
		legacy = AccountSessions.UpdateLegacyRefresh(legacy, oauth.OAuthRefreshToken);
		if (legacy == null) return false;
		string xbox = MsLoginStep2(oauth.OAuthAccessToken);
		var xsts = MsLoginStep3(xbox, interactive: false);
		var minecraft = MsLoginStep4(xsts, interactive: false);
		var profile = MsLoginStep6(minecraft.AccessToken, interactive: false);
		return AccountSessions.ConvertLegacy(legacy, profile.UUID, profile.UserName, profile.ProfileJson);
	}

	internal static AccountSessions.Session ReadMicrosoftAppearance(string id, bool renewAccess)
	{
		var session = AccountSessions.Get(id, "Ms") ??
			throw new InvalidOperationException("$这个账号的会话已被删除。");
		if (session.IsLegacy)
			throw new InvalidOperationException("$请先完成该账号的登录，以确认玩家 UUID。");

		string access = session.Get("Access");
		if (!renewAccess && access.Length > 0)
		{
			try
			{
				var cachedProfile = MsLoginStep6(access, interactive: false, fresh: true);
				return AccountSessions.SaveMicrosoftAppearance(session, cachedProfile.UUID, cachedProfile.UserName, cachedProfile.ProfileJson);
			}
			catch (HttpRequestCodeException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized) { }
		}

		string refresh = session.Get("OAuthRefresh");
		if (refresh.Length == 0) throw new InvalidOperationException("$该账号需要重新登录后才能修改外观。");
		var oauth = MsLoginStep1Refresh(refresh, interactive: false);
		if (oauth.OAuthAccessToken == "Relogin")
			throw new InvalidOperationException("$该账号的会话已过期，请重新登录后再编辑。");

		string xbox = MsLoginStep2(oauth.OAuthAccessToken);
		var xsts = MsLoginStep3(xbox, interactive: false);
		var minecraft = MsLoginStep4(xsts, interactive: false);
		var profile = MsLoginStep6(minecraft.AccessToken, interactive: false, fresh: true);
		return AccountSessions.SaveMicrosoftAppearance(session, profile.UUID, profile.UserName, profile.ProfileJson,
			oauth.OAuthRefreshToken, minecraft.AccessToken, minecraft.ExpiresAt);
	}

	private static void McLoginServerStart(ModLoader.LoaderTask<McLoginServer, McLoginResult> Data)
	{
		McLoginServer input = Data.Input;
		var saved = input.SavedSession;
		if (saved != null && !AccountSessions.SameServer(saved.Get("Server"), input.BaseUrl))
			throw new InvalidOperationException("$这个会话属于其他登录服务器。");
		bool flag = false;
		bool flag2 = false;
		McLaunchLog("登录方式：" + input.Description, (LogLevel)1);
		Data.Progress = 0.05;
		if (saved != null ? saved.Get("Access").Length == 0 || saved.Get("Client").Length == 0 :
		    (input.ForceReselectProfile || !AccountSessions.CanUseActiveServer(input.Token, input.BaseUrl) ||
		     Operators.CompareString(Settings.Get<string>("Cache" + input.Token + "Username"), input.UserName, TextCompare: false) != 0 || Operators.CompareString(Settings.Get<string>("Cache" + input.Token + "Pass"), input.Password, TextCompare: false) != 0 || Operators.CompareString(Settings.Get<string>("Cache" + input.Token + "Access"), "", TextCompare: false) == 0 || Operators.CompareString(Settings.Get<string>("Cache" + input.Token + "Client"), "", TextCompare: false) == 0 || Operators.CompareString(Settings.Get<string>("Cache" + input.Token + "Uuid"), "", TextCompare: false) == 0 || Operators.CompareString(Settings.Get<string>("Cache" + input.Token + "Name"), "", TextCompare: false) == 0))
		{
			goto IL_021d;
		}
		try
		{
			if (Data.IsCanceled)
			{
				throw new OperationCanceledException();
			}
			McLoginRequestValidate(ref Data);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Warn(ex2, "验证登录失败", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
			if (ExceptionExtensions.IsBadNetwork(ex2))
			{
				throw new Exception("$登录失败：你的网络环境不佳，导致难以连接到海外服务器。\r\n请稍后再试，或使用加速器、VPN 改善网络环境。");
			}
			ProjectData.ClearProjectError();
			goto IL_019d;
		}
		goto IL_027b;
		IL_021d:
		if (saved != null && (string.IsNullOrEmpty(input.UserName) || string.IsNullOrEmpty(input.Password)))
			throw new InvalidOperationException("$会话已失效，请在对应版本的启动页重新登录。");
		try
		{
			if (Data.IsCanceled)
			{
				throw new OperationCanceledException();
			}
			flag = McLoginRequestLogin(ref Data);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			McLaunchLog("登录失败：" + ExceptionExtensions.GetDisplay(ex4, true), (LogLevel)1);
			throw;
		}
		if (flag)
		{
			McLaunchLog("重新进行刷新登录", (LogLevel)1);
			flag2 = true;
			Data.Progress = 0.65;
			goto IL_01ad;
		}
		goto IL_027b;
		IL_027b:
		Data.Progress = 0.95;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		checked
		{
			try
			{
				if (Operators.CompareString(Settings.Get<string>("Login" + input.Token + "Email"), "", TextCompare: false) != 0)
				{
					list.AddRange(StringExtensions.Split(Settings.Get<string>("Login" + input.Token + "Email"), "\u00a8", false));
				}
				if (Operators.CompareString(Settings.Get<string>("Login" + input.Token + "Pass"), "", TextCompare: false) != 0)
				{
					list2.AddRange(StringExtensions.Split(Settings.Get<string>("Login" + input.Token + "Pass"), "\u00a8", false));
				}
				int num = list.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					dictionary.Add(list[i], list2[i]);
				}
				dictionary.Remove(input.UserName);
				list = new List<string>(dictionary.Keys);
				list.Insert(0, input.UserName);
				list2 = new List<string>(dictionary.Values);
				list2.Insert(0, input.Password);
				Settings.Set("Login" + input.Token + "Email", EnumerableExtensions.Join((IEnumerable)list, '\u00a8'));
				Settings.Set("Login" + input.Token + "Pass", EnumerableExtensions.Join((IEnumerable)list2, '\u00a8'));
				return;
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				Logger.Error(ex6, "保存启动记录失败", (LogBehavior)2, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
				Settings.Set("Login" + input.Token + "Email", "");
				Settings.Set("Login" + input.Token + "Pass", "");
				ProjectData.ClearProjectError();
				return;
			}
		}
		IL_019d:
		Data.Progress = 0.25;
		goto IL_01ad;
		IL_01ad:
		try
		{
			if (Data.IsCanceled)
			{
				throw new OperationCanceledException();
			}
			McLoginRequestRefresh(ref Data, flag);
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			McLaunchLog("刷新登录失败：" + ExceptionExtensions.GetDisplay(ex8, true), (LogLevel)1);
			if (flag2)
			{
				throw new Exception("二轮刷新登录失败", ex8);
			}
			ProjectData.ClearProjectError();
			goto IL_01ff;
		}
		goto IL_027b;
		IL_01ff:
		Data.Progress = (flag ? 0.85 : 0.45);
		goto IL_021d;
	}

	private static void McLoginLegacyStart(ModLoader.LoaderTask<McLoginLegacy, McLoginResult> Data)
	{
		McLoginLegacy input = Data.Input;
		McLaunchLog("登录方式：离线（" + input.UserName + "）", (LogLevel)1);
		Data.Progress = 0.1;
		ref McLoginResult output = ref Data.Output;
		output.Name = input.UserName;
		output.Uuid = McLoginLegacyUuidWithCustomSkin(input.UserName, input.SkinType, input.SkinName);
		output.Type = "Legacy";
		Data.Output.AccessToken = Data.Output.Uuid;
		Data.Output.ClientToken = Data.Output.Uuid;
		List<string> list = new List<string>();
		if (Operators.CompareString(Settings.Get<string>("LoginLegacyName"), "", TextCompare: false) != 0)
		{
			list.AddRange(StringExtensions.Split(Settings.Get<string>("LoginLegacyName").ToString(), "\u00a8", false));
		}
		list.Remove(input.UserName);
		list.Insert(0, input.UserName);
		Settings.Set("LoginLegacyName", EnumerableExtensions.Join((IEnumerable)list, '\u00a8'));
	}

	private static void McLoginRequestValidate(ref ModLoader.LoaderTask<McLoginServer, McLoginResult> Data)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected Obj, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected Obj, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected Obj, but got Unknown
		McLaunchLog("验证登录开始（Validate, " + Data.Input.Token + "）", (LogLevel)1);
		var saved = Data.Input.SavedSession;
		string text = saved?.Get("Access") ?? Settings.Get<string>("Cache" + Data.Input.Token + "Access");
		string text2 = saved?.Get("Client") ?? Settings.Get<string>("Cache" + Data.Input.Token + "Client");
		string uuid = saved?.Id ?? Settings.Get<string>("Cache" + Data.Input.Token + "Uuid");
		string name = saved?.Name ?? Settings.Get<string>("Cache" + Data.Input.Token + "Name");
		JObject val = new JObject(new object[3]
		{
			(object)new JProperty("accessToken", (object)text),
			(object)new JProperty("clientToken", (object)text2),
			(object)new JProperty("requestUser", (object)true)
		});
		ModNet.NetRequestByClientRetry(Data.Input.BaseUrl + "/validate", HttpMethod.Post, null, ((JToken)val).ToString((Formatting)0, new JsonConverter[0]), "application/json; charset=utf-8", "*/*", new string[1, 2] { { "Accept-Language", "zh-CN" } });
		Data.Output.AccessToken = text;
		Data.Output.ClientToken = text2;
		Data.Output.Uuid = uuid;
		Data.Output.Name = name;
		Data.Output.Type = Data.Input.Token;
		if (saved != null)
		{
			if (Data.IsCanceled) throw new OperationCanceledException();
			AccountSessions.SaveServer(Data.Input.Token, Data.Output, Data.Input);
		}
		McLaunchLog("验证登录成功（Validate, " + Data.Input.Token + "）", (LogLevel)1);
	}

	private static void McLoginRequestRefresh(ref ModLoader.LoaderTask<McLoginServer, McLoginResult> Data, bool RequestUser)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected Obj, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected Obj, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Obj, but got Unknown
		McLaunchLog("刷新登录开始（Refresh, " + Data.Input.Token + "）", (LogLevel)1);
		var saved = Data.Input.SavedSession;
		string name = saved?.Name ?? Settings.Get<string>($"Cache{Data.Input.Token}Name");
		string uuid = saved?.Id ?? Settings.Get<string>($"Cache{Data.Input.Token}Uuid");
		string access = saved == null ? Settings.Get<string>($"Cache{Data.Input.Token}Access") :
			RequestUser ? Data.Output.AccessToken : saved.Get("Access");
		JObject val = (JObject)StringExtensions.DeserializeJson(ModNet.NetRequestByClientRetry(Data.Input.BaseUrl + "/refresh", HttpMethod.Post, null, ((JToken)new JObject(new object[3]
		{
			(object)new JProperty("selectedProfile", (object)new JObject(new object[2]
			{
				(object)new JProperty("name", (object)name),
				(object)new JProperty("id", (object)uuid)
			})),
			(object)new JProperty("accessToken", (object)access),
			(object)new JProperty("requestUser", (object)true)
		})).ToString((Formatting)0, new JsonConverter[0]), "application/json; charset=utf-8", "*/*", new string[1, 2] { { "Accept-Language", "zh-CN" } }, RequireJson: true));
		if (val["selectedProfile"] == null)
		{
			throw new Exception("选择的角色 " + name + " 无效！");
		}
		Data.Output.AccessToken = val["accessToken"].ToString();
		Data.Output.ClientToken = val["clientToken"].ToString();
		Data.Output.Uuid = val["selectedProfile"][(object)"id"].ToString();
		Data.Output.Name = val["selectedProfile"][(object)"name"].ToString();
		Data.Output.Type = Data.Input.Token;
		if (Data.IsCanceled) throw new OperationCanceledException();
		AccountSessions.SaveServer(Data.Input.Token, Data.Output, Data.Input);
		McLaunchLog("刷新登录成功（Refresh, " + Data.Input.Token + "）", (LogLevel)1);
	}

	private static bool McLoginRequestLogin(ref ModLoader.LoaderTask<McLoginServer, McLoginResult> Data)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected Obj, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected Obj, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected Obj, but got Unknown
		//IL_0509: Unknown result type (might be due to invalid IL or missing references)
		bool result;
		try
		{
			_Closure_0024__35_002D0 arg = default;
			_Closure_0024__35_002D0 CS_0024_003C_003E8__locals24 = default(_Closure_0024__35_002D0);
			CS_0024_003C_003E8__locals24 = new _Closure_0024__35_002D0(arg);
			bool flag = false;
			McLaunchLog("登录开始（Login, " + Data.Input.Token + "）", (LogLevel)1);
			JObject val = new JObject(new object[4]
			{
				(object)new JProperty("agent", (object)new JObject(new object[2]
				{
					(object)new JProperty("name", (object)"Minecraft"),
					(object)new JProperty("version", (object)1)
				})),
				(object)new JProperty("username", (object)Data.Input.UserName),
				(object)new JProperty("password", (object)Data.Input.Password),
				(object)new JProperty("requestUser", (object)true)
			});
			CS_0024_003C_003E8__locals24._0024VB_0024Local_LoginJson = (JObject)StringExtensions.DeserializeJson(ModNet.NetRequestByClientRetry(Data.Input.BaseUrl + "/authenticate", HttpMethod.Post, null, ((JToken)val).ToString((Formatting)0, new JsonConverter[0]), "application/json; charset=utf-8", "*/*", new string[1, 2] { { "Accept-Language", "zh-CN" } }, RequireJson: true));
			if (((IEnumerable<JToken>)CS_0024_003C_003E8__locals24._0024VB_0024Local_LoginJson["availableProfiles"]).Count() == 0)
			{
				if (Data.Input.ForceReselectProfile)
				{
					ModMain.Hint("你还没有创建角色，无法更换！", ModMain.HintType.Red);
				}
				throw new Exception("$你还没有创建角色，请在创建角色后再试！");
			}
			if (Data.Input.ForceReselectProfile && EnumerableExtensions.IsSingle<JToken>((IEnumerable<JToken>)CS_0024_003C_003E8__locals24._0024VB_0024Local_LoginJson["availableProfiles"]))
			{
				ModMain.Hint("你的账户中只有一个角色，无法更换！", ModMain.HintType.Red);
			}
			CS_0024_003C_003E8__locals24._0024VB_0024Local_SelectedName = null;
			CS_0024_003C_003E8__locals24._0024VB_0024Local_SelectedId = null;
			if (Data.Input.SavedSession is AccountSessions.Session saved)
			{
				JObject login = CS_0024_003C_003E8__locals24._0024VB_0024Local_LoginJson;
				var profile = ((IEnumerable<JToken>)login["availableProfiles"])
					.FirstOrDefault(item => Guid.TryParse((string)item["id"], out Guid id) && id.ToString("N") == saved.Id.ToLowerInvariant());
				if (profile == null) throw new InvalidOperationException("$这个账号在登录服务器上已找不到所选角色。");

				CS_0024_003C_003E8__locals24._0024VB_0024Local_SelectedName = (string)profile["name"];
				CS_0024_003C_003E8__locals24._0024VB_0024Local_SelectedId = (string)profile["id"];
				flag = !Guid.TryParse((string)login["selectedProfile"]?["id"], out Guid selected) || selected.ToString("N") != saved.Id.ToLowerInvariant();
			}
			else if ((CS_0024_003C_003E8__locals24._0024VB_0024Local_LoginJson["selectedProfile"] == null || Data.Input.ForceReselectProfile) && ((IEnumerable<JToken>)CS_0024_003C_003E8__locals24._0024VB_0024Local_LoginJson["availableProfiles"]).Count() > 1)
			{
				flag = true;
				string right = Settings.Get<string>("Cache" + Data.Input.Token + "Uuid");
				foreach (JToken item in (IEnumerable<JToken>)CS_0024_003C_003E8__locals24._0024VB_0024Local_LoginJson["availableProfiles"])
				{
					if (Operators.CompareString(item[(object)"id"].ToString(), right, TextCompare: false) == 0)
					{
						CS_0024_003C_003E8__locals24._0024VB_0024Local_SelectedName = item[(object)"name"].ToString();
						CS_0024_003C_003E8__locals24._0024VB_0024Local_SelectedId = item[(object)"id"].ToString();
						McLaunchLog("根据缓存选择的角色：" + CS_0024_003C_003E8__locals24._0024VB_0024Local_SelectedName, (LogLevel)1);
					}
				}
				if (CS_0024_003C_003E8__locals24._0024VB_0024Local_SelectedName == null)
				{
					McLaunchLog("要求玩家选择角色", (LogLevel)1);
					ModBase.RunInUiWait(() =>
					{
						List<IMyRadio> list = new List<IMyRadio>();
						List<JToken> list2 = new List<JToken>();
						foreach (JToken item2 in (IEnumerable<JToken>)CS_0024_003C_003E8__locals24._0024VB_0024Local_LoginJson["availableProfiles"])
						{
							list.Add(new MyRadioBox
							{
								Text = item2[(object)"name"].ToString()
							});
							list2.Add(item2);
						}
						int value = ModMain.MyMsgBoxSelect(list, "选择使用的角色").Value;
						CS_0024_003C_003E8__locals24._0024VB_0024Local_SelectedName = list2[value][(object)"name"].ToString();
						CS_0024_003C_003E8__locals24._0024VB_0024Local_SelectedId = list2[value][(object)"id"].ToString();
					});
					McLaunchLog("玩家选择的角色：" + CS_0024_003C_003E8__locals24._0024VB_0024Local_SelectedName, (LogLevel)1);
				}
			}
			else
			{
				CS_0024_003C_003E8__locals24._0024VB_0024Local_SelectedName = CS_0024_003C_003E8__locals24._0024VB_0024Local_LoginJson["selectedProfile"][(object)"name"].ToString();
				CS_0024_003C_003E8__locals24._0024VB_0024Local_SelectedId = CS_0024_003C_003E8__locals24._0024VB_0024Local_LoginJson["selectedProfile"][(object)"id"].ToString();
			}
			Data.Output.AccessToken = CS_0024_003C_003E8__locals24._0024VB_0024Local_LoginJson["accessToken"].ToString();
			Data.Output.ClientToken = CS_0024_003C_003E8__locals24._0024VB_0024Local_LoginJson["clientToken"].ToString();
			Data.Output.Name = CS_0024_003C_003E8__locals24._0024VB_0024Local_SelectedName;
			Data.Output.Uuid = CS_0024_003C_003E8__locals24._0024VB_0024Local_SelectedId;
			Data.Output.Type = Data.Input.Token;
			if (Data.IsCanceled) throw new OperationCanceledException();
			if (!flag || Data.Input.SavedSession == null)
				AccountSessions.SaveServer(Data.Input.Token, Data.Output, Data.Input);
			McLaunchLog("登录成功（Login, " + Data.Input.Token + "）", (LogLevel)1);
			result = flag;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			string display = ExceptionExtensions.GetDisplay(ex2, false);
			Logger.Info(ex2, "登录失败原始错误信息", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
			if (ex2 is HttpRequestCodeException)
			{
				string text = null;
				try
				{
					string response = ((HttpRequestCodeException)ex2).Response;
					if (StringExtensions.ContainsIgnoreCase(response, "errorMessage"))
					{
						text = StringExtensions.DeserializeJson(response)[(object)"errorMessage"].ToString();
					}
				}
				catch (Exception projectError)
				{
					ProjectData.SetProjectError(projectError);
					ProjectData.ClearProjectError();
				}
				if (!string.IsNullOrWhiteSpace(text))
				{
					if (text.Contains("密码错误") || StringExtensions.ContainsIgnoreCase(text, "Incorrect username or password"))
					{
						McLaunchLog("密码错误，退出登录", (LogLevel)1);
						switch (Data.Input.SavedSession == null ? Data.Input.Type : McLoginType.Legacy)
						{
						case McLoginType.Auth:
							ModBase.RunInUi(PageLoginAuthSkin.ExitLogin);
							break;
						case McLoginType.Nide:
							ModBase.RunInUi(PageLoginNideSkin.ExitLogin);
							break;
						}
					}
					throw new Exception("$登录失败：" + text);
				}
			}
			if (!display.Contains("(403)"))
			{
				if (ExceptionExtensions.IsBadNetwork(ex2))
				{
					throw new Exception("$登录失败：你的网络环境不佳，导致难以连接到海外服务器。\r\n请稍后再试，或使用加速器、VPN 改善网络环境。");
				}
				if (StringExtensions.StartsWithF(ex2.Message, "$", false))
				{
					throw;
				}
				throw new Exception("登录失败：" + ex2.Message, ex2);
			}
			switch (Data.Input.Type)
			{
			case McLoginType.Auth:
				throw new Exception("$登录失败，以下为可能的原因：\r\n - 输入的账号或密码错误。\r\n - 登录尝试过于频繁，导致被暂时屏蔽。请不要操作，等待 10 分钟后再试。\r\n - 只注册了账号，但没有在皮肤站新建角色。");
			case McLoginType.Nide:
				throw new Exception("$登录失败，以下为可能的原因：\r\n - 输入的账号或密码错误。\r\n - 密码错误次数过多，导致被暂时屏蔽。请不要操作，等待 10 分钟后再试。\r\n" + (Data.Input.UserName.Contains("@") ? "" : " - 登录账号应为邮箱或统一通行证账号，而非游戏角色 ID。\r\n") + " - 只注册了账号，但没有加入对应服务器。");
			default:
				result = false;
				ProjectData.ClearProjectError();
				break;
			}
		}
		return result;
	}

	private static (string OAuthAccessToken, string OAuthRefreshToken) MsLoginStep1New(ModLoader.LoaderTask<McLoginMs, McLoginResult> Data)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		ModMain.MyMsgBoxConverter myMsgBoxConverter;
		while (true)
		{
			McLaunchLog("开始微软登录步骤 1/6（原始登录）", (LogLevel)1);
			JObject val = (JObject)StringExtensions.DeserializeJson(ModNet.NetRequestByClientRetry("https://login.microsoftonline.com/consumers/oauth2/v2.0/devicecode", HttpMethod.Post, null, string.Format("client_id={0}&tenant=/consumers&scope=XboxLive.signin%20offline_access", "fe72edc2-3a6f-4280-90e8-e2beb64ce7e1"), "application/x-www-form-urlencoded", "*/*", null, RequireJson: true));
			McLaunchLog("网页登录地址：" + val["verification_uri"].ToString(), (LogLevel)1);
			myMsgBoxConverter = new ModMain.MyMsgBoxConverter
			{
				Content = val,
				ForceWait = true,
				Type = ModMain.MyMsgBoxType.Login
			};
			ModMain.WaitingMyMsgBox.Enqueue(myMsgBoxConverter);
			while (myMsgBoxConverter.Result == null)
			{
				Thread.Sleep(100);
			}
			if (!(myMsgBoxConverter.Result is ModBase.RestartException))
			{
				break;
			}
			if (ModMain.MyMsgBox(string.Format("请在登录时选择 {0}其他登录方法{1}，然后选择 {2}使用我的密码{3}。{4}如果没有该选项，请选择 {5}设置密码{6}，设置完毕后再登录。", ModBase.vbLQ, ModBase.vbRQ, ModBase.vbLQ, ModBase.vbRQ, "\r\n", ModBase.vbLQ, ModBase.vbRQ), "需要使用密码登录", "重新登录", "设置密码", "取消", IsWarn: false, HighLight: true, ForceWait: false, null, () =>
			{
				ModBase.OpenWebsite("https://account.live.com/password/Change");
			}) != 1)
			{
				throw new OperationCanceledException();
			}
		}
		if (myMsgBoxConverter.Result is Exception)
		{
			throw (Exception)myMsgBoxConverter.Result;
		}
		(string, string) result = (Conversions.ToString(NewLateBinding.LateIndexGet(myMsgBoxConverter.Result, new object[1] { 0 }, null)), Conversions.ToString(NewLateBinding.LateIndexGet(myMsgBoxConverter.Result, new object[1] { 1 }, null)));
		return result;
	}

	private static (string OAuthAccessToken, string OAuthRefreshToken) MsLoginStep1Refresh(string Code, bool interactive = true)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		//IL_008b: Expected Obj, but got Unknown
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		McLaunchLog("开始微软登录步骤 1/6（刷新登录）", (LogLevel)1);
		string text;
		(string, string) result;
		try
		{
			text = ModNet.NetRequestByClientMultiple("https://login.live.com/oauth20_token.srf", HttpMethod.Post, 2, string.Format("client_id={0}&refresh_token={1}&grant_type=refresh_token&scope=XboxLive.signin%20offline_access", "fe72edc2-3a6f-4280-90e8-e2beb64ce7e1", StringUtils.FormUrlEscape(Code)), "application/x-www-form-urlencoded", "*/*", new string[2, 2]
			{
				{ "Accept-Language", "en-US,en;q=0.5" },
				{ "X-Requested-With", "XMLHttpRequest" }
			});
		}
		catch (HttpRequestCodeException ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			HttpRequestCodeException ex2 = ex;
			string response = ex2.Response ?? "";
			if (StringExtensions.ContainsIgnoreCase(response, "\"invalid_grant\"") || StringExtensions.ContainsIgnoreCase(response, "must sign in again") || StringExtensions.ContainsIgnoreCase(response, "password expired") || (response.Contains("refresh_token") && StringExtensions.ContainsIgnoreCase(response, "is not valid")) || StringExtensions.ContainsIgnoreCase(response, "expired"))
			{
				result = ("Relogin", "");
				ProjectData.ClearProjectError();
				goto IL_019e;
			}
			if (interactive && response.Contains("Account security interrupt"))
			{
				ModMain.MyMsgBox("该账号由于安全问题无法登陆，请前往微软账户页获取更多信息。", "登录失败", "我知道了", "", "", IsWarn: true);
				throw new OperationCanceledException();
			}
			if (interactive && response.Contains("service abuse"))
			{
				ModMain.MyMsgBox("非常抱歉，该账号已被微软封禁，无法登录。", "登录失败", "我知道了", "", "", IsWarn: true);
				throw new OperationCanceledException();
			}
			throw;
		}
		JObject val = (JObject)StringExtensions.DeserializeJson(text);
		string item = val["access_token"].ToString();
		string item2 = val.Value<string>("refresh_token");
		if (string.IsNullOrWhiteSpace(item2)) item2 = Code;
		result = (item, item2);
		goto IL_019e;
		IL_019e:
		return result;
	}

	private static string MsLoginStep2(string AccessToken)
	{
		McLaunchLog("开始微软登录步骤 2/6", (LogLevel)1);
		string content = "{\r\n           \"Properties\": {\r\n               \"AuthMethod\": \"RPS\",\r\n               \"SiteName\": \"user.auth.xboxlive.com\",\r\n               \"RpsTicket\": \"" + (StringExtensions.StartsWithF(AccessToken, "d=", false) ? "" : "d=") + AccessToken + "\"\r\n           },\r\n           \"RelyingParty\": \"http://auth.xboxlive.com\",\r\n           \"TokenType\": \"JWT\"\r\n        }";
		return StringExtensions.DeserializeJson(ModNet.NetRequestByClientMultiple("https://user.auth.xboxlive.com/user/authenticate", HttpMethod.Post, 3, content, "application/json", "*/*", null, RequireJson: true))[(object)"Token"].ToString();
	}

	private static (string XSTSToken, string UHS) MsLoginStep3(string XBLToken, bool interactive = true)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		//IL_004d: Expected Obj, but got Unknown
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Expected Obj, but got Unknown
		McLaunchLog("开始微软登录步骤 3/6", (LogLevel)1);
		string content = "{\r\n           \"Properties\": {\r\n               \"SandboxId\": \"RETAIL\",\r\n               \"UserTokens\": [\"" + XBLToken + "\"]\r\n           },\r\n           \"RelyingParty\": \"rp://api.minecraftservices.com/\",\r\n           \"TokenType\": \"JWT\"\r\n        }";
		string text;
		try
		{
			text = ModNet.NetRequestByClientMultiple("https://xsts.auth.xboxlive.com/xsts/authorize", HttpMethod.Post, 3, content, "application/json", "*/*", null, RequireJson: true);
		}
		catch (HttpRequestCodeException ex) when (interactive)
		{
			ProjectData.SetProjectError((Exception)ex);
			HttpRequestCodeException ex2 = ex;
			if (ex2.Response.Contains("2148916227"))
			{
				ModMain.MyMsgBox("该账号似乎已被微软封禁，无法登录。", "登录失败", "我知道了", "", "", IsWarn: true);
				throw new OperationCanceledException();
			}
			if (ex2.Response.Contains("2148916233"))
			{
				if (ModMain.MyMsgBox("你尚未注册 Xbox 账户，请在注册后再登录。", "登录提示", "注册", "取消") == 1)
				{
					ModBase.OpenWebsite("https://signup.live.com/signup");
				}
				throw new OperationCanceledException();
			}
			if (ex2.Response.Contains("2148916235"))
			{
				ModMain.MyMsgBox(string.Format("你的网络所在的国家或地区无法登录微软账号。{0}请使用加速器或 VPN，然后再试。", "\r\n"), "登录失败", "我知道了");
				throw new OperationCanceledException();
			}
			if (ex2.Response.Contains("2148916238"))
			{
				if (ModMain.MyMsgBox("该账号年龄不足，你需要先修改出生日期，然后才能登录。\r\n该账号目前填写的年龄是否在 13 岁以上？", "登录提示", "13 岁以上", "12 岁以下", "我不知道") == 1)
				{
					ModBase.OpenWebsite("https://account.live.com/editprof.aspx");
					ModMain.MyMsgBox("请在打开的网页中修改账号的出生日期（至少改为 18 岁以上）。\r\n在修改成功后等待一分钟，然后再回到 PCL，就可以正常登录了！", "登录提示");
				}
				else
				{
					ModBase.OpenWebsite("https://support.microsoft.com/zh-cn/account-billing/如何更改-microsoft-帐户上的出生日期-837badbc-999e-54d2-2617-d19206b9540a");
					ModMain.MyMsgBox("请根据打开的网页的说明，修改账号的出生日期（至少改为 18 岁以上）。\r\n在修改成功后等待一分钟，然后再回到 PCL，就可以正常登录了！", "登录提示");
				}
				throw new OperationCanceledException();
			}
			throw;
		}
		JObject val = (JObject)StringExtensions.DeserializeJson(text);
		return (XSTSToken: val["Token"].ToString(), UHS: val["DisplayClaims"][(object)"xui"][(object)0][(object)"uhs"].ToString());
	}

	private static (string AccessToken, int ExpiresAt) MsLoginStep4((string XSTSToken, string UHS) Tokens, bool interactive = true)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected Obj, but got Unknown
		//IL_0069: Expected Obj, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected Obj, but got Unknown
		McLaunchLog("开始微软登录步骤 4/6", (LogLevel)1);
		string content = ((JToken)new JObject((object)new JProperty("identityToken", (object)$"XBL3.0 x={Tokens.UHS};{Tokens.XSTSToken}"))).ToString((Formatting)0, new JsonConverter[0]);
		string text;
		try
		{
			text = ModNet.NetRequestByClientRetry("https://api.minecraftservices.com/authentication/login_with_xbox", HttpMethod.Post, null, content, "application/json", "*/*", null, RequireJson: true);
		}
		catch (HttpRequestCodeException ex) when (interactive)
		{
			ProjectData.SetProjectError((Exception)ex);
			HttpRequestCodeException ex2 = ex;
			if (ex2.StatusCode == (HttpStatusCode)429)
			{
				Logger.Warn((Exception)(object)ex2, "微软登录第 4 步汇报 429", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
				throw new Exception("$登录尝试太过频繁，请等待几分钟后再试！");
			}
			if (ex2.StatusCode == HttpStatusCode.Forbidden)
			{
				Logger.Warn((Exception)(object)ex2, "微软登录第 4 步汇报 403", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
				throw new Exception("$当前 IP 的登录尝试异常。\r\n如果你使用了 VPN 或加速器，请把它们关掉或更换节点后再试！");
			}
			if (ex2.StatusCode == HttpStatusCode.ServiceUnavailable)
			{
				Logger.Warn((Exception)(object)ex2, "微软登录第 4 步汇报 503", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
				throw new Exception("$Mojang 服务器出现问题，请稍后再试。\r\n你的网络是正常的，PCL 也是正常的，是 Mojang 出问题了……");
			}
			string response = ex2.Response;
			if (response != null && response.Contains("ACCOUNT_SUSPENDED"))
			{
				ModMain.MyMsgBox("该账号似乎已被微软封禁，无法登录。", "登录失败", "我知道了", "", "", IsWarn: true);
				throw new OperationCanceledException();
			}
			throw;
		}
		JObject val = (JObject)StringExtensions.DeserializeJson(text);
		return (AccessToken: val["access_token"].ToString(), ExpiresAt: checked((int)(val["expires_in"].ToObject<int>() + ModBase.GetUnixTimestampUtc() - 1200)));
	}

	private static void MsLoginStep5(string AccessToken)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		McLaunchLog("开始微软登录步骤 5/6", (LogLevel)1);
		string text = ModNet.NetRequestByClientMultiple("https://api.minecraftservices.com/entitlements/mcstore", null, 2, null, "application/json", "*/*", new string[1, 2] { 
		{
			"Authorization",
			"Bearer " + AccessToken
		} }, RequireJson: true);
		try
		{
			JObject val = (JObject)StringExtensions.DeserializeJson(text);
			if (!val.ContainsKey("items") || !((IEnumerable<JToken>)val["items"]).Any())
			{
				int num = ModMain.MyMsgBox("你尚未购买正版 Minecraft，或者 Xbox Game Pass 已到期。", "登录失败", "购买 Minecraft", "取消");
				if (num == 1)
				{
					ModBase.OpenWebsite("https://www.xbox.com/zh-cn/games/store/minecraft-java-bedrock-edition-for-pc/9nxp44l49shj");
				}
				throw new OperationCanceledException();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Warn(ex2, $"微软登录第 5 步异常：{text}", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
			throw;
		}
	}

	private static (string UUID, string UserName, string ProfileJson) MsLoginStep6(string AccessToken, bool interactive = true, bool fresh = false)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		//IL_005e: Expected Obj, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		McLaunchLog("开始微软登录步骤 6/6", (LogLevel)1);
		string text;
		try
		{
			string[,] headers = fresh
				? new[,] { { "Authorization", "Bearer " + AccessToken }, { "Cache-Control", "no-cache, no-store" } }
				: new[,] { { "Authorization", "Bearer " + AccessToken } };
			text = ModNet.NetRequestByClientMultiple("https://api.minecraftservices.com/minecraft/profile", null, 2, null,
				"application/json", "*/*", headers, RequireJson: true);
		}
		catch (HttpRequestCodeException ex) when (interactive)
		{
			ProjectData.SetProjectError((Exception)ex);
			HttpRequestCodeException ex2 = ex;
			switch (ex2.StatusCode)
			{
			case (HttpStatusCode)429:
				Logger.Warn((Exception)(object)ex2, "微软登录第 6 步汇报 429", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
				throw new Exception("$登录尝试太过频繁，请等待几分钟后再试！");
			case HttpStatusCode.NotFound:
				Logger.Warn((Exception)(object)ex2, "微软登录第 6 步汇报 404", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
				ModBase.RunInNewThread(() =>
				{
					int num = ModMain.MyMsgBox("请先创建 Minecraft 玩家档案，然后再重新登录。", "登录失败", "创建档案", "取消");
					if (num == 1)
					{
						ModBase.OpenWebsite("https://www.minecraft.net/zh-hans/msaprofile/mygames/editprofile");
					}
				}, "Login Failed: Create Profile");
				throw new OperationCanceledException();
			default:
				throw;
			}
		}
		JObject val = (JObject)StringExtensions.DeserializeJson(text);
		string item = val["id"].ToString();
		string item2 = val["name"].ToString();
		return (UUID: item, UserName: item2, ProfileJson: text);
	}

	private static string McLoginLegacyUuidWithCustomSkin(string UserName, int SkinType, string SkinName)
	{
		string text = Conversions.ToString(McLoginLegacyUuid(UserName));
		checked
		{
			switch (SkinType)
			{
			case 1:
				while (Operators.CompareString(ModMinecraft.McSkinSex(text), "Steve", TextCompare: false) != 0)
				{
					if (StringExtensions.EndsWithF(text, "FFFFF", false))
					{
						text = text.Substring(0, 27) + "00000";
					}
					text = text.Substring(0, 27) + (long.Parse(text.Substring(27), NumberStyles.AllowHexSpecifier) + 1).ToString("X").PadLeft(5, '0');
				}
				break;
			case 2:
				while (Operators.CompareString(ModMinecraft.McSkinSex(text), "Alex", TextCompare: false) != 0)
				{
					if (StringExtensions.EndsWithF(text, "FFFFF", false))
					{
						text = text.Substring(0, 27) + "00000";
					}
					text = text.Substring(0, 27) + (long.Parse(text.Substring(27), NumberStyles.AllowHexSpecifier) + 1).ToString("X").PadLeft(5, '0');
				}
				break;
			case 3:
				try
				{
					if (Operators.CompareString(SkinName, "", TextCompare: false) != 0 && (object)ModMinecraft.McInstanceSelected != null && ModMinecraft.McInstanceSelected.Version.Vanilla.Major < 20)
					{
						Logger.Info($"由于离线皮肤设置，使用正版 UUID：{SkinName}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
						text = Conversions.ToString(McLoginMojangUuid(SkinName, ThrowOnNotFound: false));
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					Logger.Error(ex2, "皮肤信息获取失败，游戏将以无皮肤的方式启动", (LogBehavior)2, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
					ProjectData.ClearProjectError();
				}
				break;
			case 4:
				while (Operators.CompareString(ModMinecraft.McSkinSex(text), Settings.Get<bool>("LaunchSkinSlim") ? "Alex" : "Steve", TextCompare: false) != 0)
				{
					if (StringExtensions.EndsWithF(text, "FFFFF", false))
					{
						text = text.Substring(0, 27) + "00000";
					}
					text = text.Substring(0, 27) + (long.Parse(text.Substring(27), NumberStyles.AllowHexSpecifier) + 1).ToString("X").PadLeft(5, '0');
				}
				break;
			}
			return text;
		}
	}

	public static object McLoginMojangUuid(string Name, bool ThrowOnNotFound)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (Name.Trim().Length == 0)
		{
			return new string('0', 32);
		}
		string text = ModBase.ReadIni(ModBase.PathTemp + "Cache\\Uuid\\Mojang.ini", Name);
		if (Strings.Len(text) == 32)
		{
			return text;
		}
		try
		{
			JObject val = (JObject)StringExtensions.DeserializeJson(ModNet.NetRequestByClientRetry("https://api.mojang.com/users/profiles/minecraft/" + Name, null, null, null, null, "*/*", null, RequireJson: true));
			if ((int)val == 0)
			{
				throw new FileNotFoundException("正版玩家档案不存在（" + Name + "）");
			}
			text = (string)(val["id"] ?? new JValue(""));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Warn(ex2, $"从官网获取正版 Uuid 失败（{Name}）", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
			if (ThrowOnNotFound || Operators.CompareString(ex2.GetType().Name, "FileNotFoundException", TextCompare: false) != 0)
			{
				throw new Exception("从官网获取正版 Uuid 失败", ex2);
			}
			text = Conversions.ToString(McLoginLegacyUuid(Name));
			ProjectData.ClearProjectError();
		}
		if (Strings.Len(text) != 32)
		{
			throw new Exception("获取的正版 Uuid 长度不足（" + text + "）");
		}
		ModBase.WriteIni(ModBase.PathTemp + "Cache\\Uuid\\Mojang.ini", Name, text);
		return text;
	}

	public static object McLoginLegacyUuid(string Name)
	{
		string text = StringExtensions.EnsureLength(Name.Length.ToString("X"), '0', 16) + StringExtensions.EnsureLength(StringExtensions.GetStableHashCode(Name).ToString("X"), '0', 16);
		return text.Substring(0, 12) + "3" + text.Substring(13, 3) + "9" + text.Substring(17, 15);
	}

	private static void McLaunchJava(ModLoader.LoaderTask<int, int> Task)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		McLaunchJavaSelected = ModJava.SelectOrDownloadJava((OneOf<ValueRange<Version>, ModMinecraft.McInstance>)(ModMinecraft.McInstanceSelected), TryFixOrHint: true, Task.CreateCancellationToken(), Task.CreateSyncProgressProvider());
		if (!Task.IsCanceled)
		{
			if (McLaunchJavaSelected == null)
			{
				throw new OperationCanceledException();
			}
			if (ModBase.ModeDebug)
			{
				McLaunchLog($"预期 Java 版本范围：{ModJava.GetJavaRequirement(ModMinecraft.McInstanceSelected).Range}", (LogLevel)1);
				McLaunchLog(string.Format("Java 版本设置类别：{0}", Settings.Get<int>("VersionArgumentJavaV2", ModMinecraft.McInstanceSelected)), (LogLevel)1);
			}
			McLaunchLog("选择的 Java：" + McLaunchJavaSelected.ToString(), (LogLevel)1);
		}
	}

	private static void McLaunchArgumentMain(ModLoader.LoaderTask<string, int> Loader)
	{
		List<string> list = new List<string>();
		McLaunchLog("参数获取开始", (LogLevel)1);
		list.AddRange(McLaunchArgumentsJVM());
		list.Add((string)ModMinecraft.McInstanceSelected.JsonObject["mainClass"]);
		list.AddRange(McLaunchArgumentsGame());
		McLaunchLog("=================== 启动参数开始 ===================", (LogLevel)1);
		List<(string, string)> list2 = McLaunchArgumentsReplace(list).ToList();
		string text = "";
		foreach (string item in list)
		{
			string text2 = item;
			foreach (var item2 in list2)
			{
				text2 = text2.Replace(item2.Item1, item2.Item2);
			}
			if (text2.IndexOfAny(new char[6] { '&', '|', '<', '>', '^', ' ' }) >= 0 && !StringExtensions.StartsWithF(text2, "\"", false) && !StringExtensions.EndsWithF(text2, "\"", false))
			{
				text2 = string.Format("\"{0}\"", text2.Replace("\"", "\\\""));
			}
			McLaunchLog(text2, (LogLevel)1);
			text = text + text2 + " ";
		}
		McLaunchLog("=================== 启动参数结束 ===================", (LogLevel)1);
		McLaunchArgument = text.TrimEnd();
	}

	private static List<string> McLaunchArgumentsJVM()
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Invalid comparison between Unknown and I4
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected Obj, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Invalid comparison between Unknown and I4
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Invalid comparison between Unknown and I4
		_Closure_0024__51_002D0 arg = default;
		_Closure_0024__51_002D0 CS_0024_003C_003E8__locals6 = default(_Closure_0024__51_002D0);
		CS_0024_003C_003E8__locals6 = new _Closure_0024__51_002D0(arg);
		List<string> list = new List<string>();
		if (ModMinecraft.McInstanceSelected.JsonObject["arguments"] != null && ModMinecraft.McInstanceSelected.JsonObject["arguments"][(object)"jvm"] != null)
		{
			ModMinecraft.McInstance mcInstance = ModMinecraft.McInstanceSelected;
			while (true)
			{
				McLaunchLog($"新版 JVM 参数：从版本 JSON 获取（{mcInstance.Name}）", (LogLevel)1);
				if (mcInstance.JsonObject["arguments"] != null && mcInstance.JsonObject["arguments"][(object)"jvm"] != null)
				{
					foreach (JToken item in (IEnumerable<JToken>)mcInstance.JsonObject["arguments"][(object)"jvm"])
					{
						JTokenType type = item.Type;
						if ((int)type != 1)
						{
							if ((int)type == 8)
							{
								list.Add(item.ToString().Trim());
							}
							continue;
						}
						JObject val = (JObject)item;
						if ((val.ContainsKey("rules") && !ModMinecraft.McJsonRuleCheck(val["rules"])) || !val.ContainsKey("value"))
						{
							continue;
						}
						if ((int)val["value"].Type == 8)
						{
							list.Add(val["value"].ToString().Trim());
							continue;
						}
						foreach (JToken item2 in (IEnumerable<JToken>)val["value"])
						{
							list.Add(item2.ToString().Trim());
						}
					}
				}
				if (Operators.CompareString(mcInstance.InheritName, "", TextCompare: false) == 0)
				{
					break;
				}
				mcInstance = new ModMinecraft.McInstance(mcInstance.InheritName);
			}
			list = list.Select((string a) => (!a.Contains(" ") || StringExtensions.StartsWithF(a, "\"", false) || StringExtensions.EndsWithF(a, "\"", false)) ? a : string.Format("\"{0}\"", a.Replace("\"", "\\\""))).ToList();
		}
		else
		{
			McLaunchLog("旧版 JVM 参数", (LogLevel)1);
			list.Add("-XX:HeapDumpPath=MojangTricksIntelDriversForPerformance_javaw.exe_minecraft.exe.heapdump");
			list.Add("-Djava.library.path=${natives_directory}");
			list.Add("-cp");
			list.Add("${classpath}");
		}
		string text = Settings.Get<string>("VersionAdvanceJvm", ModMinecraft.McInstanceSelected);
		if (Operators.CompareString(text, "", TextCompare: false) == 0)
		{
			text = Settings.Get<string>("LaunchAdvanceJvm");
		}
		if (Operators.CompareString(text, "", TextCompare: false) != 0)
		{
			text = ModMain.ArgumentReplace(text);
		}
		list = DeduplicateJavaArguments(SplitJavaArguments(EnumerableExtensions.Join((IEnumerable)list, ' ').Replace("McEmu= ", "McEmu=") + " " + text).ToList(), IsJVMArgs: true);
		if (Operators.CompareString(McLoginLoader.Output.Type, "Nide", TextCompare: false) == 0)
		{
			list.Add("-javaagent:\"${pure_directory}\\nide8auth.jar\"=\"" + Settings.Get<string>("VersionServerNide", ModMinecraft.McInstanceSelected) + "\"");
		}
		if (Operators.CompareString(McLoginLoader.Output.Type, "Auth", TextCompare: false) == 0)
		{
			if (McLaunchJavaSelected.Version.Major >= 6)
			{
				list.Add("-Djavax.net.ssl.trustStoreType=WINDOWS-ROOT");
			}
			string text2 = Settings.Get<string>("VersionServerAuthServer", ModMinecraft.McInstanceSelected);
			try
			{
				McLaunchLog("开始 Authlib Injector Prefetch", (LogLevel)1);
				string s = ModNet.NetRequestByClientRetry(text2, null, null, null, null, "*/*", null, RequireJson: false, Encoding.UTF8);
				list.Add("-javaagent:\"${pure_directory}\\authlib-injector.jar\"=\"" + text2 + "\"");
				list.Add("-Dauthlibinjector.side=client");
				list.Add("-Dauthlibinjector.yggdrasil.prefetched=" + Convert.ToBase64String(Encoding.UTF8.GetBytes(s)));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception innerException = ex;
				throw new Exception("无法连接到第三方登录服务器（" + text2 + "）", innerException);
			}
		}
		bool flag = !Settings.Get<bool>("LaunchAdvanceDisableJLW") && !Settings.Get<bool>("VersionAdvanceDisableJLW", ModMinecraft.McInstanceSelected) && !ModBase.IsGBKEncoding;
		if (flag && text.Contains("-javaagent"))
		{
			flag = false;
			McLaunchLog("由于使用了自定义 javaagent，已禁用 JLW，这可能导致游戏崩溃！", (LogLevel)2);
		}
		if (flag)
		{
			if (McLaunchJavaSelected.Version.Major >= 9)
			{
				list.Add("--add-exports");
				list.Add("cpw.mods.bootstraplauncher/cpw.mods.bootstraplauncher=ALL-UNNAMED");
			}
			list.Add("-Doolloo.jlw.tmpdir=${pure_directory}");
		}
		McLaunchLog("使用 JLW：" + Conversions.ToString(flag), (LogLevel)1);
		bool flag2 = !Settings.Get<bool>("LaunchAdvanceDisableLUA") && !Settings.Get<bool>("VersionAdvanceDisableLUA", ModMinecraft.McInstanceSelected) && (from e in ModMinecraft.McLibListGet(ModMinecraft.McInstanceSelected, IncludeMainJar: false)
			select e.OriginalName).Contains("org.lwjgl:lwjgl:3.4.1");
		if (flag2)
		{
			list.Add(string.Format("-javaagent:\"{0}\"", LaunchUtils.ExtractPatch("Launch\\LwjglUnsafeAgent.jar", ModBase.PathPure.Value)));
		}
		McLaunchLog("使用 LUA：" + Conversions.ToString(flag2), (LogLevel)1);
		McLaunchLog("当前剩余内存：" + Conversions.ToString(Math.Round((double)MyWpfExtension.Computer.Info.AvailablePhysicalMemory / 1024.0 / 1024.0 / 1024.0 * 10.0) / 10.0) + "G", (LogLevel)1);
		checked
		{
			int num = (int)Math.Floor(PageInstanceSetup.GetRam(ModMinecraft.McInstanceSelected) * 1024.0);
			list.Add("-Xmx" + Conversions.ToString(num) + "m");
			int num2 = Settings.Get<int>("LaunchAdvanceGC");
			if ((object)ModMinecraft.McInstanceSelected != null && Settings.Get<int>("VersionAdvanceGC", ModMinecraft.McInstanceSelected) > 0)
			{
				num2 = Settings.Get<int>("VersionAdvanceGC", ModMinecraft.McInstanceSelected) - 1;
			}
			if (num2 != 3)
			{
				bool flag3 = false;
				if ((num2 == 0 && McLaunchJavaSelected.Version.Major < 15) || (num2 == 1 && McLaunchJavaSelected.Version.Major < 21) || num2 == 2 || num2 == 4)
				{
					flag3 = true;
				}
				if (Environment.OSVersion.Version.Major < 10 || Environment.OSVersion.Version.Build < 17763)
				{
					flag3 = true;
				}
				McLaunchLog(string.Format("GC 设置：{0}，选取 {1}，Java 版本：{2}", num2, flag3 ? "G1GC" : "ZGC", McLaunchJavaSelected.Version.Major), (LogLevel)1);
				list = list.Where((string a) => !StringExtensions.RegexCheck(a, "( )*-XX:[+-]?(Use\\w+GC|ZGenerational|UseCompactObjectHeaders|G1\\w+Percent|G1\\w+Size|(Max|Min)(GCPauseMillis|HeapFreeRatio))", RegexOptions.None)).ToList();
				list.Add("-XX:+UnlockExperimentalVMOptions");
				if (McLaunchJavaSelected.Version.Major >= 24)
				{
					list.Add("-XX:+UseCompactObjectHeaders");
				}
				if (flag3 && num2 == 4)
				{
					list.Add("-XX:+UseG1GC");
					list.Add("-XX:G1NewSizePercent=20");
					list.Add("-XX:G1ReservePercent=20");
					list.Add("-XX:G1HeapRegionSize=32M");
					list.Add("-XX:MaxGCPauseMillis=50");
					if (!ModBase.ModeDebug)
					{
						list.Add("-XX:+PerfDisableSharedMem");
					}
					if (McLaunchJavaSelected.Version.Major <= 7)
					{
						list.Add("-XX:MaxPermSize=512m");
					}
					if (McLaunchJavaSelected.Version.Major == 8)
					{
						list.Add("-XX:+ParallelRefProcEnabled");
					}
					if (McLaunchJavaSelected.Version.Major >= 12)
					{
						list.Add("-XX:MinHeapFreeRatio=25");
					}
					if (McLaunchJavaSelected.Version.Major >= 12)
					{
						list.Add("-XX:MaxHeapFreeRatio=40");
					}
				}
				else if (flag3)
				{
					list.Add("-XX:+UseG1GC");
					list.Add("-XX:G1NewSizePercent=20");
					list.Add("-XX:G1ReservePercent=20");
					list.Add("-XX:G1HeapRegionSize=32M");
					list.Add("-XX:MaxGCPauseMillis=50");
					if (McLaunchJavaSelected.Version.Major <= 7)
					{
						list.Add("-XX:MaxPermSize=512m");
					}
				}
				else
				{
					list.Add("-XX:+UseZGC");
					if (McLaunchJavaSelected.Version.Major == 21 || McLaunchJavaSelected.Version.Major == 22)
					{
						list.Add("-XX:+ZGenerational");
					}
				}
			}
			list.Remove("-XX:MaxDirectMemorySize=256M");
			list.Add("-Dlog4j2.formatMsgNoLookups=true");
			int major = McLaunchJavaSelected.Version.Major;
			string text3;
			if (major >= 21)
			{
				text3 = "UTF-8";
			}
			else
			{
				text3 = ((major < 18) ? McLaunchJavaSelected.FileEncodingName : McLaunchJavaSelected.NativeEncodingName);
			}
			try
			{
				McLaunchEncoding = Encoding.GetEncoding(text3.Equals("GBK", StringComparison.OrdinalIgnoreCase) ? "GB18030" : text3);
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				Encoding encoding = Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.ANSICodePage);
				McLaunchLog(string.Format("无法识别 Java 编码 {0}，已回退为 {1}", text3 ?? "Nothing", encoding.WebName), (LogLevel)2);
				McLaunchEncoding = encoding;
				ProjectData.ClearProjectError();
			}
			McLaunchLog($"使用编码：{McLaunchEncoding.WebName}", (LogLevel)1);
			string arg2 = ((McLaunchEncoding.CodePage == 54936) ? "GBK" : McLaunchEncoding.WebName);
			CS_0024_003C_003E8__locals6._0024VB_0024Local_StdoutArgName = ((McLaunchJavaSelected.Version.Major < 19) ? "sun.stdout.encoding" : "stdout.encoding");
			CS_0024_003C_003E8__locals6._0024VB_0024Local_StderrArgName = ((McLaunchJavaSelected.Version.Major < 19) ? "sun.stderr.encoding" : "stderr.encoding");
			if (!list.Any((string a) => StringExtensions.StartsWithF(a, $"-D{CS_0024_003C_003E8__locals6._0024VB_0024Local_StdoutArgName}=", false)))
			{
				list.Add($"-D{CS_0024_003C_003E8__locals6._0024VB_0024Local_StdoutArgName}={arg2}");
			}
			if (!list.Any((string a) => StringExtensions.StartsWithF(a, $"-D{CS_0024_003C_003E8__locals6._0024VB_0024Local_StderrArgName}=", false)))
			{
				list.Add($"-D{CS_0024_003C_003E8__locals6._0024VB_0024Local_StderrArgName}={arg2}");
			}
			if (McLaunchJavaSelected.Version.Major >= 18 && McLaunchJavaSelected.Version.Major < 21)
			{
				list.Add("-Dfile.encoding=COMPAT");
			}
			if (flag)
			{
				list.Add("-jar");
				list.Add(LaunchUtils.ExtractPatch("Launch\\JavaWrapper.jar", ModBase.PathPure.Value));
			}
			return DeduplicateJavaArguments(list, IsJVMArgs: true);
		}
	}

	private static List<string> McLaunchArgumentsGame()
	{
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Invalid comparison between Unknown and I4
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Expected Obj, but got Unknown
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Invalid comparison between Unknown and I4
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Invalid comparison between Unknown and I4
		_Closure_0024__52_002D0 arg = default;
		_Closure_0024__52_002D0 CS_0024_003C_003E8__locals16 = default(_Closure_0024__52_002D0);
		CS_0024_003C_003E8__locals16 = new _Closure_0024__52_002D0(arg);
		CS_0024_003C_003E8__locals16._0024VB_0024Local_Arg = "";
		JToken val = ModMinecraft.McInstanceSelected.JsonObject["minecraftArguments"];
		if (val != null && val.ToString().Any())
		{
			string text = ModMinecraft.McInstanceSelected.JsonObject["minecraftArguments"].ToString();
			McLaunchLog("旧版游戏参数：" + text, (LogLevel)1);
			text += " --height ${resolution_height} --width ${resolution_width}";
			CS_0024_003C_003E8__locals16._0024VB_0024Local_Arg = CS_0024_003C_003E8__locals16._0024VB_0024Local_Arg + " " + text;
		}
		if (ModMinecraft.McInstanceSelected.JsonObject["arguments"] != null && ModMinecraft.McInstanceSelected.JsonObject["arguments"][(object)"game"] != null)
		{
			ModMinecraft.McInstance mcInstance = ModMinecraft.McInstanceSelected;
			VB_0024AnonymousDelegate_18<string> obj = (string a) =>
			{
				CS_0024_003C_003E8__locals16._0024VB_0024Local_Arg = CS_0024_003C_003E8__locals16._0024VB_0024Local_Arg + " " + ((a.Contains(" ") && !StringExtensions.StartsWithF(a, "\"", false) && !StringExtensions.EndsWithF(a, "\"", false)) ? string.Format("\"{0}\"", a.Replace("\"", "\\\"")) : a);
			};
			while (true)
			{
				McLaunchLog($"新版游戏参数：从版本 JSON 获取（{mcInstance.Name}）", (LogLevel)1);
				if (mcInstance.JsonObject["arguments"] != null && mcInstance.JsonObject["arguments"][(object)"game"] != null)
				{
					foreach (JToken item in (IEnumerable<JToken>)mcInstance.JsonObject["arguments"][(object)"game"])
					{
						JTokenType type = item.Type;
						if ((int)type != 1)
						{
							if ((int)type == 8)
							{
								obj(item.ToString());
							}
							continue;
						}
						JObject val2 = (JObject)item;
						if ((val2.ContainsKey("rules") && !ModMinecraft.McJsonRuleCheck(val2["rules"])) || !val2.ContainsKey("value"))
						{
							continue;
						}
						if ((int)val2["value"].Type == 8)
						{
							obj(val2["value"].ToString());
							continue;
						}
						foreach (JToken item2 in (IEnumerable<JToken>)val2["value"])
						{
							obj(item2.ToString());
						}
					}
				}
				if (Operators.CompareString(mcInstance.InheritName, "", TextCompare: false) == 0)
				{
					break;
				}
				mcInstance = new ModMinecraft.McInstance(mcInstance.InheritName);
			}
		}
		string text2 = Settings.Get<string>("VersionAdvanceGame", ModMinecraft.McInstanceSelected);
		if (Operators.CompareString(text2, "", TextCompare: false) == 0)
		{
			text2 = Settings.Get<string>("LaunchAdvanceGame");
		}
		if (Operators.CompareString(text2, "", TextCompare: false) != 0)
		{
			text2 = ModMain.ArgumentReplace(text2);
		}
		CS_0024_003C_003E8__locals16._0024VB_0024Local_Arg = CS_0024_003C_003E8__locals16._0024VB_0024Local_Arg + " " + text2;
		if ((ModMinecraft.McInstanceSelected.Version.HasForge || ModMinecraft.McInstanceSelected.Version.HasLiteLoader) && ModMinecraft.McInstanceSelected.Version.HasOptiFine)
		{
			if (CS_0024_003C_003E8__locals16._0024VB_0024Local_Arg.Contains("--tweakClass optifine.OptiFineForgeTweaker"))
			{
				McLaunchLog("发现正确的 OptiFineForge TweakClass，目前的游戏参数：" + CS_0024_003C_003E8__locals16._0024VB_0024Local_Arg, (LogLevel)1);
				CS_0024_003C_003E8__locals16._0024VB_0024Local_Arg = CS_0024_003C_003E8__locals16._0024VB_0024Local_Arg.Replace(" --tweakClass optifine.OptiFineForgeTweaker", "") + " --tweakClass optifine.OptiFineForgeTweaker";
			}
			if (CS_0024_003C_003E8__locals16._0024VB_0024Local_Arg.Contains("--tweakClass optifine.OptiFineTweaker"))
			{
				McLaunchLog("发现错误的 OptiFineForge TweakClass，目前的游戏参数：" + CS_0024_003C_003E8__locals16._0024VB_0024Local_Arg, (LogLevel)1);
				CS_0024_003C_003E8__locals16._0024VB_0024Local_Arg = CS_0024_003C_003E8__locals16._0024VB_0024Local_Arg.Replace(" --tweakClass optifine.OptiFineTweaker", "") + " --tweakClass optifine.OptiFineForgeTweaker";
				try
				{
					FileUtils.Write(ModMinecraft.McInstanceSelected.GetJsonPath(), FileUtils.ReadAsString(ModMinecraft.McInstanceSelected.GetJsonPath(), (Encoding)null, (Type)null).Replace("optifine.OptiFineTweaker", "optifine.OptiFineForgeTweaker"), (Encoding)null);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					Logger.Warn(ex2, "替换 OptiFineForge TweakClass 失败", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
					ProjectData.ClearProjectError();
				}
			}
		}
		List<string> list = DeduplicateJavaArguments(SplitJavaArguments(CS_0024_003C_003E8__locals16._0024VB_0024Local_Arg).ToList(), IsJVMArgs: false);
		list.AddRange(CurrentLaunchOptions.ExtraGameArgs);
		if (Settings.Get<int>("LaunchArgumentWindowType") == 0)
		{
			list.Add("--fullscreen");
		}
		string text3 = (string.IsNullOrEmpty(CurrentLaunchOptions.ServerIp) ? Settings.Get<string>("VersionServerEnter", ModMinecraft.McInstanceSelected) : CurrentLaunchOptions.ServerIp);
		if (text3.Any())
		{
			if (DateTime.Compare(ModMinecraft.McInstanceSelected.ReleaseTime, new DateTime(2023, 4, 4)) > 0)
			{
				list.Add("--quickPlayMultiplayer");
				list.Add(text3);
			}
			else
			{
				if (text3.Contains(":"))
				{
					list.Add("--server");
					list.Add(StringExtensions.Split(text3, ":", false)[0]);
					list.Add("--port");
					list.Add(StringExtensions.Split(text3, ":", false)[1]);
				}
				else
				{
					list.Add("--server");
					list.Add(text3);
					list.Add("--port");
					list.Add("25565");
				}
				if (ModMinecraft.McInstanceSelected.Version.HasOptiFine)
				{
					ModMain.Hint("OptiFine 与自动进入服务器可能不兼容，有概率导致材质丢失甚至游戏崩溃！", ModMain.HintType.Red);
				}
			}
		}
		return DeduplicateJavaArguments(list, IsJVMArgs: false);
	}

	private static IEnumerable<(string Key, string Value)> McLaunchArgumentsReplace(List<string> Arguments)
	{
		yield return (Key: "${classpath_separator}", Value: ";");
		yield return (Key: "${natives_directory}", Value: GetNativesFolder().TrimEnd('\\'));
		yield return (Key: "${library_directory}", Value: PathUtils.ToShortPath(ModMinecraft.McFolderSelected + "libraries"));
		yield return (Key: "${libraries_directory}", Value: PathUtils.ToShortPath(ModMinecraft.McFolderSelected + "libraries"));
		yield return (Key: "${pure_directory}", Value: ModBase.PathPure.Value.TrimEnd('\\'));
		yield return (Key: "${launcher_name}", Value: "PCL");
		yield return (Key: "${launcher_version}", Value: Conversions.ToString(ModBase.VersionCode));
		yield return (Key: "${version_name}", Value: ModMinecraft.McInstanceSelected.Name);
		checked
		{
			yield return (Key: "${game_directory}", Value: PathUtils.ToShortPath(Strings.Left(ModMinecraft.McInstanceSelected.PathIndie, ModMinecraft.McInstanceSelected.PathIndie.Count() - 1)));
			yield return (Key: "${assets_root}", Value: PathUtils.ToShortPath(ModMinecraft.McFolderSelected + "assets"));
			yield return (Key: "${user_properties}", Value: "{}");
			yield return (Key: "${auth_player_name}", Value: McLoginLoader.Output.Name);
			yield return (Key: "${auth_uuid}", Value: McLoginLoader.Output.Uuid);
			yield return (Key: "${auth_access_token}", Value: McLoginLoader.Output.AccessToken);
			yield return (Key: "${access_token}", Value: McLoginLoader.Output.AccessToken);
			yield return (Key: "${auth_session}", Value: McLoginLoader.Output.AccessToken);
			yield return (Key: "${user_type}", Value: "msa");
			yield return (Key: "${primary_jar}", Value: PathUtils.ToShortPath(ModMinecraft.McInstanceSelected.PathVersion + ModMinecraft.McInstanceSelected.Name + ".jar"));
			yield return (Key: "${game_assets}", Value: PathUtils.ToShortPath(ModMinecraft.McFolderSelected + "assets\\virtual\\legacy"));
			yield return (Key: "${assets_index_name}", Value: ModMinecraft.McAssetsGetIndexName(ModMinecraft.McInstanceSelected));
			string text = Settings.Get<string>("VersionArgumentInfo", ModMinecraft.McInstanceSelected);
			if (Operators.CompareString(text, "", TextCompare: false) == 0)
			{
				text = Settings.Get<string>("LaunchArgumentInfo");
			}
			if (Operators.CompareString(text, "", TextCompare: false) == 0)
			{
				if (Arguments.Contains("--versionType"))
				{
					int num = Arguments.IndexOf("--versionType");
					Arguments.RemoveAt(num);
					if (num < Arguments.Count)
					{
						Arguments.RemoveAt(num);
					}
				}
				yield return (Key: "${version_type}", Value: "\"\"");
			}
			else
			{
				yield return (Key: "${version_type}", Value: ModMain.ArgumentReplace(text));
			}
			Size size;
			switch (Settings.Get<int>("LaunchArgumentWindowType"))
			{
			case 2:
			{
				_Closure_0024__53_002D0 arg = default;
				_Closure_0024__53_002D0 CS_0024_003C_003E8__locals2 = default(_Closure_0024__53_002D0);
				CS_0024_003C_003E8__locals2 = new _Closure_0024__53_002D0(arg);
				ModBase.RunInUiWait(() =>
				{
					CS_0024_003C_003E8__locals2._0024VB_0024Local_Result = new Size(ModBase.GetPixelSize(ModMain.FrmMain.PanForm.ActualWidth), ModBase.GetPixelSize(ModMain.FrmMain.PanForm.ActualHeight));
				});
				size = CS_0024_003C_003E8__locals2._0024VB_0024Local_Result;
				size.Height -= 29.5 * (double)ModBase.DPI / 96.0;
				break;
			}
			case 3:
				size = new Size(Math.Max(100, Settings.Get<int>("LaunchArgumentWindowWidth")), Math.Max(100, Settings.Get<int>("LaunchArgumentWindowHeight")));
				break;
			default:
				size = new Size(854.0, 480.0);
				break;
			}
			if (ModMinecraft.McInstanceSelected.Version.Vanilla.Major <= 12 && McLaunchJavaSelected.Version >= new Version(8, 0, 200) && McLaunchJavaSelected.Version <= new Version(8, 0, 321) && !ModMinecraft.McInstanceSelected.Version.HasOptiFine && !ModMinecraft.McInstanceSelected.Version.HasForge)
			{
				McLaunchLog($"已应用窗口大小过大修复（Java 版本：{McLaunchJavaSelected.Version}）", (LogLevel)1);
				size.Width /= (double)ModBase.DPI / 96.0;
				size.Height /= (double)ModBase.DPI / 96.0;
			}
			yield return (Key: "${resolution_width}", Value: Conversions.ToString(Math.Round(size.Width)));
			yield return (Key: "${resolution_height}", Value: Conversions.ToString(Math.Round(size.Height)));
			int num2 = -1;
			List<string> list = new List<string>();
			string text2 = null;
			List<ModMinecraft.McLibEntry>.Enumerator enumerator = default;
			try
			{
				enumerator = ModMinecraft.McLibListGet(ModMinecraft.McInstanceSelected, IncludeMainJar: true).GetEnumerator();
				while (enumerator.MoveNext())
				{
					ModMinecraft.McLibEntry current = enumerator.Current;
					if (!current.IsNatives)
					{
						if (current.Name != null && Operators.CompareString(current.Name, "optifine:OptiFine", TextCompare: false) == 0)
						{
							text2 = current.LocalPath;
						}
						else
						{
							list.Add(current.LocalPath);
						}
					}
				}
			}
			finally
			{
				if (num2 < 0)
				{
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
				}
			}
			if (text2 != null)
			{
				list.Insert(list.Count - 2, text2);
			}
			yield return (Key: "${classpath}", Value: EnumerableExtensions.Join((IEnumerable)list.Select((string c) => PathUtils.ToShortPath(c)), ';'));
		}
	}

	private static IEnumerable<string> SplitJavaArguments(string Arg)
	{
		Arg = StringExtensions.ReplaceLineEndings(Arg, " ", true).Trim();
		if (string.IsNullOrWhiteSpace(Arg))
		{
			yield break;
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		checked
		{
			for (int i = 0; i < Arg.Length; i++)
			{
				char c = Arg[i];
				if (c == '\\' && i + 1 < Arg.Length && Arg[i + 1] == '"')
				{
					stringBuilder.Append("\\\"");
					i++;
					continue;
				}
				switch (c)
				{
				case '"':
					flag = !flag;
					stringBuilder.Append(c);
					continue;
				case ' ':
					if (!flag)
					{
						if (stringBuilder.Length > 0)
						{
							yield return stringBuilder.ToString();
							stringBuilder.Clear();
						}
						continue;
					}
					break;
				}
				stringBuilder.Append(c);
			}
			if (stringBuilder.Length > 0)
			{
				yield return stringBuilder.ToString();
			}
		}
	}

	private static List<string> DeduplicateJavaArguments(List<string> Args, bool IsJVMArgs)
	{
		List<string> list = new List<string>();
		int num = 0;
		checked
		{
			while (num < Args.Count)
			{
				string text = Args[num];
				if (!StringExtensions.StartsWithF(text, "-", false) || num + 1 >= Args.Count || (StringExtensions.StartsWithF(Args[num + 1], "-", false) && ModBase.Val(StringExtensions.AfterFirst(Args[num + 1], "-", false)) == 0.0))
				{
					num++;
					if (list.Contains(text))
					{
						McLaunchLog(string.Format("已去重单个{0}参数：{1}", IsJVMArgs ? " JVM " : "游戏", text), (LogLevel)1);
					}
					else
					{
						list.Add(text);
					}
					continue;
				}
				string text2 = Args[num + 1];
				num += 2;
				int num2 = list.Count - 2;
				int num3 = 0;
				while (true)
				{
					if (num3 <= num2)
					{
						if (Operators.CompareString(list[num3], text, TextCompare: false) == 0)
						{
							if (!IsJVMArgs && Operators.CompareString(text, "--tweakClass", TextCompare: false) != 0)
							{
								McLaunchLog(string.Format("已覆盖重复的{0}参数：{1} {2} → {3} {4}", IsJVMArgs ? " JVM " : "游戏", text, list[num3 + 1], text, text2), (LogLevel)1);
								list[num3 + 1] = text2;
								break;
							}
							if (Operators.CompareString(list[num3 + 1], text2, TextCompare: false) == 0)
							{
								McLaunchLog(string.Format("已去重{0}参数对：{1} {2}", IsJVMArgs ? " JVM " : "游戏", text, text2), (LogLevel)1);
								break;
							}
						}
						num3++;
						continue;
					}
					list.Add(text);
					list.Add(text2);
					break;
				}
			}
			return list;
		}
	}

	private static void McLaunchNatives(ModLoader.LoaderTask<int, int> Loader)
	{
		string nativesFolder = GetNativesFolder();
		DirectoryUtils.Create(nativesFolder);
		McLaunchLog("正在解压 Natives 文件", (LogLevel)1);
		List<string> list = new List<string>();
		foreach (ModMinecraft.McLibEntry item in ModMinecraft.McLibListGet(ModMinecraft.McInstanceSelected, IncludeMainJar: true))
		{
			if (!item.IsNatives)
			{
				continue;
			}
			ZipArchive zipArchive;
			try
			{
				zipArchive = FileUtils.OpenZip(item.LocalPath, default(CancellationToken));
			}
			catch (InvalidDataException ex)
			{
				ProjectData.SetProjectError(ex);
				InvalidDataException ex2 = ex;
				Logger.Warn((Exception)ex2, $"打开 Natives 文件失败（{item.LocalPath}）", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
				FileUtils.Delete(item.LocalPath, false);
				throw new Exception("无法打开 Natives 文件（" + item.LocalPath + "），该文件可能已损坏，请重新尝试启动游戏");
			}
			foreach (ZipArchiveEntry entry in zipArchive.Entries)
			{
				string fullName = entry.FullName;
				if (!StringExtensions.EndsWithF(fullName, ".dll", true))
				{
					continue;
				}
				string text = nativesFolder + fullName;
				list.Add(text);
				FileInfo info = FileUtils.GetInfo(text);
				if (info.Exists)
				{
					if (info.Length == entry.Length)
					{
						if (ModBase.ModeDebug)
						{
							McLaunchLog("无需解压：" + text, (LogLevel)1);
						}
						continue;
					}
					try
					{
						FileUtils.Delete(text, false);
					}
					catch (UnauthorizedAccessException ex3)
					{
						ProjectData.SetProjectError(ex3);
						UnauthorizedAccessException ex4 = ex3;
						McLaunchLog("删除原 dll 访问被拒绝，这通常代表有一个 MC 正在运行，跳过解压：" + text, (LogLevel)1);
						McLaunchLog("实际的错误信息：" + ExceptionExtensions.GetDisplay((Exception)ex4, true), (LogLevel)1);
						ProjectData.ClearProjectError();
						break;
					}
				}
				FileUtils.Write(text, entry.Open());
				McLaunchLog("已解压：" + text, (LogLevel)1);
			}
			zipArchive?.Dispose();
		}
		foreach (string item2 in DirectoryUtils.EnumerateFiles(nativesFolder, false, "*"))
		{
			if (!list.Contains(item2))
			{
				try
				{
					McLaunchLog("删除：" + item2, (LogLevel)1);
					FileUtils.Delete(item2, false);
				}
				catch (UnauthorizedAccessException ex5)
				{
					ProjectData.SetProjectError(ex5);
					UnauthorizedAccessException ex6 = ex5;
					McLaunchLog("删除多余文件访问被拒绝，跳过删除步骤", (LogLevel)1);
					McLaunchLog("实际的错误信息：" + ExceptionExtensions.GetDisplay((Exception)ex6, true), (LogLevel)1);
					ProjectData.ClearProjectError();
					break;
				}
			}
		}
	}

	private static string GetNativesFolder()
	{
		string text = PathUtils.AddSlashSuffix(PathUtils.ToShortPath(ModMinecraft.McInstanceSelected.PathVersion)) + ModMinecraft.McInstanceSelected.Name + "-natives\\";
		if (!ModBase.IsGBKEncoding && !StringExtensions.IsAsciiOnly(text))
		{
			text = Paths.AppData + ".minecraft\\bin\\natives\\";
			if (!StringExtensions.IsAsciiOnly(text))
			{
				text = ModBase.OsDrive + "ProgramData\\PCL\\natives\\";
			}
		}
		DirectoryUtils.Create(text);
		return PathUtils.AddSlashSuffix(PathUtils.ToShortPath(text));
	}

	private static void McLaunchPrerun()
	{
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Expected Obj, but got Unknown
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Expected Obj, but got Unknown
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected Obj, but got Unknown
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Expected Obj, but got Unknown
		if (Settings.Get<bool>("LaunchAdvanceGraphicCard"))
		{
			try
			{
				ModMain.SetGPUPreference(McLaunchJavaSelected.JavaExePath);
				ModMain.SetGPUPreference(ModBase.PathExe);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (WindowsUtils.HasAdminRole())
				{
					Logger.Warn(ex2, "直接调整显卡设置失败", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
				}
				else
				{
					Logger.Warn(ex2, "直接调整显卡设置失败，将以管理员权限重启 PCL 再次尝试", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
					try
					{
						if (ModBase.RunAsAdmin($"--gpu \"{McLaunchJavaSelected.JavaExePath}\"") != 5)
						{
							throw new Exception("调整过程中出现异常");
						}
						McLaunchLog("以管理员权限重启 PCL 并调整显卡设置成功", (LogLevel)1);
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						Logger.Error(ex4, "调整显卡设置失败，Minecraft 可能会使用默认显卡运行", (LogBehavior)2, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
						ProjectData.ClearProjectError();
					}
				}
				ProjectData.ClearProjectError();
			}
		}
		try
		{
			if (Operators.CompareString(McLoginLoader.Output.Type, "Microsoft", TextCompare: false) == 0)
			{
				ModMinecraft.McFolderLauncherProfilesJsonCreate(ModMinecraft.McFolderSelected);
				JObject val = (JObject)StringExtensions.DeserializeJson("\r\n            {\r\n              \"authenticationDatabase\": {\r\n                \"00000111112222233333444445555566\": {\r\n                  \"username\": \"" + McLoginLoader.Output.Name.Replace("\"", "-") + "\",\r\n                  \"profiles\": {\r\n                    \"66666555554444433333222221111100\": {\r\n                        \"displayName\": \"" + McLoginLoader.Output.Name + "\"\r\n                    }\r\n                  }\r\n                }\r\n              },\r\n              \"clientToken\": \"" + McLoginLoader.Output.ClientToken + "\",\r\n              \"selectedUser\": {\r\n                \"account\": \"00000111112222233333444445555566\", \r\n                \"profile\": \"66666555554444433333222221111100\"\r\n              }\r\n            }");
				JObject val2 = (JObject)FileUtils.ReadAsJson(ModMinecraft.McFolderSelected + "launcher_profiles.json", (Encoding)null, (Type)null);
				((JContainer)val2).Merge((object)val);
				FileUtils.Write(ModMinecraft.McFolderSelected + "launcher_profiles.json", ((JToken)val2).ToString(), Encoding.GetEncoding("GB18030"));
				McLaunchLog("已更新 launcher_profiles.json", (LogLevel)1);
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			Logger.Warn(ex6, "更新 launcher_profiles.json 失败，将在删除文件后重试", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
			try
			{
				FileUtils.Delete(ModMinecraft.McFolderSelected + "launcher_profiles.json", false);
				ModMinecraft.McFolderLauncherProfilesJsonCreate(ModMinecraft.McFolderSelected);
				JObject val3 = (JObject)StringExtensions.DeserializeJson("\r\n                    {\r\n                      \"authenticationDatabase\": {\r\n                        \"00000111112222233333444445555566\": {\r\n                          \"username\": \"" + McLoginLoader.Output.Name.Replace("\"", "-") + "\",\r\n                          \"profiles\": {\r\n                            \"66666555554444433333222221111100\": {\r\n                                \"displayName\": \"" + McLoginLoader.Output.Name + "\"\r\n                            }\r\n                          }\r\n                        }\r\n                      },\r\n                      \"clientToken\": \"" + McLoginLoader.Output.ClientToken + "\",\r\n                      \"selectedUser\": {\r\n                        \"account\": \"00000111112222233333444445555566\", \r\n                        \"profile\": \"66666555554444433333222221111100\"\r\n                      }\r\n                    }");
				JObject val4 = (JObject)FileUtils.ReadAsJson(ModMinecraft.McFolderSelected + "launcher_profiles.json", (Encoding)null, (Type)null);
				((JContainer)val4).Merge((object)val3);
				FileUtils.Write(ModMinecraft.McFolderSelected + "launcher_profiles.json", ((JToken)val4).ToString(), Encoding.GetEncoding("GB18030"));
				McLaunchLog("已在删除后更新 launcher_profiles.json", (LogLevel)1);
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				Logger.Error(ex8, "更新 launcher_profiles.json 失败", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
				ProjectData.ClearProjectError();
			}
			ProjectData.ClearProjectError();
		}
		string text = ModMinecraft.McInstanceSelected.PathIndie + "options.txt";
		if (!FileUtils.Exists(text))
		{
			string text2 = ModMinecraft.McInstanceSelected.PathIndie + "config\\yosbr\\options.txt";
			if (FileUtils.Exists(text2))
			{
				McLaunchLog("将修改 Yosbr Mod 中的 options.txt", (LogLevel)1);
				text = text2;
				ModBase.WriteIni(text, "lang", "none");
			}
		}
		try
		{
			string text3 = ModBase.ReadIni(text, "lang", "none");
			string text4;
			if (Operators.CompareString(text3, "none", TextCompare: false) != 0 && DirectoryUtils.Exists(ModMinecraft.McInstanceSelected.PathIndie + "saves"))
			{
				text4 = StringExtensions.Lower(text3);
			}
			else
			{
				text4 = (Settings.Get<bool>("ToolHelpChinese") ? "zh_cn" : "en_us");
			}
			if (!ModMinecraft.McInstanceSelected.Version.Vaild || ModMinecraft.McInstanceSelected.Version.Vanilla.Major <= 10)
			{
				text4 = checked(text4.Substring(0, text4.Length - 2) + StringExtensions.Upper(text4.Substring(text4.Length - 2)));
			}
			if (Operators.CompareString(text3, text4, TextCompare: false) == 0)
			{
				McLaunchLog($"需要的语言为 {text4}，当前语言为 {text3}，无需修改", (LogLevel)1);
			}
			else
			{
				ModBase.WriteIni(text, "lang", "-");
				ModBase.WriteIni(text, "lang", text4);
				McLaunchLog($"已将语言从 {text3} 修改为 {text4}", (LogLevel)1);
			}
			switch (Settings.Get<int>("LaunchArgumentWindowType"))
			{
			case 0:
				ModBase.WriteIni(text, "fullscreen", "true");
				break;
			default:
				ModBase.WriteIni(text, "fullscreen", "false");
				break;
			case 1:
				break;
			}
		}
		catch (Exception ex9)
		{
			ProjectData.SetProjectError(ex9);
			Exception ex10 = ex9;
			Logger.Error(ex10, "更新 options.txt 失败", (LogBehavior)2, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
			ProjectData.ClearProjectError();
		}
		if (ModMinecraft.McInstanceSelected.Version.Vanilla.Major <= 7 && ModMinecraft.McInstanceSelected.Version.Vanilla.Major >= 2 && McLoginLoader.Input.Type == McLoginType.Legacy && (Settings.Get<int>("LaunchSkinType") == 2 || (Settings.Get<int>("LaunchSkinType") == 4 && Settings.Get<bool>("LaunchSkinSlim"))))
		{
			ModMain.Hint("此 Minecraft 版本尚不支持 Alex 皮肤，你的皮肤可能会显示为 Steve！", ModMain.HintType.Red);
		}
		try
		{
			string text5 = ModMinecraft.McInstanceSelected.PathIndie + "resourcepacks\\PCL2 Skin.zip";
			bool flag = ModMinecraft.McInstanceSelected.Version.Vanilla.Major >= 13 || ModMinecraft.McInstanceSelected.Version.Vanilla.Major < 6;
			if (McLoginLoader.Input.Type == McLoginType.Legacy && Settings.Get<int>("LaunchSkinType") == 4 && FileUtils.Exists(Paths.AppDataThenName + "CustomSkin.png"))
			{
				string text6 = ModBase.PathTemp + "pack.mcmeta";
				string text7 = ModBase.PathTemp + "pack.png";
				int num;
				switch (ModMinecraft.McInstanceSelected.Version.Vanilla.Major)
				{
				case 0:
				case 1:
				case 2:
				case 3:
				case 4:
				case 5:
					McLaunchLog("Minecraft 版本过老，尚不支持自定义离线皮肤", (LogLevel)1);
					return;
				case 6:
				case 7:
				case 8:
					num = 1;
					break;
				case 9:
				case 10:
					num = 2;
					break;
				case 11:
				case 12:
					num = 3;
					break;
				case 13:
				case 14:
					num = 4;
					break;
				case 15:
					num = 5;
					break;
				case 16:
					num = 6;
					break;
				case 17:
					num = 7;
					break;
				case 18:
					num = ((ModMinecraft.McInstanceSelected.Version.Vanilla.Minor > 2) ? 9 : 8);
					break;
				case 19:
					num = ((ModMinecraft.McInstanceSelected.Version.Vanilla.Minor > 3) ? 12 : 9);
					break;
				case 20:
					num = ((ModMinecraft.McInstanceSelected.Version.Vanilla.Minor > 1) ? 17 : 15);
					break;
				default:
					num = 17;
					break;
				}
				McLaunchLog("正在构建自定义皮肤资源包，格式为：" + Conversions.ToString(num), (LogLevel)1);
				new MyBitmap(ModBase.PathImage + "Heads/Logo.png").Save(text7);
				FileUtils.Write(text6, "{\"pack\":{\"pack_format\":" + Conversions.ToString(num) + ",\"description\":\"PCL 自定义离线皮肤资源包\"}}", (Encoding)null);
				MyBitmap myBitmap = new MyBitmap(Paths.AppDataThenName + "CustomSkin.png");
				if ((ModMinecraft.McInstanceSelected.Version.Vanilla.Major == 6 || ModMinecraft.McInstanceSelected.Version.Vanilla.Major == 7) && myBitmap.Pic.Height == 64)
				{
					McLaunchLog("该 Minecraft 版本不支持双层皮肤，已进行裁剪", (LogLevel)1);
					myBitmap = myBitmap.Clip(0, 0, 64, 32);
				}
				myBitmap.Save(Paths.Base + "PCL\\CustomSkin_Cliped.png");
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{ "pack.mcmeta", text6 },
					{ "pack.png", text7 }
				};
				if (ModMinecraft.McInstanceSelected.Version.Vanilla >= new Version(19, 0, 3))
				{
					string[] array = new string[9] { "alex", "ari", "efe", "kai", "makena", "noor", "steve", "sunny", "zuri" };
					foreach (string arg in array)
					{
						dictionary.Add(string.Format("assets/minecraft/textures/entity/player/{0}/{1}.png", Settings.Get<bool>("LaunchSkinSlim") ? "slim" : "wide", arg), Paths.Base + "PCL\\CustomSkin_Cliped.png");
					}
				}
				else
				{
					dictionary.Add(string.Format("assets/minecraft/textures/entity/{0}", Settings.Get<bool>("LaunchSkinSlim") ? "alex.png" : "steve.png"), Paths.Base + "PCL\\CustomSkin_Cliped.png");
				}
				FileUtils.CreateZipFromFiles(text5, (IDictionary<string, string>)dictionary);
				FileUtils.Delete(Paths.Base + "PCL\\CustomSkin_Cliped.png", false);
				ModBase.IniClearCache(text);
				string text8 = ModBase.ReadIni(text, "resourcePacks", "[]").TrimStart('[').TrimEnd(']');
				if (flag)
				{
					if (Operators.CompareString(text8, "", TextCompare: false) == 0)
					{
						text8 = "\"vanilla\"";
					}
					List<string> list = new List<string>(StringExtensions.Split(text8, ",", false));
					List<string> list2 = new List<string>();
					foreach (string item in list)
					{
						switch (item)
						{
						case "\"file/PCL2 Skin.zip\"":
						case null:
						case "":
							continue;
						}
						list2.Add(item);
					}
					list2.Add("\"file/PCL2 Skin.zip\"");
					string value = "[" + EnumerableExtensions.Join((IEnumerable)list2, ',') + "]";
					ModBase.WriteIni(text, "resourcePacks", value);
					return;
				}
				List<string> list3 = new List<string>(StringExtensions.Split(text8, ",", false));
				List<string> list4 = new List<string>();
				foreach (string item2 in list3)
				{
					switch (item2)
					{
					case "\"PCL2 Skin.zip\"":
					case null:
					case "":
						continue;
					}
					list4.Add(item2);
				}
				list4.Add("\"PCL2 Skin.zip\"");
				string value2 = "[" + EnumerableExtensions.Join((IEnumerable)list4, ',') + "]";
				ModBase.WriteIni(text, "resourcePacks", value2);
			}
			else
			{
				if (!FileUtils.Exists(text5))
				{
					return;
				}
				McLaunchLog("正在清空自定义皮肤资源包", (LogLevel)1);
				FileUtils.Delete(text5, false);
				ModBase.IniClearCache(text);
				string text9 = ModBase.ReadIni(text, "resourcePacks", "[]").TrimStart('[').TrimEnd(']');
				if (flag)
				{
					if (Operators.CompareString(text9, "", TextCompare: false) == 0)
					{
						text9 = "\"vanilla\"";
					}
					List<string> list5 = new List<string>(StringExtensions.Split(text9, ",", false));
					list5.Remove("\"file/PCL2 Skin.zip\"");
					string value3 = "[" + EnumerableExtensions.Join((IEnumerable)list5, ',') + "]";
					ModBase.WriteIni(text, "resourcePacks", value3);
				}
				else
				{
					List<string> list6 = new List<string>(StringExtensions.Split(text9, ",", false));
					list6.Remove("\"PCL2 Skin.zip\"");
					string value4 = "[" + EnumerableExtensions.Join((IEnumerable)list6, ',') + "]";
					ModBase.WriteIni(text, "resourcePacks", value4);
				}
			}
		}
		catch (Exception ex11)
		{
			ProjectData.SetProjectError(ex11);
			Exception ex12 = ex11;
			Logger.Error(ex12, "离线皮肤资源包设置失败", (LogBehavior)2, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
			ProjectData.ClearProjectError();
		}
	}

	private static void McLaunchCustom(ModLoader.LoaderTask<int, int> Loader)
	{
		string text = Settings.Get<string>("LaunchAdvanceRun");
		if (Operators.CompareString(text, "", TextCompare: false) != 0)
		{
			text = ModMain.ArgumentReplace(text);
		}
		string text2 = Settings.Get<string>("VersionAdvanceRun", ModMinecraft.McInstanceSelected);
		if (Operators.CompareString(text2, "", TextCompare: false) != 0)
		{
			text2 = ModMain.ArgumentReplace(text2);
		}
		try
		{
			string raw = $"chcp {((McLaunchEncoding.CodePage == 54936 && ModBase.IsGBKEncoding) ? 936 : McLaunchEncoding.CodePage)}>nul" + "\r\n@echo off\r\n" + $"title 启动 - {ModMinecraft.McInstanceSelected.Name}" + "\r\necho 游戏正在启动，请稍候。\r\n" + $"cd /D \"{PathUtils.ToShortPath(ModMinecraft.McInstanceSelected.PathIndie)}\"" + "\r\n" + text + "\r\n" + text2 + "\r\n" + $"\"{McLaunchJavaSelected.JavaExePath}\" {McLaunchArgument}" + "\r\necho 游戏已退出。\r\npause";
			FileUtils.Write(CurrentLaunchOptions.SaveBatch ?? (Paths.Base + "PCL\\LatestLaunch.bat"), ModMinecraft.FilterAccessToken(raw, 'F').Replace("%", "%%"), McLaunchEncoding);
			if (CurrentLaunchOptions.SaveBatch != null)
			{
				McLaunchLog("导出启动脚本完成，强制结束启动过程", (LogLevel)1);
				CanceledHint = "导出启动脚本成功！";
				ModBase.OpenExplorer(CurrentLaunchOptions.SaveBatch);
				Loader.Parent.Cancel();
				return;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Warn(ex2, "输出启动脚本失败", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
			if (CurrentLaunchOptions.SaveBatch != null)
			{
				throw ex2;
			}
			ProjectData.ClearProjectError();
		}
		if (Operators.CompareString(text, "", TextCompare: false) != 0)
		{
			McLaunchLog("正在执行全局自定义命令：" + text, (LogLevel)1);
			Process process = null;
			try
			{
				process = ModBase.StartProcess(new ProcessStartInfo
				{
					FileName = "cmd.exe",
					Arguments = $"/c \"{text}\"",
					WorkingDirectory = ModMinecraft.McFolderSelected,
					UseShellExecute = false,
					CreateNoWindow = true
				});
				if (Settings.Get<bool>("LaunchAdvanceRunWait"))
				{
					while (!process.HasExited && !Loader.IsCanceled)
					{
						Thread.Sleep(10);
					}
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				Logger.Error(ex4, "执行全局自定义命令失败", (LogBehavior)2, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
				ProjectData.ClearProjectError();
			}
			finally
			{
				if (process != null && !process.HasExited && Loader.IsCanceled)
				{
					McLaunchLog("由于取消启动，已强制结束自定义命令 CMD 进程", (LogLevel)1);
					process.Kill();
				}
			}
		}
		if (Operators.CompareString(text2, "", TextCompare: false) == 0)
		{
			return;
		}
		McLaunchLog("正在执行版本自定义命令：" + text2, (LogLevel)1);
		Process process2 = null;
		try
		{
			process2 = ModBase.StartProcess(new ProcessStartInfo
			{
				FileName = "cmd.exe",
				Arguments = $"/c \"{text2}\"",
				WorkingDirectory = ModMinecraft.McFolderSelected,
				UseShellExecute = false,
				CreateNoWindow = true
			});
			if (Settings.Get<bool>("VersionAdvanceRunWait", ModMinecraft.McInstanceSelected))
			{
				while (!process2.HasExited && !Loader.IsCanceled)
				{
					Thread.Sleep(10);
				}
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			Logger.Error(ex6, "执行版本自定义命令失败", (LogBehavior)2, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
			ProjectData.ClearProjectError();
		}
		finally
		{
			if (process2 != null && !process2.HasExited && Loader.IsCanceled)
			{
				McLaunchLog("由于取消启动，已强制结束自定义命令 CMD 进程", (LogLevel)1);
				process2.Kill();
			}
		}
	}

	private static void McLaunchRun(ModLoader.LoaderTask<int, Process> Loader)
	{
		ProcessStartInfo processStartInfo = new ProcessStartInfo(McLaunchJavaSelected.JavaExePath);
		string text = processStartInfo.EnvironmentVariables["Path"];
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(text))
		{
			list.AddRange(StringExtensions.Split(text, ";", false));
		}
		list.Add(PathUtils.ToShortPath(McLaunchJavaSelected.Folder));
		processStartInfo.EnvironmentVariables["Path"] = EnumerableExtensions.Join((IEnumerable)list.Distinct(), ';');
		processStartInfo.EnvironmentVariables["appdata"] = PathUtils.ToShortPath(ModMinecraft.McFolderSelected);
		processStartInfo.WorkingDirectory = ModMinecraft.McInstanceSelected.PathIndie;
		processStartInfo.UseShellExecute = false;
		processStartInfo.StandardOutputEncoding = McLaunchEncoding;
		processStartInfo.StandardErrorEncoding = McLaunchEncoding;
		processStartInfo.RedirectStandardOutput = true;
		processStartInfo.RedirectStandardError = true;
		processStartInfo.CreateNoWindow = true;
		processStartInfo.Arguments = McLaunchArgument;
		Process process = ModBase.StartProcess(processStartInfo);
		McLaunchLog("已启动游戏进程：" + McLaunchJavaSelected.JavaExePath, (LogLevel)1);
		if (Loader.IsCanceled)
		{
			McLaunchLog("由于取消启动，已强制结束游戏进程", (LogLevel)1);
			process.Kill();
			return;
		}
		Loader.Output = process;
		McLaunchProcess = process;
		try
		{
			process.PriorityBoostEnabled = true;
			switch (Settings.Get<int>("LaunchArgumentPriority"))
			{
			case 0:
				process.PriorityClass = ProcessPriorityClass.AboveNormal;
				break;
			case 2:
				process.PriorityClass = ProcessPriorityClass.BelowNormal;
				break;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Error(ex2, "设置进程优先级失败", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
			ProjectData.ClearProjectError();
		}
	}

	private static void McLaunchWait(ModLoader.LoaderTask<Process, int> Loader)
	{
		McLaunchLog("", (LogLevel)1);
		McLaunchLog("~ 基础参数 ~", (LogLevel)1);
		McLaunchLog("PCL 版本：" + ModBase.VersionDisplay + " (" + Conversions.ToString(ModBase.VersionCode) + ")", (LogLevel)1);
		McLaunchLog(string.Format("游戏版本：{0}（{1}，Drop {2}{3}）", ModMinecraft.McInstanceSelected.VersionDisplayName(), ModMinecraft.McInstanceSelected.Version.Vanilla, ModMinecraft.McInstanceSelected.Version.Drop, ModMinecraft.McInstanceSelected.Version.Reliable ? "" : "，无法完全确定"), (LogLevel)1);
		McLaunchLog("资源版本：" + ModMinecraft.McAssetsGetIndexName(ModMinecraft.McInstanceSelected), (LogLevel)1);
		McLaunchLog("版本继承：" + ((Operators.CompareString(ModMinecraft.McInstanceSelected.InheritName, "", TextCompare: false) == 0) ? "无" : ModMinecraft.McInstanceSelected.InheritName), (LogLevel)1);
		McLaunchLog("分配的内存：" + Conversions.ToString(PageInstanceSetup.GetRam(ModMinecraft.McInstanceSelected)) + " GB（" + Conversions.ToString(Math.Round(PageInstanceSetup.GetRam(ModMinecraft.McInstanceSelected) * 1024.0)) + " MB）", (LogLevel)1);
		McLaunchLog("MC 文件夹：" + ModMinecraft.McFolderSelected, (LogLevel)1);
		McLaunchLog("版本文件夹：" + ModMinecraft.McInstanceSelected.PathVersion, (LogLevel)1);
		McLaunchLog("版本隔离：" + Conversions.ToString(Operators.CompareString(ModMinecraft.McInstanceSelected.PathIndie, ModMinecraft.McInstanceSelected.PathVersion, TextCompare: false) == 0), (LogLevel)1);
		McLaunchLog("HMCL 格式：" + Conversions.ToString(ModMinecraft.McInstanceSelected.IsHmclFormatJson), (LogLevel)1);
		McLaunchLog("Java 信息：" + ((McLaunchJavaSelected != null) ? McLaunchJavaSelected.ToString() : "无可用 Java"), (LogLevel)1);
		McLaunchLog("Natives 文件夹：" + GetNativesFolder(), (LogLevel)1);
		McLaunchLog("", (LogLevel)1);
		McLaunchLog("~ 登录参数 ~", (LogLevel)1);
		McLaunchLog("玩家用户名：" + McLoginLoader.Output.Name, (LogLevel)1);
		McLaunchLog("AccessToken：" + McLoginLoader.Output.AccessToken, (LogLevel)1);
		McLaunchLog("ClientToken：" + McLoginLoader.Output.ClientToken, (LogLevel)1);
		McLaunchLog("UUID：" + McLoginLoader.Output.Uuid, (LogLevel)1);
		McLaunchLog("登录方式：" + McLoginLoader.Output.Type, (LogLevel)1);
		McLaunchLog("", (LogLevel)1);
		string text = Settings.Get<string>("VersionArgumentTitle", ModMinecraft.McInstanceSelected);
		if (Operators.CompareString(text, "", TextCompare: false) == 0)
		{
			text = Settings.Get<string>("LaunchArgumentTitle");
		}
		text = ModMain.ArgumentReplace(text, null, ReplaceTime: false);
		ModWatcher.Watcher watcher = (McLaunchWatcher = new ModWatcher.Watcher(Loader, ModMinecraft.McInstanceSelected, text));
		while (watcher.State == ModWatcher.Watcher.MinecraftState.Loading)
		{
			Thread.Sleep(100);
		}
		if (watcher.State == ModWatcher.Watcher.MinecraftState.Crashed)
		{
			throw new OperationCanceledException();
		}
	}

	private static void McLaunchEnd()
	{
		McLaunchLog("开始启动结束处理", (LogLevel)1);
		if (Settings.Get<bool>("UiMusicStop"))
		{
			ModBase.RunInUi(() =>
			{
				if (ModMusic.MusicPause())
				{
					Logger.Info("已根据设置，在启动后暂停音乐播放", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
				}
			});
		}
		else if (Settings.Get<bool>("UiMusicStart"))
		{
			ModBase.RunInUi(() =>
			{
				if (ModMusic.MusicResume())
				{
					Logger.Info("已根据设置，在启动后开始音乐播放", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\Minecraft\\ModLaunch.vb");
				}
			});
		}
		McLaunchLog("启动器可见性：" + Conversions.ToString(Settings.Get<int>("LaunchArgumentVisible")), (LogLevel)1);
		switch (Settings.Get<int>("LaunchArgumentVisible"))
		{
		case 0:
			McLaunchLog("已根据设置，在启动后关闭启动器", (LogLevel)1);
			ModBase.RunInUi(() =>
			{
				ModMain.FrmMain.EndProgram(SendWarning: false);
			});
			break;
		case 2:
		case 3:
			McLaunchLog("已根据设置，在启动后隐藏启动器", (LogLevel)1);
			ModBase.RunInUi(() =>
			{
				ModMain.FrmMain.Hidden = true;
			});
			break;
		case 4:
			McLaunchLog("已根据设置，在启动后最小化启动器", (LogLevel)1);
			ModBase.RunInUi(() =>
			{
				ModMain.FrmMain.WindowState = WindowState.Minimized;
			});
			break;
		}
		Settings.Set("SystemLaunchCount", checked(Settings.Get<int>("SystemLaunchCount") + 1));
	}
}
