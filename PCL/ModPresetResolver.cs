using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PCLCS;

namespace PCL;

internal static class ModPresetResolver
{
	private static readonly ModLoaders[] SupportedLoaders =
	{
		ModLoaders.Forge, ModLoaders.LiteLoader, ModLoaders.Fabric, ModLoaders.NeoForge
	};

	internal static ResourceVersion Resolve(ModPresetEntry entry, string gameVersion, ModLoaders loaders, bool isQuilt = false)
	{
		string[] loaderNames = SupportedLoaders
			.Where(loader => (loaders & loader) != 0)
			.Select(loader => isQuilt && loader == ModLoaders.Fabric ? "quilt" : loader.ToString().ToLowerInvariant())
			.ToArray();
		if (string.IsNullOrWhiteSpace(gameVersion) || loaderNames.Length == 0)
		{
			return null;
		}

		string projectId = Uri.EscapeDataString(entry.ProjectId);
		return entry.Platform switch
		{
			ResourcePlatforms.Modrinth => ResolveModrinth(projectId, gameVersion, loaderNames),
			ResourcePlatforms.CurseForge => ResolveCurseForge(projectId, gameVersion, loaderNames),
			_ => throw new ArgumentOutOfRangeException(nameof(entry), entry.Platform, "不支持此 Mod 下载平台")
		};
	}

	private static ResourceVersion ResolveModrinth(string projectId, string gameVersion, string[] loaderNames)
	{
		string versionsQuery = Uri.EscapeDataString(JsonConvert.SerializeObject(new[] { gameVersion }));
		string loadersQuery = Uri.EscapeDataString(JsonConvert.SerializeObject(loaderNames));
		string url = $"https://api.modrinth.com/v2/project/{projectId}/version?include_changelog=false&game_versions={versionsQuery}&loaders={loadersQuery}";
		JArray versions = (JArray)ModDownload.DlModRequest(url);
		foreach (JObject version in versions.OfType<JObject>()
			.Where(version => version.Value<string>("version_type") == "release"
				&& version["game_versions"]?.Values<string>().Contains(gameVersion, StringComparer.OrdinalIgnoreCase) == true
				&& version["loaders"]?.Values<string>().Intersect(loaderNames, StringComparer.OrdinalIgnoreCase).Any() == true)
			.OrderByDescending(version => ((DateTime)version["date_published"]).ToUniversalTime()))
		{
			JObject[] files = version["files"]?.OfType<JObject>().ToArray() ?? Array.Empty<JObject>();
			JObject primary = files.FirstOrDefault(file => file.Value<bool?>("primary") == true);
			var candidates = primary == null ? files : new[] { primary };
			JObject selected = candidates.Where(IsModrinthModFile)
				.FirstOrDefault(file => primary != null || MatchesModFileName(file.Value<string>("filename"), loaderNames));
			if (selected == null)
			{
				continue;
			}

			// ResourceVersion reads only the first file.
			version["files"] = new JArray(selected.DeepClone());
			return ResourceVersion.FromPlatformJson(version, ResourceTypes.Mod);
		}
		return null;
	}

	private static bool IsModrinthModFile(JObject file)
	{
		return IsModFileName(file.Value<string>("filename")) && IsDownloadUrl(file.Value<string>("url"))
			&& file.Value<long?>("size") is > 0 and <= int.MaxValue
			&& string.IsNullOrEmpty(file.Value<string>("file_type"));
	}

	private static bool MatchesModFileName(string name, string[] loaderNames)
	{
		// Without a primary file, a release can mix loader builds and auxiliary archives.
		string[] parts = Path.GetFileNameWithoutExtension(name).ToLowerInvariant().Split('-', '_', '.', '+', ' ');
		if (parts.Last() is "sources" or "source" or "src" or "javadoc" or "docs" or "dev")
		{
			return false;
		}
		return !parts.Any(part => part is "forge" or "neoforge" or "fabric" or "quilt" or "liteloader")
			|| parts.Intersect(loaderNames).Any();
	}

