using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using CrystalNyaCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PCL;

internal static class AccountSessions
{
	internal sealed class Session
	{
		internal string Id { get; }
		internal string Provider { get; }
		internal Dictionary<string, string> Values { get; }
		internal string Name => Values.TryGetValue("Name", out string name) && name.Length > 0 ? name : Id;
		internal bool IsLegacy => IsLegacyId(Id);
		internal string Get(string key) => Values.TryGetValue(key, out string value) ? value : "";

		internal Session(string id, string provider, Dictionary<string, string> values)
		{
			Id = id;
			Provider = provider;
			Values = values;
		}
	}

	private static readonly object Sync = new();
	private static readonly ConcurrentDictionary<string, object> MicrosoftSessionLocks = new(StringComparer.OrdinalIgnoreCase);
	private static readonly Dictionary<string, string> ResolvedLegacyIds = new(StringComparer.OrdinalIgnoreCase);
	private static readonly string[] Providers = { "Ms", "Nide", "Auth" };
	private static readonly string[] MicrosoftFields = { "Name", "OAuthRefresh", "Access", "ProfileJson", "Expires" };
	private static readonly string[] ServerFields = { "Name", "Access", "Client", "Username", "Pass" };
	private static readonly Dictionary<string, Session> Active = new();
	private static readonly Regex ValidId = new(@"\A(?:[a-f0-9]{32}|legacy-[a-z0-9_]{1,16})\z",
		RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
	private const int MaxBackupEntries = 1024;
	private const int MaxSessionBytes = 512 * 1024;
	private const int MaxBackupBytes = 32 * 1024 * 1024;
	private static readonly UTF8Encoding BackupEncoding = new(false, true);
	private static bool _initialized;
	private static Task<bool> _legacyMigration;
	internal static string DirectoryPath => Path.Combine(Paths.Base, "PCL", "Session");

	internal static void Initialize()
	{
		lock (Sync)
		{
			if (_initialized) return;
			try
			{
				MigrateSetup();
				foreach (string provider in Providers)
				{
					string id = ModBase.ReadIni("Setup", "ActiveSession." + provider);
					if (ValidId.IsMatch(id))
					{
						Session session = ReadForList(id).FirstOrDefault(item => item.Provider == provider);
						if (session != null)
						{
							// Older builds only recorded the server for the currently signed-in account.
							if (provider != "Ms" && session.Get("Server").Length == 0 &&
							    ReadPreviousServer(provider) is string server && server.Length > 0)
							{
								session.Values["Server"] = server;
								Write(session);
							}
							Active[provider] = session;
						}
					}
				}
				_initialized = true;
			}
			catch (Exception)
			{
				Logger.Warn("无法迁移或读取账号会话。原有登录设置会保留，请检查 Session 文件夹后重启。");
			}
		}
	}

	private static string Prefix(string provider) => provider == "Ms" ? "CacheMsV2" : "Cache" + provider;
	private static string[] Fields(string provider) => provider == "Ms" ? MicrosoftFields : ServerFields;
	internal static bool IsLegacyId(string id) => id?.StartsWith("legacy-", StringComparison.OrdinalIgnoreCase) == true;
	internal static object MicrosoftSessionLock(string id) => MicrosoftSessionLocks.GetOrAdd(ResolveId(id, "Ms"), _ => new object());

	internal static string ResolveId(string id, string provider)
	{
		lock (Sync)
			return provider == "Ms" && IsLegacyId(id) && ResolvedLegacyIds.TryGetValue(id, out string uuid) ? uuid : id;
	}

	internal static Session GetActive(string provider)
	{
		lock (Sync) return Active.TryGetValue(provider, out Session session) ? session : null;
	}

	internal static ModLaunch.McLoginMs MicrosoftInput(Session session) => new()
	{
		SessionId = session.Id, UserName = session.Name, OAuthRefreshToken = session.Get("OAuthRefresh"),
		Uuid = session.IsLegacy ? "" : session.Id, AccessToken = session.Get("Access"), ProfileJson = session.Get("ProfileJson")
	};

	internal static bool SameServer(string first, string second)
	{
		return Uri.TryCreate(first?.TrimEnd('/'), UriKind.Absolute, out Uri left) &&
		       Uri.TryCreate(second?.TrimEnd('/'), UriKind.Absolute, out Uri right) &&
		       (left.Scheme == Uri.UriSchemeHttps || left.Scheme == Uri.UriSchemeHttp) &&
		       left.UserInfo.Length == 0 && left.Query.Length == 0 && left.Fragment.Length == 0 && left.Equals(right);
	}

	internal static string CurrentServer(string provider)
	{
		var version = ModMinecraft.McInstanceSelected;
		string server = provider == "Nide"
			? (version == null ? Settings.Get<string>("CacheNideServer") : Settings.Get<string>("VersionServerNide", version))
			: (version == null ? Settings.Get<string>("CacheAuthServerServer") : Settings.Get<string>("VersionServerAuthServer", version));
		return ServerUrl(provider, server);
	}

	internal static bool CanUseActiveServer(string provider, string url)
	{
		var current = GetActive(provider);
		return current == null || SameServer(current.Get("Server"), url);
	}

	private static string ReadPreviousServer(string provider)
	{
		string server = ModBase.ReadIni("Setup", provider == "Auth" ? "CacheAuthServerServer" : "CacheNideServer");
		return string.IsNullOrWhiteSpace(server) ? "" : ServerUrl(provider, server);
	}

	private static string ServerUrl(string provider, string server) =>
		(provider == "Nide" ? "https://auth.mc-user.com:233/" + server.Trim('/') : server.TrimEnd('/')) + "/authserver";

	private static bool TryKey(string key, out string provider, out string field)
	{
		foreach (string current in Providers)
		{
			string prefix = Prefix(current);
			if (!key.StartsWith(prefix, StringComparison.Ordinal)) continue;
			string suffix = key.Substring(prefix.Length);
			if (suffix != "Uuid" && !Fields(current).Contains(suffix)) break;
			provider = current;
			field = suffix;
			return true;
		}
		provider = field = null;
		return false;
	}

	internal static bool TryGetSetting(string key, out object value)
	{
		value = null;
		if (!TryKey(key, out string provider, out string field)) return false;
		lock (Sync)
		{
			if (!_initialized) return false;
			Active.TryGetValue(provider, out Session session);
			string text = field == "Uuid" ? (session != null && !session.IsLegacy ? session.Id : "") : (session?.Get(field) ?? "");
			value = field == "Expires" ? (object)(long.TryParse(text, out long expires) ? expires : 0L) : text;
			return true;
		}
	}

	internal static bool TrySetSetting(string key, object value)
	{
		if (!TryKey(key, out string provider, out string field)) return false;
		lock (Sync)
		{
			if (!_initialized) return false;
			if (!Active.TryGetValue(provider, out Session session)) return true;
			string text = Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
			if (text.Length == 0 && (field == "Access" && provider != "Ms" || field == "OAuthRefresh"))
			{
				SetActive(provider, null);
			}
			else if (field != "Uuid" && session.Get(field) != text)
			{
				var values = new Dictionary<string, string>(session.Values) { [field] = text };
				var updated = new Session(session.Id, provider, values);
				Write(updated);
				Active[provider] = updated;
			}
			return true;
		}
	}

	internal static void SaveMicrosoft(string id, string name, string refresh, string access, string profile, long expires, Session legacy)
	{
		var session = new Session(NormalizeUuid(id), "Ms", new Dictionary<string, string>
		{
			["Name"] = name, ["OAuthRefresh"] = refresh, ["Access"] = access,
			["ProfileJson"] = profile, ["Expires"] = expires.ToString(CultureInfo.InvariantCulture)
		});
		lock (Sync)
		{
			Write(session);
			SetActive("Ms", session);
			if (legacy?.IsLegacy == true)
				RetireLegacy(legacy.Id, session.Id);
		}
	}

	internal static Session RequireMicrosoftAppearanceSession(Session expected)
	{
		lock (Sync)
		{
			var current = Get(expected.Id, "Ms");
			if (current == null || current.Get("OAuthRefresh") != expected.Get("OAuthRefresh") ||
			    current.Get("Access") != expected.Get("Access"))
				throw new InvalidOperationException("$该账号的会话已变更或被删除，请重新打开编辑菜单。");
			return current;
		}
	}

	internal static Session SaveMicrosoftAppearance(Session expected, string profileId, string profileName, string profile,
		string refresh = null, string access = null, long? expires = null)
	{
		if (!Guid.TryParse(expected.Id, out Guid expectedId) ||
		    !Guid.TryParse(profileId, out Guid actualId) || expectedId != actualId)
			throw new InvalidOperationException("$微软返回的玩家与选中的账号不一致。");

		lock (Sync)
		{
			var current = RequireMicrosoftAppearanceSession(expected);
			var values = new Dictionary<string, string>(current.Values) { ["ProfileJson"] = profile };
			if (!string.IsNullOrWhiteSpace(profileName)) values["Name"] = profileName;
			if (refresh != null) values["OAuthRefresh"] = refresh;
			if (access != null) values["Access"] = access;
			if (expires.HasValue) values["Expires"] = expires.Value.ToString(CultureInfo.InvariantCulture);
			if (values.All(value => current.Get(value.Key) == value.Value)) return current;
			var updated = new Session(current.Id, "Ms", values);
			Write(updated);
			if (IsActive(current)) Active["Ms"] = updated;
			return updated;
		}
	}

	internal static void SaveServer(string provider, ModLaunch.McLoginResult result, ModLaunch.McLoginServer input)
	{
		string uuid = NormalizeUuid(result.Uuid);
		if (input.SavedSession != null && !string.Equals(uuid, input.SavedSession.Id, StringComparison.OrdinalIgnoreCase))
			throw new InvalidOperationException("$登录服务返回的玩家与选中的账号不一致。");
		var session = new Session(uuid, provider, new Dictionary<string, string>
		{
			["Name"] = result.Name, ["Access"] = result.AccessToken, ["Client"] = result.ClientToken,
			["Username"] = input.UserName, ["Pass"] = input.Password, ["Server"] = input.BaseUrl
		});
		lock (Sync)
		{
			Write(session);
			if (input.SavedSession != null && !SameServer(input.BaseUrl, CurrentServer(provider)))
				throw new InvalidOperationException("$登录期间切换了游戏版本。请回到对应的登录服务器后再试。");
			SetActive(provider, session);
		}
	}

	private static string NormalizeUuid(string id)
	{
		if (!Guid.TryParse(id, out Guid uuid)) throw new InvalidDataException("登录服务没有返回有效的玩家 UUID。");
		return uuid.ToString("N");
	}

	internal static Task<bool> MigrateLegacyAsync(bool retry = false)
	{
		lock (Sync)
		{
			if (_legacyMigration == null || (retry && _legacyMigration.IsCompleted))
				_legacyMigration = Task.Run(MigrateLegacy);
			return _legacyMigration;
		}
	}

	private static bool MigrateLegacy()
	{
		bool changed = false;
		try
		{
			foreach (Session pending in List().Where(session => session.IsLegacy && session.Provider == "Ms"))
			{
				try
				{
					lock (MicrosoftSessionLock(pending.Id))
					{
						Session current = Get(pending.Id, "Ms");
						if (current?.IsLegacy == true && current.Get("OAuthRefresh").Length > 0)
							changed |= ModLaunch.MigrateMicrosoftSession(current);
					}
				}
				catch (Exception)
				{
					Logger.Warn($"暂未能转换旧版账号会话 {pending.Id}.ini。");
				}
			}
		}
		catch (Exception)
		{
			Logger.Warn("无法扫描待转换的旧版账号会话。");
		}
		return changed;
	}

	internal static Session UpdateLegacyRefresh(Session session, string refresh)
	{
		lock (Sync)
		{
			Session current = Get(session.Id, "Ms");
			if (current?.IsLegacy != true || current.Get("OAuthRefresh") != session.Get("OAuthRefresh")) return null;
			if (refresh.Length == 0 || refresh == current.Get("OAuthRefresh")) return current;

			var updated = new Session(current.Id, "Ms", new Dictionary<string, string>(current.Values) { ["OAuthRefresh"] = refresh });
			Write(updated);
			if (IsActive(current)) Active["Ms"] = updated;
			return updated;
		}
	}

	internal static bool ConvertLegacy(Session legacy, string uuid, string name, string profile)
	{
		string id = NormalizeUuid(uuid);
		lock (Sync)
		{
			Session current = Get(legacy.Id, "Ms");
			if (current?.IsLegacy != true || current.Get("OAuthRefresh") != legacy.Get("OAuthRefresh")) return false;
			Session existing = Get(id, "Ms");
			var values = existing != null ? new Dictionary<string, string>(existing.Values) : new Dictionary<string, string>();
			values["Name"] = name;
			values["ProfileJson"] = profile;
			values["OAuthRefresh"] = current.Get("OAuthRefresh");
			var upgraded = new Session(id, "Ms", values);
			Write(upgraded);
			if (IsActive(current)) SetActive("Ms", upgraded);
			else if (IsActive(upgraded)) Active["Ms"] = upgraded;
			RetireLegacy(current.Id, id);
			return true;
		}
	}

	private static void RetireLegacy(string oldId, string uuid)
	{
		ResolvedLegacyIds[oldId] = uuid;
		try { Remove(oldId, "Ms"); }
		catch (IOException) { Logger.Warn($"旧版会话已转换，暂无法移除 {oldId}.ini。"); }
		catch (UnauthorizedAccessException) { Logger.Warn($"旧版会话已转换，暂无法移除 {oldId}.ini。"); }
	}

	private static void SetActive(string provider, Session session)
	{
		ModBase.WriteIni("Setup", "ActiveSession." + provider, session?.Id ?? "");
		if (session == null) Active.Remove(provider);
		else Active[provider] = session;
	}

	internal static bool IsActive(Session session)
	{
		lock (Sync)
			return Active.TryGetValue(session.Provider, out Session active) &&
			       string.Equals(active.Id, ResolveId(session.Id, session.Provider), StringComparison.OrdinalIgnoreCase);
	}

	internal static IReadOnlyList<Session> List()
	{
		lock (Sync)
		{
			if (!Directory.Exists(DirectoryPath)) return Array.Empty<Session>();
			return Directory.EnumerateFiles(DirectoryPath, "*.ini")
				.Select(Path.GetFileNameWithoutExtension).Where(id => ValidId.IsMatch(id))
				.SelectMany(ReadForList).Where(session => ResolveId(session.Id, session.Provider) == session.Id)
				.OrderBy(session => session.Name, StringComparer.CurrentCultureIgnoreCase).ToArray();
		}
	}

	internal static Session Get(string id, string provider)
	{
		lock (Sync)
			return Read(ResolveId(id, provider)).FirstOrDefault(session => session.Provider == provider);
	}

	internal static bool Delete(string id, string provider)
	{
		lock (Sync)
		{
			id = ResolveId(id, provider);
			if (provider == "Ms")
			{
				foreach (var alias in ResolvedLegacyIds.Where(entry => string.Equals(entry.Value, id, StringComparison.OrdinalIgnoreCase)))
					Remove(alias.Key, provider);
			}
			Remove(id, provider);
			if (!Active.TryGetValue(provider, out Session session) || !string.Equals(session.Id, id, StringComparison.OrdinalIgnoreCase))
				return false;
			SetActive(provider, null);
			return true;
		}
	}

	internal static void ExportZip(IEnumerable<Session> sessions, string destination)
	{
		string fullPath = Path.GetFullPath(destination);
		if (!string.Equals(Path.GetExtension(fullPath), ".zip", StringComparison.OrdinalIgnoreCase))
			throw new IOException("请使用 .zip 扩展名导出会话。");
		string managed = Path.GetFullPath(DirectoryPath).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
		if (fullPath.StartsWith(managed, StringComparison.OrdinalIgnoreCase))
			throw new IOException("请选择其他位置导出会话。");

		IGrouping<string, Session>[] groups;
		lock (Sync)
		{
			groups = sessions.Select(session => Get(session.Id, session.Provider) ?? throw new IOException("会话已被删除。"))
				.GroupBy(session => session.Id, StringComparer.OrdinalIgnoreCase).ToArray();
		}
		if (groups.Length == 0 || groups.Length > MaxBackupEntries)
			throw new InvalidDataException("备份中的会话数量无效或超出限制。");

		WriteAtomic(fullPath, output =>
		{
			using var archive = new ZipArchive(output, ZipArchiveMode.Create, leaveOpen: true);
			int totalBytes = 0;
			foreach (var group in groups)
			{
				var selected = group.GroupBy(session => session.Provider).Select(provider => provider.First()).ToArray();
				ValidateBackupSessions(selected);
				byte[] data = BackupEncoding.GetBytes(Serialize(selected));
				if (data.Length > MaxSessionBytes || data.Length > MaxBackupBytes - totalBytes)
					throw new InvalidDataException("会话数据超过备份大小限制。");
				totalBytes += data.Length;

				using Stream entry = archive.CreateEntry(group.Key + ".ini", CompressionLevel.Optimal).Open();
				entry.Write(data, 0, data.Length);
			}
		});
	}

	internal static (int Imported, int Skipped, int Failed) ImportBackup(string source)
	{
		// Validate the whole backup before changing any local session files.
		var entries = ReadBackup(source);
		int imported = 0, skipped = 0, failed = 0;
		lock (Sync)
		{
			Directory.CreateDirectory(DirectoryPath);
			foreach (var entry in entries)
			{
				string id = entry[0].Id;
				int pending = entry.Length;
				try
				{
					var existing = Read(id);
					var additions = entry.Where(session => !existing.Any(saved => saved.Provider == session.Provider) &&
						(!session.IsLegacy || Get(id, session.Provider) == null)).ToArray();
					pending = additions.Length;
					skipped += entry.Length - pending;
					if (pending == 0) continue;

					WriteAtomic(Path.Combine(DirectoryPath, id + ".ini"), Serialize(existing.Concat(additions)));
					if (IsLegacyId(id)) ResolvedLegacyIds.Remove(id);
					imported += pending;
				}
				catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
				{
					failed += pending;
				}
			}
		}
		return (imported, skipped, failed);
	}

	private static List<Session[]> ReadBackup(string source)
	{
		using var input = File.OpenRead(source);
		string extension = Path.GetExtension(source);
		if (string.Equals(extension, ".ini", StringComparison.OrdinalIgnoreCase))
			return new List<Session[]> { ReadBackupEntry(Path.GetFileName(source), input, input.Length, out _) };
		if (!string.Equals(extension, ".zip", StringComparison.OrdinalIgnoreCase) ||
		    input.Length > MaxBackupBytes + 1024 * 1024)
			throw new InvalidDataException("文件不是有效的会话备份，或超过大小限制。");

		using var archive = new ZipArchive(input, ZipArchiveMode.Read);
		if (archive.Entries.Count == 0 || archive.Entries.Count > MaxBackupEntries)
			throw new InvalidDataException("备份中的会话数量无效或超出限制。");
		var entries = new List<Session[]>(archive.Entries.Count);
		var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		int totalBytes = 0;
		foreach (var entry in archive.Entries)
		{
			if (entry.Length > MaxBackupBytes - totalBytes)
				throw new InvalidDataException("会话数据超过备份大小限制。");
			using Stream data = entry.Open();
			var sessions = ReadBackupEntry(entry.FullName, data, entry.Length, out int entryBytes);
			if (!ids.Add(sessions[0].Id)) throw new InvalidDataException("备份包含重复的会话文件。");
			entries.Add(sessions);
			totalBytes += entryBytes;
		}
		return entries;
	}

	private static Session[] ReadBackupEntry(string fileName, Stream input, long length, out int entryBytes)
	{
		string id = fileName.EndsWith(".ini", StringComparison.OrdinalIgnoreCase) ?
			fileName.Substring(0, fileName.Length - 4).ToLowerInvariant() : "";
		if (!ValidId.IsMatch(id))
			throw new InvalidDataException("备份中的会话文件必须使用有效的本地账号标识命名。");
		if (length == 0 || length > MaxSessionBytes)
			throw new InvalidDataException("会话文件大小无效或超出限制。");

		entryBytes = (int)length;
		var bytes = new byte[entryBytes];
		int offset = 0;
		while (offset < bytes.Length)
		{
			int read = input.Read(bytes, offset, bytes.Length - offset);
			if (read == 0) throw new InvalidDataException("备份中的会话文件不完整。");
			offset += read;
		}
		if (input.ReadByte() != -1) throw new InvalidDataException("备份中的会话文件大小无效。");

		try
		{
			string content = BackupEncoding.GetString(bytes).TrimStart('\uFEFF');
			var sessions = ReadSessions(id, content.Split('\n').Select(line => line.TrimEnd('\r')), fromBackup: true);
			ValidateBackupSessions(sessions);
			return sessions;
		}
		catch (DecoderFallbackException ex)
		{
			throw new InvalidDataException("备份中的会话文件编码无效。", ex);
		}
	}

	private static void ValidateBackupSessions(Session[] sessions)
	{
		if (sessions.Length == 0 ||
		    sessions.Any(session => session.IsLegacy && session.Provider != "Ms" ||
			(session.Provider == "Ms"
				? session.Get("OAuthRefresh").Length == 0 && session.Get("Access").Length == 0
				: session.Get("Access").Length == 0 && (session.Get("Username").Length == 0 || session.Get("Pass").Length == 0))))
		{
			throw new InvalidDataException("备份中的会话缺少有效登录信息。");
		}
	}

	private static void MigrateSetup()
	{
		var oldKeys = new HashSet<string> { "LoginMsJson", "CacheMsV2Migrated" };
		foreach (string provider in Providers)
		{
			string prefix = Prefix(provider);
			string[] fields = Fields(provider).Concat(new[] { "Uuid" }).ToArray();
			foreach (string field in fields) oldKeys.Add(prefix + field);
			if (provider == "Ms")
				foreach (string field in fields) oldKeys.Add("CacheMs" + field);

			var values = fields.ToDictionary(field => field, field => ModBase.ReadIni("Setup", prefix + field));
			if (provider == "Ms" && values["OAuthRefresh"].Length == 0 &&
			    !ModBase.HasIniKey("Setup", "ActiveSession.Ms") &&
			    !string.Equals(ModBase.ReadIni("Setup", "CacheMsV2Migrated"), "True", StringComparison.OrdinalIgnoreCase))
				foreach (string field in fields) values[field] = ModBase.ReadIni("Setup", "CacheMs" + field);
			if (values[provider == "Ms" ? "OAuthRefresh" : "Access"].Length == 0) continue;

			string id = Guid.TryParse(values["Uuid"], out Guid uuid) ? uuid.ToString("N") :
				(provider == "Ms" ? "legacy-" + values["Name"].ToLowerInvariant() : "");
			if (!ValidId.IsMatch(id)) throw new InvalidDataException("旧会话缺少有效的玩家 ID。");
			values.Remove("Uuid");
			if (provider != "Ms") values["Server"] = ReadPreviousServer(provider);
			var session = Get(id, provider) ?? new Session(id, provider, values);
			Write(session);
			if (!ModBase.HasIniKey("Setup", "ActiveSession." + provider)) SetActive(provider, session);
		}

		string history = ModBase.ReadIni("Setup", "LoginMsJson", "{}");
		JObject savedAccounts;
		try
		{
			savedAccounts = string.IsNullOrWhiteSpace(history) ? new JObject() : JObject.Parse(history);
		}
		catch (JsonException)
		{
			Logger.Warn("旧版微软账号列表格式无效，已保留原始设置。");
			oldKeys.Remove("LoginMsJson");
			savedAccounts = new JObject();
		}
		Session currentMs = GetActive("Ms") ?? Get(ModBase.ReadIni("Setup", "ActiveSession.Ms"), "Ms");
		foreach (JProperty account in savedAccounts.Properties())
		{
			string refresh = account.Value.Type == JTokenType.String ? (string)account.Value : null;
			if (string.IsNullOrWhiteSpace(refresh) || currentMs?.Get("OAuthRefresh") == refresh ||
			    string.Equals(currentMs?.Name, account.Name, StringComparison.OrdinalIgnoreCase)) continue;
			string id = "legacy-" + account.Name.ToLowerInvariant();
			if (!ValidId.IsMatch(id)) throw new InvalidDataException("旧会话缺少有效的玩家 ID。");
			if (Get(id, "Ms") == null)
				Write(new Session(id, "Ms", new Dictionary<string, string> { ["Name"] = account.Name, ["OAuthRefresh"] = refresh }));
		}
		if (!oldKeys.Any(key => ModBase.HasIniKey("Setup", key))) return;
		string setup = Path.Combine(Paths.Base, "PCL", "Setup.ini");
		string[] lines = FileUtils.ReadAsLines(setup);
		WriteAtomic(setup, string.Join(Environment.NewLine, lines.Where(line => !oldKeys.Contains(line.Split(':')[0]))) + Environment.NewLine);
		ModBase.IniClearCache("Setup");
	}

	private static Session[] ReadForList(string id)
	{
		try { return Read(id); }
		catch (IOException) { Logger.Warn($"无法读取账号会话文件 {id}.ini。"); }
		catch (UnauthorizedAccessException) { Logger.Warn($"无权读取账号会话文件 {id}.ini。"); }
		return Array.Empty<Session>();
	}

	private static Session[] Read(string id)
	{
		if (string.IsNullOrEmpty(id) || !ValidId.IsMatch(id)) return Array.Empty<Session>();
		string path = Path.Combine(DirectoryPath, id + ".ini");
		if (!File.Exists(path)) return Array.Empty<Session>();
		return ReadSessions(id, File.ReadLines(path), fromBackup: false);
	}

	private static Session[] ReadSessions(string id, IEnumerable<string> lines, bool fromBackup)
	{
		var sessions = new Dictionary<string, Session>();
		Session current = null;
		foreach (string line in lines)
		{
			if (string.IsNullOrWhiteSpace(line)) continue;
			if (line.StartsWith("[") && line.EndsWith("]"))
			{
				string provider = line.Substring(1, line.Length - 2);
				current = Providers.Contains(provider) ? new Session(id, provider, new Dictionary<string, string>()) : null;
				if (fromBackup && (current == null || sessions.ContainsKey(provider)))
					throw new InvalidDataException("备份中的登录方式无效或重复。");
				if (current != null) sessions[provider] = current;
				continue;
			}
			int equals = line.IndexOf('=');
			if (current == null || equals <= 0)
			{
				if (fromBackup) throw new InvalidDataException("备份中的会话文件格式无效。");
				continue;
			}
			string field = line.Substring(0, equals).Trim();
			if (Fields(current.Provider).Contains(field) || (current.Provider != "Ms" && field == "Server"))
			{
				string value = line.Substring(equals + 1).Trim();
				if (fromBackup && (current.Values.ContainsKey(field) || (!value.StartsWith("\"") && value != "null")))
					throw new InvalidDataException("备份中的会话字段无效或重复。");
				try { current.Values[field] = JsonConvert.DeserializeObject<string>(value) ?? ""; }
				catch (JsonException) { throw new InvalidDataException("会话文件格式无效。"); }
			}
			else if (fromBackup)
			{
				throw new InvalidDataException("备份包含未知的会话字段。");
			}
		}
		return sessions.Values.ToArray();
	}

	private static void Write(Session session)
	{
		Directory.CreateDirectory(DirectoryPath);
		string path = Path.Combine(DirectoryPath, session.Id + ".ini");
		WriteAtomic(path, Serialize(Read(session.Id).Where(item => item.Provider != session.Provider).Append(session)));
	}

	private static void Remove(string id, string provider)
	{
		var existing = Read(id);
		var remaining = existing.Where(session => session.Provider != provider).ToArray();
		if (remaining.Length == existing.Length) return;
		string path = Path.Combine(DirectoryPath, id + ".ini");
		if (remaining.Length == 0) File.Delete(path);
		else WriteAtomic(path, Serialize(remaining));
	}

	private static string Serialize(IEnumerable<Session> sessions)
	{
		var text = new StringBuilder();
		foreach (Session session in sessions)
		{
			text.Append('[').Append(session.Provider).AppendLine("]");
			foreach (var pair in session.Values)
				text.Append(pair.Key).Append('=').AppendLine(JsonConvert.SerializeObject(pair.Value, Formatting.None));
			text.AppendLine();
		}
		return text.ToString();
	}

	private static void WriteAtomic(string path, string text) => WriteAtomic(path, output =>
	{
		using var writer = new StreamWriter(output, new UTF8Encoding(false), 1024, leaveOpen: true);
		writer.Write(text);
	});

	private static void WriteAtomic(string path, Action<Stream> write)
	{
		string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
		try
		{
			using (var output = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
				write(output);
			if (File.Exists(path)) File.Replace(temporary, path, null);
			else File.Move(temporary, path);
		}
		finally
		{
			if (File.Exists(temporary)) File.Delete(temporary);
		}
	}
}
