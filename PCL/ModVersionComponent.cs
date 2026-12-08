using System;
using System.Collections.Generic;
using System.Windows;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Input;
using CrystalNyaCore;
using CrystalNyaCore.Extensions;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PCL;

// 2.14 特性：修改、添加、移除、更新已安装版本的 MC 版本与各个组件
// 一个已安装版本由基础游戏版本与若干组件共同描述：
// 新版加载器会把自身写成 version.json 的 patches 中的一项，老安装方式则直接把库写进 libraries 与 arguments
public enum McComponentType
{
	Vanilla,
	Fabric,
	Forge,
	NeoForge,
	LiteLoader,
	OptiFine
}

public static class ModVersionComponent
{
	public class McComponentInfo
	{
		public McComponentType Type;

		public string Name;

		// 组件在 patches 中的 id 前缀，例如 fabric-loader
		public string PatchPrefix;

		// libraries 与启动参数中属于该组件的 maven 坐标前缀
		public string[] LibraryPrefixes;

		public McComponentInfo(McComponentType Type, string Name, string PatchPrefix, params string[] LibraryPrefixes)
		{
			this.Type = Type;
			this.Name = Name;
			this.PatchPrefix = PatchPrefix;
			this.LibraryPrefixes = LibraryPrefixes;
		}
	}

	public class McComponent
	{
		public McComponentType Type;

		public string Name;

		// 已安装的组件版本，未安装时为 null
		public string Version;

		public bool Installed;

		public McComponentInfo Info;
	}

	private static readonly McComponentInfo[] Infos = new McComponentInfo[5]
	{
		new McComponentInfo(McComponentType.Fabric, "Fabric 加载器", "net.fabricmc:fabric-loader", "net.fabricmc:fabric-loader"),
		new McComponentInfo(McComponentType.Forge, "Forge 加载器", "forge", "net.minecraftforge"),
		new McComponentInfo(McComponentType.NeoForge, "NeoForge 加载器", "neoforge", "net.neoforged"),
		new McComponentInfo(McComponentType.LiteLoader, "LiteLoader 加载器", "liteloader", "com.mumfrey"),
		new McComponentInfo(McComponentType.OptiFine, "OptiFine 优化", "optifine", "optifine")
	};

	public static McComponentInfo GetInfo(McComponentType Type)
	{
		return Infos.FirstOrDefault((McComponentInfo Item) => Item.Type == Type);
	}

	// 2.14 特性：各个组件的图标，与版本列表里加载器版本的图标保持一致（ModMinecraft 中按 McInstanceState 取图标）
	public static string ComponentLogo(McComponentType Type)
	{
		return Type switch
		{
			McComponentType.Fabric => ModBase.PathImage + "Blocks/Fabric.png",
			McComponentType.Forge => ModBase.PathImage + "Blocks/Anvil.png",
			McComponentType.NeoForge => ModBase.PathImage + "Blocks/NeoForge.png",
			McComponentType.LiteLoader => ModBase.PathImage + "Blocks/Egg.png",
			McComponentType.OptiFine => ModBase.PathImage + "Blocks/GrassPath.png",
			_ => ModBase.PathImage + "Blocks/RedstoneBlock.png"
		};
	}

