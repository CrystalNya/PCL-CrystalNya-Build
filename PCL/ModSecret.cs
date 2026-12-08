using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using CrystalNyaCore;
using CrystalNyaCore.Extensions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json.Linq;
using PCL.My;
using PCLCS;

namespace PCL;

[StandardModule]
internal sealed class ModSecret
{
	public const string OAuthClientId = "fe72edc2-3a6f-4280-90e8-e2beb64ce7e1";

	public static ModBase.MyColor Color1 = new ModBase.MyColor(52.0, 61.0, 74.0);

	public static ModBase.MyColor Color2 = new ModBase.MyColor(11.0, 91.0, 203.0);

	public static ModBase.MyColor Color3 = new ModBase.MyColor(19.0, 112.0, 243.0);

	public static ModBase.MyColor Color4 = new ModBase.MyColor(72.0, 144.0, 245.0);

	public static ModBase.MyColor Color5 = new ModBase.MyColor(150.0, 192.0, 249.0);

	public static ModBase.MyColor Color6 = new ModBase.MyColor(213.0, 230.0, 253.0);

	public static ModBase.MyColor Color7 = new ModBase.MyColor(222.0, 236.0, 253.0);

	public static ModBase.MyColor Color8 = new ModBase.MyColor(234.0, 242.0, 254.0);

	public static ModBase.MyColor ColorBg0 = new ModBase.MyColor(150.0, 192.0, 249.0);

	public static ModBase.MyColor ColorBg1 = new ModBase.MyColor(190.0, Color7);

	public static ModBase.MyColor ColorGray1 = new ModBase.MyColor(64.0, 64.0, 64.0);

	public static ModBase.MyColor ColorGray2 = new ModBase.MyColor(115.0, 115.0, 115.0);

	public static ModBase.MyColor ColorGray3 = new ModBase.MyColor(140.0, 140.0, 140.0);

	public static ModBase.MyColor ColorGray4 = new ModBase.MyColor(166.0, 166.0, 166.0);

	public static ModBase.MyColor ColorGray5 = new ModBase.MyColor(204.0, 204.0, 204.0);

	public static ModBase.MyColor ColorGray6 = new ModBase.MyColor(235.0, 235.0, 235.0);

	public static ModBase.MyColor ColorGray7 = new ModBase.MyColor(240.0, 240.0, 240.0);

	public static ModBase.MyColor ColorGray8 = new ModBase.MyColor(245.0, 245.0, 245.0);

	public static ModBase.MyColor ColorSemiTransparent = new ModBase.MyColor(1.0, Color8);

	public static int ThemeNow = -1;

	public static int ColorHue = 210;

	public static int ColorSat = 85;

	public static int ColorLightAdjust = 0;

	public static OneOf<int, int[]> ColorHueTopbarDelta = (OneOf<int, int[]>)(0);

	internal static string SecretCdnSign(string UrlWithMark)
	{
		if (ModBase.ApplicationStartTick < 1)
		{
			return UrlWithMark;
		}
		if (!StringExtensions.EndsWithF(UrlWithMark, "{CDN}", false))
		{
			return UrlWithMark;
		}
		string text = UrlWithMark.Replace("{CDN}", "").Replace(" ", "%20");
		string text2 = StringExtensions.EnsureLength(ModBase.RandomInteger(0, 2147483645).ToString("x"), '0', 8);
		string text3 = Conversions.ToString(ModBase.GetUnixTimestampUtc());
		string text4 = text.Substring(checked(StringExtensions.IndexOfF(text, "://", false) + 3));
		text4 = text4.Substring(StringExtensions.IndexOfF(text4, "/", false));
		string text5 = CryptographyUtils.ComputeHash(EnumerableExtensions.Join((IEnumerable)new string[5] { text4, text3, text2, "0", "PCL2Server" }, "-"), (CryptographyUtils.HashMethod)0);
		return text + (text.Contains("?") ? "&" : "?") + "sign=" + EnumerableExtensions.Join((IEnumerable)new string[4] { text3, text2, "0", text5 }, "-");
	}

