using Newtonsoft.Json.Linq;
using System;
using Newtonsoft.Json.Linq;
using System.CodeDom.Compiler;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using System.Collections.ObjectModel;
using Newtonsoft.Json.Linq;
using System.Diagnostics;
using Newtonsoft.Json.Linq;
using System.IO;
using Newtonsoft.Json.Linq;
using System.Linq;
using Newtonsoft.Json.Linq;
using System.Runtime.CompilerServices;
using Newtonsoft.Json.Linq;
using System.Threading;
using Newtonsoft.Json.Linq;
using System.Windows;
using Newtonsoft.Json.Linq;
using System.Windows.Controls;
using Newtonsoft.Json.Linq;
using System.Windows.Input;
using Newtonsoft.Json.Linq;
using System.Windows.Markup;
using Newtonsoft.Json.Linq;
using System.Windows.Shapes;
using Newtonsoft.Json.Linq;
using System.Windows.Threading;
using Newtonsoft.Json.Linq;
using CrystalNyaCore;
using Newtonsoft.Json.Linq;
using CrystalNyaCore.Extensions;
using Newtonsoft.Json.Linq;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json.Linq;
using PCL.My;
using Newtonsoft.Json.Linq;
using PCLCS;

namespace PCL;

[DesignerGenerated]
public partial class PageInstanceSetup : MyPageRight, IComponentConnector
{
	[Serializable]
	[CompilerGenerated]
	internal new sealed class _Closure_0024__
	{
		public static readonly _Closure_0024__ _0024I;

		public static Func<string, Version> _0024I2_002D1;

		public static Func<string, string> _0024I2_002D0;

		public static Func<FileInfo, bool> _0024I12_002D0;

		public static MouseButtonEventHandler _0024I23_002D0;

		public static MouseButtonEventHandler _0024I23_002D4;

		static _Closure_0024__()
		{
			_0024I = new _Closure_0024__();
		}

		internal string _Lambda_0024__2_002D0(string Str)
		{
			string result;
			try
			{
				if (string.IsNullOrWhiteSpace(Str))
				{
					result = "不能为空";
				}
				else
				{
					ValueRange<Version> val = ValueRange<Version>.FromString(Str, (Func<string, Version>)((string s) => StringUtils.ParseVersionWithDefaults(s)));
					if (val.IsEmpty())
					{
						result = "范围下限的版本号比上限更高，导致该范围无法匹配到任何版本";
					}
					else if (val.HasLower && val.Lower.Major <= 1 && (val.Lower.Minor > 0 || val.Lower.Build > 0 || val.Lower.Revision > 0))
					{
						result = "不应使用 1.x 格式进行匹配（例如，若想匹配 Java 17，应填写 17 而非 1.17）";
					}
					else if (val.HasUpper && val.Upper.Major <= 1 && (val.Upper.Minor > 0 || val.Upper.Build > 0 || val.Upper.Revision > 0))
					{
						result = "不应使用 1.x 格式进行匹配（例如，若想匹配 Java 17，应填写 17 而非 1.17）";
					}
					else if (val.HasUpper && val.Upper.Major <= 4)
					{
						result = "该范围所要求的 Java 版本过低";
					}
					else if (val.HasUpper && val.IsUpperInclusive && val.Upper.Minor <= 0 && val.Upper.Build <= 0)
					{
						result = $"右侧闭区间的意图并不明确。如果不想允许 Java {val.Upper.Major}，请改为 {ModBase.vbLQ}{val.Upper.Major}){ModBase.vbRQ}。如果想允许 Java {val.Upper.Major}，请改为 {ModBase.vbLQ}{checked(val.Upper.Major + 1)}){ModBase.vbRQ}。";
					}
					else
					{
						result = ((!val.Intersect(ValueRange<Version>.OpenClosed(new Version(5, 0), new Version(99, 0))).IsEmpty()) ? "" : "该范围无法匹配到任何常见的 Java");
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				result = ex2.Message;
				ProjectData.ClearProjectError();
			}
			return result;
		}

		internal Version _Lambda_0024__2_002D1(string s)
		{
			return StringUtils.ParseVersionWithDefaults(s);
		}

		internal bool _Lambda_0024__12_002D0(FileInfo f)
		{
			return new string[3] { ".jar", ".zip", ".litemod" }.Contains(StringExtensions.Lower(f.Extension));
		}

		internal void _Lambda_0024__23_002D0(object sender, MouseButtonEventArgs e)
		{
			e.Handled = true;
		}

		internal void _Lambda_0024__23_002D4(object sender, MouseButtonEventArgs e)
		{
			e.Handled = true;
			ModJava.ManuallyImportJava();
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__23_002D0
	{
		public Java _0024VB_0024Local_JavaEntry;

		public PageInstanceSetup _0024VB_0024Me;

		public _Closure_0024__23_002D0(_Closure_0024__23_002D0 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_JavaEntry = arg0._0024VB_0024Local_JavaEntry;
			}
		}

		internal void _Lambda_0024__R2(object a0, MouseButtonEventArgs a1)
		{
			_Lambda_0024__1();
		}

		internal void _Lambda_0024__1()
		{
			Configs.JavaForced.Set(_0024VB_0024Local_JavaEntry, (IConfigProvider)(object)PageInstanceLeft.Instance.Config);
			_0024VB_0024Me.UpdateJavaList();
			_0024VB_0024Me.ComboArgumentJavaSelect.IsDropDownOpen = false;
		}

		internal void _Lambda_0024__R3(object a0, EventArgs a1)
		{
			_Lambda_0024__2();
		}

		internal void _Lambda_0024__2()
		{
			ModJava.ManuallyRemoveJava(_0024VB_0024Local_JavaEntry);
		}

		internal void _Lambda_0024__R4(object a0, EventArgs a1)
		{
			_Lambda_0024__3();
		}

		internal void _Lambda_0024__3()
		{
			ModBase.OpenExplorer(_0024VB_0024Local_JavaEntry.JavaExePath);
		}
	}

	private bool LoadedFirst;

	private int RamTextLeft;

	private int RamTextRight;

	private int ComboServerLoginLast;

	private bool _0024STATIC_0024ComboArgumentIndieV2_SelectionChanged_002420211C128129_0024IsReverting;

	private StaticLocalInitFlag _0024STATIC_0024ComboArgumentIndieV2_SelectionChanged_002420211C128129_0024IsReverting_0024Init;

	public PageInstanceSetup()
	{
		Loaded += PageSetupSystem_Loaded;
		LoadedFirst = false;
		RamTextLeft = 2;
		RamTextRight = 1;
		InitializeComponent();
		WireEvents();
	}

	private void PageSetupSystem_Loaded(object sender, RoutedEventArgs e)
	{
		PanBack.ScrollToHome();
		RefreshRam(ShowAnim: false);
		checked
		{
			ModAnimation.AniControlEnabled++;
			Reload();
			ModAnimation.AniControlEnabled--;
			if (LoadedFirst)
			{
				return;
			}
			LoadedFirst = true;
			((RedoableWorkerBase<Java>)(object)PageInstanceLeft.CurrentJavaWorker).Started += UpdateJavaRelatedUi;
			((RedoableWorkerBase<Java>)(object)PageInstanceLeft.CurrentJavaWorker).Stopped += UpdateJavaRelatedUi;
			TextArgumentJavaRange.ValidateRules = new Collection<ValidateBase>
			{
				new ValidateFunc((string Str) =>
				{
					string result;
					try
					{
						if (string.IsNullOrWhiteSpace(Str))
						{
							result = "不能为空";
						}
						else
						{
							ValueRange<Version> val = ValueRange<Version>.FromString(Str, (Func<string, Version>)((string s) => StringUtils.ParseVersionWithDefaults(s)));
							result = (val.IsEmpty() ? "范围下限的版本号比上限更高，导致该范围无法匹配到任何版本" : ((val.HasLower && val.Lower.Major <= 1 && (val.Lower.Minor > 0 || val.Lower.Build > 0 || val.Lower.Revision > 0)) ? "不应使用 1.x 格式进行匹配（例如，若想匹配 Java 17，应填写 17 而非 1.17）" : ((val.HasUpper && val.Upper.Major <= 1 && (val.Upper.Minor > 0 || val.Upper.Build > 0 || val.Upper.Revision > 0)) ? "不应使用 1.x 格式进行匹配（例如，若想匹配 Java 17，应填写 17 而非 1.17）" : ((val.HasUpper && val.Upper.Major <= 4) ? "该范围所要求的 Java 版本过低" : ((val.HasUpper && val.IsUpperInclusive && val.Upper.Minor <= 0 && val.Upper.Build <= 0) ? $"右侧闭区间的意图并不明确。如果不想允许 Java {val.Upper.Major}，请改为 {ModBase.vbLQ}{val.Upper.Major}){ModBase.vbRQ}。如果想允许 Java {val.Upper.Major}，请改为 {ModBase.vbLQ}{val.Upper.Major + 1}){ModBase.vbRQ}。" : ((!val.Intersect(ValueRange<Version>.OpenClosed(new Version(5, 0), new Version(99, 0))).IsEmpty()) ? "" : "该范围无法匹配到任何常见的 Java"))))));
						}
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						result = ex2.Message;
						ProjectData.ClearProjectError();
					}
					return result;
				})
			};
			DispatcherTimer dispatcherTimer = new DispatcherTimer();
			dispatcherTimer.Interval = new TimeSpan(0, 0, 0, 1);
			dispatcherTimer.Tick += (object a0, EventArgs a1) =>
			{
				RefreshRam();
			};
			dispatcherTimer.Start();
		}
	}

	public void Reload()
	{
		try
		{
			_ = PageInstanceLeft.Instance.PathIndie;
			ComboArgumentIndieV2.SelectedIndex = ((!Settings.Get<bool>("VersionArgumentIndieV2", PageInstanceLeft.Instance)) ? 1 : 0);
			UpdateJavaList();
			ComboServerLogin.SelectedIndex = Settings.Get<int>("VersionServerLogin", PageInstanceLeft.Instance);
			ComboServerLoginLast = ComboServerLogin.SelectedIndex;
			UpdateServerLoginUI();
			if (Settings.Get<int>("VersionAdvanceAssets", PageInstanceLeft.Instance) == 2)
			{
				Logger.Info("已迁移老版本的关闭文件校验设置", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceSetup.xaml.vb");
				Settings.Reset("VersionAdvanceAssets", PageInstanceLeft.Instance);
				Settings.Set("VersionAdvanceAssetsV2", true, PageInstanceLeft.Instance);
			}
			SettingService.RefreshSettings(this);
			RefreshVersionComponents();
			OnVersionRamTypeChanged(Settings.Get<int>("VersionRamType", PageInstanceLeft.Instance));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Error(ex2, "重载版本独立设置时出错", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceSetup.xaml.vb");
			ProjectData.ClearProjectError();
		}
	}

	public void Reset()
	{
		try
		{
			SettingService.ResetSettings(this);
			Settings.Reset("VersionServerLogin", PageInstanceLeft.Instance);
			Settings.Reset("VersionArgumentIndieV2", PageInstanceLeft.Instance);
			Settings.Reset("VersionAdvanceAssets", PageInstanceLeft.Instance);
			Configs.JavaForced.Reset((IConfigProvider)(object)PageInstanceLeft.Instance.Config);
			((RedoableWorkerBase<NoType>)(object)ModJava.JavaListRefreshWorker).Start(default(CancellationToken), (ProgressProvider)null);
			Logger.Info("已初始化版本独立设置", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceSetup.xaml.vb");
			ModMain.Hint("已初始化版本独立设置！", ModMain.HintType.Green, Log: false);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Error(ex2, "初始化版本独立设置失败", (LogBehavior)3, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceSetup.xaml.vb");
			ProjectData.ClearProjectError();
		}
		Reload();
	}

	public static void OnVersionRamTypeChanged(int Type)
	{
		if (ModMain.FrmInstanceSetup != null)
		{
			ModMain.FrmInstanceSetup.RamType(Type);
		}
	}

	public void RamType(int Type)
	{
		if (SliderRamCustom != null)
		{
			SliderRamCustom.IsEnabled = Type == 1;
		}
	}

	public void RefreshRam(bool ShowAnim)
	{
		checked
		{
			if (LabRamGame != null && LabRamUsed != null && !(ModMain.FrmMain.PageCurrent != FormMain.PageType.InstanceSetup) && ModMain.FrmInstanceLeft.PageID == FormMain.PageSubType.SetupLink)
			{
				double num = Math.Round(GetRam(PageInstanceLeft.Instance), 5);
				double num2 = Math.Round((double)MyWpfExtension.Computer.Info.TotalPhysicalMemory / 1024.0 / 1024.0 / 1024.0, 1);
				double num3 = Math.Round((double)MyWpfExtension.Computer.Info.AvailablePhysicalMemory / 1024.0 / 1024.0 / 1024.0, 1);
				double num4 = Math.Round(Math.Min(num, num3), 5);
				double num5 = Math.Round(num2 - num3, 5);
				double num6 = Math.Round(MathUtils.Clamp<double>(num2 - num5 - num, 0.0, 1000.0), 1);
				if (num2 <= 1.5)
				{
					SliderRamCustom.MaxValue = (int)Math.Round(Math.Max(Math.Floor((num2 - 0.3) / 0.1), 1.0));
				}
				else if (num2 <= 8.0)
				{
					SliderRamCustom.MaxValue = (int)Math.Round(Math.Floor((num2 - 1.5) / 0.5) + 12.0);
				}
				else if (num2 <= 16.0)
				{
					SliderRamCustom.MaxValue = (int)Math.Round(Math.Floor((num2 - 8.0) / 1.0) + 25.0);
				}
				else
				{
					SliderRamCustom.MaxValue = (int)Math.Round(Math.Floor((num2 - 16.0) / 2.0) + 33.0);
				}
				LabRamGame.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject((num == Math.Floor(num)) ? (Conversions.ToString(num) + ".0") : ((object)num), " GB"), (num != num4) ? Operators.ConcatenateObject(Operators.ConcatenateObject(" (可用 ", (num4 == Math.Floor(num4)) ? (Conversions.ToString(num4) + ".0") : ((object)num4)), " GB)") : ""));
				LabRamUsed.Text = Conversions.ToString(Operators.ConcatenateObject((num5 == Math.Floor(num5)) ? (Conversions.ToString(num5) + ".0") : ((object)num5), " GB"));
				LabRamTotal.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" / ", (num2 == Math.Floor(num2)) ? (Conversions.ToString(num2) + ".0") : ((object)num2)), " GB"));
				if (ShowAnim)
				{
					ModAnimation.AniStart(new ModAnimation.AniData[3]
					{
						ModAnimation.AaGridLengthWidth(ColumnRamUsed, num5 - ColumnRamUsed.Width.Value, 800, 0, new ModAnimation.AniEaseOutFluent(ModAnimation.AniEasePower.Strong)),
						ModAnimation.AaGridLengthWidth(ColumnRamGame, num4 - ColumnRamGame.Width.Value, 800, 0, new ModAnimation.AniEaseOutFluent(ModAnimation.AniEasePower.Strong)),
						ModAnimation.AaGridLengthWidth(ColumnRamEmpty, num6 - ColumnRamEmpty.Width.Value, 800, 0, new ModAnimation.AniEaseOutFluent(ModAnimation.AniEasePower.Strong))
					}, "VersionSetup Ram Grid");
				}
				else
				{
					ColumnRamUsed.Width = new GridLength(num5, GridUnitType.Star);
					ColumnRamGame.Width = new GridLength(num4, GridUnitType.Star);
					ColumnRamEmpty.Width = new GridLength(num6, GridUnitType.Star);
				}
			}
		}
	}

	private void RefreshRam()
	{
		RefreshRam(ShowAnim: true);
	}

	private void RefreshRamText()
	{
		double actualWidth = RectRamUsed.ActualWidth;
		double actualWidth2 = PanRamDisplay.ActualWidth;
		double actualWidth3 = LabRamGame.ActualWidth;
		double actualWidth4 = LabRamUsed.ActualWidth;
		double actualWidth5 = LabRamTotal.ActualWidth;
		double actualWidth6 = LabRamGameTitle.ActualWidth;
		double actualWidth7 = LabRamUsedTitle.ActualWidth;
		int num = ((!(actualWidth - 30.0 < actualWidth4) && !(actualWidth - 30.0 < actualWidth7)) ? ((actualWidth - 25.0 < actualWidth4 + actualWidth5) ? 1 : 2) : 0);
		if (RamTextLeft != num)
		{
			RamTextLeft = num;
			switch (num)
			{
			case 0:
				ModAnimation.AniStart(new ModAnimation.AniData[3]
				{
					ModAnimation.AaOpacity(LabRamUsed, 0.0 - LabRamUsed.Opacity, 100),
					ModAnimation.AaOpacity(LabRamTotal, 0.0 - LabRamTotal.Opacity, 100),
					ModAnimation.AaOpacity(LabRamUsedTitle, 0.0 - LabRamUsedTitle.Opacity, 100)
				}, "VersionSetup Ram TextLeft");
				break;
			case 1:
				ModAnimation.AniStart(new ModAnimation.AniData[3]
				{
					ModAnimation.AaOpacity(LabRamUsed, 1.0 - LabRamUsed.Opacity, 100),
					ModAnimation.AaOpacity(LabRamTotal, 0.0 - LabRamTotal.Opacity, 100),
					ModAnimation.AaOpacity(LabRamUsedTitle, 0.7 - LabRamUsedTitle.Opacity, 100)
				}, "VersionSetup Ram TextLeft");
				break;
			case 2:
				ModAnimation.AniStart(new ModAnimation.AniData[3]
				{
					ModAnimation.AaOpacity(LabRamUsed, 1.0 - LabRamUsed.Opacity, 100),
					ModAnimation.AaOpacity(LabRamTotal, 1.0 - LabRamTotal.Opacity, 100),
					ModAnimation.AaOpacity(LabRamUsedTitle, 0.7 - LabRamUsedTitle.Opacity, 100)
				}, "VersionSetup Ram TextLeft");
				break;
			}
		}
		int num2 = ((!(actualWidth2 < actualWidth3 + 2.0 + actualWidth) && !(actualWidth2 < actualWidth6 + 2.0 + actualWidth)) ? 1 : 0);
		if (num2 == 0)
		{
			if (ModAnimation.AniControlEnabled == 0 && (RamTextRight != num2 || ModAnimation.AniIsRun("VersionSetup Ram TextRight")))
			{
				ModAnimation.AniStart(new ModAnimation.AniData[2]
				{
					ModAnimation.AaX(LabRamGame, actualWidth2 - actualWidth3 - LabRamGame.Margin.Left, 100, 0, new ModAnimation.AniEaseOutFluent(ModAnimation.AniEasePower.Weak)),
					ModAnimation.AaX(LabRamGameTitle, actualWidth2 - actualWidth6 - LabRamGameTitle.Margin.Left, 100, 0, new ModAnimation.AniEaseOutFluent(ModAnimation.AniEasePower.Weak))
				}, "VersionSetup Ram TextRight");
			}
			else
			{
				LabRamGame.Margin = new Thickness(actualWidth2 - actualWidth3, 3.0, 0.0, 0.0);
				LabRamGameTitle.Margin = new Thickness(actualWidth2 - actualWidth6, 0.0, 0.0, 5.0);
			}
		}
		else if (ModAnimation.AniControlEnabled == 0 && (RamTextRight != num2 || ModAnimation.AniIsRun("VersionSetup Ram TextRight")))
		{
			ModAnimation.AniStart(new ModAnimation.AniData[2]
			{
				ModAnimation.AaX(LabRamGame, 2.0 + actualWidth - LabRamGame.Margin.Left, 100, 0, new ModAnimation.AniEaseOutFluent(ModAnimation.AniEasePower.Weak)),
				ModAnimation.AaX(LabRamGameTitle, 2.0 + actualWidth - LabRamGameTitle.Margin.Left, 100, 0, new ModAnimation.AniEaseOutFluent(ModAnimation.AniEasePower.Weak))
			}, "VersionSetup Ram TextRight");
		}
		else
		{
			LabRamGame.Margin = new Thickness(2.0 + actualWidth, 3.0, 0.0, 0.0);
			LabRamGameTitle.Margin = new Thickness(2.0 + actualWidth, 0.0, 0.0, 5.0);
		}
		RamTextRight = num2;
	}

	public static double GetRam(ModMinecraft.McInstance Instance)
	{
		if (Settings.Get<int>("VersionRamType", Instance) == 2)
		{
			return PageSetupLaunch.GetRam(Instance, UseVersionJavaSetup: true);
		}
		checked
		{
			double num7 = default;
			if (Settings.Get<int>("VersionRamType", Instance) == 0)
			{
				double num = Math.Round((double)MyWpfExtension.Computer.Info.AvailablePhysicalMemory / 1024.0 / 1024.0 / 1024.0 * 10.0) / 10.0;
				if ((object)Instance != null && !Instance.IsLoaded)
				{
					Instance.Load();
				}
				double val;
				double num3;
				double num4;
				double num5;
				if ((object)Instance != null && Instance.Modable)
				{
					DirectoryInfo info = DirectoryUtils.GetInfo(Instance.PathIndie + "mods\\");
					int num2 = (info.Exists ? info.GetFiles().Count((FileInfo f) => new string[3] { ".jar", ".zip", ".litemod" }.Contains(StringExtensions.Lower(f.Extension))) : 0);
					val = 0.5 + (double)num2 / 150.0;
					num3 = 1.5 + (double)num2 / 90.0;
					num4 = 2.7 + (double)num2 / 50.0;
					num5 = 4.5 + (double)num2 / 25.0;
				}
				else if ((object)Instance != null && Instance.Version.HasOptiFine)
				{
					val = 0.5;
					num3 = 1.5;
					num4 = 3.0;
					num5 = 5.0;
				}
				else
				{
					val = 0.5;
					num3 = 1.5;
					num4 = 2.5;
					num5 = 4.0;
				}
				double num6 = num3;
				num7 += Math.Min(num, num6);
				num -= num6;
				if (!(num < 0.1))
				{
					num6 = num4 - num3;
					num7 += Math.Min(num * 0.7, num6);
					num -= num6 / 0.7;
					if (!(num < 0.1))
					{
						num6 = num5 - num4;
						num7 += Math.Min(num * 0.4, num6);
						num -= num6 / 0.4;
						if (!(num < 0.1))
						{
							num6 = num5;
							num7 += Math.Min(num * 0.15, num6);
							num -= num6 / 0.15;
							_ = 0.1;
						}
					}
				}
				num7 = Math.Round(Math.Max(num7, val), 1);
			}
			else
			{
				int num8 = Settings.Get<int>("VersionRamCustom", Instance);
				if (num8 <= 12)
				{
					num7 = (double)num8 * 0.1 + 0.3;
				}
				else if (num8 <= 25)
				{
					num7 = (double)(num8 - 12) * 0.5 + 1.5;
				}
				else
				{
					num7 = ((num8 > 33) ? ((double)((num8 - 33) * 2 + 16)) : ((double)((num8 - 25) * 1 + 8)));
				}
			}
			return num7;
		}
	}

	public static void OnVersionServerLoginChanged(int Type)
	{
		if (ModMain.FrmInstanceSetup != null)
		{
			ModBase.WriteIni(ModMinecraft.McFolderSelected + "PCL.ini", "InstanceCache", "");
			if ((object)PageInstanceLeft.Instance != null)
			{
				PageInstanceLeft.Instance = new ModMinecraft.McInstance(PageInstanceLeft.Instance.Name).Load();
				ModLoader.LoaderFolderRun(ModMinecraft.McInstanceListLoader, ModMinecraft.McFolderSelected, ModLoader.LoaderFolderRunType.ForceRun, 1, "versions\\");
			}
		}
	}

	private void TextServerEnter_Change()
	{
		string text = TextServerEnter.Text.Replace("：", ":").Replace("。", ".");
		if (Operators.CompareString(text, TextServerEnter.Text, TextCompare: false) != 0)
		{
			int selectionStart = TextServerEnter.SelectionStart;
			TextServerEnter.Text = text;
			TextServerEnter.SelectionStart = selectionStart;
		}
	}

	private void ComboServerLogin_Changed()
	{
		if (ModAnimation.AniControlEnabled == 0)
		{
			UpdateServerLoginUI();
			if ((ComboServerLogin.SelectedIndex != 3 || TextServerNide.IsValidated) && (ComboServerLogin.SelectedIndex != 4 || TextServerAuthServer.IsValidated) && ComboServerLoginLast != ComboServerLogin.SelectedIndex)
			{
				ComboServerLoginLast = ComboServerLogin.SelectedIndex;
				Settings.Set("VersionServerLogin", ComboServerLogin.SelectedIndex, PageInstanceLeft.Instance);
			}
		}
	}

	private void UpdateServerLoginUI()
	{
		if (LabServerNide != null)
		{
			int selectedIndex = ComboServerLogin.SelectedIndex;
			LabServerNide.Visibility = ((selectedIndex != 3) ? Visibility.Collapsed : Visibility.Visible);
			TextServerNide.Visibility = ((selectedIndex != 3) ? Visibility.Collapsed : Visibility.Visible);
			PanServerNide.Visibility = ((selectedIndex != 3) ? Visibility.Collapsed : Visibility.Visible);
			LabServerAuthName.Visibility = ((selectedIndex != 4) ? Visibility.Collapsed : Visibility.Visible);
			TextServerAuthName.Visibility = ((selectedIndex != 4) ? Visibility.Collapsed : Visibility.Visible);
			LabServerAuthRegister.Visibility = ((selectedIndex != 4) ? Visibility.Collapsed : Visibility.Visible);
			TextServerAuthRegister.Visibility = ((selectedIndex != 4) ? Visibility.Collapsed : Visibility.Visible);
			LabServerAuthServer.Visibility = ((selectedIndex != 4) ? Visibility.Collapsed : Visibility.Visible);
			TextServerAuthServer.Visibility = ((selectedIndex != 4) ? Visibility.Collapsed : Visibility.Visible);
			BtnServerAuthLittle.Visibility = ((selectedIndex != 4) ? Visibility.Collapsed : Visibility.Visible);
			CardServer.TriggerForceResize();
		}
	}

	private void BtnServerAuthLittle_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TextServerAuthServer.Text, "", TextCompare: false) == 0 || Operators.CompareString(TextServerAuthServer.Text, "https://littleskin.cn/api/yggdrasil", TextCompare: false) == 0 || ModMain.MyMsgBox("即将把第三方登录设置覆盖为 LittleSkin 登录。\r\n除非你是服主，或者服主要求你这样做，否则请不要继续。\r\n\r\n是否确实需要覆盖当前设置？", "设置覆盖确认", "继续", "取消") != 2)
		{
			TextServerAuthServer.Text = "https://littleskin.cn/api/yggdrasil";
			TextServerAuthRegister.Text = "https://littleskin.cn/auth/register";
			TextServerAuthName.Text = "LittleSkin 登录";
		}
	}

	private void ReloadCurrentJava()
	{
		PageInstanceLeft.ReloadCurrentJava();
	}

	private void UpdateJavaRelatedUi()
	{
		ModBase.RunInUi(_UpdateJavaRelatedUi);
	}

	private void _UpdateJavaRelatedUi()
	{
		RedoableWorker<Java> currentJavaWorker = PageInstanceLeft.CurrentJavaWorker;
		switch (ComboArgumentJava.SelectedIndex)
		{
		case 0:
		case 2:
			HintArgumentJava.Visibility = Visibility.Visible;
			TextArgumentJavaRange.Visibility = Visibility.Collapsed;
			PanArgumentJavaSelect.Visibility = Visibility.Collapsed;
			if (!((RedoableWorkerBase<Java>)(object)currentJavaWorker).LastSucceeded || ((RedoableWorkerBase<Java>)(object)currentJavaWorker).Running)
			{
				if (!((RedoableWorkerBase<Java>)(object)currentJavaWorker).Running)
				{
					((RedoableWorkerBase<Java>)(object)currentJavaWorker).Start(default(CancellationToken), (ProgressProvider)null);
				}
				HintArgumentJava.Text = "正在查找 Java……";
				HintArgumentJava.Theme = MyHint.Themes.Blue;
			}
			else if (((RedoableWorkerBase<Java>)(object)currentJavaWorker).LastResult == null)
			{
				if (ComboArgumentJava.SelectedIndex == 0)
				{
					HintArgumentJava.Text = "你的电脑上没有可供该版本使用的 Java，PCL 会在启动游戏时自动下载。";
					HintArgumentJava.Theme = MyHint.Themes.Yellow;
				}
				else
				{
					HintArgumentJava.Text = string.Format("该版本的版本文件夹中没有发现任何 Java！{0}请点击此处打开版本文件夹，然后将 Java 文件夹复制进去。", "\r\n");
					HintArgumentJava.Theme = MyHint.Themes.Red;
				}
			}
			else
			{
				HintArgumentJava.Text = $"将会使用：{((RedoableWorkerBase<Java>)(object)currentJavaWorker).LastResult}";
				HintArgumentJava.Theme = MyHint.Themes.Blue;
			}
			break;
		case 1:
			HintArgumentJava.Visibility = Visibility.Visible;
			TextArgumentJavaRange.Visibility = Visibility.Visible;
			PanArgumentJavaSelect.Visibility = Visibility.Collapsed;
			if (!Settings.HasSaved("VersionArgumentJavaRange", PageInstanceLeft.Instance))
			{
				string text = ModJava.GetJavaRequirement(PageInstanceLeft.Instance).Range.ToString().Replace("-∞", "").Replace("+∞", "");
				Settings.Set("VersionArgumentJavaRange", text, PageInstanceLeft.Instance);
				TextArgumentJavaRange.Text = text;
			}
			if (!string.IsNullOrEmpty(TextArgumentJavaRange.ValidateResult))
			{
				HintArgumentJava.Text = $"Java 版本范围错误：{TextArgumentJavaRange.ValidateResult}";
				HintArgumentJava.Theme = MyHint.Themes.Red;
			}
			else if (!((RedoableWorkerBase<Java>)(object)currentJavaWorker).LastSucceeded || ((RedoableWorkerBase<Java>)(object)currentJavaWorker).Running)
			{
				if (!((RedoableWorkerBase<Java>)(object)currentJavaWorker).Running)
				{
					((RedoableWorkerBase<Java>)(object)currentJavaWorker).Start(default(CancellationToken), (ProgressProvider)null);
				}
				HintArgumentJava.Text = "正在查找 Java……";
				HintArgumentJava.Theme = MyHint.Themes.Blue;
			}
			else if (((RedoableWorkerBase<Java>)(object)currentJavaWorker).LastResult == null)
			{
				HintArgumentJava.Text = string.Format("你的电脑上没有任何 Java 符合该版本范围！{0}如果 Mojang 提供了对应版本的 Java，PCL 会在启动游戏时自动下载。", "\r\n");
				HintArgumentJava.Theme = MyHint.Themes.Yellow;
			}
			else
			{
				HintArgumentJava.Text = $"将会使用：{((RedoableWorkerBase<Java>)(object)currentJavaWorker).LastResult}";
				HintArgumentJava.Theme = MyHint.Themes.Blue;
			}
			break;
		case 3:
			HintArgumentJava.Visibility = Visibility.Collapsed;
			TextArgumentJavaRange.Visibility = Visibility.Collapsed;
			PanArgumentJavaSelect.Visibility = Visibility.Visible;
			break;
		}
	}

	private void HintArgumentJava_Click(object sender, MouseButtonEventArgs e)
	{
		if (ComboArgumentJava.SelectedIndex == 2)
		{
			PageInstanceOverall.OpenInstanceFolder(PageInstanceLeft.Instance);
		}
	}

	public void UpdateJavaList()
	{
		if (ComboArgumentJavaSelect == null || LabArgumentJava == null || !ComboArgumentJavaSelect.IsLoaded)
		{
			return;
		}
		ComboArgumentJavaSelect.Items.Clear();
		if (((RedoableWorkerBase<NoType>)(object)ModJava.JavaListRefreshWorker).Running)
		{
			BtnArgumentJavaSearch.IsEnabled = false;
			ComboArgumentJavaSelect.IsEnabled = false;
			LabArgumentJava.Text = "搜索中\u200a…";
			return;
		}
		BtnArgumentJavaSearch.IsEnabled = true;
		ComboArgumentJavaSelect.IsEnabled = true;
		Java val = Configs.JavaForced.Get((IConfigProvider)(object)PageInstanceLeft.Instance.Config);
		if (!((IEnumerable<Java>)Configs.JavaList.Get()).Any())
		{
			LabArgumentJava.Text = "未找到 Java，点击以导入已有的 Java";
		}
		else if (val == null)
		{
			LabArgumentJava.Text = "点击选择 Java\u200a…";
		}
		else
		{
			LabArgumentJava.Text = val.ToString();
		}
		try
		{
			using (IEnumerator<Java> enumerator = Configs.JavaList.Get().GetEnumerator())
			{
				_Closure_0024__23_002D0 obj = default;
				while (enumerator.MoveNext())
				{
					obj = new _Closure_0024__23_002D0(obj);
					obj._0024VB_0024Me = this;
					obj._0024VB_0024Local_JavaEntry = enumerator.Current;
					MyListItem myListItem = new MyListItem
					{
						FontSize = 13.0,
						Height = 24.0,
						IsScaleAnimationEnabled = false,
						Type = MyListItem.CheckType.Clickable,
						Tag = obj._0024VB_0024Local_JavaEntry,
						Title = obj._0024VB_0024Local_JavaEntry.ToString()
					};
					myListItem.MouseLeftButtonUp += ((_Closure_0024__._0024I23_002D0 == null) ? (_Closure_0024__._0024I23_002D0 = (object sender, MouseButtonEventArgs e) =>
					{
						e.Handled = true;
					}) : _Closure_0024__._0024I23_002D0);
					myListItem.Click += obj._Lambda_0024__R2;
					ComboArgumentJavaSelect.Items.Add(myListItem);
					List<MyIconButton> list = new List<MyIconButton>();
					bool flag = StringExtensions.StartsWithF(obj._0024VB_0024Local_JavaEntry.Folder, $"{Paths.AppData}.minecraft\\runtime\\", false);
					MyIconButton myIconButton = new MyIconButton
					{
						Logo = "M508 990.4c-261.6 0-474.4-212-474.4-474.4S246.4 41.6 508 41.6s474.4 212 474.4 474.4S769.6 990.4 508 990.4zM508 136.8c-209.6 0-379.2 169.6-379.2 379.2 0 209.6 169.6 379.2 379.2 379.2s379.2-169.6 379.2-379.2C887.2 306.4 717.6 136.8 508 136.8zM697.6 563.2 318.4 563.2c-26.4 0-47.2-21.6-47.2-47.2 0-26.4 21.6-47.2 47.2-47.2l379.2 0c26.4 0 47.2 21.6 47.2 47.2C744.8 542.4 724 563.2 697.6 563.2z",
						Height = 24.0,
						Width = 24.0
					};
					myIconButton.IsEnabled = !flag;
					myIconButton.ToolTip = (myIconButton.IsEnabled ? "从列表中移除" : "无法移除官方 Java");
					myIconButton.Click += obj._Lambda_0024__R3;
					ToolTipService.SetShowOnDisabled(myIconButton, value: true);
					list.Add(myIconButton);
					MyIconButton myIconButton2 = new MyIconButton
					{
						Logo = "M889.018182 418.909091H884.363636V316.509091a93.090909 93.090909 0 0 0-99.607272-89.832727h-302.545455l-93.090909-76.334546A46.545455 46.545455 0 0 0 358.865455 139.636364H146.152727A93.090909 93.090909 0 0 0 46.545455 229.469091V837.818182a46.545455 46.545455 0 0 0 46.545454 46.545454 46.545455 46.545455 0 0 0 16.756364-3.258181 109.381818 109.381818 0 0 0 25.134545 3.258181h586.472727a85.178182 85.178182 0 0 0 87.04-63.301818l163.374546-302.545454a46.545455 46.545455 0 0 0 5.585454-21.876364A82.385455 82.385455 0 0 0 889.018182 418.909091z m-744.727273-186.181818h198.283636l93.09091 76.334545a46.545455 46.545455 0 0 0 29.323636 10.705455h319.301818a12.101818 12.101818 0 0 1 6.516364 0V418.909091H302.545455a85.178182 85.178182 0 0 0-87.04 63.301818L139.636364 622.778182V232.727273a19.549091 19.549091 0 0 1 6.516363 0z m578.094546 552.029091a27.461818 27.461818 0 0 0-2.792728 6.516363H154.530909l147.083636-272.290909a27.461818 27.461818 0 0 0 2.792728-6.981818h565.061818z",
						LogoScale = 1.1,
						Height = 24.0,
						Width = 24.0
					};
					myIconButton2.ToolTip = "打开文件夹";
					myIconButton2.Click += obj._Lambda_0024__R4;
					list.Add(myIconButton2);
					myListItem.Buttons = list;
				}
			}
			MyListItem myListItem2 = new MyListItem
			{
				FontSize = 13.0,
				Height = 24.0,
				IsScaleAnimationEnabled = false,
				Title = "\u200a导入电脑中已有的 Java…",
				Type = MyListItem.CheckType.Clickable
			};
			myListItem2.MouseLeftButtonUp += (object sender, MouseButtonEventArgs e) =>
			{
				e.Handled = true;
				ModJava.ManuallyImportJava();
			};
			ComboArgumentJavaSelect.Items.Add(myListItem2);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Error(ex2, "更新 Java 下拉框失败", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceSetup.xaml.vb");
			ProjectData.ClearProjectError();
		}
	}

	private void BtnAdvanceJavaSearch_Click()
	{
		ModJava.ManuallySearchJava();
	}

	private void ComboArgumentIndieV2_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (ModAnimation.AniControlEnabled != 0)
		{
			return;
		}
		if (_0024STATIC_0024ComboArgumentIndieV2_SelectionChanged_002420211C128129_0024IsReverting_0024Init == null)
		{
			Interlocked.CompareExchange(ref _0024STATIC_0024ComboArgumentIndieV2_SelectionChanged_002420211C128129_0024IsReverting_0024Init, new StaticLocalInitFlag(), null);
		}
		bool lockTaken = false;
		try
		{
			Monitor.Enter(_0024STATIC_0024ComboArgumentIndieV2_SelectionChanged_002420211C128129_0024IsReverting_0024Init, ref lockTaken);
			if (_0024STATIC_0024ComboArgumentIndieV2_SelectionChanged_002420211C128129_0024IsReverting_0024Init.State == 0)
			{
				_0024STATIC_0024ComboArgumentIndieV2_SelectionChanged_002420211C128129_0024IsReverting_0024Init.State = 2;
				_0024STATIC_0024ComboArgumentIndieV2_SelectionChanged_002420211C128129_0024IsReverting = false;
			}
			else if (_0024STATIC_0024ComboArgumentIndieV2_SelectionChanged_002420211C128129_0024IsReverting_0024Init.State == 2)
			{
				throw new IncompleteInitialization();
			}
		}
		finally
		{
			_0024STATIC_0024ComboArgumentIndieV2_SelectionChanged_002420211C128129_0024IsReverting_0024Init.State = 1;
			if (lockTaken)
			{
				Monitor.Exit(_0024STATIC_0024ComboArgumentIndieV2_SelectionChanged_002420211C128129_0024IsReverting_0024Init);
			}
		}
		if (_0024STATIC_0024ComboArgumentIndieV2_SelectionChanged_002420211C128129_0024IsReverting)
		{
			return;
		}
		if (ModMain.MyMsgBox("调整版本隔离设置后，你需要游戏存档、Mod 等文件手动迁移到新的游戏文件夹中。\r\n如果发现存档消失，把这项设置改回来就能恢复。\r\n如果你不会迁移存档，不建议修改这项设置！", "警告", "我知道我在做什么", "取消", "", IsWarn: true) == 2)
		{
			_0024STATIC_0024ComboArgumentIndieV2_SelectionChanged_002420211C128129_0024IsReverting = true;
			if (e.RemovedItems.Count > 0)
			{
				ComboArgumentIndieV2.SelectedItem = RuntimeHelpers.GetObjectValue(e.RemovedItems[0]);
			}
			_0024STATIC_0024ComboArgumentIndieV2_SelectionChanged_002420211C128129_0024IsReverting = false;
		}
		Settings.Set("VersionArgumentIndieV2", RuntimeHelpers.GetObjectValue(Operators.CompareObjectEqual(NewLateBinding.LateGet(sender, null, "SelectedIndex", new object[0], null, null, null), 0, TextCompare: false)), PageInstanceLeft.Instance);
	}

	private void TextAdvanceRun_TextChanged(object sender, TextChangedEventArgs e)
	{
		CheckAdvanceRunWait.Visibility = ModBase.ToVisibility(Operators.CompareString(TextAdvanceRun.Text, "", TextCompare: false) != 0);
	}

	private void BtnSwitch_Click(object sender, MouseButtonEventArgs e)
	{
		ModMain.FrmMain.PageChange(FormMain.PageType.Setup);
	}

	private void ReplaceEnter(MyTextBox sender, TextChangedEventArgs e)
	{
		string text = StringExtensions.ReplaceLineEndings(sender.Text, " ", true);
		if (Operators.CompareString(text, sender.Text, TextCompare: false) != 0)
		{
			int caretIndex = sender.CaretIndex;
			sender.Text = text;
			sender.CaretIndex = Math.Max(0, checked(caretIndex - 1));
		}
	}
	[CompilerGenerated]
	private void WireEvents()
	{
		if (ComboArgumentIndieV2 != null)
		{
			SelectionChangedEventHandler value2 = ComboArgumentIndieV2_SelectionChanged;
			ComboArgumentIndieV2.SelectionChanged += value2;
		}
		if (ComboArgumentJava != null)
		{
			SelectionChangedEventHandler value2 = (object a0, SelectionChangedEventArgs a1) =>
			{
				ReloadCurrentJava();
			};
			SelectionChangedEventHandler value3 = (object a0, SelectionChangedEventArgs a1) =>
			{
				UpdateJavaRelatedUi();
			};
			ComboArgumentJava.SelectionChanged += value2;
			ComboArgumentJava.SelectionChanged += value3;
		}
		if (TextArgumentJavaRange != null)
		{
			RoutedEventHandler value2 = (object a0, RoutedEventArgs a1) =>
			{
				ReloadCurrentJava();
			};
			TextChangedEventHandler value3 = (object a0, TextChangedEventArgs a1) =>
			{
				UpdateJavaRelatedUi();
			};
			TextArgumentJavaRange.ValidatedTextChanged += value2;
			TextArgumentJavaRange.TextChanged += value3;
		}
		if (HintArgumentJava != null)
		{
			MyHint.ClickEventHandler obj = HintArgumentJava_Click;
			HintArgumentJava.Click += obj;
		}
		if (BtnArgumentJavaSearch != null)
		{
			MyIconButton.ClickEventHandler obj = (object a0, EventArgs a1) =>
			{
				BtnAdvanceJavaSearch_Click();
			};
			BtnArgumentJavaSearch.Click += obj;
		}
		if (RadioRamType2 != null)
		{
			IMyRadio.CheckEventHandler obj = (object a0, ModBase.RouteEventArgs a1) =>
			{
				RefreshRam();
			};
			RadioRamType2.Check += obj;
		}
		if (RadioRamType0 != null)
		{
			IMyRadio.CheckEventHandler obj = (object a0, ModBase.RouteEventArgs a1) =>
			{
				RefreshRam();
			};
			RadioRamType0.Check += obj;
		}
		if (RadioRamType1 != null)
		{
			IMyRadio.CheckEventHandler obj = (object a0, ModBase.RouteEventArgs a1) =>
			{
				RefreshRam();
			};
			RadioRamType1.Check += obj;
		}
		if (SliderRamCustom != null)
		{
			MySlider.ChangeEventHandler obj = (object a0, bool a1) =>
			{
				RefreshRam();
			};
			SliderRamCustom.Change += obj;
		}
		if (RectRamGame != null)
		{
			SizeChangedEventHandler value2 = (object a0, SizeChangedEventArgs a1) =>
			{
				RefreshRamText();
			};
			RectRamGame.SizeChanged += value2;
		}
		if (RectRamEmpty != null)
		{
			SizeChangedEventHandler value2 = (object a0, SizeChangedEventArgs a1) =>
			{
				RefreshRamText();
			};
			RectRamEmpty.SizeChanged += value2;
		}
		if (LabRamGame != null)
		{
			SizeChangedEventHandler value2 = (object a0, SizeChangedEventArgs a1) =>
			{
				RefreshRamText();
			};
			LabRamGame.SizeChanged += value2;
		}
		if (ComboServerLogin != null)
		{
			SelectionChangedEventHandler value2 = (object a0, SelectionChangedEventArgs a1) =>
			{
				ComboServerLogin_Changed();
			};
			ComboServerLogin.SelectionChanged += value2;
		}
		if (TextServerNide != null)
		{
			RoutedEventHandler value2 = (object a0, RoutedEventArgs a1) =>
			{
				ComboServerLogin_Changed();
			};
			TextServerNide.ValidatedTextChanged += value2;
		}
		if (TextServerAuthServer != null)
		{
			RoutedEventHandler value2 = (object a0, RoutedEventArgs a1) =>
			{
				ComboServerLogin_Changed();
			};
			TextServerAuthServer.ValidatedTextChanged += value2;
		}
		if (TextServerAuthRegister != null)
		{
			RoutedEventHandler value2 = (object a0, RoutedEventArgs a1) =>
			{
				ComboServerLogin_Changed();
			};
			TextServerAuthRegister.ValidatedTextChanged += value2;
		}
		if (TextServerEnter != null)
		{
			TextChangedEventHandler value2 = (object a0, TextChangedEventArgs a1) =>
			{
				TextServerEnter_Change();
			};
			TextServerEnter.TextChanged += value2;
		}
		if (BtnServerAuthLittle != null)
		{
			MyButton.ClickEventHandler obj = BtnServerAuthLittle_Click;
			BtnServerAuthLittle.Click += obj;
		}
		if (TextAdvanceJvm != null)
		{
			TextChangedEventHandler value2 = (object a0, TextChangedEventArgs a1) =>
			{
				ReplaceEnter((MyTextBox)a0, a1);
			};
			TextAdvanceJvm.TextChanged += value2;
		}
		if (TextAdvanceGame != null)
		{
			TextChangedEventHandler value2 = (object a0, TextChangedEventArgs a1) =>
			{
				ReplaceEnter((MyTextBox)a0, a1);
			};
			TextAdvanceGame.TextChanged += value2;
		}
		if (TextAdvanceRun != null)
		{
			TextChangedEventHandler value2 = TextAdvanceRun_TextChanged;
			TextAdvanceRun.TextChanged += value2;
		}
		if (BtnSwitch != null)
		{
			MyExtraTextButton.ClickEventHandler obj = BtnSwitch_Click;
			BtnSwitch.Click += obj;
		}
		if (BtnVersionChange != null)
		{
			MyExtraTextButton.ClickEventHandler obj2 = BtnVersionChange_Click;
			BtnVersionChange.Click += obj2;
		}
	}

	// 2.14 特性：显示该版本的 MC 版本与各个组件，支持修改游戏版本、添加、更新与移除组件
	public void RefreshVersionComponents()
	{
		try
		{
			ModMinecraft.McInstance instance = PageInstanceLeft.Instance;
			if (instance == null || instance.Version == null)
			{
				CardVersion.Visibility = Visibility.Collapsed;
				return;
			}
			CardVersion.Visibility = Visibility.Visible;
			LabVersionTitle.Text = "游戏版本：" + instance.Name + "（" + instance.Version.VanillaName + "）";
			PanVersionComponents.Children.Clear();

		// 进入版本设置页即拉起各加载器版本列表，点组件时才有版本可选
		try
		{
			string vanillaForList = PageInstanceLeft.Instance?.Version?.VanillaName;
			if (!string.IsNullOrEmpty(vanillaForList))
			{
				int drop = ModMinecraft.McVersion.VersionToDrop(vanillaForList);
				Logger.Info($"[组件列表] 目标MC={vanillaForList} drop={drop} Fabric={ModDownload.DlFabricListLoader.State} Forge={ModDownload.DlForgeListLoader.State} ForgeVer={ModDownload.DlForgeVersionLoader.State} NeoForge={ModDownload.DlNeoForgeListLoader.State} OptiFine={ModDownload.DlOptiFineListLoader.State}", (LogBehavior)0, "PageDownloadInstall");
				ModDownload.DlFabricListLoader.Start(drop, true);
				ModDownload.DlForgeListLoader.Start(drop, true);
				// Forge 的静态列表只有 MC 版本，还要按当前 MC 版本单独拉一次 Forge 版本列表
				ModDownload.DlForgeVersionLoader.Start(vanillaForList, true);
			// Fabric 的 loader 也要按当前 MC 版本单独取一次，条目里带着 ASM 版本才能做 Java 兼容性过滤
			ModDownload.DlFabricVersionLoader.Start(vanillaForList, true);
				ModDownload.DlNeoForgeListLoader.Start(drop, true);
				ModDownload.DlOptiFineListLoader.Start(drop, true);
			}
		}
		catch
		{
			// 列表加载器启动失败不影响卡片渲染
		}
		int cardIndex = 0;
			foreach (ModVersionComponent.McComponent item in ModVersionComponent.GetComponents(instance))
			{
				if (item.Type == McComponentType.Vanilla)
				{
					continue;
				}
				ModVersionComponent.McComponent component = item;
				// 2.14：与已安装组件冲突的条目不隐藏，但直接显示原因并压暗，点击只提示不进入安装流程
				string conflict = (component.Installed ? null : ModVersionComponent.ConflictReason(instance.Version, component.Type));
				MyListItem myListItem = new MyListItem();
				myListItem.Title = component.Name;
				myListItem.Info = (component.Installed ? ("已安装，当前版本 " + component.Version) : (conflict ?? "未安装，点击以添加"));
				// 2.14 特性：每个组件显示各自的图标（Fabric 线团、Forge 铁砧、NeoForge 方块、LiteLoader 刷怪蛋、OptiFine 草径）
				myListItem.Logo = ModVersionComponent.ComponentLogo(component.Type);
				myListItem.LogoScale = 0.66;
				myListItem.Margin = new Thickness(0, 0, 0, 9);
				myListItem.Type = MyListItem.CheckType.Clickable;
				myListItem.Click += (object a0, MouseButtonEventArgs a1) =>
				{
					if (conflict != null)
					{
						ModMain.Hint(conflict, ModMain.HintType.Red);
						return;
					}
					VersionComponentClick(component);
				};
			// 2.14 特性：卡片淡入并依次出现
			myListItem.Opacity = 0.0;
			ModAnimation.AniStart(ModAnimation.AaOpacity(myListItem, (conflict != null ? 0.55 : 1.0), 200, cardIndex * 40, new ModAnimation.AniEaseOutFluent(ModAnimation.AniEasePower.Weak)), "版本组件卡片 " + myListItem.GetHashCode(), RefreshTime: true);
			cardIndex++;
				PanVersionComponents.Children.Add(myListItem);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Logger.Warn(ex, "刷新游戏版本与组件列表失败", (LogBehavior)1, "PCL\\PageInstanceSetup.xaml.cs");
			ProjectData.ClearProjectError();
		}
	}

	private void BtnVersionChange_Click(object sender, MouseButtonEventArgs e)
	{
		ModMinecraft.McInstance instance = PageInstanceLeft.Instance;
		string text = ModMain.MyMsgBoxInput("修改游戏版本", "当前版本文件夹：" + PageInstanceLeft.Instance.Name + "\n新的版本号会替换该版本文件夹的 MC 版本，已安装的组件会被保留并重新安装。", instance.Version.VanillaName, null, "例如 1.20.1", "确定", "取消");
		if (text == null)
		{
			return;
		}
		string text2;
		string error;
		if (ModVersionComponent.ChangeVersion(PageInstanceLeft.Instance, text2 = text.Trim(), out error))
		{
			ModMain.Hint("已开始把该版本更换为 " + text2 + "，进度见下载管理", ModMain.HintType.Blue);
		}
		else
		{
			ModMain.Hint(error, ModMain.HintType.Red);
		}
	}

		private void VersionComponentClick(ModVersionComponent.McComponent Component)
		{
			if (!Component.Installed)
			{
				VersionComponentInstall(Component);
			}
			else
			{
				// fork 的 MyMsgText.Btn1/2_Click 在设了 Action 时会直接 return 而不 Close()，
				// 所以这里不传 Action，改用返回值分支，保证弹窗点完能正常关闭。
				int num = ModMain.MyMsgBox(("当前版本：" + Component.Version + "\n更新会以当前 MC 版本重新安装该组件，移除会把该组件从版本 json 中剥离。"), Component.Name, (Component.Type == McComponentType.Vanilla ? "确定" : "更新"), (Component.Type == McComponentType.Vanilla ? "" : "移除"), "取消");
				if (num == 1)
				{
					VersionComponentInstall(Component);
				}
				else if (num == 2)
				{
					VersionComponentRemove(Component);
				}
			}
	}
	// 2.14 特性：未安装的组件默认给出该 MC 版本下当前可用的最新组件版本，避免要人手打版本号
	private string BestComponentVersion(McComponentType Type)
	{
		try
		{
			string vanilla = PageInstanceLeft.Instance.Version.VanillaName;
			ModBase.LoadState finished = ModBase.LoadState.Finished;
			switch (Type)
			{
			case McComponentType.Forge:
				// Forge 的具体版本要按 MC 版本单独取，静态列表里只有 MC 版本
				if (ModDownload.DlForgeVersionLoader.State == finished && ModDownload.DlForgeVersionLoader.Output != null && Operators.CompareString(ModDownload.DlForgeVersionLoader.Input, vanilla, TextCompare: false) == 0)
				{
					return ModDownload.DlForgeVersionLoader.Output.Where((ModDownload.DlForgeVersionEntry v) => Operators.CompareString(v.Inherit, vanilla, TextCompare: false) == 0 && Operators.CompareString(v.Category, "universal", TextCompare: false) != 0 && Operators.CompareString(v.Category, "client", TextCompare: false) != 0 && !string.IsNullOrEmpty(v.VersionName)).OrderByDescending((ModDownload.DlForgeVersionEntry v) => v.Version).Select((ModDownload.DlForgeVersionEntry v) => v.VersionName).FirstOrDefault();
				}
				break;
			case McComponentType.NeoForge:
				if (ModDownload.DlNeoForgeListLoader.State == finished && ModDownload.DlNeoForgeListLoader.Output.Value != null)
				{
					return ModDownload.DlNeoForgeListLoader.Output.Value.Where((ModDownload.DlNeoForgeListEntry v) => Operators.CompareString(v.Inherit, vanilla, TextCompare: false) == 0 && !v.IsBeta).Select((ModDownload.DlNeoForgeListEntry v) => v.VersionName).FirstOrDefault();
				}
				break;
			case McComponentType.OptiFine:
				if (ModDownload.DlOptiFineListLoader.State == finished && ModDownload.DlOptiFineListLoader.Output.Value != null)
				{
					return ModDownload.DlOptiFineListLoader.Output.Value.Where((ModDownload.DlOptiFineListEntry v) => Operators.CompareString(v.Inherit, vanilla, TextCompare: false) == 0).Select((ModDownload.DlOptiFineListEntry v) => v.DisplayName).FirstOrDefault();
				}
				break;
			case McComponentType.Fabric:
				// meta 的 loader 数组是扁平结构且不分 MC 版本，正式版在前、测试版在后
				if (ModDownload.DlFabricListLoader.State == finished && ModDownload.DlFabricListLoader.Output.Value != null && ModDownload.DlFabricListLoader.Output.Value["loader"] is Newtonsoft.Json.Linq.JArray val)
				{
					return val.OfType<Newtonsoft.Json.Linq.JObject>().Where((JObject v) => Conversions.ToBoolean((v["stable"] ?? v["loader"]?["stable"] ?? new Newtonsoft.Json.Linq.JValue(true)).ToString())).Select((JObject v) => (v["version"] ?? v["loader"]?["version"] ?? new Newtonsoft.Json.Linq.JValue("")).ToString()).FirstOrDefault();
				}
				break;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Logger.Warn(ex, "读取组件可用版本失败", (LogBehavior)1, "PCL\\PageInstanceSetup.xaml.cs");
			ProjectData.ClearProjectError();
		}
		return null;
	}
	private void VersionComponentInstall(ModVersionComponent.McComponent Component)
	{
		// 2.14 语义：像下载页那样从现有版本列表里选，点条目直接安装
		// 按 MC 版本单取的版本列表还没回来时先拉起加载器，避免弹窗退回到全局列表（条数不对、正式版标记也不对）
		string vanillaForComponent = PageInstanceLeft.Instance?.Version?.VanillaName;
		if (!string.IsNullOrEmpty(vanillaForComponent))
		{
			if (Component.Type == McComponentType.Fabric && ModDownload.DlFabricVersionLoader.State != ModBase.LoadState.Finished)
			{
				ModDownload.DlFabricVersionLoader.Start(vanillaForComponent, true);
			}
			else if (Component.Type == McComponentType.Forge && ModDownload.DlForgeVersionLoader.State != ModBase.LoadState.Finished)
			{
				ModDownload.DlForgeVersionLoader.Start(vanillaForComponent, true);
			}
		}
		List<ModVersionComponent.ComponentVersion> entries = ModVersionComponent.ComponentVersionEntries(Component.Type, PageInstanceLeft.Instance?.Version?.VanillaName, ModVersionComponent.JavaMajorOf(PageInstanceLeft.Instance));
		if (entries.Count == 0)
		{
			ModMain.Hint("版本列表还在获取中，请稍候再点一次", ModMain.HintType.Blue);
			return;
		}
		// 与下载页一致：最新的两个直接显示，其余收进「展开全部 N 个版本」，条目是加载器图标 + 版本号 + 发布时间
		StackPanel panel = ModVersionComponent.BuildComponentVersionList(Component.Type, entries, Component.Version, null);
		int? index = ModMain.MyMsgBoxSelect(panel, (Component.Installed ? ("更新 " + Component.Name) : ("添加 " + Component.Name)), "取消", "", IsWarn: false);
		if (!index.HasValue || index.Value < 0 || index.Value >= entries.Count)
		{
			return;
		}
		string version = entries[index.Value].Version;
		string error;
		// 弹窗关闭之后再启动安装任务，避免任务启动打断弹窗关闭动画
		string pickedVersion = version;
		System.Windows.Application.Current.Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Background, new System.Action(delegate
		{
			string error;
			if (ModVersionComponent.InstallOrUpdate(PageInstanceLeft.Instance, Component.Type, pickedVersion, out error))
			{
				ModMain.Hint($"已开始安装 {Component.Name} {pickedVersion}，进度见下载管理", ModMain.HintType.Blue);
				// LiteLoader 官方声明支持与 OptiFine 共存，但需要注入式安装，这里给出提醒而不是拦截
				if (Component.Type == McComponentType.OptiFine && PageInstanceLeft.Instance != null && PageInstanceLeft.Instance.Version.HasLiteLoader)
				{
					ModMain.Hint("OptiFine 与 LiteLoader 官方支持共存，但需要注入式安装；如果启动后 OptiFine 没有生效，请只保留其中一个。", ModMain.HintType.Blue);
				}
			}
			else
			{
				ModMain.Hint(error, ModMain.HintType.Red);
			}
		}));
	}

	private void VersionComponentRemove(ModVersionComponent.McComponent Component)
	{
		string error;
		if (ModVersionComponent.RemoveComponent(PageInstanceLeft.Instance, Component.Type, out error))
		{
			// ModMain.Hint("已移除 " + Component.Name + "，版本列表已刷新", ModMain.HintType.Green);
			RefreshVersionComponents();
		}
		else
		{
			ModMain.Hint(error, ModMain.HintType.Red);
		}
	}
}
