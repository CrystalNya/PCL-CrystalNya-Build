using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using CrystalNyaCore;
using CrystalNyaCore.Wpf;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PCL;

internal static class MicrosoftAccountAppearance
{
	private const string ProfileEndpoint = "https://api.minecraftservices.com/minecraft/profile";

	internal static ContextMenu CreateMenu(FrameworkElement anchor, AccountSessions.Session account, Action<string> skinChanged)
	{
		var menu = new ContextMenu { Placement = PlacementMode.Bottom, PlacementTarget = anchor };
		bool busy = false;

		void Add(string title, Func<Task> action)
		{
			var item = new MyMenuItem { Header = title };
			item.Click += async (_, _) =>
			{
				if (busy)
				{
					ModMain.Hint("正在更新这个账号的外观，请稍候。");
					return;
				}
				busy = true;
				try
				{
					await action();
				}
				catch (OperationCanceledException) { }
				catch (Exception ex)
				{
					string message = ex.Message.StartsWith("$", StringComparison.Ordinal) ? ex.Message.Substring(1) :
						ex is HttpRequestCodeException error && error.StatusCode == HttpStatusCode.Unauthorized
							? "该账号需要重新登录后才能操作。"
							: title + "失败，请检查网络、会话或所选文件。";
					ModMain.Hint(message, ModMain.HintType.Red);
				}
				finally
				{
					busy = false;
				}
			};
			menu.Items.Add(item);
		}

		Add("修改皮肤", async () =>
		{
			var skin = ModMinecraft.McSkinSelect();
			if (!skin.IsVaild) return;
			await Task.Run(() => WithVerifiedSession(account.Id, session => UploadSkin(session, skin)));
			skinChanged(account.Id);
			ModMain.Hint("已修改 " + account.Name + " 的皮肤。", ModMain.HintType.Green);
		});
		Add("刷新皮肤", async () =>
		{
			await Task.Run(() => WithVerifiedSession(account.Id, CacheSkinAddress));
			skinChanged(account.Id);
			ModMain.Hint("已刷新 " + account.Name + " 的皮肤。", ModMain.HintType.Green);
		});
		Add("保存皮肤文件", async () =>
		{
			string fileName = account.Name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0
				? "Minecraft-" + account.Name + ".png" : "Minecraft-Skin.png";
			string target = Dialogs.SaveFile("保存 " + account.Name + " 的皮肤", fileName, filter: new[] { ("png", "皮肤图片") });
			if (string.IsNullOrEmpty(target)) return;
			string source = await Task.Run(() => WithVerifiedSession(account.Id, session =>
			{
				string address = SkinAddress(ReadProfile(session));
				return address == null ? null : ModMinecraft.McSkinDownload(address);
			}));
			if (source == null)
				new MyBitmap(ModBase.PathImage + "Skins/" + ModMinecraft.McSkinSex(account.Id) + ".png").Save(target);
			else
				await Task.Run(() => FileUtils.Copy(source, target));
			ModMain.Hint("已保存 " + account.Name + " 的皮肤文件。", ModMain.HintType.Green);
		});

		menu.Items.Add(new Separator());
		Add("修改披风", async () =>
		{
			var profile = await Task.Run(() => WithVerifiedSession(account.Id, ReadProfile));
			var capes = ReadCapes(profile);
			var options = new List<IMyRadio>
			{
				new MyRadioBox { Text = "无披风", Checked = !capes.Any(IsActive) }
			};
			options.AddRange(capes.Select(cape => new MyRadioBox
			{
				Text = MySkin.CapeName(cape.Value<string>("alias")),
				Checked = IsActive(cape)
			}));
			int? selection = ModMain.MyMsgBoxSelect(options, "选择 " + account.Name + " 的披风", "确定", "取消");
			if (!selection.HasValue) return;

			string capeId = selection.Value == 0 ? null : capes[selection.Value - 1].Value<string>("id");
			await Task.Run(() => WithVerifiedSession(account.Id, session => ChangeCape(session, capeId)));
			ModMain.Hint("已修改 " + account.Name + " 的披风。", ModMain.HintType.Green);
		});
		Add("刷新披风列表", async () =>
		{
			int count = await Task.Run(() => WithVerifiedSession(account.Id, session => ReadCapes(ReadProfile(session)).Length));
			ModMain.Hint("已刷新 " + account.Name + $" 的披风列表（{count} 项）。", ModMain.HintType.Green);
		});
		Add("使用 CDKEY 兑换奖励", () =>
		{
			ModBase.OpenWebsite("https://www.minecraft.net/zh-hans/redeem");
			return Task.CompletedTask;
		});

		return menu;
	}