	private static ResourceVersion ResolveCurseForge(string projectId, string gameVersion, string[] loaderNames)
	{
		JObject file = GetCurseForgeFiles(projectId, gameVersion)
			.Where(candidate => candidate.Value<int?>("releaseType") == (int)ResourceVersion.ReleaseTypes.Release
				&& candidate.Value<bool?>("isAvailable") != false
				&& candidate.Value<bool?>("isServerPack") != true
				&& candidate.Value<long?>("fileLength") is > 0 and <= int.MaxValue
				&& candidate["gameVersions"]?.Values<string>().Contains(gameVersion, StringComparer.OrdinalIgnoreCase) == true
				&& HasCurseForgeLoader(candidate, loaderNames)
				&& IsModFileName(candidate.Value<string>("fileName"))
				&& (string.IsNullOrEmpty(candidate.Value<string>("downloadUrl")) || IsDownloadUrl(candidate.Value<string>("downloadUrl"))))
			.OrderByDescending(candidate => ((DateTime)candidate["fileDate"]).ToUniversalTime())
			.FirstOrDefault();
		if (file == null)
		{
			return null;
		}

		if (string.IsNullOrEmpty(file.Value<string>("downloadUrl")))
		{
			// Match the existing CDN fallback, including IDs outside the original seven-digit range.
			int fileId = file.Value<int>("id");
			string fileName = Uri.EscapeDataString(file.Value<string>("fileName"));
			file["downloadUrl"] = $"https://edge.forgecdn.net/files/{fileId / 1000}/{fileId % 1000}/{fileName}";
		}
		return ResourceVersion.FromPlatformJson(file, ResourceTypes.Mod);
	}

	private static IEnumerable<JObject> GetCurseForgeFiles(string projectId, string gameVersion)
	{
		const int pageSize = 50;
		string url = $"https://api.curseforge.com/v1/mods/{projectId}/files?gameVersion={Uri.EscapeDataString(gameVersion)}&pageSize={pageSize}";
		for (int index = 0; index < 10000;)
		{
			JToken response = ModDownload.DlModRequest($"{url}&index={index}");
			JArray files = (JArray)response["data"];
			foreach (JObject file in files.OfType<JObject>())
			{
				yield return file;
			}

			index += files.Count;
			if (files.Count == 0 || index >= (response["pagination"]?.Value<int?>("totalCount") ?? index))
			{
				yield break;
			}
		}
	}

	private static bool HasCurseForgeLoader(JObject file, string[] loaderNames)
	{
		IEnumerable<string> tags = file["gameVersions"]?.Values<string>() ?? Enumerable.Empty<string>();
		IEnumerable<string> sortableTags = file["sortableGameVersions"]?.OfType<JObject>()
			.Select(tag => tag.Value<string>("gameVersionName")) ?? Enumerable.Empty<string>();
		return tags.Concat(sortableTags).Intersect(loaderNames, StringComparer.OrdinalIgnoreCase).Any();
	}

	internal static bool IsModFileName(string name)
	{
		if (string.IsNullOrWhiteSpace(name) || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0
			|| Regex.IsMatch(name, @"^(?:CON|PRN|AUX|NUL|CONIN\$|CONOUT\$|(?:COM|LPT)[0-9¹²³]) *\.", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
		{
			return false;
		}
		return name.EndsWith(".jar", StringComparison.OrdinalIgnoreCase)
			|| name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)
			|| name.EndsWith(".litemod", StringComparison.OrdinalIgnoreCase);
	}

	private static bool IsDownloadUrl(string url)
	{
		return Uri.TryCreate(url, UriKind.Absolute, out Uri parsed) && parsed.Scheme == Uri.UriSchemeHttps && !string.IsNullOrEmpty(parsed.Host);
	}
}