	internal static void SecretHeadersSign(string Url, ref HttpRequestMessage Req, bool SimulateBrowserHeaders = false)
	{
		if (ModBase.ApplicationStartTick < 1)
		{
			return;
		}
		if (!Req.Headers.UserAgent.Any())
		{
			if (Url.Contains("baidupcs.com") || Url.Contains("baidu.com"))
			{
				Req.Headers.Add("User-Agent", "LogStatistic");
			}
			else if (SimulateBrowserHeaders)
			{
				Req.Headers.Add("User-Agent", string.Format("PCL2/{0}.{1} Mozilla/5.0 AppleWebKit/537.36 Chrome/63.0.3239.132 Safari/537.36", ModBase.VersionBaseName, ModBase.VersionCode));
			}
			else
			{
				Req.Headers.Add("User-Agent", string.Format("PCL2/{0}.{1}", ModBase.VersionBaseName, ModBase.VersionCode));
			}
		}
		// 2.14：删除指向原作者服务器（pcl2.server）的 Referrer 头，不再与官方服务器产生任何关联
		string curseForgeApiKey = Environment.GetEnvironmentVariable("PCL_CURSEFORGE_API_KEY");
		if (!string.IsNullOrWhiteSpace(curseForgeApiKey) &&
			Uri.TryCreate(Url, UriKind.Absolute, out var uri) &&
			uri.Scheme == Uri.UriSchemeHttps &&
			uri.Host.Equals("api.curseforge.com", StringComparison.OrdinalIgnoreCase))
		{
			Req.Headers.TryAddWithoutValidation("x-api-key", curseForgeApiKey.Trim());
		}
	}