	private static T WithVerifiedSession<T>(string accountId, Func<AccountSessions.Session, T> action)
	{
		lock (AccountSessions.MicrosoftSessionLock(accountId))
		{
			var session = ModLaunch.ReadMicrosoftAppearance(accountId, renewAccess: false);
			try
			{
				return action(session);
			}
			catch (HttpRequestCodeException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
			{
				return action(ModLaunch.ReadMicrosoftAppearance(accountId, renewAccess: true));
			}
		}
	}

	private static string UploadSkin(AccountSessions.Session session, ModMinecraft.McSkinInfo skin)
	{
		using var form = new MultipartFormDataContent
		{
			{ new StringContent(skin.IsSlim ? "slim" : "classic"), "variant" },
			{ new ByteArrayContent(FileUtils.ReadAsBytes(skin.LocalFile)), "file", Path.GetFileName(skin.LocalFile) }
		};
		AccountSessions.RequireMicrosoftAppearanceSession(session);
		var response = Request(session, "/skins", HttpMethod.Post, form);
		var profile = JObject.Parse(response);
		var updated = SaveProfile(session, profile);
		return CacheSkinAddress(updated);
	}

	private static bool ChangeCape(AccountSessions.Session session, string capeId)
	{
		var profile = ReadProfile(session);
		var capes = ReadCapes(profile);
		if (capeId != null && !capes.Any(cape => cape.Value<string>("id") == capeId))
			throw new InvalidOperationException("$该披风已不在这个账号的披风列表中，请刷新后重试。");

		AccountSessions.RequireMicrosoftAppearanceSession(session);
		Request(session, "/capes/active", capeId == null ? HttpMethod.Delete : HttpMethod.Put,
			capeId == null ? null : new JObject { ["capeId"] = capeId }.ToString(Formatting.None));
		foreach (var cape in capes)
			cape["state"] = cape.Value<string>("id") == capeId ? "ACTIVE" : "INACTIVE";
		SaveProfile(session, profile);
		return true;
	}

	private static string Request(AccountSessions.Session session, string suffix, HttpMethod method, object content)
	{
		return ModNet.NetRequestByClient(ProfileEndpoint + suffix, method, content,
			ContentType: content is string ? "application/json" : null,
			Headers: new[,] { { "Authorization", "Bearer " + session.Get("Access") } }, MakeLog: false);
	}

	private static JObject ReadProfile(AccountSessions.Session session) => JObject.Parse(session.Get("ProfileJson"));

	private static AccountSessions.Session SaveProfile(AccountSessions.Session session, JObject profile)
	{
		return AccountSessions.SaveMicrosoftAppearance(session, profile.Value<string>("id"), profile.Value<string>("name"),
			profile.ToString(Formatting.None));
	}

	private static JObject[] ReadCapes(JObject profile) =>
		(profile["capes"] as JArray)?.OfType<JObject>().Where(cape => !string.IsNullOrEmpty(cape.Value<string>("id"))).ToArray() ??
		Array.Empty<JObject>();

	private static bool IsActive(JObject layer) => layer.Value<string>("state") == "ACTIVE";

	private static string SkinAddress(JObject profile)
	{
		string url = (profile["skins"] as JArray)?.OfType<JObject>().FirstOrDefault(IsActive)?.Value<string>("url");
		if (!Uri.TryCreate(url, UriKind.Absolute, out Uri uri) ||
		    !string.Equals(uri.Host, "textures.minecraft.net", StringComparison.OrdinalIgnoreCase) ||
		    uri.UserInfo.Length != 0 || (uri.Scheme != "http" && uri.Scheme != "https"))
			return null;
		return new UriBuilder(uri) { Scheme = "https", Port = -1 }.Uri.AbsoluteUri;
	}

	private static string CacheSkinAddress(AccountSessions.Session session)
	{
		string address = SkinAddress(ReadProfile(session));
		string index = ModBase.PathTemp + "Cache\\Skin\\IndexMs.ini";
		if (address == null) ModBase.DeleteIniKey(index, session.Id);
		else ModBase.WriteIni(index, session.Id, address);
		return address;
	}
}