	// 读取某个已安装版本包含的各个组件，第一项固定为游戏版本本身，未安装的组件也会按顺序列出
	public static List<McComponent> GetComponents(ModMinecraft.McInstance Instance)
	{
		List<McComponent> result = new List<McComponent>();
		try
		{
			Dictionary<McComponentType, string> dictionary = new Dictionary<McComponentType, string>();
			result.Add(new McComponent
			{
				Type = McComponentType.Vanilla,
				Name = "游戏版本",
				Version = Instance.Version.VanillaName,
				Installed = Instance.Version.Vaild
			});
			if (Instance.JsonObject?["patches"] is JArray val)
			{
				// 新安装方式：每个 patch 就是一个组件，其中被继承的那个就是基础游戏版本本身
				string text = (Instance.JsonObject["inheritsFrom"] ?? new JValue("")).ToString();
				foreach (JToken item in val)
				{
					string text2 = (item?["id"] ?? new JValue("")).ToString();
					if (Operators.CompareString(text2, "game", TextCompare: false) == 0 || Operators.CompareString(text2, text, TextCompare: false) == 0)
					{
						continue;
					}
					McComponentInfo val2 = Infos.FirstOrDefault((McComponentInfo Item) => text2.StartsWith(Item.PatchPrefix, StringComparison.OrdinalIgnoreCase));
					if (!(val2 == null) && !dictionary.ContainsKey(val2.Type))
					{
						dictionary.Add(val2.Type, (item["version"] ?? new JValue("")).ToString());
					}
				}
			}
			else
			{
				// 老安装方式：组件被直接合并进主 json，只能从已解析出的版本信息里回退读取
			// 2.14 语义：组件状态以每实例 Setup.ini 缓存为准（ModMinecraft 写入 VersionFabric/VersionForge/…）
			ModMinecraft.McVersion version = Instance.Version;
			dictionary[McComponentType.Fabric] = Normalize(version.Fabric);
			dictionary[McComponentType.Forge] = Normalize(version.Forge);
			dictionary[McComponentType.NeoForge] = Normalize(version.NeoForge);
			dictionary[McComponentType.OptiFine] = Normalize(version.OptiFine);
			if (version.HasLiteLoader)
			{
				dictionary[McComponentType.LiteLoader] = "已安装";
			}
			}
			foreach (McComponentInfo info in Infos)
			{
				string value;
				bool installed = dictionary.TryGetValue(info.Type, out value) && !string.IsNullOrEmpty(value) && Operators.CompareString(value, "未知版本", TextCompare: false) != 0;
				result.Add(new McComponent
				{
					Type = info.Type,
					Name = info.Name,
					Version = (installed ? value : null),
					Installed = installed,
					Info = info
				});
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Logger.Warn(ex, $"读取版本 {Instance.Name} 的组件信息失败", (LogBehavior)1, "PCL\\ModVersionComponent.cs");
			ProjectData.ClearProjectError();
		}
		return result;
	}

	// 修改已安装版本的 MC 版本：以新版本重装同一版本文件夹，其余组件保持不变
	public static bool ChangeVersion(ModMinecraft.McInstance Instance, string Version, out string Error)
	{
		if (string.IsNullOrEmpty(Version))
		{
			Error = "游戏版本号不能为空";
			return false;
		}
		return Install(Instance, null, Version, out Error);
	}

	// 2.14：组件兼容矩阵（按各加载器官方的安装方式整理）
	//             ┌─ Forge   Fabric   NeoForge   LiteLoader   OptiFine
	// Forge       │   —        ✗        ✗           ✓            ✓
	// Fabric      │   ✗        —        ✗           ✗            ✗(需 OptiFabric)
	// NeoForge    │   ✗        ✗        —           ✗            ✗
	// LiteLoader  │   ✓        ✗        ✗           —            ✓(需注入式安装)
	// OptiFine    │   ✓        ✗        ✗           ✓            —
	// 说明：LiteLoader 官方支持与 Forge 一起安装，也声明支持与 OptiFine、Shaders Mod 共存
	// （http://www.liteloader.com/explore/docs/user:install），因此这里不把 LiteLoader 判为「与所有人冲突」，
	// 只拦掉它与 Fabric / NeoForge 的组合；LiteLoader 与 OptiFine 的组合保留但会在安装时额外提示。
	// 返回 null 表示可以安装，否则返回直接给用户看的原因
	public static string ConflictReason(ModMinecraft.McVersion Version, McComponentType Type)
	{
		if (Version == null)
		{
			return null;
		}
		bool hasFabric = Version.HasFabric;
		bool hasForge = Version.HasForge;
		bool hasNeoForge = Version.HasNeoForge;
		bool hasLiteLoader = Version.HasLiteLoader;
		bool hasOptiFine = !string.IsNullOrEmpty(Version.OptiFine);
		switch (Type)
		{
		case McComponentType.Fabric:
			if (hasForge)
			{
				return "该版本已安装 Forge。一个版本只能有一个主加载器，请先移除 Forge 再安装 Fabric。";
			}
			if (hasNeoForge)
			{
				return "该版本已安装 NeoForge。一个版本只能有一个主加载器，请先移除 NeoForge 再安装 Fabric。";
			}
			if (hasLiteLoader)
			{
				return "该版本已安装 LiteLoader，而 LiteLoader 只能与 Forge 一起使用，无法与 Fabric 共存。";
			}
			if (hasOptiFine)
			{
				return "OptiFine 不能直接与 Fabric 共存（需要 OptiFabric，本 Build 未提供），请先移除 OptiFine。";
			}
			return null;
		case McComponentType.Forge:
			if (hasFabric)
			{
				return "该版本已安装 Fabric。一个版本只能有一个主加载器，请先移除 Fabric 再安装 Forge。";
			}
			if (hasNeoForge)
			{
				return "该版本已安装 NeoForge，Forge 与 NeoForge 不能共存，请先移除 NeoForge。";
			}
			return null;
		case McComponentType.NeoForge:
			if (hasFabric)
			{
				return "该版本已安装 Fabric。一个版本只能有一个主加载器，请先移除 Fabric 再安装 NeoForge。";
			}
			if (hasForge)
			{
				return "该版本已安装 Forge，Forge 与 NeoForge 不能共存，请先移除 Forge。";
			}
			if (hasLiteLoader)
			{
				return "该版本已安装 LiteLoader，NeoForge 无法与 LiteLoader 共存。";
			}
			if (hasOptiFine)
			{
				return "该版本已安装 OptiFine，OptiFine 与 NeoForge 不能共存，请先移除 OptiFine。";
			}
			return null;
		case McComponentType.OptiFine:
			if (hasFabric)
			{
				return "该版本已安装 Fabric，OptiFine 需要 OptiFabric 才能配合 Fabric 使用（本 Build 未提供）。";
			}
			if (hasNeoForge)
			{
				return "该版本已安装 NeoForge，OptiFine 与 NeoForge 不能共存。";
			}
			return null;
		case McComponentType.LiteLoader:
			if (hasFabric || hasNeoForge)
			{
				return "LiteLoader 只能与 Forge 一起使用，无法与 Fabric / NeoForge 共存。";
			}
			return null;
		default:
			return null;
		}
	}

	// 添加或更新某个组件：以当前 MC 版本为基础重建版本 json，并保留其余已安装的组件
	public static bool InstallOrUpdate(ModMinecraft.McInstance Instance, McComponentType Type, string Version, out string Error)
	{
		if (Type == McComponentType.LiteLoader)
		{
			Error = "LiteLoader 暂不支持在此处添加或更新，请到下载页安装";
			return false;
		}
		// 2.14：先做互斥校验，避免把 Fabric / Forge / NeoForge 叠进同一个版本
		string conflict = ConflictReason(Instance.Version, Type);
		if (conflict != null)
		{
			Error = conflict;
			Logger.Info($"[组件安装] 拒绝安装 {Type}：{conflict}", (LogBehavior)0, "PageDownloadInstall");
			return false;
		}
		if (string.IsNullOrEmpty(Version))
		{
			Error = "尚未取到该组件的可用版本列表，请稍后重试或先到下载页加载版本列表";
			// 首次进入版本设置页时各加载器可能尚未启动，这里顺带拉起，下一次点击即可取到版本号
			try
			{
				if (Type == McComponentType.Fabric)
				{
					ModDownload.DlFabricListLoader.Start(ModMinecraft.McVersion.VersionToDrop(Instance.Version.VanillaName));
				}
				else if (Type == McComponentType.NeoForge)
				{
					ModDownload.DlNeoForgeListLoader.Start(ModMinecraft.McVersion.VersionToDrop(Instance.Version.VanillaName));
				}
				else if (Type == McComponentType.OptiFine)
				{
					ModDownload.DlOptiFineListLoader.Start(ModMinecraft.McVersion.VersionToDrop(Instance.Version.VanillaName));
				}
			}
			catch (Exception ex)
			{
				Logger.Warn(ex, "启动组件版本列表加载器失败", (LogBehavior)1, "PCL\\ModVersionComponent.cs");
			}
			return false;
		}
		return Install(Instance, Type, Version, out Error);
	}

	// 组件安装进行中：失败时不清理实例目录（上游 McInstallFailedClearFolder 会连玩家版本目录一起删）
	public static bool IsComponentInstalling;
	private static bool Install(ModMinecraft.McInstance Instance, McComponentType? Type, string Version, out string Error)
	{
		Error = "";
		// 被操作的那个组件使用新版本号，其余组件沿用当前已安装的版本
			ModDownloadLib.McInstallRequest request = new ModDownloadLib.McInstallRequest
			{
				// 2.14 两段式：先建到临时目录，成功后再提交回实例目录，失败也只清临时目录，不动真实例
				IsComponentInstall = true,
				NewInstanceName = Instance.Name,
				VersionFolder = Instance.PathVersion,
				MinecraftName = Instance.Version.VanillaName,
				FabricVersion = Normalize(((Type != McComponentType.Fabric) ? Instance.Version.Fabric : Version)),
				ForgeVersion = Normalize(((Type != McComponentType.Forge) ? Instance.Version.Forge : Version)),
				NeoForgeVersion = Normalize(((Type != McComponentType.NeoForge) ? Instance.Version.NeoForge : Version)),
				OptiFineVersion = Normalize(((Type != McComponentType.OptiFine) ? Instance.Version.OptiFine : Version)),
				LiteLoaderEntry = (Instance.Version.HasLiteLoader ? new ModDownload.DlLiteLoaderListEntry() : null)
			};
		Logger.Info($"[组件安装] 实例={Instance.Name} 目标类型={Type} 目标版本={Version} 当前MC={Instance.Version.VanillaName} Fabric={request.FabricVersion} Forge={request.ForgeVersion} NeoForge={request.NeoForgeVersion} OptiFine={request.OptiFineVersion}", (LogBehavior)0, "PageDownloadInstall");
			List<ModLoader.LoaderBase> loaders = null;
			try
			{
				loaders = ModDownloadLib.McInstallLoader(request);
				Logger.Info($"[组件安装] 生成任务数={((loaders == null) ? -1 : loaders.Count)}", (LogBehavior)0, "PageDownloadInstall");
				if (loaders != null && loaders.Count != 0)
				{
					// 2.14 两段式：先在临时目录里构建新版本 json，成功后再提交回实例目录，避免就地写失败清空实例目录
					ModLoader.LoaderCombo<string> combo = new ModLoader.LoaderCombo<string>(Instance.Name + " 安装", loaders);
					combo.OnStateChanged = delegate (ModLoader.LoaderBase Loader)
					{
						if (!ReferenceEquals(Loader, combo))
						{
							return;
						}
						IsComponentInstalling = false;
						Logger.Info($"[组件安装] 状态回调 同一引用={ReferenceEquals(Loader, combo)} 状态={Loader.State}", (LogBehavior)0, "PageDownloadInstall");
							if (Loader.State == ModBase.LoadState.Finished)
						{
							// 提交：把临时目录里构建好的版本 json 写回实例自身目录，并清掉忽略标识
							// 就地安装：下载链会把原版 jar 与版本 json 直接写进实例目录，不再另建临时构建目录
							Logger.Info($"[组件安装] 进入成功提交 源={request.VersionFolder}{Instance.Name}.json 目标={Instance.PathVersion}{Instance.Name}.json 源存在={System.IO.File.Exists(request.VersionFolder + Instance.Name + ".json")}", (LogBehavior)0, "PageDownloadInstall");
							// 就地安装时 VersionFolder 与 PathVersion 是同一个目录，自己拷自己会抛 IOException，这里只在两者不同时提交
							string srcJson = request.VersionFolder + Instance.Name + ".json";
							string dstJson = Instance.PathVersion + Instance.Name + ".json";
							if (Operators.CompareString(System.IO.Path.GetFullPath(srcJson), System.IO.Path.GetFullPath(dstJson), TextCompare: true) != 0 && System.IO.File.Exists(srcJson))
							{
								System.IO.File.Copy(srcJson, dstJson, true);
							}
							// 上游语义：合并产物的顶层 id 必须等于实例名；合并器取的是原版基础版本目录名（如 34），这里按实例名写回
							try
							{
								string jsonPath = Instance.PathVersion + Instance.Name + ".json";
								if (System.IO.File.Exists(jsonPath))
								{
									Newtonsoft.Json.Linq.JObject json = (Newtonsoft.Json.Linq.JObject)StringExtensions.DeserializeJson(System.IO.File.ReadAllText(jsonPath));
									if (json != null && Operators.CompareString((json["id"] ?? new Newtonsoft.Json.Linq.JValue("")).ToString(), Instance.Name, TextCompare: false) != 0)
									{
										json["id"] = new Newtonsoft.Json.Linq.JValue(Instance.Name);
										System.IO.File.WriteAllText(jsonPath, json.ToString(), new System.Text.UTF8Encoding(false));
										Logger.Info($"[组件安装] 已将版本 json 的 id 写回实例名 {Instance.Name}", (LogBehavior)0, "PageDownloadInstall");
									}
								}
							}
							catch
							{
							}
							// 2.14 语义：组件状态以每实例 Setup.ini 缓存为准，安装成功后直接写入
							ModBase.WriteIni(Instance.PathVersion + "PCL\\Setup.ini", "VersionFabric", request.FabricVersion ?? "");
							ModBase.WriteIni(Instance.PathVersion + "PCL\\Setup.ini", "VersionForge", request.ForgeVersion ?? "");
							ModBase.WriteIni(Instance.PathVersion + "PCL\\Setup.ini", "VersionNeoForge", request.NeoForgeVersion ?? "");
							ModBase.WriteIni(Instance.PathVersion + "PCL\\Setup.ini", "VersionOptiFine", request.OptiFineVersion ?? "");
							ModBase.WriteIni(Instance.PathVersion + "PCL\\Setup.ini", "VersionLiteLoader", Conversions.ToString(request.LiteLoaderEntry != null));
							// 同时把内存里这个实例的组件状态一起改掉，否则打开着的版本设置页要等列表重载完才会变
							Instance.Version.Fabric = request.FabricVersion;
							Instance.Version.Forge = request.ForgeVersion;
							Instance.Version.NeoForge = request.NeoForgeVersion;
							Instance.Version.OptiFine = request.OptiFineVersion;
							Instance.Version.HasLiteLoader = request.LiteLoaderEntry != null;
							// 安装/移除是异步完成的，不主动刷新的话版本设置页仍会显示旧状态
							Logger.Info("[组件安装] 准备刷新版本设置页", (LogBehavior)0, "PageDownloadInstall");
							ModBase.RunInUi(delegate
							{
								try
								{
									if (ModMain.FrmInstanceSetup != null)
									{
										ModMain.FrmInstanceSetup.RefreshVersionComponents();
										Logger.Info("[组件安装] 已调用 RefreshVersionComponents", (LogBehavior)0, "PageDownloadInstall");
									}
									else
									{
										Logger.Info("[组件安装] FrmInstanceSetup 为 null，跳过刷新", (LogBehavior)0, "PageDownloadInstall");
									}
								}
								catch (Exception exRefresh)
								{
									Logger.Error(exRefresh, "刷新版本设置页失败", (LogBehavior)4, "PCL\\ModVersionComponent.cs");
								}
							});
							// 组件安装失败时不清理实例目录，避免把玩家已有版本目录整个删掉
							ModMinecraft.McInstanceListLoader.Start();
							ModMain.Hint($"已更新版本 {Instance.Name} 的组件，进度见下载管理", ModMain.HintType.Green);
						}
						else if (Loader.State == ModBase.LoadState.Failed)
						{
							// 组件安装失败时不清理实例目录，避免把玩家已有版本目录整个删掉
						}
					};
				// 就地安装：下载链会把原版 jar 与版本 json 直接写进实例目录，不再另建临时构建目录
					IsComponentInstalling = true;
					combo.Start(request.VersionFolder);
					ModLoader.LoaderTaskbarAdd(combo);
					ModMain.FrmMain.BtnExtraDownload.ShowRefresh();
					ModMain.FrmMain.BtnExtraDownload.Ribble();
				}
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Logger.Error(ex2, "组件安装任务启动失败", (LogBehavior)4, "PCL\\ModVersionComponent.cs");
				ProjectData.ClearProjectError();
				Error = "安装任务启动失败：" + ex2.Message;
				return false;
			}
			return true;
	}

	// 2.14 特性：一个组件版本的候选项，Info 是与下载页一致的说明文字（最新版 / 推荐版 / 发布时间）
	public class ComponentVersion
	{
		public string Version;

		public string Info;
	}

	// 组件版本号排序用，解析不出来的当作 0.0 排到最后
	private static Version VersionParse(string VersionString)
	{
		Version result2;
		return Version.TryParse(VersionString, out result2) ? result2 : new Version(0, 0);
	}

		// 当前实例要求的 Java 主版本号，用来过滤掉读不动这个 MC class 文件的 Fabric loader
		public static int JavaMajorOf(ModMinecraft.McInstance Instance)
		{
			try
			{
				JToken token = ((Instance == null) ? null : Instance.JsonObject?["javaVersion"]?["majorVersion"]);
				int major;
				if (token != null && int.TryParse(token.ToString(), out major) && major > 0)
				{
					return major;
				}
			}
			catch (Exception ex)
			{
				Logger.Warn(ex, "读取实例 Java 版本要求失败", (LogBehavior)0, "PageDownloadInstall");
			}
			return 0;
		}

	// 2.14 特性：从已加载的加载器版本列表里取出当前 MC 版本可用的组件版本，最新的在最前，并带上说明文字
	public static List<ComponentVersion> ComponentVersionEntries(McComponentType Type, string VanillaName, int JavaMajor = 0)
	{
		List<ComponentVersion> result = new List<ComponentVersion>();
		try
		{
			string vanilla = (VanillaName ?? "").Replace("∞", "infinite").Replace("Combat Test 7c", "1.16_combat-3");
			if (Type == McComponentType.Fabric && ModDownload.DlFabricVersionLoader.State == ModBase.LoadState.Finished && Operators.CompareString(ModDownload.DlFabricVersionLoader.Input, vanilla, TextCompare: false) == 0 && ModDownload.DlFabricVersionLoader.Output != null)
			{
				// 2.14 兼容性检测：loader 自带的 ASM 读不动当前 MC 的 class 文件（Unsupported class file major version 69）就不提供
				int maxMajor = 44 + JavaMajor;
				List<ComponentVersion> fabricVersions = new List<ComponentVersion>();
				// Fabric 官网只给「当前最新稳定版」打 stable，历史版本即使当年是正式版现在也是 false，
				// 所以不能直接拿 stable 当「是不是测试版」，要用版本号和稳定版比：比稳定版新才算测试版，旧的就是旧版
				Version stableVersion = null;
				foreach (ModDownload.DlFabricVersionEntry entry0 in ModDownload.DlFabricVersionLoader.Output)
				{
					if (!entry0.IsBeta && stableVersion == null && !string.IsNullOrWhiteSpace(entry0.VersionName))
					{
						stableVersion = VersionParse(entry0.VersionName);
					}
				}
				foreach (ModDownload.DlFabricVersionEntry entry2 in ModDownload.DlFabricVersionLoader.Output)
				{
					if (string.IsNullOrWhiteSpace(entry2.VersionName) || (maxMajor > 44 && entry2.MaxClassMajor > 0 && entry2.MaxClassMajor < maxMajor))
					{
						continue;
					}
					string info2;
					if (!entry2.IsBeta)
					{
						info2 = "正式版";
					}
					else if (stableVersion != null && VersionParse(entry2.VersionName).CompareTo(stableVersion) > 0)
					{
						info2 = "测试版";
					}
					else
					{
						info2 = "旧版";
					}
					fabricVersions.Add(new ComponentVersion
					{
						Version = entry2.VersionName,
						Info = info2
					});
				}
				fabricVersions = fabricVersions.OrderByDescending((ComponentVersion i) => VersionParse(i.Version)).ToList();
				if (fabricVersions.Count > 0)
				{
					fabricVersions[0].Info = ((fabricVersions[0].Info == "正式版") ? "最新版，正式版" : ("最新版，" + fabricVersions[0].Info));
				}
				Logger.Info("[组件版本] Fabric 兼容性过滤 Java=" + JavaMajor + " 可用=" + fabricVersions.Count + " 当前稳定版=" + ((stableVersion == null) ? "无" : stableVersion.ToString()), (LogBehavior)0, "PageDownloadInstall");
				result = fabricVersions;
			}
			else if (Type == McComponentType.NeoForge && ModDownload.DlNeoForgeListLoader.State == ModBase.LoadState.Finished && ModDownload.DlNeoForgeListLoader.Output.Value != null)
			{
				List<ModDownload.DlNeoForgeListEntry> entries = ModDownload.DlNeoForgeListLoader.Output.Value.Where((ModDownload.DlNeoForgeListEntry v) => Operators.CompareString(v.Inherit, vanilla, TextCompare: false) == 0).OrderByDescending((ModDownload.DlNeoForgeListEntry v) => v.Version).ToList();
				bool firstStable = true;
				bool firstBeta = true;
				foreach (ModDownload.DlNeoForgeListEntry entry2 in entries)
				{
					string info = entry2.IsBeta ? (firstBeta ? "最新版，测试版" : "") : (firstStable ? "最新稳定版" : "");
					firstStable = false;
					if (entry2.IsBeta)
					{
						firstBeta = false;
					}
					result.Add(new ComponentVersion
					{
						Version = entry2.VersionName,
						Info = info
					});
				}
			}
			else if (Type == McComponentType.Forge && ModDownload.DlForgeVersionLoader.State == ModBase.LoadState.Finished && Operators.CompareString(ModDownload.DlForgeVersionLoader.Input, vanilla, TextCompare: false) == 0 && ModDownload.DlForgeVersionLoader.Output != null)
			{
				// 2.14 语义：DlForgeListLoader 给的只是「哪些 MC 版本有 Forge」，具体的 Forge 版本要按 MC 版本单独取（DlForgeVersionLoader）
				// 与上游一致：universal / client 包无法自动安装，不进候选列表；同一版本只保留一条
				List<ModDownload.DlForgeVersionEntry> entries = ModDownload.DlForgeVersionLoader.Output
					.Where((ModDownload.DlForgeVersionEntry v) => Operators.CompareString(v.Inherit, vanilla, TextCompare: false) == 0 && Operators.CompareString(v.Category, "universal", TextCompare: false) != 0 && Operators.CompareString(v.Category, "client", TextCompare: false) != 0 && !string.IsNullOrWhiteSpace(v.VersionName))
					.OrderByDescending((ModDownload.DlForgeVersionEntry v) => v.Version)
					.GroupBy((ModDownload.DlForgeVersionEntry v) => v.FileVersion ?? v.VersionName)
					.Select((IGrouping<string, ModDownload.DlForgeVersionEntry> g) => g.First())
					.ToList();
				bool first = true;
				foreach (ModDownload.DlForgeVersionEntry entry3 in entries)
				{
					// 与下载页一致：推荐版单独标出，其余按发布时间标注
					string info = (entry3.IsRecommended ? "推荐版" : (first ? "最新版" : ""));
					first = false;
					if (!string.IsNullOrWhiteSpace(entry3.ReleaseTime))
					{
						info = ((info == "") ? ("发布于 " + entry3.ReleaseTime) : (info + "，发布于 " + entry3.ReleaseTime));
					}
					result.Add(new ComponentVersion
					{
						Version = entry3.VersionName,
						Info = info
					});
				}
			}
			else if (Type == McComponentType.OptiFine && ModDownload.DlOptiFineListLoader.State == ModBase.LoadState.Finished && ModDownload.DlOptiFineListLoader.Output.Value != null)
			{
				bool firstOptifine = true;
				foreach (ModDownload.DlOptiFineListEntry entry4 in ModDownload.DlOptiFineListLoader.Output.Value.Where((ModDownload.DlOptiFineListEntry v) => Operators.CompareString(v.Inherit, vanilla, TextCompare: false) == 0 && !v.IsPreview))
				{
					string info = firstOptifine ? "最新版" : "";
					firstOptifine = false;
					if (!string.IsNullOrWhiteSpace(entry4.ReleaseTime))
					{
						info = ((info == "") ? ("发布于 " + entry4.ReleaseTime) : (info + "，发布于 " + entry4.ReleaseTime));
					}
					result.Add(new ComponentVersion
					{
						Version = entry4.DisplayName,
						Info = info
					});
				}
			}
			else if (Type == McComponentType.LiteLoader && ModDownload.DlLiteLoaderListLoader.State == ModBase.LoadState.Finished && ModDownload.DlLiteLoaderListLoader.Output.Value != null)
			{
				foreach (ModDownload.DlLiteLoaderListEntry entry5 in ModDownload.DlLiteLoaderListLoader.Output.Value.Where((ModDownload.DlLiteLoaderListEntry v) => Operators.CompareString(v.Inherit, vanilla, TextCompare: false) == 0))
				{
					result.Add(new ComponentVersion
					{
						// LiteLoader 就是按 MC 版本发布的，标题与下载页一致显示 MC 版本
						Version = entry5.Inherit,
						Info = (entry5.IsPreview ? "测试版" : "稳定版") + (string.IsNullOrWhiteSpace(entry5.ReleaseTime) ? "" : ("，发布于 " + entry5.ReleaseTime))
					});
				}
			}
		}
		catch (Exception ex)
		{
			Logger.Error(ex, "组件版本列表解析失败（Type=" + Type + ", Vanilla=" + VanillaName + "）", (LogBehavior)0, "PageDownloadInstall");
			return result;
		}
		Logger.Info($"[组件版本] 类型={Type} 目标MC={VanillaName} 取到={result.Count}", (LogBehavior)0, "PageDownloadInstall");
		return result;
	}

	// 2.14 特性：组件版本号本身，供安装与默认推荐用
	public static List<string> ComponentVersions(McComponentType Type, string VanillaName)
	{
		return ComponentVersionEntries(Type, VanillaName).Select((ComponentVersion v) => v.Version).ToList();
	}

		// 2.14 特性：按下载页那种列表样式生成组件版本列表（图标 + 版本号 + 发布时间），分段展开，一次只往后加载 10 个
		public static StackPanel BuildComponentVersionList(McComponentType Type, List<ComponentVersion> Entries, string InstalledVersion, MyListItem.ClickEventHandler OnClick)
		{
			StackPanel stack = new StackPanel();
			List<ComponentVersion> entries = Entries ?? new List<ComponentVersion>();
			int shown = Math.Min(entries.Count, 2);
			for (int i = 0; i < shown; i++)
			{
				MyListItem firstItem = BuildComponentVersionItem(Type, entries[i], InstalledVersion, OnClick, i);
				stack.Children.Add(firstItem);
				// 入场动画：淡入并依次出现
				AnimateComponentItem(firstItem, 42.0, i * 40, GrowHeight: false);
			}
			if (entries.Count <= shown)
			{
				return stack;
			}
			StackPanel extraPanel = new StackPanel
			{
				Visibility = Visibility.Collapsed
			};
			MyListItem toggle = null;
			// 分段展开：每次点击只往后多创建 10 个条目，避免一次创建上百个控件造成卡顿；收起后再点只是重新展开，不会重复往后加载
			int loaded = 0;
			bool collapsed = false;
			bool panelShownOnce = false;
			toggle = new MyListItem
			{
				Title = "展开全部 " + entries.Count + " 个版本",
				Info = "每次展开 10 个",
				SnapsToDevicePixels = true,
				Height = 42.0,
				Type = MyListItem.CheckType.Clickable
			};
			toggle.Click += delegate
			{
				if (loaded >= entries.Count - shown)
				{
					// 全部加载完了才允许收起，收起后再点只重新展开，不会再往后加载
					collapsed = !collapsed;
					if (collapsed)
					{
						AnimatePanelHide(extraPanel);
					}
					else
					{
						extraPanel.Visibility = Visibility.Visible;
						AnimatePanelShow(extraPanel);
					}
					toggle.Title = (collapsed ? ("展开全部 " + entries.Count + " 个版本") : "收起版本列表");
					toggle.Info = "共 " + entries.Count + " 个版本";
					return;
				}
				// 还有没显示的版本：每次点击只往后多创建 10 个条目
				int target = Math.Min(loaded + 10, entries.Count - shown);
				for (int k = loaded; k < target; k++)
				{
					MyListItem pageItem = BuildComponentVersionItem(Type, entries[shown + k], InstalledVersion, OnClick, shown + k);
					extraPanel.Children.Add(pageItem);
					// 新加载的条目依次淡入并把高度撑开
					AnimateComponentItem(pageItem, 42.0, (k - loaded) * 30, GrowHeight: true);
				}
				loaded = target;
				extraPanel.Visibility = Visibility.Visible;
				if (!panelShownOnce)
				{
					// 首次展开时整个面板淡入，后续追加只让新条目自己淡入，避免整面板闪烁
					panelShownOnce = true;
					AnimatePanelShow(extraPanel);
				}
				collapsed = false;
				bool allLoaded = loaded >= entries.Count - shown;
				toggle.Title = (allLoaded ? "收起版本列表" : "继续显示 10 个版本");
				toggle.Info = (allLoaded ? ("共 " + entries.Count + " 个版本") : ("已显示 " + (shown + loaded) + " / " + entries.Count));
				Logger.Info("[组件版本] 展开列表 " + Type + " 已显示=" + (shown + loaded) + "/" + entries.Count, (LogBehavior)0, "PageDownloadInstall");
			};
			stack.Children.Add(extraPanel);
			stack.Children.Add(toggle);
			// 「展开全部 N 个版本」也做入场动画
			AnimateComponentItem(toggle, 42.0, 80, GrowHeight: false);
			return stack;
		}

	private static MyListItem BuildComponentVersionItem(McComponentType Type, ComponentVersion Entry, string InstalledVersion, MyListItem.ClickEventHandler OnClick, int Index)
	{
		string info = Entry.Info ?? "";
		if (!string.IsNullOrWhiteSpace(InstalledVersion) && Operators.CompareString(InstalledVersion, Entry.Version, TextCompare: false) == 0)
		{
			info = ((info == "") ? "当前使用" : (info + "，当前使用"));
		}
		MyListItem item = new MyListItem
		{
			Title = Entry.Version,
			Info = info,
			// 与下载页的加载器版本列表一致，用对应加载器的方块图标
			Logo = ComponentLogo(Type),
			SnapsToDevicePixels = true,
			Height = 42.0,
			Type = MyListItem.CheckType.Clickable,
			Tag = Entry.Version
		};
		item.Click += OnClick;
		return item;
	}

	// 2.14 特性：条目入场动画（只做淡入；高度动画每帧都会触发整页布局，条目一多就掉帧，所以不用）
	private static void AnimateComponentItem(FrameworkElement Item, double TargetHeight, int Delay, bool GrowHeight)
	{
		try
		{
			Item.Opacity = 0.0;
			ModAnimation.AniStart(ModAnimation.AaOpacity(Item, 1.0, 180, Delay, ModAnimation.EaseOutWeak), "组件版本条目 " + Item.GetHashCode(), RefreshTime: true);
		}
		catch (Exception ex)
		{
			Logger.Warn(ex, "组件版本条目入场动画失败", (LogBehavior)0, "PageDownloadInstall");
			Item.Opacity = 1.0;
			Item.Height = TargetHeight;
		}
	}

	// 2.14 特性：折叠面板淡入
	private static void AnimatePanelShow(FrameworkElement Panel)
	{
		try
		{
			Panel.Opacity = 0.0;
			ModAnimation.AniStart(ModAnimation.AaOpacity(Panel, 1.0, 180, 0, ModAnimation.EaseOutWeak), "组件版本面板 " + Panel.GetHashCode(), RefreshTime: true);
		}
		catch (Exception ex)
		{
			Logger.Warn(ex, "组件版本面板动画失败", (LogBehavior)0, "PageDownloadInstall");
			Panel.Opacity = 1.0;
		}
	}

	// 2.14 特性：折叠面板淡出后再真正隐藏
	private static void AnimatePanelHide(FrameworkElement Panel)
	{
		try
		{
			ModAnimation.AniStart(new ModAnimation.AniData[2]
			{
				ModAnimation.AaOpacity(Panel, 0.0 - Panel.Opacity, 150),
				ModAnimation.AaCode(delegate
				{
					Panel.Visibility = Visibility.Collapsed;
					Panel.Opacity = 1.0;
				}, 0, After: true)
			}, "组件版本面板 " + Panel.GetHashCode(), RefreshTime: true);
		}
		catch (Exception ex)
		{
			Logger.Warn(ex, "组件版本面板动画失败", (LogBehavior)0, "PageDownloadInstall");
			Panel.Visibility = Visibility.Collapsed;
			Panel.Opacity = 1.0;
		}
	}

	// 空字符串、"未知版本" 一律归一为 null，避免被当成需要安装的组件
	private static string Normalize(string Version)
	{
		if (string.IsNullOrWhiteSpace(Version) || Operators.CompareString(Version, "未知版本", TextCompare: false) == 0)
		{
			return null;
		}
		return Version;
	}

	// 2.14 语义：移除组件不是改 json，而是以去掉该组件后的组件集合重新安装一次（上游 PageDownloadModify.vb:73/84/274）
	public static bool RemoveComponent(ModMinecraft.McInstance Instance, McComponentType Type, out string Error)
	{
		McComponentInfo info = GetInfo(Type);
		if (info == null)
		{
			Error = "未知的组件类型";
		return false;
		}
		// 目标版本传 null，即该组件在重建时不再参与合并
		if (!Install(Instance, new McComponentType?(Type), null, out Error))
		{
			return false;
		}
		// 移除 Fabric 加载器后，依赖它的 Fabric API 已经没有意义，顺手把 mods 里的 fabric-api 一起删掉
		if (Type == McComponentType.Fabric)
		{
			RemoveFabricApiMods(Instance);
		}
		ModMain.Hint($"已开始从版本 {Instance.Name} 移除 {info.Name}，进度见下载管理", ModMain.HintType.Green);
		return true;
	}

	// 删除该实例 mods 下的 fabric-api jar（版本隔离时在实例目录，否则在 .minecraft 根目录），并提示删了几个
	private static void RemoveFabricApiMods(ModMinecraft.McInstance Instance)
	{
		try
		{
			List<string> folders = new List<string>
			{
				Instance.PathVersion + "mods\\",
				Instance.PathIndie + "mods\\"
			};
			int removed = 0;
			List<string> names = new List<string>();
			foreach (string folder in folders.Distinct(StringComparer.OrdinalIgnoreCase))
			{
				if (!System.IO.Directory.Exists(folder))
				{
					continue;
				}
				foreach (string file in System.IO.Directory.GetFiles(folder, "*.jar", System.IO.SearchOption.TopDirectoryOnly))
				{
					string name = System.IO.Path.GetFileName(file);
					// fabric-api 的发布名形如 fabric-api-0.165.0+26.3.jar，老版本还有 fabric-api-xxx.jar，统一按文件名前缀判断
					if (!StringExtensions.StartsWithF(name, "fabric-api", false) && !StringExtensions.ContainsIgnoreCase(name, "fabric-api"))
					{
						continue;
					}
					try
					{
						System.IO.File.Delete(file);
						removed++;
						names.Add(name);
					}
					catch (Exception ex)
					{
						Logger.Warn(ex, "删除 Fabric API 失败：" + file, (LogBehavior)1, "PCL\\ModVersionComponent.cs");
					}
				}
			}
			if (removed > 0)
			{
				Logger.Info($"[组件移除] 已删除 {removed} 个 Fabric API：{string.Join("，", names)}", (LogBehavior)0, "PageDownloadInstall");
				ModMain.Hint($"已同时删除 {removed} 个 Fabric API（{string.Join("，", names)}）", ModMain.HintType.Green);
			}
			else
			{
				// 老版 Fabric API 是内嵌进版本 json 的，只在提示里说明一下，不算失败
				Logger.Info("[组件移除] 未找到独立的 Fabric API 文件", (LogBehavior)0, "PageDownloadInstall");
			}
		}
		catch (Exception ex2)
		{
			Logger.Warn(ex2, "清理 Fabric API 时出错", (LogBehavior)1, "PCL\\ModVersionComponent.cs");
		}
	}

	private static bool IsComponentArgument(string Text, McComponentInfo Info)
	{
		if (string.IsNullOrEmpty(Text))
		{
			return false;
		}
		if (IsIn(Text, "tweakClass") || IsIn(Text, "tweakclass"))
		{
			return true;
		}
		return Info.LibraryPrefixes.Any((string Prefix) => IsIn(Text, Prefix));
	}

	private static bool IsIn(string Source, string Target)
	{
		if (Source == null || Target == null)
		{
			return false;
		}
		return Source.IndexOf(Target, StringComparison.OrdinalIgnoreCase) >= 0;
	}
}