	public static void ThemeRefresh(int NewTheme = -1)
	{
		checked
		{
			try
			{
				// 已解除主题切换限制：全部主题（含 5~14 号隐藏主题与自定义主题）都可以直接切换、直接生效
				if (ThemeNow != NewTheme || NewTheme < 0)
				{
					if (NewTheme >= 0)
					{
						ThemeNow = NewTheme;
					}
					if (ThemeNow == 14)
					{
						// 自定义主题：色调、饱和度、亮度、色调渐变取自 设置 → 个性化 中的滑块
						ColorHue = Settings.Get<int>("UiLauncherHue");
						ColorSat = Settings.Get<int>("UiLauncherSat");
						ColorLightAdjust = Settings.Get<int>("UiLauncherLight");
						ColorHueTopbarDelta = (OneOf<int, int[]>)(Settings.Get<int>("UiLauncherDelta"));
					}
					else if (ThemeNow >= 5 && ThemeNow <= 13)
					{
						// 隐藏主题专属配色（严格对应界面上的主题名称）
						int themeHue;
						int themeSat;
						int themeLight;
						int themeDelta;
						switch (ThemeNow)
						{
						case 5: // 玄素黑
							themeHue = 220; themeSat = 8; themeLight = -22; themeDelta = 10;
							break;
						case 6: // 铁杆粉
							themeHue = 335; themeSat = 78; themeLight = 4; themeDelta = 24;
							break;
						case 7: // 神秘紫
							themeHue = 275; themeSat = 72; themeLight = 2; themeDelta = 24;
							break;
						case 8: // 秋仪金
							themeHue = 42; themeSat = 82; themeLight = 2; themeDelta = 20;
							break;
						case 9: // 活跃橙
							themeHue = 24; themeSat = 90; themeLight = 2; themeDelta = 22;
							break;
						case 10: // 跳票红
							themeHue = 358; themeSat = 80; themeLight = 1; themeDelta = 20;
							break;
						case 11: // 极客蓝
							themeHue = 212; themeSat = 88; themeLight = 0; themeDelta = 22;
							break;
						case 12: // 滑稽彩（原版走特殊分支，此处仅作兜底）
							themeHue = 45; themeSat = 88; themeLight = 2; themeDelta = 20;
							break;
						default: // 13：欧皇彩（原版走特殊分支，此处仅作兜底）
							themeHue = 300; themeSat = 80; themeLight = 2; themeDelta = 24;
							break;
						}
						ColorHue = themeHue;
						ColorSat = themeSat;
						ColorLightAdjust = themeLight;
						ColorHueTopbarDelta = (OneOf<int, int[]>)(themeDelta);
					}
					else if (ThemeNow >= 0 && ThemeNow <= 4)
					{
						// 五个基础主题（原版被 NewTheme = 0 锁定，此处恢复各自配色）
						int baseHue;
						int baseSat;
						int baseLight;
						int baseDelta;
						switch (ThemeNow)
						{
						case 0: // 龙猫蓝
							baseHue = 210; baseSat = 85; baseLight = 0; baseDelta = 0;
							break;
						case 1: // 甜柠青
							baseHue = 178; baseSat = 72; baseLight = 2; baseDelta = 20;
							break;
						case 2: // 小草绿
							baseHue = 128; baseSat = 68; baseLight = 1; baseDelta = 18;
							break;
						case 3: // 菠萝黄
							baseHue = 45; baseSat = 88; baseLight = 2; baseDelta = 20;
							break;
						default: // 4：橡木棕
							baseHue = 24; baseSat = 52; baseLight = -4; baseDelta = 16;
							break;
						}
						ColorHue = baseHue;
						ColorSat = baseSat;
						ColorLightAdjust = baseLight;
						ColorHueTopbarDelta = (OneOf<int, int[]>)(baseDelta);
					}
					else
					{
						ColorHue = 210;
						ColorSat = 85;
						ColorLightAdjust = 0;
						ColorHueTopbarDelta = (OneOf<int, int[]>)(0);
					}
					Color1 = new ModBase.MyColor().FromHSL2(ColorHue, (double)ColorSat * 0.2, 25.0 + (double)ColorLightAdjust * 0.3);
					Color2 = new ModBase.MyColor().FromHSL2(ColorHue, ColorSat, 45 + ColorLightAdjust);
					Color3 = new ModBase.MyColor().FromHSL2(ColorHue, ColorSat, 55 + ColorLightAdjust);
					Color4 = new ModBase.MyColor().FromHSL2(ColorHue, ColorSat, 65 + ColorLightAdjust);
					Color5 = new ModBase.MyColor().FromHSL2(ColorHue, ColorSat, 80.0 + (double)ColorLightAdjust * 0.4);
					Color6 = new ModBase.MyColor().FromHSL2(ColorHue, ColorSat, 91.0 + (double)ColorLightAdjust * 0.1);
					Color7 = new ModBase.MyColor().FromHSL2(ColorHue, ColorSat, 95.0);
					Color8 = new ModBase.MyColor().FromHSL2(ColorHue, ColorSat, 97.0);
					ColorBg0 = Color4 * 0.4 + Color5 * 0.4 + ColorGray4 * 0.2;
					ColorBg1 = new ModBase.MyColor(190.0, Color7);
					ColorSemiTransparent = new ModBase.MyColor(1.0, Color8);
					System.Windows.Application.Current.Resources["ColorBrush1"] = new SolidColorBrush(Color1);
					System.Windows.Application.Current.Resources["ColorBrush2"] = new SolidColorBrush(Color2);
					System.Windows.Application.Current.Resources["ColorBrush3"] = new SolidColorBrush(Color3);
					System.Windows.Application.Current.Resources["ColorBrush4"] = new SolidColorBrush(Color4);
					System.Windows.Application.Current.Resources["ColorBrush5"] = new SolidColorBrush(Color5);
					System.Windows.Application.Current.Resources["ColorBrush6"] = new SolidColorBrush(Color6);
					System.Windows.Application.Current.Resources["ColorBrush7"] = new SolidColorBrush(Color7);
					System.Windows.Application.Current.Resources["ColorBrush8"] = new SolidColorBrush(Color8);
					System.Windows.Application.Current.Resources["ColorBrushBg0"] = new SolidColorBrush(ColorBg0);
					System.Windows.Application.Current.Resources["ColorBrushBg1"] = new SolidColorBrush(ColorBg1);
					System.Windows.Application.Current.Resources["ColorObject1"] = (Color)Color1;
					System.Windows.Application.Current.Resources["ColorObject2"] = (Color)Color2;
					System.Windows.Application.Current.Resources["ColorObject3"] = (Color)Color3;
					System.Windows.Application.Current.Resources["ColorObject4"] = (Color)Color4;
					System.Windows.Application.Current.Resources["ColorObject5"] = (Color)Color5;
					System.Windows.Application.Current.Resources["ColorObject6"] = (Color)Color6;
					System.Windows.Application.Current.Resources["ColorObject7"] = (Color)Color7;
					System.Windows.Application.Current.Resources["ColorObject8"] = (Color)Color8;
					System.Windows.Application.Current.Resources["ColorObjectBg0"] = (Color)ColorBg0;
					System.Windows.Application.Current.Resources["ColorObjectBg1"] = (Color)ColorBg1;
					ThemeRefreshMain();
					if (ThemeNow != 12 && ThemeNow != 14)
					{
						Logger.Info($"刷新主题：{ThemeNow}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\ModSecret.vb");
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Logger.Error(ex2, "刷新主题颜色失败", (LogBehavior)2, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\ModSecret.vb");
				ProjectData.ClearProjectError();
			}
		}
	}

	public static void ThemeRefreshMain()
	{
		ModBase.RunInUi(checked(() =>
		{
			if (ModMain.FrmMain.IsLoaded)
			{
				LinearGradientBrush linearGradientBrush = new LinearGradientBrush
				{
					EndPoint = new Point(1.0, 0.0),
					StartPoint = new Point(0.0, 0.0)
				};
				if (ThemeNow == 5)
				{
					linearGradientBrush.GradientStops.Add(new GradientStop
					{
						Offset = 0.0,
						Color = new ModBase.MyColor().FromHSL2(ColorHue, ColorSat, 25.0)
					});
					linearGradientBrush.GradientStops.Add(new GradientStop
					{
						Offset = 0.5,
						Color = new ModBase.MyColor().FromHSL2(ColorHue, ColorSat, 15.0)
					});
					linearGradientBrush.GradientStops.Add(new GradientStop
					{
						Offset = 1.0,
						Color = new ModBase.MyColor().FromHSL2(ColorHue, ColorSat, 25.0)
					});
					ModMain.FrmMain.PanTitle.Background = linearGradientBrush;
					ModMain.FrmMain.PanTitle.Background.Freeze();
				}
				else if (ThemeNow != 12)
				{
					int[] array = ColorHueTopbarDelta.Switch<int[]>((Func<int, int[]>)((int d) => new int[3]
					{
						-d,
						0,
						d
					}), (Func<int[], int[]>)((int[] d) => d));
					linearGradientBrush.GradientStops.Add(new GradientStop
					{
						Offset = 0.0,
						Color = new ModBase.MyColor().FromHSL2(ColorHue + array[0], ColorSat, 48 + ColorLightAdjust)
					});
					linearGradientBrush.GradientStops.Add(new GradientStop
					{
						Offset = 0.5,
						Color = new ModBase.MyColor().FromHSL2(ColorHue + array[1], ColorSat, 54 + ColorLightAdjust)
					});
					linearGradientBrush.GradientStops.Add(new GradientStop
					{
						Offset = 1.0,
						Color = new ModBase.MyColor().FromHSL2(ColorHue + array[2], ColorSat, 48 + ColorLightAdjust)
					});
					ModMain.FrmMain.PanTitle.Background = linearGradientBrush;
					ModMain.FrmMain.PanTitle.Background.Freeze();
				}
				else
				{
					linearGradientBrush.GradientStops.Add(new GradientStop
					{
						Offset = 0.0,
						Color = new ModBase.MyColor().FromHSL2(ColorHue - 21, ColorSat, 53 + ColorLightAdjust)
					});
					linearGradientBrush.GradientStops.Add(new GradientStop
					{
						Offset = 0.33,
						Color = new ModBase.MyColor().FromHSL2(ColorHue - 7, ColorSat, 47 + ColorLightAdjust)
					});
					linearGradientBrush.GradientStops.Add(new GradientStop
					{
						Offset = 0.67,
						Color = new ModBase.MyColor().FromHSL2(ColorHue + 7, ColorSat, 47 + ColorLightAdjust)
					});
					linearGradientBrush.GradientStops.Add(new GradientStop
					{
						Offset = 1.0,
						Color = new ModBase.MyColor().FromHSL2(ColorHue + 21, ColorSat, 53 + ColorLightAdjust)
					});
					ModMain.FrmMain.PanTitle.Background = linearGradientBrush;
				}
				if (ThemeNow >= 5 && ThemeNow != 14)
				{
					ModMain.FrmMain.ImgTitle.Source = $"{ModBase.PathImage}Themes/{ThemeNow}.png";
				}
				else
				{
					ModMain.FrmMain.ImgTitle.Source = null;
				}
				ModMain.FrmMain.ImgTitle.Opacity = ((ThemeNow == 13) ? 0.25 : 0.5);
				if (Settings.Get<bool>("UiBackgroundColorful"))
				{
					linearGradientBrush = new LinearGradientBrush
					{
						EndPoint = new Point(0.1, 1.0),
						StartPoint = new Point(0.9, 0.0)
					};
					linearGradientBrush.GradientStops.Add(new GradientStop
					{
						Offset = -0.1,
						Color = new ModBase.MyColor().FromHSL2(ColorHue - 15, (double)ColorSat * 0.8, 91.0)
					});
					linearGradientBrush.GradientStops.Add(new GradientStop
					{
						Offset = 0.4,
						Color = new ModBase.MyColor().FromHSL2(ColorHue, (double)ColorSat * 0.8, 91.0)
					});
					linearGradientBrush.GradientStops.Add(new GradientStop
					{
						Offset = 1.1,
						Color = new ModBase.MyColor().FromHSL2(ColorHue + 15, (double)ColorSat * 0.8, 91.0)
					});
					ModMain.FrmMain.PanForm.Background = linearGradientBrush;
				}
				else
				{
					ModMain.FrmMain.PanForm.Background = new ModBase.MyColor(245.0, 245.0, 245.0);
				}
				ModMain.FrmMain.PanForm.Background.Freeze();
			}
		}));
	}

	internal static string GetIdentify()
	{
		string result;
		try
		{
			if (ModBase.ApplicationStartTick < 1)
			{
				result = "0000-0000-0000-0000";
			}
			else
			{
				string text;
				try
				{
					text = StringExtensions.Upper(RegistryUtils.TryRead(string.Format("HKEY_LOCAL_MACHINE\\SYSTEM\\Har{0}wareConfig", StringExtensions.Lower("D")), "LastConfig", (object)"Unknown").ToString()).Trim('{', '}');
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					Logger.Warn(ex2, "获取主板标识码失败", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\ModSecret.vb");
					text = "Unknown";
					ProjectData.ClearProjectError();
				}
				string text2;
				try
				{
					// 识别码作为加密密钥的基础，固定存于注册表以保证换目录后仍能解密登录数据
					text2 = Conversions.ToString(RegistryUtils.TryRead("HKEY_CURRENT_USER\\Software\\PCL", "Identify", (object)""));
				}
				catch (Exception projectError)
				{
					ProjectData.SetProjectError(projectError);
					text2 = "";
					ProjectData.ClearProjectError();
				}
				if (text2.Length < 3)
				{
					text2 = Conversions.ToString(ModBase.GetTimeMs()) + Conversions.ToString(MyWpfExtension.Computer.Info.AvailablePhysicalMemory);
					try
					{
						RegistryUtils.Write("HKEY_CURRENT_USER\\Software\\PCL", "Identify", (object)text2);
					}
					catch
					{
					}
				}
				string text3 = StringExtensions.EnsureLength(StringExtensions.GetStableHashCode(text + text2).ToString("X"), '7', 16);
				result = $"{text3.Substring(4, 4)}-{text3.Substring(12, 4)}-{text3.Substring(0, 4)}-{text3.Substring(8, 4)}";
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			Logger.Error(ex4, string.Format("PCL 无法获取设备识别码，这可能会导致部分设置无法正常存储。{0}{1}详细的错误信息", "\r\n", "\r\n"), (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\ModSecret.vb");
			result = "0000-0000-0000-0000";
			ProjectData.ClearProjectError();
		}
		return result;
	}
}
