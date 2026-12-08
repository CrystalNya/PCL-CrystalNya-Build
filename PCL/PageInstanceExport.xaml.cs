using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using CrystalNyaCore;
using CrystalNyaCore.Extensions;
using CrystalNyaCore.Wpf;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PCLCS;

namespace PCL;

[DesignerGenerated]
public partial class PageInstanceExport : MyPageRight, IRefreshable, IComponentConnector
{
	[Serializable]
	[CompilerGenerated]
	internal new sealed class _Closure_0024__
	{
		public static readonly _Closure_0024__ _0024I;

		public static Func<DirectoryInfo, DateTime> _0024I7_002D1;

		public static Func<FileInfo, string> _0024I8_002D3;

		public static Func<LocalResourceFile, string> _0024I25_002D6;

		public static Func<LocalResourceFile, uint> _0024I25_002D8;

		public static Func<string, bool> _0024I25_002D11;

		static _Closure_0024__()
		{
			_0024I = new _Closure_0024__();
		}

		internal DateTime _Lambda_0024__7_002D1(DirectoryInfo f)
		{
			return f.LastWriteTime;
		}

		internal string _Lambda_0024__8_002D3(FileInfo f)
		{
			return f.Name;
		}

		internal string _Lambda_0024__25_002D6(LocalResourceFile m)
		{
			return m.ModrinthHash;
		}

		internal uint _Lambda_0024__25_002D8(LocalResourceFile m)
		{
			return m.CurseForgeHash;
		}

		internal bool _Lambda_0024__25_002D11(string u)
		{
			return u.Contains("modrinth.com");
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__25_002D0
	{
		public string _0024VB_0024Local_CacheFolder;

		public string _0024VB_0024Local_PathIndie;

		public List<string> _0024VB_0024Local_AllRules;

		public string _0024VB_0024Local_OverridesFolder;

		public bool _0024VB_0024Local_CheckHostedAssets;

		public bool _0024VB_0024Local_IncludeJava;

		public ModMinecraft.McInstance _0024VB_0024Local_McVersion;

		public bool _0024VB_0024Local_IncludePCL;

		public List<string> _0024VB_0024Local_AllExtraFiles;

		public bool _0024VB_0024Local_IncludePCLCustom;

		public string _0024VB_0024Local_LoaderName;

		public bool _0024VB_0024Local_ModrinthUploadMode;

		public string _0024VB_0024Local_PackVersion;

		public string _0024VB_0024Local_PackName;

		public string _0024VB_0024Local_PackPath;

		public _Closure_0024__25_002D0(_Closure_0024__25_002D0 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_CacheFolder = arg0._0024VB_0024Local_CacheFolder;
				_0024VB_0024Local_PathIndie = arg0._0024VB_0024Local_PathIndie;
				_0024VB_0024Local_AllRules = arg0._0024VB_0024Local_AllRules;
				_0024VB_0024Local_OverridesFolder = arg0._0024VB_0024Local_OverridesFolder;
				_0024VB_0024Local_CheckHostedAssets = arg0._0024VB_0024Local_CheckHostedAssets;
				_0024VB_0024Local_IncludeJava = arg0._0024VB_0024Local_IncludeJava;
				_0024VB_0024Local_McVersion = arg0._0024VB_0024Local_McVersion;
				_0024VB_0024Local_IncludePCL = arg0._0024VB_0024Local_IncludePCL;
				_0024VB_0024Local_AllExtraFiles = arg0._0024VB_0024Local_AllExtraFiles;
				_0024VB_0024Local_IncludePCLCustom = arg0._0024VB_0024Local_IncludePCLCustom;
				_0024VB_0024Local_LoaderName = arg0._0024VB_0024Local_LoaderName;
				_0024VB_0024Local_ModrinthUploadMode = arg0._0024VB_0024Local_ModrinthUploadMode;
				_0024VB_0024Local_PackVersion = arg0._0024VB_0024Local_PackVersion;
				_0024VB_0024Local_PackName = arg0._0024VB_0024Local_PackName;
				_0024VB_0024Local_PackPath = arg0._0024VB_0024Local_PackPath;
			}
		}

		internal void _Lambda_0024__0(ModLoader.LoaderTask<int, int> Loader)
		{
			FileUtils.Copy(ModBase.PathExe, _0024VB_0024Local_CacheFolder + "Plain Craft Launcher.exe");
		}

		internal void _Lambda_0024__1(ModLoader.LoaderTask<int, List<LocalResourceFile>> Loader)
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			_Closure_0024__25_002D1 arg = default;
			_Closure_0024__25_002D1 CS_0024_003C_003E8__locals24 = default(_Closure_0024__25_002D1);
			CS_0024_003C_003E8__locals24 = new _Closure_0024__25_002D1(arg);
			CS_0024_003C_003E8__locals24._0024VB_0024NonLocal__0024VB_0024Closure_2 = this;
			CS_0024_003C_003E8__locals24._0024VB_0024Local_Loader = Loader;
			CS_0024_003C_003E8__locals24._0024VB_0024Local_Loader.Output = new List<LocalResourceFile>();
			CS_0024_003C_003E8__locals24._0024VB_0024Local_Progress = 0;
			CS_0024_003C_003E8__locals24._0024VB_0024Local_SearchFolder = checked((DirectoryInfo Folder) =>
			{
				foreach (DirectoryInfo item in Folder.EnumerateDirectories("*", SearchOption.TopDirectoryOnly))
				{
					if ((!new string[3] { "assets", "versions", "libraries" }.Contains(item.Name) || Operators.CompareString(CS_0024_003C_003E8__locals24._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_PathIndie, PathUtils.RemoveExtendedPrefix(Folder.FullName), TextCompare: false) != 0) && !new string[5] { "structureCacheV1", ".fabric", ".git", "avatar-cache", "cosmetic-cache" }.Contains(item.Name))
					{
						CS_0024_003C_003E8__locals24._0024VB_0024Local_SearchFolder(item);
					}
				}
				_Closure_0024__25_002D2 obj = default;
				foreach (FileInfo item2 in Folder.EnumerateFiles("*", SearchOption.TopDirectoryOnly))
				{
					obj = new _Closure_0024__25_002D2(obj);
					obj._0024VB_0024Local_RelativePath = StringExtensions.AfterFirst(item2.FullName, CS_0024_003C_003E8__locals24._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_PathIndie, false);
					bool flag = false;
					foreach (string item3 in CS_0024_003C_003E8__locals24._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_AllRules)
					{
						bool flag2 = StringExtensions.StartsWithF(item3, "!", false);
						if (LikeOperator.LikeString(StringExtensions.Lower(obj._0024VB_0024Local_RelativePath), StringExtensions.Lower(item3.TrimStart('!')), CompareMethod.Binary))
						{
							flag = !flag2;
						}
					}
					if (flag)
					{
						string text4 = CS_0024_003C_003E8__locals24._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_OverridesFolder + obj._0024VB_0024Local_RelativePath;
						FileUtils.Copy(item2.FullName, text4);
						if (CS_0024_003C_003E8__locals24._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_CheckHostedAssets && new string[5] { ".zip", ".rar", ".jar", ".disabled", ".old" }.Contains(StringExtensions.Lower(item2.Extension)) && new string[4] { "mods", "packs", "openloader", "resource" }.Any(obj._Lambda_0024__3))
						{
							LocalResourceFile localResourceFile = new LocalResourceFile(text4);
							_ = localResourceFile.ModrinthHash;
							Conversions.ToString(localResourceFile.CurseForgeHash);
							CS_0024_003C_003E8__locals24._0024VB_0024Local_Loader.Output.Add(localResourceFile);
						}
						CS_0024_003C_003E8__locals24._0024VB_0024Local_Progress++;
						if (CS_0024_003C_003E8__locals24._0024VB_0024Local_Progress == 25)
						{
							CS_0024_003C_003E8__locals24._0024VB_0024Local_Loader.Progress += (0.84 - CS_0024_003C_003E8__locals24._0024VB_0024Local_Loader.Progress) * 0.012;
							CS_0024_003C_003E8__locals24._0024VB_0024Local_Progress = 0;
						}
					}
				}
			});
			CS_0024_003C_003E8__locals24._0024VB_0024Local_SearchFolder(DirectoryUtils.GetInfo(_0024VB_0024Local_PathIndie));
			Logger.Info($"复制 overrides 文件完成，有 {CS_0024_003C_003E8__locals24._0024VB_0024Local_Loader.Output.Count} 个文件需要联网检查", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
			CS_0024_003C_003E8__locals24._0024VB_0024Local_Loader.Progress = 0.85;
			if (_0024VB_0024Local_IncludeJava)
			{
				string text = PathUtils.RemoveLastPart((ModJava.SelectOrDownloadJava((OneOf<ValueRange<Version>, ModMinecraft.McInstance>)(_0024VB_0024Local_McVersion), TryFixOrHint: false, CS_0024_003C_003E8__locals24._0024VB_0024Local_Loader.CreateCancellationToken(), CS_0024_003C_003E8__locals24._0024VB_0024Local_Loader.CreateSyncProgressProvider(0.85, 0.93)) ?? throw new FileNotFoundException("版本文件夹中没有找到可导出的 Java。")).Folder);
				string text2 = Path.Combine(_0024VB_0024Local_OverridesFolder, StringExtensions.AfterFirst(text, _0024VB_0024Local_McVersion.PathVersion, true));
				DirectoryUtils.Copy(text, text2);
				Logger.Info($"已复制版本文件夹中的 Java：{text} → {text2}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
			}
			CS_0024_003C_003E8__locals24._0024VB_0024Local_Loader.Progress = 0.95;
			string text3 = (_0024VB_0024Local_IncludePCL ? _0024VB_0024Local_CacheFolder : (_0024VB_0024Local_CacheFolder + "modpack\\"));
			foreach (string item4 in _0024VB_0024Local_AllExtraFiles)
			{
				if (StringExtensions.EndsWithF(item4, "\\", false) || StringExtensions.EndsWithF(item4, "/", false))
				{
					if (DirectoryUtils.Exists(item4))
					{
						DirectoryUtils.Copy(item4, text3 + PathUtils.GetLastPart(item4) + "\\");
					}
					else
					{
						ModMain.Hint($"未找到配置文件中指定的文件夹：{item4}", ModMain.HintType.Red);
					}
				}
				else if (FileUtils.Exists(item4))
				{
					FileUtils.Copy(item4, text3 + PathUtils.GetLastPart(item4));
				}
				else
				{
					ModMain.Hint($"未找到配置文件中指定的单个文件：{item4}", ModMain.HintType.Red);
				}
			}
			CS_0024_003C_003E8__locals24._0024VB_0024Local_Loader.Progress = 0.97;
			if (DirectoryUtils.Exists(_0024VB_0024Local_McVersion.PathVersion + "PCL\\"))
			{
				DirectoryUtils.Copy(_0024VB_0024Local_McVersion.PathVersion + "PCL\\", _0024VB_0024Local_OverridesFolder + "PCL\\");
			}
			ModBase.WriteIni(_0024VB_0024Local_OverridesFolder + "PCL\\Setup.ini", "IsStar", Conversions.ToString(Value: false));
			if (_0024VB_0024Local_IncludePCL)
			{
				FileUtils.Copy(ModBase.PathExe, _0024VB_0024Local_CacheFolder + "Plain Craft Launcher.exe");
			}
			if (_0024VB_0024Local_IncludePCLCustom)
			{
				if (DirectoryUtils.Exists(Paths.Base + "PCL\\Pictures\\"))
				{
					DirectoryUtils.Copy(Paths.Base + "PCL\\Pictures\\", _0024VB_0024Local_CacheFolder + "PCL\\Pictures\\");
				}
				if (DirectoryUtils.Exists(Paths.Base + "PCL\\Musics\\"))
				{
					DirectoryUtils.Copy(Paths.Base + "PCL\\Musics\\", _0024VB_0024Local_CacheFolder + "PCL\\Musics\\");
				}
				if (DirectoryUtils.Exists(Paths.Base + "PCL\\Help\\"))
				{
					DirectoryUtils.Copy(Paths.Base + "PCL\\Help\\", _0024VB_0024Local_CacheFolder + "PCL\\Help\\");
				}
				if (FileUtils.Exists(Paths.Base + "PCL\\Custom.xaml"))
				{
					FileUtils.Copy(Paths.Base + "PCL\\Custom.xaml", _0024VB_0024Local_CacheFolder + "PCL\\Custom.xaml");
				}
				if (FileUtils.Exists(Paths.Base + "PCL\\Setup.ini"))
				{
					FileUtils.Copy(Paths.Base + "PCL\\Setup.ini", _0024VB_0024Local_CacheFolder + "PCL\\Setup.ini");
				}
				if (FileUtils.Exists(Paths.Base + "PCL\\hints.txt"))
				{
					FileUtils.Copy(Paths.Base + "PCL\\hints.txt", _0024VB_0024Local_CacheFolder + "PCL\\hints.txt");
				}
				if (FileUtils.Exists(Paths.Base + "PCL\\Logo.png"))
				{
					FileUtils.Copy(Paths.Base + "PCL\\Logo.png", _0024VB_0024Local_CacheFolder + "PCL\\Logo.png");
				}
			}
		}

		internal void _Lambda_0024__4(ModLoader.LoaderTask<List<LocalResourceFile>, Dictionary<LocalResourceFile, List<string>>> Loader)
		{
			_Closure_0024__25_002D3 arg = default;
			_Closure_0024__25_002D3 CS_0024_003C_003E8__locals25 = default(_Closure_0024__25_002D3);
			CS_0024_003C_003E8__locals25 = new _Closure_0024__25_002D3(arg);
			CS_0024_003C_003E8__locals25._0024VB_0024NonLocal__0024VB_0024Closure_3 = this;
			CS_0024_003C_003E8__locals25._0024VB_0024Local_Loader = Loader;
			CS_0024_003C_003E8__locals25._0024VB_0024Local_Loader.Output = new Dictionary<LocalResourceFile, List<string>>();
			if (!_0024VB_0024Local_CheckHostedAssets)
			{
				Logger.Info("要求跳过联网获取步骤", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
				return;
			}
			if (!CS_0024_003C_003E8__locals25._0024VB_0024Local_Loader.Input.Any())
			{
				Logger.Info("没有需要联网检查的文件，跳过联网获取步骤", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
				return;
			}
			CS_0024_003C_003E8__locals25._0024VB_0024Local_EndedThreadCount = 0;
			CS_0024_003C_003E8__locals25._0024VB_0024Local_FailedExceptions = new List<Exception>();
			checked
			{
				ModBase.RunInNewThread(() =>
				{
					//IL_005e: Unknown result type (might be due to invalid IL or missing references)
					//IL_0064: Expected Obj, but got Unknown
					try
					{
						IEnumerable<string> enumerable = CS_0024_003C_003E8__locals25._0024VB_0024Local_Loader.Input.Select((LocalResourceFile m) => m.ModrinthHash);
						JObject val = (JObject)ModDownload.DlModRequest("https://api.modrinth.com/v2/version_files", HttpMethod.Post, string.Format("{{\"hashes\": [\"{0}\"], \"algorithm\": \"sha1\"}}", EnumerableExtensions.Join((IEnumerable)enumerable, "\",\"")), "application/json");
						foreach (LocalResourceFile item in CS_0024_003C_003E8__locals25._0024VB_0024Local_Loader.Input)
						{
							if (val.ContainsKey(item.ModrinthHash))
							{
								JToken val2 = val[item.ModrinthHash];
								object obj;
								if (val2 == null)
								{
									obj = null;
								}
								else
								{
									JToken val3 = val2[(object)"files"];
									if (val3 == null)
									{
										obj = null;
									}
									else
									{
										JToken val4 = val3[(object)0][(object)"hashes"];
										obj = ((val4 != null) ? val4[(object)"sha1"] : null);
									}
								}
								if (!((string)(JToken)obj != item.ModrinthHash))
								{
									EnumerableExtensions.AddIntoValueCollection<LocalResourceFile, string>((IDictionary<LocalResourceFile, List<string>>)CS_0024_003C_003E8__locals25._0024VB_0024Local_Loader.Output, item, (string)val[item.ModrinthHash][(object)"files"][(object)0][(object)"url"]);
								}
							}
						}
						Logger.Info($"从 Modrinth 获取到 {((JContainer)val).Count} 个本地资源项的对应信息", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						Logger.Warn(ex2, "从 Modrinth 获取本地 Mod 信息失败", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
						CS_0024_003C_003E8__locals25._0024VB_0024Local_FailedExceptions.Add(ex2);
						ProjectData.ClearProjectError();
					}
					finally
					{
						CS_0024_003C_003E8__locals25._0024VB_0024Local_EndedThreadCount++;
						CS_0024_003C_003E8__locals25._0024VB_0024Local_Loader.Progress += 0.45;
					}
				}, "Modrinth - " + _0024VB_0024Local_LoaderName);
				ModBase.RunInNewThread(() =>
				{
					//IL_0084: Unknown result type (might be due to invalid IL or missing references)
					//IL_008a: Expected Obj, but got Unknown
					//IL_009c: Unknown result type (might be due to invalid IL or missing references)
					//IL_00a2: Expected Obj, but got Unknown
					//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
					//IL_00d2: Expected Obj, but got Unknown
					try
					{
						if (!CS_0024_003C_003E8__locals25._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024Local_ModrinthUploadMode)
						{
							IEnumerable<uint> enumerable = CS_0024_003C_003E8__locals25._0024VB_0024Local_Loader.Input.Select((LocalResourceFile m) => m.CurseForgeHash);
							JContainer val = (JContainer)ModDownload.DlModRequest("https://api.curseforge.com/v1/fingerprints/432", HttpMethod.Post, string.Format("{{\"fingerprints\": [{0}]}}", EnumerableExtensions.Join((IEnumerable)enumerable, ",")), "application/json")[(object)"data"][(object)"exactMatches"];
							_Closure_0024__25_002D4 obj = default;
							foreach (JObject item2 in (IEnumerable<JToken>)val)
							{
								JObject val2 = item2;
								obj = new _Closure_0024__25_002D4(obj);
								if (val2.ContainsKey("file"))
								{
									obj._0024VB_0024Local_File = (JObject)val2["file"];
									if (!string.IsNullOrEmpty((string)obj._0024VB_0024Local_File["downloadUrl"]))
									{
										LocalResourceFile localResourceFile = CS_0024_003C_003E8__locals25._0024VB_0024Local_Loader.Input.FirstOrDefault(obj._Lambda_0024__9);
										if (localResourceFile != null)
										{
											foreach (string item3 in ResourceVersion.ParseCurseForgeDownloadUrls(obj._0024VB_0024Local_File["downloadUrl"].ToString()))
											{
												EnumerableExtensions.AddIntoValueCollection<LocalResourceFile, string>((IDictionary<LocalResourceFile, List<string>>)CS_0024_003C_003E8__locals25._0024VB_0024Local_Loader.Output, localResourceFile, item3);
											}
										}
									}
								}
							}
							Logger.Info($"从 CurseForge 获取到 {val.Count} 个本地资源项的对应信息", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
						}
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						Logger.Warn(ex2, "从 CurseForge 获取本地 Mod 信息失败", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
						CS_0024_003C_003E8__locals25._0024VB_0024Local_FailedExceptions.Add(ex2);
						ProjectData.ClearProjectError();
					}
					finally
					{
						CS_0024_003C_003E8__locals25._0024VB_0024Local_EndedThreadCount++;
						CS_0024_003C_003E8__locals25._0024VB_0024Local_Loader.Progress += 0.45;
					}
				}, "CurseForge - " + _0024VB_0024Local_LoaderName);
				while (true)
				{
					if (CS_0024_003C_003E8__locals25._0024VB_0024Local_EndedThreadCount != 2)
					{
						if (!CS_0024_003C_003E8__locals25._0024VB_0024Local_Loader.IsCanceled)
						{
							Thread.Sleep(10);
							continue;
						}
						break;
					}
					if (CS_0024_003C_003E8__locals25._0024VB_0024Local_FailedExceptions.Count == 1)
					{
						if (ModMain.MyMsgBox("联网获取部分文件信息失败，是否继续导出？\r\n\r\n若继续，无法获取信息的文件将被直接打包。\r\n由于二次分发可能违反使用协议，请尽量不要公开发布导出的整合包！", "部分文件信息获取失败", "继续", "取消") == 2)
						{
							throw CS_0024_003C_003E8__locals25._0024VB_0024Local_FailedExceptions.First();
						}
						break;
					}
					if (CS_0024_003C_003E8__locals25._0024VB_0024Local_FailedExceptions.Count > 1 && ModMain.MyMsgBox("联网获取文件信息失败，是否继续导出？\r\n\r\n若继续，所有文件都将被直接打包。\r\n由于二次分发可能违反使用协议，请尽量不要公开发布导出的整合包！", "文件信息获取失败", "继续", "取消") == 2)
					{
						throw CS_0024_003C_003E8__locals25._0024VB_0024Local_FailedExceptions.First();
					}
					break;
				}
			}
		}

		internal void _Lambda_0024__10(ModLoader.LoaderTask<Dictionary<LocalResourceFile, List<string>>, int> Loader)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected Obj, but got Unknown
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Expected Obj, but got Unknown
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Expected Obj, but got Unknown
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Expected Obj, but got Unknown
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Expected Obj, but got Unknown
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_020d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_0293: Expected Obj, but got Unknown
			JArray val = new JArray();
			foreach (KeyValuePair<LocalResourceFile, List<string>> item in Loader.Input)
			{
				LocalResourceFile key = item.Key;
				JObject val2 = new JObject();
				val2.Add("path", new JValue(StringExtensions.AfterFirst(PathUtils.RemoveExtendedPrefix(key.File.FullName), _0024VB_0024Local_OverridesFolder, false).Replace("\\", "/")));
				JObject val3 = new JObject();
				val3.Add("sha1", new JValue(key.ModrinthHash));
				val3.Add("sha512", new JValue(CryptographyUtils.ComputeFileHash(key.File.FullName, (CryptographyUtils.HashMethod)3)));
				val2.Add("hashes", (JToken)val3);
				val2.Add("downloads", (JToken)new JArray((object)item.Value.OrderBy((_Closure_0024__._0024I25_002D11 == null) ? (_Closure_0024__._0024I25_002D11 = (string u) => u.Contains("modrinth.com")) : _Closure_0024__._0024I25_002D11)));
				val2.Add("fileSize", new JValue(key.File.Length));
				val.Add((JToken)val2);
				key.File.Delete();
			}
			Loader.Progress = 0.2;
			JObject val4 = new JObject();
			val4.Add("minecraft", new JValue(_0024VB_0024Local_McVersion.Version.VanillaName));
			JObject val5 = val4;
			if (_0024VB_0024Local_McVersion.Version.HasForge)
			{
				val5.Add("forge", new JValue(_0024VB_0024Local_McVersion.Version.Forge));
			}
			if (_0024VB_0024Local_McVersion.Version.HasFabric)
			{
				val5.Add("fabric-loader", new JValue(_0024VB_0024Local_McVersion.Version.Fabric));
			}
			if (_0024VB_0024Local_McVersion.Version.HasNeoForge)
			{
				val5.Add("neoforge", new JValue(_0024VB_0024Local_McVersion.Version.NeoForge));
			}
			JObject val6 = new JObject();
			val6.Add("game", new JValue("minecraft"));
			val6.Add("formatVersion", new JValue(1));
			val6.Add("versionId", new JValue(_0024VB_0024Local_PackVersion));
			val6.Add("name", new JValue(_0024VB_0024Local_PackName));
			val6.Add("summary", new JValue(_0024VB_0024Local_McVersion.Info));
			val6.Add("files", (JToken)(object)val);
			val6.Add("dependencies", (JToken)(object)val5);
			JObject val7 = val6;
			FileUtils.Write(_0024VB_0024Local_CacheFolder + "modpack\\modrinth.index.json", ((JToken)val7).ToString((Formatting)1, new JsonConverter[0]), (Encoding)null);
			if (_0024VB_0024Local_IncludePCL)
			{
				FileUtils.CreateZipFromDirectory(_0024VB_0024Local_CacheFolder + "modpack.mrpack", _0024VB_0024Local_CacheFolder + "modpack\\");
				Loader.Progress = 0.5;
				DirectoryUtils.Delete(_0024VB_0024Local_CacheFolder + "modpack\\", false);
				Loader.Progress = 0.6;
				FileUtils.CreateZipFromDirectory(_0024VB_0024Local_PackPath, _0024VB_0024Local_CacheFolder);
				Loader.Progress = 0.9;
			}
			else
			{
				FileUtils.CreateZipFromDirectory(_0024VB_0024Local_PackPath, _0024VB_0024Local_CacheFolder + "modpack\\");
				Loader.Progress = 0.8;
			}
			ModBase.OpenExplorer(_0024VB_0024Local_PackPath);
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__25_002D1
	{
		public Action<DirectoryInfo> _0024VB_0024Local_SearchFolder;

		public ModLoader.LoaderTask<int, List<LocalResourceFile>> _0024VB_0024Local_Loader;

		public int _0024VB_0024Local_Progress;

		public _Closure_0024__25_002D0 _0024VB_0024NonLocal__0024VB_0024Closure_2;

		public _Closure_0024__25_002D1(_Closure_0024__25_002D1 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_SearchFolder = arg0._0024VB_0024Local_SearchFolder;
				_0024VB_0024Local_Loader = arg0._0024VB_0024Local_Loader;
				_0024VB_0024Local_Progress = arg0._0024VB_0024Local_Progress;
			}
		}

		internal void _Lambda_0024__2(DirectoryInfo Folder)
		{
			foreach (DirectoryInfo item in Folder.EnumerateDirectories("*", SearchOption.TopDirectoryOnly))
			{
				if ((!new string[3] { "assets", "versions", "libraries" }.Contains(item.Name) || Operators.CompareString(_0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_PathIndie, PathUtils.RemoveExtendedPrefix(Folder.FullName), TextCompare: false) != 0) && !new string[5] { "structureCacheV1", ".fabric", ".git", "avatar-cache", "cosmetic-cache" }.Contains(item.Name))
				{
					_0024VB_0024Local_SearchFolder(item);
				}
			}
			checked
			{
				_Closure_0024__25_002D2 obj = default;
				foreach (FileInfo item2 in Folder.EnumerateFiles("*", SearchOption.TopDirectoryOnly))
				{
					obj = new _Closure_0024__25_002D2(obj);
					obj._0024VB_0024Local_RelativePath = StringExtensions.AfterFirst(item2.FullName, _0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_PathIndie, false);
					bool flag = false;
					foreach (string item3 in _0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_AllRules)
					{
						bool flag2 = StringExtensions.StartsWithF(item3, "!", false);
						if (LikeOperator.LikeString(StringExtensions.Lower(obj._0024VB_0024Local_RelativePath), StringExtensions.Lower(item3.TrimStart('!')), CompareMethod.Binary))
						{
							flag = !flag2;
						}
					}
					if (flag)
					{
						string text = _0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_OverridesFolder + obj._0024VB_0024Local_RelativePath;
						FileUtils.Copy(item2.FullName, text);
						if (_0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_CheckHostedAssets && new string[5] { ".zip", ".rar", ".jar", ".disabled", ".old" }.Contains(StringExtensions.Lower(item2.Extension)) && new string[4] { "mods", "packs", "openloader", "resource" }.Any(obj._Lambda_0024__3))
						{
							LocalResourceFile localResourceFile = new LocalResourceFile(text);
							_ = localResourceFile.ModrinthHash;
							Conversions.ToString(localResourceFile.CurseForgeHash);
							_0024VB_0024Local_Loader.Output.Add(localResourceFile);
						}
						_0024VB_0024Local_Progress++;
						if (_0024VB_0024Local_Progress == 25)
						{
							_0024VB_0024Local_Loader.Progress += (0.84 - _0024VB_0024Local_Loader.Progress) * 0.012;
							_0024VB_0024Local_Progress = 0;
						}
					}
				}
			}
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__25_002D2
	{
		public string _0024VB_0024Local_RelativePath;

		public _Closure_0024__25_002D2(_Closure_0024__25_002D2 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_RelativePath = arg0._0024VB_0024Local_RelativePath;
			}
		}

		internal bool _Lambda_0024__3(string s)
		{
			return _0024VB_0024Local_RelativePath.Contains(s);
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__25_002D3
	{
		public ModLoader.LoaderTask<List<LocalResourceFile>, Dictionary<LocalResourceFile, List<string>>> _0024VB_0024Local_Loader;

		public List<Exception> _0024VB_0024Local_FailedExceptions;

		public int _0024VB_0024Local_EndedThreadCount;

		public _Closure_0024__25_002D0 _0024VB_0024NonLocal__0024VB_0024Closure_3;

		public _Closure_0024__25_002D3(_Closure_0024__25_002D3 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_Loader = arg0._0024VB_0024Local_Loader;
				_0024VB_0024Local_FailedExceptions = arg0._0024VB_0024Local_FailedExceptions;
				_0024VB_0024Local_EndedThreadCount = arg0._0024VB_0024Local_EndedThreadCount;
			}
		}

		internal void _Lambda_0024__5()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Expected Obj, but got Unknown
			checked
			{
				try
				{
					IEnumerable<string> enumerable = _0024VB_0024Local_Loader.Input.Select((LocalResourceFile m) => m.ModrinthHash);
					JObject val = (JObject)ModDownload.DlModRequest("https://api.modrinth.com/v2/version_files", HttpMethod.Post, string.Format("{{\"hashes\": [\"{0}\"], \"algorithm\": \"sha1\"}}", EnumerableExtensions.Join((IEnumerable)enumerable, "\",\"")), "application/json");
					foreach (LocalResourceFile item in _0024VB_0024Local_Loader.Input)
					{
						if (!val.ContainsKey(item.ModrinthHash))
						{
							continue;
						}
						JToken val2 = val[item.ModrinthHash];
						object obj;
						if (val2 == null)
						{
							obj = null;
						}
						else
						{
							JToken val3 = val2[(object)"files"];
							if (val3 == null)
							{
								obj = null;
							}
							else
							{
								JToken val4 = val3[(object)0][(object)"hashes"];
								obj = ((val4 != null) ? val4[(object)"sha1"] : null);
							}
						}
						if (!((string)(JToken)obj != item.ModrinthHash))
						{
							EnumerableExtensions.AddIntoValueCollection<LocalResourceFile, string>((IDictionary<LocalResourceFile, List<string>>)_0024VB_0024Local_Loader.Output, item, (string)val[item.ModrinthHash][(object)"files"][(object)0][(object)"url"]);
						}
					}
					Logger.Info($"从 Modrinth 获取到 {((JContainer)val).Count} 个本地资源项的对应信息", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					Logger.Warn(ex2, "从 Modrinth 获取本地 Mod 信息失败", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
					_0024VB_0024Local_FailedExceptions.Add(ex2);
					ProjectData.ClearProjectError();
				}
				finally
				{
					_0024VB_0024Local_EndedThreadCount++;
					_0024VB_0024Local_Loader.Progress += 0.45;
				}
			}
		}

		internal void _Lambda_0024__7()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Expected Obj, but got Unknown
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Expected Obj, but got Unknown
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Expected Obj, but got Unknown
			checked
			{
				try
				{
					if (_0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024Local_ModrinthUploadMode)
					{
						return;
					}
					IEnumerable<uint> enumerable = _0024VB_0024Local_Loader.Input.Select((LocalResourceFile m) => m.CurseForgeHash);
					JContainer val = (JContainer)ModDownload.DlModRequest("https://api.curseforge.com/v1/fingerprints/432", HttpMethod.Post, string.Format("{{\"fingerprints\": [{0}]}}", EnumerableExtensions.Join((IEnumerable)enumerable, ",")), "application/json")[(object)"data"][(object)"exactMatches"];
					_Closure_0024__25_002D4 obj = default;
					foreach (JObject item in (IEnumerable<JToken>)val)
					{
						JObject val2 = item;
						obj = new _Closure_0024__25_002D4(obj);
						if (!val2.ContainsKey("file"))
						{
							continue;
						}
						obj._0024VB_0024Local_File = (JObject)val2["file"];
						if (string.IsNullOrEmpty((string)obj._0024VB_0024Local_File["downloadUrl"]))
						{
							continue;
						}
						LocalResourceFile localResourceFile = _0024VB_0024Local_Loader.Input.FirstOrDefault(obj._Lambda_0024__9);
						if (localResourceFile == null)
						{
							continue;
						}
						foreach (string item2 in ResourceVersion.ParseCurseForgeDownloadUrls(obj._0024VB_0024Local_File["downloadUrl"].ToString()))
						{
							EnumerableExtensions.AddIntoValueCollection<LocalResourceFile, string>((IDictionary<LocalResourceFile, List<string>>)_0024VB_0024Local_Loader.Output, localResourceFile, item2);
						}
					}
					Logger.Info($"从 CurseForge 获取到 {val.Count} 个本地资源项的对应信息", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					Logger.Warn(ex2, "从 CurseForge 获取本地 Mod 信息失败", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
					_0024VB_0024Local_FailedExceptions.Add(ex2);
					ProjectData.ClearProjectError();
				}
				finally
				{
					_0024VB_0024Local_EndedThreadCount++;
					_0024VB_0024Local_Loader.Progress += 0.45;
				}
			}
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__25_002D4
	{
		public JObject _0024VB_0024Local_File;

		public _Closure_0024__25_002D4(_Closure_0024__25_002D4 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_File = arg0._0024VB_0024Local_File;
			}
		}

		internal bool _Lambda_0024__9(LocalResourceFile m)
		{
			return m.CurseForgeHash == _0024VB_0024Local_File["fileFingerprint"].ToObject<uint>();
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__7_002D0
	{
		public FileInfo _0024VB_0024Local_File;

		public _Closure_0024__7_002D0(_Closure_0024__7_002D0 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_File = arg0._0024VB_0024Local_File;
			}
		}

		internal bool _Lambda_0024__0(string b)
		{
			return _0024VB_0024Local_File.Name.Contains(b);
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__7_002D1
	{
		public DirectoryInfo _0024VB_0024Local_SubFolder;

		public _Closure_0024__7_002D1(_Closure_0024__7_002D1 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_SubFolder = arg0._0024VB_0024Local_SubFolder;
			}
		}

		internal bool _Lambda_0024__2(string b)
		{
			return _0024VB_0024Local_SubFolder.Name.Contains(b);
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__8_002D0
	{
		public FileSystemInfo _0024VB_0024Local_i;

		public _Closure_0024__8_002D0(_Closure_0024__8_002D0 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_i = arg0._0024VB_0024Local_i;
			}
		}

		internal bool _Lambda_0024__2(string b)
		{
			return _0024VB_0024Local_i.Name.Contains(b);
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__8_002D1
	{
		public DirectoryInfo _0024VB_0024Local_SubFolder;

		public _Closure_0024__8_002D1(_Closure_0024__8_002D1 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_SubFolder = arg0._0024VB_0024Local_SubFolder;
			}
		}

		internal string _Lambda_0024__4(FileInfo f)
		{
			return $"{_0024VB_0024Local_SubFolder.Name}\\{f.Name}";
		}

		internal string _Lambda_0024__5(DirectoryInfo d)
		{
			return $"{_0024VB_0024Local_SubFolder.Name}\\{d.Name}\\";
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__8_002D2
	{
		public List<string> _0024VB_0024Local_AllEntries;

		public VB_0024AnonymousDelegate_14<DirectoryInfo, bool> _0024VB_0024Local_IsValidDirectory;

		public PageInstanceExport _0024VB_0024Me;

		public Func<string, bool> _0024I7;

		public _Closure_0024__8_002D2(_Closure_0024__8_002D2 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_AllEntries = arg0._0024VB_0024Local_AllEntries;
				_0024VB_0024Local_IsValidDirectory = arg0._0024VB_0024Local_IsValidDirectory;
			}
		}

		internal bool _Lambda_0024__6(ExportOption TargetOption)
		{
			if (TargetOption.RequireOptiFine && !PageInstanceLeft.Instance.Version.HasOptiFine)
			{
				return false;
			}
			if (TargetOption.RequireModLoader && !PageInstanceLeft.Instance.Modable)
			{
				return false;
			}
			if (TargetOption.RequireModLoaderOrOptiFine && !PageInstanceLeft.Instance.Version.HasOptiFine && !PageInstanceLeft.Instance.Modable)
			{
				return false;
			}
			return _0024VB_0024Me.StandardizeLines((TargetOption.Rules ?? TargetOption.ShowRules).Split('|'), AddSuffixStarToFolderPath: true).Any((string Rule) =>
			{
				_Closure_0024__8_002D3 arg = default;
				_Closure_0024__8_002D3 CS_0024_003C_003E8__locals10 = default(_Closure_0024__8_002D3);
				CS_0024_003C_003E8__locals10 = new _Closure_0024__8_002D3(arg);
				CS_0024_003C_003E8__locals10._0024VB_0024Local_Rule = Rule;
				bool result;
				if (StringExtensions.StartsWithF(CS_0024_003C_003E8__locals10._0024VB_0024Local_Rule, "!", false))
				{
					result = false;
				}
				else
				{
					try
					{
						if (_0024VB_0024Local_AllEntries.Any((string Entry) => LikeOperator.LikeString(StringExtensions.Lower(Entry), StringExtensions.Lower(CS_0024_003C_003E8__locals10._0024VB_0024Local_Rule), CompareMethod.Binary)))
						{
							result = true;
							goto IL_0105;
						}
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						Logger.Error(ex2, $"错误的规则：{CS_0024_003C_003E8__locals10._0024VB_0024Local_Rule}", (LogBehavior)2, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
						result = false;
						ProjectData.ClearProjectError();
						goto IL_0105;
					}
					CS_0024_003C_003E8__locals10._0024VB_0024Local_Rule = CS_0024_003C_003E8__locals10._0024VB_0024Local_Rule.Trim("*?".ToCharArray());
					result = StringExtensions.Split(CS_0024_003C_003E8__locals10._0024VB_0024Local_Rule, '\\', true).Count() >= 3 && ((!StringExtensions.EndsWithF(CS_0024_003C_003E8__locals10._0024VB_0024Local_Rule, "\\", false)) ? FileUtils.Exists(PageInstanceLeft.Instance.PathIndie + CS_0024_003C_003E8__locals10._0024VB_0024Local_Rule) : _0024VB_0024Local_IsValidDirectory(DirectoryUtils.GetInfo(PageInstanceLeft.Instance.PathIndie + CS_0024_003C_003E8__locals10._0024VB_0024Local_Rule)));
				}
				goto IL_0105;
				IL_0105:
				return result;
			});
		}

		internal bool _Lambda_0024__7(string Rule)
		{
			_Closure_0024__8_002D3 arg = default;
			_Closure_0024__8_002D3 CS_0024_003C_003E8__locals10 = default(_Closure_0024__8_002D3);
			CS_0024_003C_003E8__locals10 = new _Closure_0024__8_002D3(arg);
			CS_0024_003C_003E8__locals10._0024VB_0024Local_Rule = Rule;
			bool result;
			if (StringExtensions.StartsWithF(CS_0024_003C_003E8__locals10._0024VB_0024Local_Rule, "!", false))
			{
				result = false;
			}
			else
			{
				try
				{
					if (_0024VB_0024Local_AllEntries.Any((string Entry) => LikeOperator.LikeString(StringExtensions.Lower(Entry), StringExtensions.Lower(CS_0024_003C_003E8__locals10._0024VB_0024Local_Rule), CompareMethod.Binary)))
					{
						result = true;
						goto IL_0105;
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					Logger.Error(ex2, $"错误的规则：{CS_0024_003C_003E8__locals10._0024VB_0024Local_Rule}", (LogBehavior)2, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
					result = false;
					ProjectData.ClearProjectError();
					goto IL_0105;
				}
				CS_0024_003C_003E8__locals10._0024VB_0024Local_Rule = CS_0024_003C_003E8__locals10._0024VB_0024Local_Rule.Trim("*?".ToCharArray());
				result = StringExtensions.Split(CS_0024_003C_003E8__locals10._0024VB_0024Local_Rule, '\\', true).Count() >= 3 && ((!StringExtensions.EndsWithF(CS_0024_003C_003E8__locals10._0024VB_0024Local_Rule, "\\", false)) ? FileUtils.Exists(PageInstanceLeft.Instance.PathIndie + CS_0024_003C_003E8__locals10._0024VB_0024Local_Rule) : _0024VB_0024Local_IsValidDirectory(DirectoryUtils.GetInfo(PageInstanceLeft.Instance.PathIndie + CS_0024_003C_003E8__locals10._0024VB_0024Local_Rule)));
			}
			goto IL_0105;
			IL_0105:
			return result;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__8_002D3
	{
		public string _0024VB_0024Local_Rule;

		public _Closure_0024__8_002D3(_Closure_0024__8_002D3 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_Rule = arg0._0024VB_0024Local_Rule;
			}
		}

		internal bool _Lambda_0024__8(string Entry)
		{
			return LikeOperator.LikeString(StringExtensions.Lower(Entry), StringExtensions.Lower(_0024VB_0024Local_Rule), CompareMethod.Binary);
		}
	}

	private string CurrentInstance;

	private string[] SubOptionBlackList;

	private const string Sperator = "==============================================================";

	private List<string> _RulesOverrides;

	private List<string> ExtraFiles;

	private string ConfigPackPath;

	private List<string> RulesOverrides
	{
		get
		{
			return _RulesOverrides;
		}
		set
		{
			_RulesOverrides = value;
			if (value == null)
			{
				BtnOverrideCancel.Visibility = Visibility.Collapsed;
				PanOptions.Visibility = Visibility.Visible;
				CardOptions.Inlines.Clear();
				CardOptions.Inlines.Add(new Run("导出内容列表")
				{
					FontWeight = FontWeights.Bold
				});
			}
			else
			{
				BtnOverrideCancel.Visibility = Visibility.Visible;
				PanOptions.Visibility = Visibility.Collapsed;
				CardOptions.Inlines.Clear();
				CardOptions.Inlines.Add(new Run("导出内容列表:\u200a\u200a\u200a\u200a")
				{
					FontWeight = FontWeights.Bold
				});
				CardOptions.Inlines.Add(new Run("从配置文件中读取")
				{
					FontWeight = FontWeights.Normal
				});
			}
		}
	}

	public PageInstanceExport()
	{
		Initialized += PageInstanceExport_Initialized;
		Loaded += (object a0, RoutedEventArgs a1) =>
		{
			PageInstanceExport_Loaded();
		};
		Loaded += (object a0, RoutedEventArgs a1) =>
		{
			RefreshJavaInfo();
		};
		CurrentInstance = "";
		SubOptionBlackList = new string[3] { "Quark Programmer Art.zip", "+ EuphoriaPatches_", "PCL2 Skin.zip" };
		_RulesOverrides = null;
		ExtraFiles = null;
		ConfigPackPath = null;
		InitializeComponent();
		WireEvents();
	}

	private void PageInstanceExport_Initialized(object sender, EventArgs e)
	{
		((RedoableWorkerBase<Java>)(object)PageInstanceLeft.CurrentJavaWorker).Stopped += () =>
		{
			ModBase.RunInUi(RefreshJavaInfo);
		};
	}

	private void PageInstanceExport_Loaded()
	{
		checked
		{
			ModAnimation.AniControlEnabled++;
			if (Operators.CompareString(CurrentInstance, PageInstanceLeft.Instance.PathVersion, TextCompare: false) != 0)
			{
				RefreshAll();
			}
			CustomEventService.SetEventData(BtnAdvancedHelp, "指南/整合包制作 - Public.json");
			ModAnimation.AniControlEnabled--;
		}
	}

	public void RefreshAll()
	{
		Logger.Info("刷新导出页面", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
		HintOptiFine.Visibility = ((!PageInstanceLeft.Instance.Version.HasOptiFine) ? Visibility.Collapsed : Visibility.Visible);
		CurrentInstance = PageInstanceLeft.Instance.PathVersion;
		TextExportName.Text = "";
		TextExportName.HintText = PageInstanceLeft.Instance.Name;
		TextExportVersion.Text = "";
		TextExportVersion.HintText = "1.0.0";
		CheckAdvancedInclude.Checked = false;
		CheckAdvancedModrinth.Checked = false;
		GetExportOption(CheckOptionsBasic).Description = PageInstanceLeft.Instance.VersionDisplayName();
		ResetConfigOverrides();
		ReloadAllSubOptions();
		RefreshAllOptionsUI();
		RefreshJavaInfo();
		PanBack.ScrollToHome();
	}

	void IRefreshable.Refresh()
	{
		//ILSpy generated this explicit interface implementation from .override directive in RefreshAll
		this.RefreshAll();
	}

	private void ReloadAllSubOptions()
	{
		ReloadSubOptions(PanOptionsResourcePacks, true, true, "resourcepacks", "texturepacks");
		ReloadSubOptions(PanOptionsSaves, false, true, "saves");
		ReloadSubOptions(PanOptionsShaderPacks, true, true, "shaderpacks");
	}

	private void ReloadSubOptions(StackPanel Panel, bool AcceptCompressedFile, bool AcceptFolder, params string[] Folders)
	{
		Panel.Children.Clear();
		_Closure_0024__7_002D0 obj = default;
		_Closure_0024__7_002D1 obj2 = default;
		foreach (string text in Folders)
		{
			DirectoryInfo info = DirectoryUtils.GetInfo(PageInstanceLeft.Instance.PathIndie + text);
			if (!info.Exists)
			{
				continue;
			}
			if (AcceptCompressedFile)
			{
				using IEnumerator<FileInfo> enumerator = info.EnumerateFiles("*.zip").Concat(info.EnumerateFiles("*.rar")).GetEnumerator();
				while (enumerator.MoveNext())
				{
					obj = new _Closure_0024__7_002D0(obj);
					obj._0024VB_0024Local_File = enumerator.Current;
					if (!SubOptionBlackList.Any(obj._Lambda_0024__0))
					{
						Panel.Children.Add(new MyCheckBox
						{
							Tag = new ExportOption
							{
								Title = obj._0024VB_0024Local_File.Name,
								DefaultChecked = true,
								Rules = StringUtils.LikePatternEscape($"{text}/{obj._0024VB_0024Local_File.Name}")
							}
						});
					}
				}
			}
			if (!AcceptFolder)
			{
				continue;
			}
			using IEnumerator<DirectoryInfo> enumerator2 = (from f in info.EnumerateDirectories()
				orderby f.LastWriteTime descending
				select f).GetEnumerator();
			while (enumerator2.MoveNext())
			{
				obj2 = new _Closure_0024__7_002D1(obj2);
				obj2._0024VB_0024Local_SubFolder = enumerator2.Current;
				if (!SubOptionBlackList.Any(obj2._Lambda_0024__2) && obj2._0024VB_0024Local_SubFolder.EnumerateFileSystemInfos().Any())
				{
					MyCheckBox myCheckBox = new MyCheckBox
					{
						Tag = new ExportOption
						{
							Title = obj2._0024VB_0024Local_SubFolder.Name,
							DefaultChecked = true,
							Rules = StringUtils.LikePatternEscape($"{text}/{obj2._0024VB_0024Local_SubFolder.Name}/")
						}
					};
					if (AcceptCompressedFile)
					{
						GetExportOption(myCheckBox).Description = "文件夹";
					}
					if (Panel == PanOptionsSaves)
					{
						GetExportOption(myCheckBox).Description = obj2._0024VB_0024Local_SubFolder.LastWriteTime.ToString("yyyy'/'MM'/'dd HH':'mm");
					}
					Panel.Children.Add(myCheckBox);
				}
			}
		}
	}

	private void RefreshAllOptionsUI()
	{
		_Closure_0024__8_002D2 arg = default;
		_Closure_0024__8_002D2 CS_0024_003C_003E8__locals24 = default(_Closure_0024__8_002D2);
		CS_0024_003C_003E8__locals24 = new _Closure_0024__8_002D2(arg);
		CS_0024_003C_003E8__locals24._0024VB_0024Me = this;
		CS_0024_003C_003E8__locals24._0024VB_0024Local_AllEntries = new List<string>();
		CS_0024_003C_003E8__locals24._0024VB_0024Local_IsValidDirectory = (DirectoryInfo Folder) =>
		{
			bool result;
			try
			{
				result = Folder.Exists && Folder.EnumerateFileSystemInfos().Any((FileSystemInfo i) =>
				{
					_Closure_0024__8_002D0 arg2 = default;
					_Closure_0024__8_002D0 CS_0024_003C_003E8__locals26 = default(_Closure_0024__8_002D0);
					CS_0024_003C_003E8__locals26 = new _Closure_0024__8_002D0(arg2);
					CS_0024_003C_003E8__locals26._0024VB_0024Local_i = i;
					return !SubOptionBlackList.Any((string b) => CS_0024_003C_003E8__locals26._0024VB_0024Local_i.Name.Contains(b));
				});
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				result = false;
				ProjectData.ClearProjectError();
			}
			return result;
		};
		DirectoryInfo info = DirectoryUtils.GetInfo(PageInstanceLeft.Instance.PathIndie);
		CS_0024_003C_003E8__locals24._0024VB_0024Local_AllEntries.AddRange(from f in info.EnumerateFiles()
			select f.Name);
		IEnumerator<DirectoryInfo> enumerator = default;
		try
		{
			IEnumerable<DirectoryInfo> source = info.EnumerateDirectories();
			VB_0024AnonymousDelegate_14<DirectoryInfo, bool> obj = CS_0024_003C_003E8__locals24._0024VB_0024Local_IsValidDirectory;
			enumerator = source.Where((obj == null) ? null : new Func<DirectoryInfo, bool>(obj.Invoke)).GetEnumerator();
			_Closure_0024__8_002D1 obj2 = default;
			while (enumerator.MoveNext())
			{
				obj2 = new _Closure_0024__8_002D1(obj2);
				obj2._0024VB_0024Local_SubFolder = enumerator.Current;
				CS_0024_003C_003E8__locals24._0024VB_0024Local_AllEntries.Add($"{obj2._0024VB_0024Local_SubFolder.Name}\\");
				CS_0024_003C_003E8__locals24._0024VB_0024Local_AllEntries.AddRange(obj2._0024VB_0024Local_SubFolder.EnumerateFiles().Select(obj2._Lambda_0024__4));
				List<string> list = CS_0024_003C_003E8__locals24._0024VB_0024Local_AllEntries;
				IEnumerable<DirectoryInfo> source2 = obj2._0024VB_0024Local_SubFolder.EnumerateDirectories();
				obj = CS_0024_003C_003E8__locals24._0024VB_0024Local_IsValidDirectory;
				list.AddRange(source2.Where((obj == null) ? null : new Func<DirectoryInfo, bool>(obj.Invoke)).Select(obj2._Lambda_0024__5));
			}
		}
		finally
		{
			enumerator?.Dispose();
		}
		Logger.Info($"共发现 {CS_0024_003C_003E8__locals24._0024VB_0024Local_AllEntries.Count} 个可行的二级文件/文件夹", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
		VB_0024AnonymousDelegate_15<ExportOption, bool> obj3 = (ExportOption TargetOption) =>
		{
			if (TargetOption.RequireOptiFine && !PageInstanceLeft.Instance.Version.HasOptiFine)
			{
				return false;
			}
			if (TargetOption.RequireModLoader && !PageInstanceLeft.Instance.Modable)
			{
				return false;
			}
			return (!TargetOption.RequireModLoaderOrOptiFine || PageInstanceLeft.Instance.Version.HasOptiFine || PageInstanceLeft.Instance.Modable) && CS_0024_003C_003E8__locals24._0024VB_0024Me.StandardizeLines((TargetOption.Rules ?? TargetOption.ShowRules).Split('|'), AddSuffixStarToFolderPath: true).Any((string Rule) =>
			{
				_Closure_0024__8_002D3 arg2 = default;
				_Closure_0024__8_002D3 CS_0024_003C_003E8__locals27 = default(_Closure_0024__8_002D3);
				CS_0024_003C_003E8__locals27 = new _Closure_0024__8_002D3(arg2);
				CS_0024_003C_003E8__locals27._0024VB_0024Local_Rule = Rule;
				bool result;
				if (StringExtensions.StartsWithF(CS_0024_003C_003E8__locals27._0024VB_0024Local_Rule, "!", false))
				{
					result = false;
				}
				else
				{
					try
					{
						if (CS_0024_003C_003E8__locals24._0024VB_0024Local_AllEntries.Any((string Entry) => LikeOperator.LikeString(StringExtensions.Lower(Entry), StringExtensions.Lower(CS_0024_003C_003E8__locals27._0024VB_0024Local_Rule), CompareMethod.Binary)))
						{
							result = true;
							goto IL_0105;
						}
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						Logger.Error(ex2, $"错误的规则：{CS_0024_003C_003E8__locals27._0024VB_0024Local_Rule}", (LogBehavior)2, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
						result = false;
						ProjectData.ClearProjectError();
						goto IL_0105;
					}
					CS_0024_003C_003E8__locals27._0024VB_0024Local_Rule = CS_0024_003C_003E8__locals27._0024VB_0024Local_Rule.Trim("*?".ToCharArray());
					result = StringExtensions.Split(CS_0024_003C_003E8__locals27._0024VB_0024Local_Rule, '\\', true).Count() >= 3 && ((!StringExtensions.EndsWithF(CS_0024_003C_003E8__locals27._0024VB_0024Local_Rule, "\\", false)) ? FileUtils.Exists(PageInstanceLeft.Instance.PathIndie + CS_0024_003C_003E8__locals27._0024VB_0024Local_Rule) : CS_0024_003C_003E8__locals24._0024VB_0024Local_IsValidDirectory(DirectoryUtils.GetInfo(PageInstanceLeft.Instance.PathIndie + CS_0024_003C_003E8__locals27._0024VB_0024Local_Rule)));
				}
				goto IL_0105;
				IL_0105:
				return result;
			});
		};
		foreach (MyCheckBox allOption in GetAllOptions(IncludeHidden: true))
		{
			ExportOption exportOption = GetExportOption(allOption);
			if (string.IsNullOrEmpty(exportOption.Rules) && string.IsNullOrEmpty(exportOption.ShowRules))
			{
				allOption.Visibility = Visibility.Visible;
				allOption.Checked = exportOption.DefaultChecked;
			}
			else
			{
				bool flag = obj3(exportOption);
				allOption.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
				allOption.Checked = exportOption.DefaultChecked && flag;
			}
			allOption.Inlines.Clear();
			if (allOption.Visibility == Visibility.Visible)
			{
				allOption.Inlines.Add(new Run(exportOption.Title));
				if (!string.IsNullOrEmpty(exportOption.Description))
				{
					allOption.Inlines.Add(new Run("   " + exportOption.Description)
					{
						Foreground = ModSecret.ColorGray5
					});
				}
			}
		}
	}

	private IEnumerable<string> StandardizeLines(IEnumerable<string> Raw, bool AddSuffixStarToFolderPath)
	{
		foreach (string item in Raw)
		{
			string current = item.Trim();
			if (Operators.CompareString(current, "", TextCompare: false) != 0 && !StringExtensions.StartsWithF(current, "#", false) && !StringExtensions.StartsWithF(current, "=", false))
			{
				current = current.Replace("/", "\\");
				yield return current + ((StringExtensions.EndsWithF(current, "\\", false) && AddSuffixStarToFolderPath) ? "*" : "");
			}
		}
	}

	private IEnumerable<MyCheckBox> GetAllOptions(bool IncludeHidden)
	{
		foreach (object child in PanOptions.Children)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(child);
			if (!IncludeHidden && Operators.ConditionalCompareObjectNotEqual(NewLateBinding.LateGet(objectValue, null, "Visibility", new object[0], null, null, null), Visibility.Visible, TextCompare: false))
			{
				continue;
			}
			if (objectValue is MyCheckBox)
			{
				yield return (MyCheckBox)objectValue;
			}
			else
			{
				if (!(objectValue is StackPanel))
				{
					continue;
				}
				foreach (object child2 in ((StackPanel)objectValue).Children)
				{
					object objectValue2 = RuntimeHelpers.GetObjectValue(child2);
					if ((IncludeHidden || !Operators.ConditionalCompareObjectNotEqual(NewLateBinding.LateGet(objectValue2, null, "Visibility", new object[0], null, null, null), Visibility.Visible, TextCompare: false)) && objectValue2 is MyCheckBox)
					{
						yield return (MyCheckBox)objectValue2;
					}
				}
			}
		}
	}

	private ExportOption GetExportOption(MyCheckBox CheckBox)
	{
		return (ExportOption)CheckBox.Tag;
	}

	private IEnumerable<string> GetAllRules()
	{
		if (RulesOverrides != null)
		{
			foreach (string rulesOverride in RulesOverrides)
			{
				yield return rulesOverride;
			}
			yield break;
		}
		yield return "";
		yield return "# 修改下方的规则以控制需要导出的内容。";
		yield return "# 以 ! 开头以反选。可以使用 *、?、[] 通配符。靠后的行覆盖靠前的。";
		yield return "";
		foreach (MyCheckBox allOption in GetAllOptions(IncludeHidden: false))
		{
			if (!allOption.Checked)
			{
				continue;
			}
			ExportOption exportOption = GetExportOption(allOption);
			List<string> list = exportOption.Rules?.Split('|').ToList() ?? new List<string>();
			if (allOption == CheckOptionsShaderPackSettings)
			{
				foreach (MyCheckBox item in PanOptionsShaderPacks.Children.OfType<MyCheckBox>())
				{
					if (item.Checked)
					{
						string text = GetExportOption(item).Rules.TrimEnd('/') + ".txt";
						if (FileUtils.Exists(Path.Combine(PageInstanceLeft.Instance.PathIndie, text)))
						{
							list.Add(StringUtils.LikePatternEscape($"shaderpacks/{text}"));
						}
					}
				}
			}
			if (!list.Any())
			{
				continue;
			}
			yield return $"# {exportOption.Title}";
			foreach (string item2 in list)
			{
				yield return item2;
			}
			yield return "";
		}
		yield return "# 排除的文件";
		yield return "!*.log";
		yield return "!*.dat_old";
		yield return "!*.BakaCoreInfo";
		yield return "!hmclversion.cfg";
		yield return "!log4j2.xml";
		yield return "";
	}

	private IEnumerable<string> GetExtraFileLines()
	{
		if (ExtraFiles != null)
		{
			foreach (string extraFile in ExtraFiles)
			{
				yield return extraFile;
			}
			yield break;
		}
		yield return "";
		yield return "# 如果想将额外的文件自动放到压缩包根目录中，可以将它们的路径写在下方。";
		yield return "# 必须是完整路径。每行中，若以 \\ 结尾则代表是文件夹，不以 \\ 结尾则代表是文件。";
		yield return "";
	}

	private void ResetConfigOverrides()
	{
		RulesOverrides = null;
		ConfigPackPath = null;
		ExtraFiles = null;
		PanBack.ScrollToHome();
	}

	private void CardOptions_MouseLeftButtonDown()
	{
		if (RulesOverrides != null)
		{
			ResetConfigOverrides();
		}
	}

	private void ExportConfig()
	{
		try
		{
			string text = Dialogs.SaveFile("选择文件位置", "export_config.txt", Settings.Get<string>("CacheExportConfig"), (IEnumerable<ValueTuple<string, string>>)new (string, string)[1] { ("txt", "整合包导出配置") });
			if (text != null)
			{
				Settings.Set("CacheExportConfig", text);
				List<string> list = new List<string>();
				list.Add("Name:" + TextExportName.Text);
				list.Add("Version:" + TextExportVersion.Text);
				list.Add("");
				list.Add($"# 当版本设置中选择了 {ModBase.vbLQ}使用版本文件夹中的 Java{ModBase.vbRQ} 时，是否打包版本文件夹中的 Java。");
				list.Add("IncludeJava:" + Conversions.ToString(CheckOptionsJava.Checked));
				list.Add("");
				list.Add("# 是否打包正式版 PCL，以便没有启动器的玩家安装整合包。");
				list.Add("IncludeLauncher:" + Conversions.ToString(CheckOptionsPcl.Checked));
				list.Add("");
				list.Add("# 是否打包 PCL 个性化内容，例如功能隐藏设置、主页、背景音乐和图片等。");
				list.Add("IncludeLauncherCustom:" + Conversions.ToString(CheckOptionsPclCustom.Checked));
				list.Add("");
				list.Add("# 是否将 Mod、资源包、光影包的文件直接放入整合包中，这样在导入时就无需联网下载它们。");
				list.Add("# 建议仅在无法稳定连接 CurseForge 或 Modrinth 时才考虑启用。");
				list.Add("# 二次分发可能违反使用协议，请尽量不要公开发布包含资源文件的整合包！");
				list.Add("DontCheckHostedAssets:" + Conversions.ToString(CheckAdvancedInclude.Checked));
				list.Add("");
				list.Add("# 若资源未在 Modrinth 上托管，则将其原始文件直接放入整合包中。");
				list.Add("# 如果你想将整合包上传到 Modrinth，这能帮助你分辨哪些文件未在 Modrinth 上托管。");
				list.Add("# 此选项与 DontCheckHostedAssets 冲突。");
				list.Add("ModrinthUploadMode:" + Conversions.ToString(CheckAdvancedModrinth.Checked));
				list.Add("");
				list.Add("# 导出的文件的存放位置。");
				list.Add("# 若设置了此项，在导出时会直接将文件放到此路径，不会弹窗要求选择。");
				list.Add("# 若 IncludeLauncher 为 True，应以 .zip 结尾；若为 False，应以 .mrpack 结尾。");
				list.Add("PackPath:" + ConfigPackPath);
				list.Add("");
				list.Add("==============================================================");
				list.AddRange(GetAllRules());
				list.Add("==============================================================");
				list.AddRange(GetExtraFileLines());
				FileUtils.Write(text, EnumerableExtensions.Join((IEnumerable)list, "\r\n"), (Encoding)null);
				ModMain.Hint("已保存配置文件：" + text, ModMain.HintType.Green);
				ModBase.OpenExplorer(text);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Error(ex2, "保存配置失败", (LogBehavior)3, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
			ProjectData.ClearProjectError();
		}
	}

	private void ImportConfig()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			try
			{
				string text = Dialogs.SelectFile("选择配置文件", false, Settings.Get<string>("CacheExportConfig"), (OneOf<IEnumerable<ValueTuple<string[], string>>, string>?)OneOf<IEnumerable<(string[], string)>, string>.FromT1((IEnumerable<(string[], string)>)new (string[], string)[1] { (new string[1] { "txt" }, "整合包导出配置") })).FirstOrDefault();
				if (string.IsNullOrEmpty(text))
				{
					return;
				}
				Settings.Set("CacheExportConfig", text);
				string[] array = StringExtensions.Split(FileUtils.ReadAsString(text, (Encoding)null, (Type)null), "==============================================================", false);
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				string[] array2 = StringExtensions.SplitLines(array[0], true);
				for (int i = 0; i < array2.Length; i++)
				{
					string text2 = array2[i];
					text2 = text2.Trim();
					if (Operators.CompareString(text2, "", TextCompare: false) != 0 && !StringExtensions.StartsWithF(text2, "#", false) && !StringExtensions.StartsWithF(text2, "=", false))
					{
						int num = StringExtensions.IndexOfF(text2, ":", false);
						if (num > 0)
						{
							dictionary[text2.Substring(0, num)] = text2.Substring(num + 1);
						}
					}
				}
				TextExportName.Text = EnumerableExtensions.GetOrDefault<string, string>((IDictionary<string, string>)dictionary, "Name", "");
				TextExportVersion.Text = EnumerableExtensions.GetOrDefault<string, string>((IDictionary<string, string>)dictionary, "Version", "");
				CheckOptionsJava.Checked = Conversions.ToBoolean(EnumerableExtensions.GetOrDefault<string, string>((IDictionary<string, string>)dictionary, "IncludeJava", Conversions.ToString(Value: true)));
				CheckOptionsPcl.Checked = Conversions.ToBoolean(EnumerableExtensions.GetOrDefault<string, string>((IDictionary<string, string>)dictionary, "IncludeLauncher", Conversions.ToString(Value: true)));
				CheckOptionsPclCustom.Checked = Conversions.ToBoolean(EnumerableExtensions.GetOrDefault<string, string>((IDictionary<string, string>)dictionary, "IncludeLauncherCustom", Conversions.ToString(Value: true)));
				CheckAdvancedInclude.Checked = Conversions.ToBoolean(EnumerableExtensions.GetOrDefault<string, string>((IDictionary<string, string>)dictionary, "DontCheckHostedAssets", Conversions.ToString(Value: false)));
				if (!CheckAdvancedInclude.Checked)
				{
					CheckAdvancedModrinth.Checked = Conversions.ToBoolean(EnumerableExtensions.GetOrDefault<string, string>((IDictionary<string, string>)dictionary, "ModrinthUploadMode", Conversions.ToString(Value: false)));
				}
				ConfigPackPath = EnumerableExtensions.GetOrDefault<string, string>((IDictionary<string, string>)dictionary, "PackPath", (string)null);
				RulesOverrides = StringExtensions.SplitLines(array[1], true).ToList();
				if (array.Length > 2)
				{
					ExtraFiles = StringExtensions.SplitLines(array[2], true).ToList();
				}
				else
				{
					ExtraFiles = null;
				}
				ModMain.Hint("已读取配置文件：" + text, ModMain.HintType.Green);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Logger.Error(ex2, "读取配置失败", (LogBehavior)3, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
				ProjectData.ClearProjectError();
			}
		}
	}

	private void StartExport()
	{
		_Closure_0024__25_002D0 arg = default;
		_Closure_0024__25_002D0 CS_0024_003C_003E8__locals107 = default(_Closure_0024__25_002D0);
		CS_0024_003C_003E8__locals107 = new _Closure_0024__25_002D0(arg);
		CS_0024_003C_003E8__locals107._0024VB_0024Local_PackName = (string.IsNullOrEmpty(TextExportName.Text) ? TextExportName.HintText : TextExportName.Text);
		CS_0024_003C_003E8__locals107._0024VB_0024Local_PackVersion = (string.IsNullOrEmpty(TextExportVersion.Text) ? "1.0.0" : TextExportVersion.Text);
		CS_0024_003C_003E8__locals107._0024VB_0024Local_LoaderName = "导出整合包：" + CS_0024_003C_003E8__locals107._0024VB_0024Local_PackName;
		foreach (ModLoader.LoaderBase item in ModLoader.LoaderTaskbar)
		{
			if (Operators.CompareString(item.Name, CS_0024_003C_003E8__locals107._0024VB_0024Local_LoaderName, TextCompare: false) == 0)
			{
				ModMain.FrmMain.PageChange(FormMain.PageType.TaskManager);
				return;
			}
		}
		CS_0024_003C_003E8__locals107._0024VB_0024Local_PackPath = null;
		if (!string.IsNullOrWhiteSpace(ConfigPackPath) && !StringExtensions.EndsWithF(ConfigPackPath, "\\", false) && !StringExtensions.EndsWithF(ConfigPackPath, "/", false))
		{
			try
			{
				DirectoryUtils.Create(PathUtils.RemoveLastPart(ConfigPackPath));
				CS_0024_003C_003E8__locals107._0024VB_0024Local_PackPath = ConfigPackPath;
				Logger.Info($"使用配置文件中指定的导出路径：{ConfigPackPath}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Logger.Warn(ex2, $"无法使用配置文件中指定的导出路径（{ConfigPackPath}）", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
				if (ModMain.MyMsgBox(string.Format("指定的路径：{0}{1}{2}{3}", ConfigPackPath, "\r\n", "\r\n", ExceptionExtensions.GetDisplay(ex2, true)), "无法使用配置文件中指定的导出路径", "确定", "取消") == 2)
				{
					ProjectData.ClearProjectError();
					return;
				}
				ProjectData.ClearProjectError();
			}
		}
		if (CS_0024_003C_003E8__locals107._0024VB_0024Local_PackPath == null)
		{
			List<(string, string)> list = new List<(string, string)>();
			if (!CheckOptionsPcl.Checked && CheckAdvancedModrinth.Checked)
			{
				list.Add(("mrpack", "Modrinth 整合包文件"));
			}
			list.Add(("zip", "压缩文件"));
			if (!CheckOptionsPcl.Checked && !CheckAdvancedModrinth.Checked)
			{
				list.Add(("mrpack", "Modrinth 整合包文件"));
			}
			CS_0024_003C_003E8__locals107._0024VB_0024Local_PackPath = Dialogs.SaveFile("选择导出位置", CS_0024_003C_003E8__locals107._0024VB_0024Local_PackName + (string.IsNullOrEmpty(TextExportVersion.Text) ? "" : (" " + TextExportVersion.Text)), (string)null, (IEnumerable<ValueTuple<string, string>>)list);
			Logger.Info($"手动指定的导出路径：{CS_0024_003C_003E8__locals107._0024VB_0024Local_PackPath}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
		}
		if (CS_0024_003C_003E8__locals107._0024VB_0024Local_PackPath == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals107._0024VB_0024Local_CacheFolder = ModMain.RequestTaskTempFolder();
		CS_0024_003C_003E8__locals107._0024VB_0024Local_OverridesFolder = CS_0024_003C_003E8__locals107._0024VB_0024Local_CacheFolder + "modpack\\overrides\\";
		CS_0024_003C_003E8__locals107._0024VB_0024Local_McVersion = PageInstanceLeft.Instance;
		CS_0024_003C_003E8__locals107._0024VB_0024Local_IncludeJava = (RulesOverrides == null && CheckOptionsJava.Visibility == Visibility.Visible && CheckOptionsJava.Checked) || (RulesOverrides != null && CheckOptionsJava.Checked && Settings.Get<int>("VersionArgumentJavaV2", CS_0024_003C_003E8__locals107._0024VB_0024Local_McVersion) == 2);
		CS_0024_003C_003E8__locals107._0024VB_0024Local_PathIndie = CS_0024_003C_003E8__locals107._0024VB_0024Local_McVersion.PathIndie;
		CS_0024_003C_003E8__locals107._0024VB_0024Local_CheckHostedAssets = !CheckAdvancedInclude.Checked;
		CS_0024_003C_003E8__locals107._0024VB_0024Local_ModrinthUploadMode = CheckAdvancedModrinth.Checked;
		CS_0024_003C_003E8__locals107._0024VB_0024Local_IncludePCL = CheckOptionsPcl.Checked;
		CS_0024_003C_003E8__locals107._0024VB_0024Local_IncludePCLCustom = CS_0024_003C_003E8__locals107._0024VB_0024Local_IncludePCL && CheckOptionsPclCustom.Checked;
		CS_0024_003C_003E8__locals107._0024VB_0024Local_AllRules = StandardizeLines(GetAllRules(), AddSuffixStarToFolderPath: true).ToList();
		CS_0024_003C_003E8__locals107._0024VB_0024Local_AllExtraFiles = StandardizeLines(GetExtraFileLines(), AddSuffixStarToFolderPath: false).ToList();
		Logger.Info($"准备导出整合包，共有 {CS_0024_003C_003E8__locals107._0024VB_0024Local_AllRules.Count} 条规则，{CS_0024_003C_003E8__locals107._0024VB_0024Local_AllExtraFiles.Count} 条追加内容行", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
		List<ModLoader.LoaderBase> list2 = new List<ModLoader.LoaderBase>();
		checked
		{
			list2.Add(new ModLoader.LoaderTask<int, List<LocalResourceFile>>("复制导出内容", (ModLoader.LoaderTask<int, List<LocalResourceFile>> Loader) =>
			{
				//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
				_Closure_0024__25_002D1 arg2 = default;
				_Closure_0024__25_002D1 CS_0024_003C_003E8__locals119 = default(_Closure_0024__25_002D1);
				CS_0024_003C_003E8__locals119 = new _Closure_0024__25_002D1(arg2);
				CS_0024_003C_003E8__locals119._0024VB_0024NonLocal__0024VB_0024Closure_2 = CS_0024_003C_003E8__locals107;
				CS_0024_003C_003E8__locals119._0024VB_0024Local_Loader = Loader;
				CS_0024_003C_003E8__locals119._0024VB_0024Local_Loader.Output = new List<LocalResourceFile>();
				CS_0024_003C_003E8__locals119._0024VB_0024Local_Progress = 0;
				CS_0024_003C_003E8__locals119._0024VB_0024Local_SearchFolder = (DirectoryInfo Folder) =>
				{
					foreach (DirectoryInfo item2 in Folder.EnumerateDirectories("*", SearchOption.TopDirectoryOnly))
					{
						if ((!new string[3] { "assets", "versions", "libraries" }.Contains(item2.Name) || Operators.CompareString(CS_0024_003C_003E8__locals119._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_PathIndie, PathUtils.RemoveExtendedPrefix(Folder.FullName), TextCompare: false) != 0) && !new string[5] { "structureCacheV1", ".fabric", ".git", "avatar-cache", "cosmetic-cache" }.Contains(item2.Name))
						{
							CS_0024_003C_003E8__locals119._0024VB_0024Local_SearchFolder(item2);
						}
					}
					_Closure_0024__25_002D2 obj = default;
					foreach (FileInfo item3 in Folder.EnumerateFiles("*", SearchOption.TopDirectoryOnly))
					{
						obj = new _Closure_0024__25_002D2(obj);
						obj._0024VB_0024Local_RelativePath = StringExtensions.AfterFirst(item3.FullName, CS_0024_003C_003E8__locals119._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_PathIndie, false);
						bool flag = false;
						foreach (string item4 in CS_0024_003C_003E8__locals119._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_AllRules)
						{
							bool flag2 = StringExtensions.StartsWithF(item4, "!", false);
							if (LikeOperator.LikeString(StringExtensions.Lower(obj._0024VB_0024Local_RelativePath), StringExtensions.Lower(item4.TrimStart('!')), CompareMethod.Binary))
							{
								flag = !flag2;
							}
						}
						if (flag)
						{
							string text4 = CS_0024_003C_003E8__locals119._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_OverridesFolder + obj._0024VB_0024Local_RelativePath;
							FileUtils.Copy(item3.FullName, text4);
							if (CS_0024_003C_003E8__locals119._0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_CheckHostedAssets && new string[5] { ".zip", ".rar", ".jar", ".disabled", ".old" }.Contains(StringExtensions.Lower(item3.Extension)) && new string[4] { "mods", "packs", "openloader", "resource" }.Any(obj._Lambda_0024__3))
							{
								LocalResourceFile localResourceFile = new LocalResourceFile(text4);
								_ = localResourceFile.ModrinthHash;
								Conversions.ToString(localResourceFile.CurseForgeHash);
								CS_0024_003C_003E8__locals119._0024VB_0024Local_Loader.Output.Add(localResourceFile);
							}
							CS_0024_003C_003E8__locals119._0024VB_0024Local_Progress++;
							if (CS_0024_003C_003E8__locals119._0024VB_0024Local_Progress == 25)
							{
								CS_0024_003C_003E8__locals119._0024VB_0024Local_Loader.Progress += (0.84 - CS_0024_003C_003E8__locals119._0024VB_0024Local_Loader.Progress) * 0.012;
								CS_0024_003C_003E8__locals119._0024VB_0024Local_Progress = 0;
							}
						}
					}
				};
				CS_0024_003C_003E8__locals119._0024VB_0024Local_SearchFolder(DirectoryUtils.GetInfo(CS_0024_003C_003E8__locals107._0024VB_0024Local_PathIndie));
				Logger.Info($"复制 overrides 文件完成，有 {CS_0024_003C_003E8__locals119._0024VB_0024Local_Loader.Output.Count} 个文件需要联网检查", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
				CS_0024_003C_003E8__locals119._0024VB_0024Local_Loader.Progress = 0.85;
				if (CS_0024_003C_003E8__locals107._0024VB_0024Local_IncludeJava)
				{
					string text = PathUtils.RemoveLastPart((ModJava.SelectOrDownloadJava((OneOf<ValueRange<Version>, ModMinecraft.McInstance>)(CS_0024_003C_003E8__locals107._0024VB_0024Local_McVersion), TryFixOrHint: false, CS_0024_003C_003E8__locals119._0024VB_0024Local_Loader.CreateCancellationToken(), CS_0024_003C_003E8__locals119._0024VB_0024Local_Loader.CreateSyncProgressProvider(0.85, 0.93)) ?? throw new FileNotFoundException("版本文件夹中没有找到可导出的 Java。")).Folder);
					string text2 = Path.Combine(CS_0024_003C_003E8__locals107._0024VB_0024Local_OverridesFolder, StringExtensions.AfterFirst(text, CS_0024_003C_003E8__locals107._0024VB_0024Local_McVersion.PathVersion, true));
					DirectoryUtils.Copy(text, text2);
					Logger.Info($"已复制版本文件夹中的 Java：{text} → {text2}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
				}
				CS_0024_003C_003E8__locals119._0024VB_0024Local_Loader.Progress = 0.95;
				string text3 = (CS_0024_003C_003E8__locals107._0024VB_0024Local_IncludePCL ? CS_0024_003C_003E8__locals107._0024VB_0024Local_CacheFolder : (CS_0024_003C_003E8__locals107._0024VB_0024Local_CacheFolder + "modpack\\"));
				foreach (string item5 in CS_0024_003C_003E8__locals107._0024VB_0024Local_AllExtraFiles)
				{
					if (StringExtensions.EndsWithF(item5, "\\", false) || StringExtensions.EndsWithF(item5, "/", false))
					{
						if (DirectoryUtils.Exists(item5))
						{
							DirectoryUtils.Copy(item5, text3 + PathUtils.GetLastPart(item5) + "\\");
						}
						else
						{
							ModMain.Hint($"未找到配置文件中指定的文件夹：{item5}", ModMain.HintType.Red);
						}
					}
					else if (FileUtils.Exists(item5))
					{
						FileUtils.Copy(item5, text3 + PathUtils.GetLastPart(item5));
					}
					else
					{
						ModMain.Hint($"未找到配置文件中指定的单个文件：{item5}", ModMain.HintType.Red);
					}
				}
				CS_0024_003C_003E8__locals119._0024VB_0024Local_Loader.Progress = 0.97;
				if (DirectoryUtils.Exists(CS_0024_003C_003E8__locals107._0024VB_0024Local_McVersion.PathVersion + "PCL\\"))
				{
					DirectoryUtils.Copy(CS_0024_003C_003E8__locals107._0024VB_0024Local_McVersion.PathVersion + "PCL\\", CS_0024_003C_003E8__locals107._0024VB_0024Local_OverridesFolder + "PCL\\");
				}
				ModBase.WriteIni(CS_0024_003C_003E8__locals107._0024VB_0024Local_OverridesFolder + "PCL\\Setup.ini", "IsStar", Conversions.ToString(Value: false));
				if (CS_0024_003C_003E8__locals107._0024VB_0024Local_IncludePCL)
				{
					FileUtils.Copy(ModBase.PathExe, CS_0024_003C_003E8__locals107._0024VB_0024Local_CacheFolder + "Plain Craft Launcher.exe");
				}
				if (CS_0024_003C_003E8__locals107._0024VB_0024Local_IncludePCLCustom)
				{
					if (DirectoryUtils.Exists(Paths.Base + "PCL\\Pictures\\"))
					{
						DirectoryUtils.Copy(Paths.Base + "PCL\\Pictures\\", CS_0024_003C_003E8__locals107._0024VB_0024Local_CacheFolder + "PCL\\Pictures\\");
					}
					if (DirectoryUtils.Exists(Paths.Base + "PCL\\Musics\\"))
					{
						DirectoryUtils.Copy(Paths.Base + "PCL\\Musics\\", CS_0024_003C_003E8__locals107._0024VB_0024Local_CacheFolder + "PCL\\Musics\\");
					}
					if (DirectoryUtils.Exists(Paths.Base + "PCL\\Help\\"))
					{
						DirectoryUtils.Copy(Paths.Base + "PCL\\Help\\", CS_0024_003C_003E8__locals107._0024VB_0024Local_CacheFolder + "PCL\\Help\\");
					}
					if (FileUtils.Exists(Paths.Base + "PCL\\Custom.xaml"))
					{
						FileUtils.Copy(Paths.Base + "PCL\\Custom.xaml", CS_0024_003C_003E8__locals107._0024VB_0024Local_CacheFolder + "PCL\\Custom.xaml");
					}
					if (FileUtils.Exists(Paths.Base + "PCL\\Setup.ini"))
					{
						FileUtils.Copy(Paths.Base + "PCL\\Setup.ini", CS_0024_003C_003E8__locals107._0024VB_0024Local_CacheFolder + "PCL\\Setup.ini");
					}
					if (FileUtils.Exists(Paths.Base + "PCL\\hints.txt"))
					{
						FileUtils.Copy(Paths.Base + "PCL\\hints.txt", CS_0024_003C_003E8__locals107._0024VB_0024Local_CacheFolder + "PCL\\hints.txt");
					}
					if (FileUtils.Exists(Paths.Base + "PCL\\Logo.png"))
					{
						FileUtils.Copy(Paths.Base + "PCL\\Logo.png", CS_0024_003C_003E8__locals107._0024VB_0024Local_CacheFolder + "PCL\\Logo.png");
					}
				}
			})
			{
				ProgressWeight = 5.0
			});
			list2.Add(new ModLoader.LoaderTask<List<LocalResourceFile>, Dictionary<LocalResourceFile, List<string>>>("联网获取文件信息", (ModLoader.LoaderTask<List<LocalResourceFile>, Dictionary<LocalResourceFile, List<string>>> Loader) =>
			{
				_Closure_0024__25_002D3 arg2 = default;
				_Closure_0024__25_002D3 CS_0024_003C_003E8__locals132 = default(_Closure_0024__25_002D3);
				CS_0024_003C_003E8__locals132 = new _Closure_0024__25_002D3(arg2);
				CS_0024_003C_003E8__locals132._0024VB_0024NonLocal__0024VB_0024Closure_3 = CS_0024_003C_003E8__locals107;
				CS_0024_003C_003E8__locals132._0024VB_0024Local_Loader = Loader;
				CS_0024_003C_003E8__locals132._0024VB_0024Local_Loader.Output = new Dictionary<LocalResourceFile, List<string>>();
				if (!CS_0024_003C_003E8__locals107._0024VB_0024Local_CheckHostedAssets)
				{
					Logger.Info("要求跳过联网获取步骤", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
				}
				else if (!CS_0024_003C_003E8__locals132._0024VB_0024Local_Loader.Input.Any())
				{
					Logger.Info("没有需要联网检查的文件，跳过联网获取步骤", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
				}
				else
				{
					CS_0024_003C_003E8__locals132._0024VB_0024Local_EndedThreadCount = 0;
					CS_0024_003C_003E8__locals132._0024VB_0024Local_FailedExceptions = new List<Exception>();
					ModBase.RunInNewThread(() =>
					{
						//IL_005e: Unknown result type (might be due to invalid IL or missing references)
						//IL_0064: Expected Obj, but got Unknown
						try
						{
							IEnumerable<string> enumerable = CS_0024_003C_003E8__locals132._0024VB_0024Local_Loader.Input.Select((LocalResourceFile m) => m.ModrinthHash);
							JObject val = (JObject)ModDownload.DlModRequest("https://api.modrinth.com/v2/version_files", HttpMethod.Post, string.Format("{{\"hashes\": [\"{0}\"], \"algorithm\": \"sha1\"}}", EnumerableExtensions.Join((IEnumerable)enumerable, "\",\"")), "application/json");
							foreach (LocalResourceFile item6 in CS_0024_003C_003E8__locals132._0024VB_0024Local_Loader.Input)
							{
								if (val.ContainsKey(item6.ModrinthHash))
								{
									JToken val2 = val[item6.ModrinthHash];
									object obj;
									if (val2 == null)
									{
										obj = null;
									}
									else
									{
										JToken val3 = val2[(object)"files"];
										if (val3 == null)
										{
											obj = null;
										}
										else
										{
											JToken val4 = val3[(object)0][(object)"hashes"];
											obj = ((val4 != null) ? val4[(object)"sha1"] : null);
										}
									}
									if (!((string)(JToken)obj != item6.ModrinthHash))
									{
										EnumerableExtensions.AddIntoValueCollection<LocalResourceFile, string>((IDictionary<LocalResourceFile, List<string>>)CS_0024_003C_003E8__locals132._0024VB_0024Local_Loader.Output, item6, (string)val[item6.ModrinthHash][(object)"files"][(object)0][(object)"url"]);
									}
								}
							}
							Logger.Info($"从 Modrinth 获取到 {((JContainer)val).Count} 个本地资源项的对应信息", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
						}
						catch (Exception ex3)
						{
							ProjectData.SetProjectError(ex3);
							Exception ex4 = ex3;
							Logger.Warn(ex4, "从 Modrinth 获取本地 Mod 信息失败", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
							CS_0024_003C_003E8__locals132._0024VB_0024Local_FailedExceptions.Add(ex4);
							ProjectData.ClearProjectError();
						}
						finally
						{
							CS_0024_003C_003E8__locals132._0024VB_0024Local_EndedThreadCount++;
							CS_0024_003C_003E8__locals132._0024VB_0024Local_Loader.Progress += 0.45;
						}
					}, "Modrinth - " + CS_0024_003C_003E8__locals107._0024VB_0024Local_LoaderName);
					ModBase.RunInNewThread(() =>
					{
						//IL_0084: Unknown result type (might be due to invalid IL or missing references)
						//IL_008a: Expected Obj, but got Unknown
						//IL_009c: Unknown result type (might be due to invalid IL or missing references)
						//IL_00a2: Expected Obj, but got Unknown
						//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
						//IL_00d2: Expected Obj, but got Unknown
						try
						{
							if (!CS_0024_003C_003E8__locals132._0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024Local_ModrinthUploadMode)
							{
								IEnumerable<uint> enumerable = CS_0024_003C_003E8__locals132._0024VB_0024Local_Loader.Input.Select((LocalResourceFile m) => m.CurseForgeHash);
								JContainer val = (JContainer)ModDownload.DlModRequest("https://api.curseforge.com/v1/fingerprints/432", HttpMethod.Post, string.Format("{{\"fingerprints\": [{0}]}}", EnumerableExtensions.Join((IEnumerable)enumerable, ",")), "application/json")[(object)"data"][(object)"exactMatches"];
								_Closure_0024__25_002D4 obj = default;
								foreach (JObject item7 in (IEnumerable<JToken>)val)
								{
									JObject val2 = item7;
									obj = new _Closure_0024__25_002D4(obj);
									if (val2.ContainsKey("file"))
									{
										obj._0024VB_0024Local_File = (JObject)val2["file"];
										if (!string.IsNullOrEmpty((string)obj._0024VB_0024Local_File["downloadUrl"]))
										{
											LocalResourceFile localResourceFile = CS_0024_003C_003E8__locals132._0024VB_0024Local_Loader.Input.FirstOrDefault(obj._Lambda_0024__9);
											if (localResourceFile != null)
											{
												foreach (string item8 in ResourceVersion.ParseCurseForgeDownloadUrls(obj._0024VB_0024Local_File["downloadUrl"].ToString()))
												{
													EnumerableExtensions.AddIntoValueCollection<LocalResourceFile, string>((IDictionary<LocalResourceFile, List<string>>)CS_0024_003C_003E8__locals132._0024VB_0024Local_Loader.Output, localResourceFile, item8);
												}
											}
										}
									}
								}
								Logger.Info($"从 CurseForge 获取到 {val.Count} 个本地资源项的对应信息", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
							}
						}
						catch (Exception ex3)
						{
							ProjectData.SetProjectError(ex3);
							Exception ex4 = ex3;
							Logger.Warn(ex4, "从 CurseForge 获取本地 Mod 信息失败", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageInstance\\PageInstanceExport.xaml.vb");
							CS_0024_003C_003E8__locals132._0024VB_0024Local_FailedExceptions.Add(ex4);
							ProjectData.ClearProjectError();
						}
						finally
						{
							CS_0024_003C_003E8__locals132._0024VB_0024Local_EndedThreadCount++;
							CS_0024_003C_003E8__locals132._0024VB_0024Local_Loader.Progress += 0.45;
						}
					}, "CurseForge - " + CS_0024_003C_003E8__locals107._0024VB_0024Local_LoaderName);
					while (true)
					{
						if (CS_0024_003C_003E8__locals132._0024VB_0024Local_EndedThreadCount == 2)
						{
							if (CS_0024_003C_003E8__locals132._0024VB_0024Local_FailedExceptions.Count == 1)
							{
								if (ModMain.MyMsgBox("联网获取部分文件信息失败，是否继续导出？\r\n\r\n若继续，无法获取信息的文件将被直接打包。\r\n由于二次分发可能违反使用协议，请尽量不要公开发布导出的整合包！", "部分文件信息获取失败", "继续", "取消") != 2)
								{
									break;
								}
								throw CS_0024_003C_003E8__locals132._0024VB_0024Local_FailedExceptions.First();
							}
							if (CS_0024_003C_003E8__locals132._0024VB_0024Local_FailedExceptions.Count <= 1 || ModMain.MyMsgBox("联网获取文件信息失败，是否继续导出？\r\n\r\n若继续，所有文件都将被直接打包。\r\n由于二次分发可能违反使用协议，请尽量不要公开发布导出的整合包！", "文件信息获取失败", "继续", "取消") != 2)
							{
								break;
							}
							throw CS_0024_003C_003E8__locals132._0024VB_0024Local_FailedExceptions.First();
						}
						if (CS_0024_003C_003E8__locals132._0024VB_0024Local_Loader.IsCanceled)
						{
							break;
						}
						Thread.Sleep(10);
					}
				}
			})
			{
				Show = CS_0024_003C_003E8__locals107._0024VB_0024Local_CheckHostedAssets,
				ProgressWeight = (CS_0024_003C_003E8__locals107._0024VB_0024Local_CheckHostedAssets ? 2.0 : 0.01)
			});
			list2.Add(new ModLoader.LoaderTask<Dictionary<LocalResourceFile, List<string>>, int>("生成压缩包", (ModLoader.LoaderTask<Dictionary<LocalResourceFile, List<string>>, int> Loader) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Expected Obj, but got Unknown
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_006b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0071: Unknown result type (might be due to invalid IL or missing references)
				//IL_0076: Unknown result type (might be due to invalid IL or missing references)
				//IL_008d: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b4: Expected Obj, but got Unknown
				//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
				//IL_014c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0151: Unknown result type (might be due to invalid IL or missing references)
				//IL_0172: Expected Obj, but got Unknown
				//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f4: Expected Obj, but got Unknown
				//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
				//IL_0115: Expected Obj, but got Unknown
				//IL_0208: Unknown result type (might be due to invalid IL or missing references)
				//IL_020d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0222: Unknown result type (might be due to invalid IL or missing references)
				//IL_0233: Unknown result type (might be due to invalid IL or missing references)
				//IL_0249: Unknown result type (might be due to invalid IL or missing references)
				//IL_025f: Unknown result type (might be due to invalid IL or missing references)
				//IL_027a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0286: Unknown result type (might be due to invalid IL or missing references)
				//IL_0293: Expected Obj, but got Unknown
				JArray val = new JArray();
				foreach (KeyValuePair<LocalResourceFile, List<string>> item9 in Loader.Input)
				{
					LocalResourceFile key = item9.Key;
					JObject val2 = new JObject();
					val2.Add("path", new JValue(StringExtensions.AfterFirst(PathUtils.RemoveExtendedPrefix(key.File.FullName), CS_0024_003C_003E8__locals107._0024VB_0024Local_OverridesFolder, false).Replace("\\", "/")));
					JObject val3 = new JObject();
					val3.Add("sha1", new JValue(key.ModrinthHash));
					val3.Add("sha512", new JValue(CryptographyUtils.ComputeFileHash(key.File.FullName, (CryptographyUtils.HashMethod)3)));
					val2.Add("hashes", (JToken)val3);
					val2.Add("downloads", (JToken)new JArray((object)item9.Value.OrderBy((_Closure_0024__._0024I25_002D11 == null) ? (_Closure_0024__._0024I25_002D11 = (string u) => u.Contains("modrinth.com")) : _Closure_0024__._0024I25_002D11)));
					val2.Add("fileSize", new JValue(key.File.Length));
					val.Add((JToken)val2);
					key.File.Delete();
				}
				Loader.Progress = 0.2;
				JObject val4 = new JObject();
				val4.Add("minecraft", new JValue(CS_0024_003C_003E8__locals107._0024VB_0024Local_McVersion.Version.VanillaName));
				JObject val5 = val4;
				if (CS_0024_003C_003E8__locals107._0024VB_0024Local_McVersion.Version.HasForge)
				{
					val5.Add("forge", new JValue(CS_0024_003C_003E8__locals107._0024VB_0024Local_McVersion.Version.Forge));
				}
				if (CS_0024_003C_003E8__locals107._0024VB_0024Local_McVersion.Version.HasFabric)
				{
					val5.Add("fabric-loader", new JValue(CS_0024_003C_003E8__locals107._0024VB_0024Local_McVersion.Version.Fabric));
				}
				if (CS_0024_003C_003E8__locals107._0024VB_0024Local_McVersion.Version.HasNeoForge)
				{
					val5.Add("neoforge", new JValue(CS_0024_003C_003E8__locals107._0024VB_0024Local_McVersion.Version.NeoForge));
				}
				JObject val6 = new JObject();
				val6.Add("game", new JValue("minecraft"));
				val6.Add("formatVersion", new JValue(1));
				val6.Add("versionId", new JValue(CS_0024_003C_003E8__locals107._0024VB_0024Local_PackVersion));
				val6.Add("name", new JValue(CS_0024_003C_003E8__locals107._0024VB_0024Local_PackName));
				val6.Add("summary", new JValue(CS_0024_003C_003E8__locals107._0024VB_0024Local_McVersion.Info));
				val6.Add("files", (JToken)(object)val);
				val6.Add("dependencies", (JToken)(object)val5);
				JObject val7 = val6;
				FileUtils.Write(CS_0024_003C_003E8__locals107._0024VB_0024Local_CacheFolder + "modpack\\modrinth.index.json", ((JToken)val7).ToString((Formatting)1, new JsonConverter[0]), (Encoding)null);
				if (CS_0024_003C_003E8__locals107._0024VB_0024Local_IncludePCL)
				{
					FileUtils.CreateZipFromDirectory(CS_0024_003C_003E8__locals107._0024VB_0024Local_CacheFolder + "modpack.mrpack", CS_0024_003C_003E8__locals107._0024VB_0024Local_CacheFolder + "modpack\\");
					Loader.Progress = 0.5;
					DirectoryUtils.Delete(CS_0024_003C_003E8__locals107._0024VB_0024Local_CacheFolder + "modpack\\", false);
					Loader.Progress = 0.6;
					FileUtils.CreateZipFromDirectory(CS_0024_003C_003E8__locals107._0024VB_0024Local_PackPath, CS_0024_003C_003E8__locals107._0024VB_0024Local_CacheFolder);
					Loader.Progress = 0.9;
				}
				else
				{
					FileUtils.CreateZipFromDirectory(CS_0024_003C_003E8__locals107._0024VB_0024Local_PackPath, CS_0024_003C_003E8__locals107._0024VB_0024Local_CacheFolder + "modpack\\");
					Loader.Progress = 0.8;
				}
				ModBase.OpenExplorer(CS_0024_003C_003E8__locals107._0024VB_0024Local_PackPath);
			})
			{
				ProgressWeight = 6.0
			});
			ModLoader.LoaderCombo<string> loaderCombo = new ModLoader.LoaderCombo<string>(CS_0024_003C_003E8__locals107._0024VB_0024Local_LoaderName, list2);
			loaderCombo.OnStateChanged = ModDownloadLib.LoaderStateChangedHintOnly;
			loaderCombo.Start();
			ModLoader.LoaderTaskbarAdd(loaderCombo);
			ModMain.FrmMain.BtnExtraDownload.ShowRefresh();
			ModMain.FrmMain.BtnExtraDownload.Ribble();
			ModMain.FrmMain.PageChange(FormMain.PageType.TaskManager);
		}
	}

	private void RefreshJavaInfo()
	{
		int num = Settings.Get<int>("VersionArgumentJavaV2", PageInstanceLeft.Instance);
		RedoableWorker<Java> currentJavaWorker = PageInstanceLeft.CurrentJavaWorker;
		Java val = ((num == 2 && ((RedoableWorkerBase<Java>)(object)currentJavaWorker).LastSucceeded && !((RedoableWorkerBase<Java>)(object)currentJavaWorker).Running) ? ((RedoableWorkerBase<Java>)(object)currentJavaWorker).LastResult : null);
		if (val == null)
		{
			CheckOptionsJava.Visibility = Visibility.Collapsed;
		}
		else
		{
			CheckOptionsJava.Visibility = Visibility.Visible;
			CheckOptionsJava.Inlines.Clear();
			CheckOptionsJava.Inlines.Add(new Run(GetExportOption(CheckOptionsJava).Title));
			CheckOptionsJava.Inlines.Add(new Run("   " + string.Format("Java {0} ({1})：{2}", val.Version.Major, val.Version, PathUtils.AddSlashSuffix(PathUtils.RemoveLastPart(val.Folder.Replace(PathUtils.RemoveLastPart(PathUtils.RemoveLastPart(PageInstanceLeft.Instance.PathVersion)), ""))).TrimStart('\\')))
			{
				Foreground = ModSecret.ColorGray5
			});
		}
		switch (num)
		{
		case 3:
			BtnExport.IsEnabled = true;
			HintJava.Visibility = Visibility.Visible;
			HintJava.Theme = MyHint.Themes.Yellow;
			HintJava.Text = $"该版本设置要求 {ModBase.vbLQ}使用指定的 Java{ModBase.vbRQ}，这在导出后很可能会失效。建议修改为 {ModBase.vbLQ}使用版本文件夹中的 Java{ModBase.vbRQ}。";
			return;
		case 2:
			if (((RedoableWorkerBase<Java>)(object)currentJavaWorker).HasSucceeded && ((RedoableWorkerBase<Java>)(object)currentJavaWorker).LastResult == null)
			{
				BtnExport.IsEnabled = false;
				HintJava.Visibility = Visibility.Visible;
				HintJava.Theme = MyHint.Themes.Red;
				HintJava.Text = $"该版本设置要求 {ModBase.vbLQ}使用版本文件夹中的 Java{ModBase.vbRQ}，但版本文件夹中没能找到任何 Java。";
				return;
			}
			break;
		}
		BtnExport.IsEnabled = true;
		HintJava.Visibility = Visibility.Collapsed;
	}

	private void TextExportName_GotFocus()
	{
		if (Operators.CompareString(TextExportName.Text, "", TextCompare: false) == 0)
		{
			TextExportName.Text = TextExportName.HintText;
			TextExportName.SelectionStart = TextExportName.Text.Length;
		}
	}

	private void CheckAdvancedInclude_Change(object sender, bool user)
	{
		if (CheckAdvancedInclude.Checked)
		{
			CheckAdvancedModrinth.Checked = false;
		}
		CheckAdvancedModrinth.IsEnabled = !CheckAdvancedInclude.Checked;
	}

	private void CheckAdvancedModrinth_Change(object sender, bool user)
	{
		HintModrinthFormat.Visibility = ModBase.ToVisibility(CheckAdvancedModrinth.Checked && CheckOptionsPcl.Checked);
	}
	[CompilerGenerated]
	private void WireEvents()
	{
		if (TextExportName != null)
		{
			RoutedEventHandler value2 = (object a0, RoutedEventArgs a1) =>
			{
				TextExportName_GotFocus();
			};
			TextExportName.GotFocus += value2;
		}
		if (CardOptions != null)
		{
			MouseButtonEventHandler value2 = (object a0, MouseButtonEventArgs a1) =>
			{
				CardOptions_MouseLeftButtonDown();
			};
			CardOptions.MouseLeftButtonDown += value2;
		}
		if (CheckOptionsPcl != null)
		{
			MyCheckBox.ChangeEventHandler obj = CheckAdvancedModrinth_Change;
			CheckOptionsPcl.Change += obj;
		}
		if (CheckAdvancedInclude != null)
		{
			MyCheckBox.ChangeEventHandler obj = CheckAdvancedInclude_Change;
			CheckAdvancedInclude.Change += obj;
		}
		if (CheckAdvancedModrinth != null)
		{
			MyCheckBox.ChangeEventHandler obj = CheckAdvancedModrinth_Change;
			CheckAdvancedModrinth.Change += obj;
		}
		if (BtnAdvancedImport != null)
		{
			MyButton.ClickEventHandler obj = (object a0, MouseButtonEventArgs a1) =>
			{
				ImportConfig();
			};
			BtnAdvancedImport.Click += obj;
		}
		if (BtnAdvancedExport != null)
		{
			MyButton.ClickEventHandler obj = (object a0, MouseButtonEventArgs a1) =>
			{
				ExportConfig();
			};
			BtnAdvancedExport.Click += obj;
		}
		if (BtnExport != null)
		{
			MyExtraTextButton.ClickEventHandler obj = (object a0, MouseButtonEventArgs a1) =>
			{
				StartExport();
			};
			BtnExport.Click += obj;
		}
	}
}
