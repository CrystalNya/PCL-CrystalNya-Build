using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using CrystalNyaCore.Wpf;

namespace PCL;

public partial class PageSetupAccounts : MyPageRight, IRefreshable
{
	private const string SelectionBarAnimation = "Account Selection";

	private readonly List<(AccountSessions.Session Session, MyListItem Item, MySkin Skin, MyButton Login, Grid View)> _rows = new();
	private readonly Dictionary<(string Id, string Provider), (ImageSource Face, ImageSource Overlay)> _avatarCache = new();
	private readonly Dictionary<string, (ImageSource Face, ImageSource Overlay)> _defaultAvatars = new();
	private CancellationTokenSource _avatars;
	private int _refreshVersion;
	private int _shownSelectionCount;
	private bool _changingSelection;
	private bool _loggingIn;
	private bool _loadFailed;
	private bool _exportingBackup;
	private bool _importingBackup;

	public PageSetupAccounts()
	{
		InitializeComponent();
		DisabledPageAnimControls.Add(CardSelect);
		Loaded += (_, _) => Refresh();
		Unloaded += (_, _) =>
		{
			_refreshVersion++;
			_avatars?.Cancel();
		};
	}

	private IEnumerable<MyListItem> VisibleItems => _rows.Where(row => row.View.Parent == Rows).Select(row => row.Item);
	private AccountSessions.Session[] Selection => VisibleItems.Where(item => item.Checked)
		.Select(item => (AccountSessions.Session)item.Tag).ToArray();

	private async void Refresh(bool retryLegacy = false)
	{
		int version = ++_refreshVersion;
		var migration = AccountSessions.MigrateLegacyAsync(retryLegacy);
		bool pending = !migration.IsCompleted;
		ReloadRows(migrationComplete: !pending);
		if (pending && await migration && version == _refreshVersion)
		{
			ReloadRows(migrationComplete: true);
		}
		else if (version == _refreshVersion)
		{
			RefreshMigrationMessage(migration.IsCompleted);
		}
	}

	private void ReloadRows(bool migrationComplete)
	{
		_avatars?.Cancel();
		var selected = new HashSet<(string Id, string Provider)>(Selection.Select(session =>
			(AccountSessions.ResolveId(session.Id, session.Provider), session.Provider)));
		Rows.Children.Clear();
		_rows.Clear();
		_loadFailed = false;
		try
		{
			var sessions = AccountSessions.List();
			foreach (var session in sessions)
				AddRow(session, selected.Contains((session.Id, session.Provider)));
		}
		catch (Exception)
		{
			_loadFailed = true;
		}
		RefreshVisibleRows();
		RefreshMigrationMessage(migrationComplete);
		LoadAvatars();
	}

	private void AddRow(AccountSessions.Session session, bool selected)
	{
		string provider = ProviderName(session.Provider);
		var details = new ToolTip { Content = session.Name + "\n" + session.Id };
		var item = new MyListItem
		{
			Height = 64, PaddingLeft = 64, Title = session.Name,
			Info = AccountSessions.IsActive(session) ? provider + " · 当前会话" : provider,
			Tag = session, Type = MyListItem.CheckType.CheckBox, Focusable = true, IsScaleAnimationEnabled = false,
			ToolTip = details
		};
		item.SetChecked(selected, user: false, anime: false);
		ToolTipService.SetIsEnabled(item, !item.Checked);
		AutomationProperties.SetName(item, session.Name + " · " + provider);
		item.KeyDown += (_, args) =>
		{
			if (!args.IsRepeat && args.Key == Key.Space)
			{
				item.SetChecked(!item.Checked, user: true, anime: true);
				args.Handled = true;
			}
		};

		var skin = new MySkin
		{
			IsHitTestVisible = false, ContextMenu = null, HorizontalAlignment = HorizontalAlignment.Left,
			Margin = new Thickness(7, 0, 0, 0)
		};
		skin.ShowAvatar(_avatarCache.TryGetValue((session.Id, session.Provider), out var avatar) ? avatar : DefaultAvatar(session.Id));

		var login = new MyButton
		{
			Width = 78, Height = 28, Text = "登录", Focusable = true,
			VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 6, 0)
		};
		AutomationProperties.SetName(login, "登录 " + session.Name);
		login.Click += (_, _) => Login(session, login);
		login.KeyDown += (_, args) =>
		{
			if (!args.IsRepeat && (args.Key == Key.Enter || args.Key == Key.Space))
			{
				Login(session, login);
				args.Handled = true;
			}
		};

		var view = new Grid { Margin = new Thickness(1, 0, 1, 2) };
		view.ColumnDefinitions.Add(new ColumnDefinition());
		view.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		view.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		Grid.SetColumn(login, 2);
		view.Children.Add(item);
		view.Children.Add(skin);
		if (session.Provider == "Ms")
		{
			var edit = new MyButton
			{
				Width = 68, Height = 28, Text = "编辑", Focusable = true,
				VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 0, 0)
			};
			AutomationProperties.SetName(edit, "编辑 " + session.Name + " 的皮肤和披风");
			void ShowEditor()
			{
				edit.ContextMenu ??= MicrosoftAccountAppearance.CreateMenu(edit, session, RefreshEditedAvatar);
				edit.ContextMenu.IsOpen = true;
			}
			edit.Click += (_, _) => ShowEditor();
			edit.KeyDown += (_, args) =>
			{
				if (!args.IsRepeat && (args.Key == Key.Enter || args.Key == Key.Space))
				{
					ShowEditor();
					args.Handled = true;
				}
			};
			Grid.SetColumn(edit, 1);
			view.Children.Add(edit);
		}
		view.Children.Add(login);
		item.Changed += (_, e) =>
		{
			if (item.Checked) details.IsOpen = false;
			ToolTipService.SetIsEnabled(item, !item.Checked);
			if (!_changingSelection) RefreshActions(e.RaiseByMouse && item.Checked ? view : null);
		};
		_rows.Add((session, item, skin, login, view));
	}

	private void RefreshEditedAvatar(string id)
	{
		id = AccountSessions.ResolveId(id, "Ms");
		_avatarCache.Remove((id, "Ms"));
		if (IsLoaded)
		{
			_avatars?.Cancel();
			foreach (var row in _rows.Where(row => row.Session.Provider == "Ms" && row.Session.Id == id))
				row.Skin.ShowAvatar(DefaultAvatar(id));
			LoadAvatars();
		}
		if (string.Equals(AccountSessions.GetActive("Ms")?.Id, id, StringComparison.OrdinalIgnoreCase))
			PageLaunchLeft.SkinMs.Start(IsForceRestart: true);
	}

	private static string ProviderName(string provider) => provider switch
	{
		"Ms" => "微软正版", "Nide" => "统一通行证", _ => "第三方登录"
	};

	private (ImageSource Face, ImageSource Overlay) DefaultAvatar(string id)
	{
		string model = ModMinecraft.McSkinSex(id);
		if (_defaultAvatars.TryGetValue(model, out var avatar)) return avatar;
		try { avatar = MySkin.AvatarLayers(new MyBitmap(ModBase.PathImage + "Skins/" + model + ".png")); }
		catch (Exception) { }
		_defaultAvatars[model] = avatar;
		return avatar;
	}

	private void RefreshVisibleRows()
	{
		if (Rows == null || SearchAccounts == null || BtnCancel == null) return;
		string query = SearchAccounts.Text?.Trim() ?? "";
		string idQuery = Guid.TryParse(query, out var uuid) ? uuid.ToString("N") : query;
		_changingSelection = true;
		try
		{
			Rows.Children.Clear();
			foreach (var row in _rows)
			{
				if (row.Session.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
					row.Session.Id.IndexOf(idQuery, StringComparison.OrdinalIgnoreCase) >= 0 ||
				    ProviderName(row.Session.Provider).IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
					Rows.Children.Add(row.View);
				else
					row.Item.SetChecked(false, user: false, anime: false);
			}
		}
		finally
		{
			_changingSelection = false;
		}

		LabAccounts.Text = (query.Length == 0 ? "全部" : "搜索结果") + $" ({Rows.Children.Count})";
		EmptyText.Visibility = Rows.Children.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
		EmptyText.Text = _loadFailed ? "无法读取账号会话。" :
			_rows.Count == 0 ? "暂无已保存的账号会话" : "没有匹配的账号";
		RefreshActions();
	}

	private void RefreshMigrationMessage(bool complete)
	{
		int remaining = _rows.Count(row => row.Session.IsLegacy);
		LabMigration.Visibility = remaining == 0 ? Visibility.Collapsed : Visibility.Visible;
		LabMigration.Text = complete ? $"还有 {remaining} 个旧会话未取得 UUID。可刷新重试，或点击登录重新授权。" :
			$"正在核对 {remaining} 个旧会话的 UUID…";
	}

	private async void LoadAvatars()
	{
		var load = new CancellationTokenSource();
		_avatars = load;
		var token = load.Token;
		try
		{
			foreach (var row in _rows.ToArray())
			{
				if (token.IsCancellationRequested) break;
				var key = (row.Session.Id, row.Session.Provider);
				if (row.Session.IsLegacy || _avatarCache.ContainsKey(key)) continue;
				var avatar = await Task.Run(() => ReadAvatar(row.Session, token), token);
				if (token.IsCancellationRequested) break;
				if (avatar.Face == null) continue;
				_avatarCache[key] = avatar;
				row.Skin.ShowAvatar(avatar);
			}
		}
		catch (OperationCanceledException) when (token.IsCancellationRequested) { }
		finally
		{
			if (_avatars == load) _avatars = null;
			load.Dispose();
		}
	}

	private static (ImageSource Face, ImageSource Overlay) ReadAvatar(AccountSessions.Session session, CancellationToken token)
	{
		try
		{
			token.ThrowIfCancellationRequested();
			string address;
			if (session.Provider == "Ms")
			{
				address = ModMinecraft.McSkinGetAddress(session.Id, session.Provider);
			}
			else
			{
				const string authPath = "/authserver";
				string server = session.Get("Server").TrimEnd('/');
				address = AccountSessions.SameServer(server, AccountSessions.CurrentServer(session.Provider)) &&
				          server.EndsWith(authPath, StringComparison.OrdinalIgnoreCase)
					? ModMinecraft.McSkinGetAddress(session.Id, session.Provider, server.Substring(0, server.Length - authPath.Length))
					: ModBase.ReadIni(ModBase.PathTemp + "Cache\\Skin\\Index" + session.Provider + ".ini", session.Id);
			}
			if (token.IsCancellationRequested || !Uri.TryCreate(address, UriKind.Absolute, out Uri uri) ||
			    (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp)) return default;
			var skin = new MyBitmap(ModMinecraft.McSkinDownload(address));
			using (skin.Pic) return MySkin.AvatarLayers(skin);
		}
		catch (Exception) { return default; }
	}

	private async void Login(AccountSessions.Session row, MyButton button)
	{
		if (_loggingIn || LaunchOrLoginBusy())
		{
			ModMain.Hint("请等待当前登录或游戏启动结束后再切换账号。");
			return;
		}
		_loggingIn = true;
		button.Text = "登录中…";
		RefreshActions();
		try
		{
			var session = AccountSessions.Get(row.Id, row.Provider) ??
				throw new InvalidOperationException("$这个账号的会话已被删除。");
			ModLoader.LoaderBase loader;
			ModLaunch.McLoginData input;
			if (session.Provider == "Ms")
			{
				input = AccountSessions.MicrosoftInput(session);
				loader = ModLaunch.McLoginMsLoader;
			}
			else
			{
				bool auth = session.Provider == "Auth";
				string server = AccountSessions.CurrentServer(session.Provider);
				if (session.Get("Server").Length == 0)
					throw new InvalidOperationException("$这个旧会话没有记录登录服务器，请在对应版本的启动页重新登录一次。");
				if (!AccountSessions.SameServer(session.Get("Server"), server))
					throw new InvalidOperationException("$请先选择使用这个登录服务器的游戏版本。");
				input = new ModLaunch.McLoginServer(auth ? ModLaunch.McLoginType.Auth : ModLaunch.McLoginType.Nide)
				{
					BaseUrl = server, Token = session.Provider, Description = ProviderName(session.Provider),
					UserName = session.Get("Username"), Password = session.Get("Pass"), SavedSession = session
				};
				loader = auth ? ModLaunch.McLoginAuthLoader : ModLaunch.McLoginNideLoader;
			}
			await Task.Run(() => loader.WaitForExit(input, IsForceRestart: true));
			ModLaunch.McLoginLoader.State = ModBase.LoadState.Waiting;
			ModMain.FrmLaunchLeft?.RefreshSavedSessions(selectMicrosoft: session.Provider == "Ms");
			ModMain.Hint("账号登录成功。", ModMain.HintType.Green);
		}
		catch (OperationCanceledException) { }
		catch (Exception ex)
		{
			ModMain.Hint(ex.Message.StartsWith("$", StringComparison.Ordinal) ? ex.Message.Substring(1) :
				"登录失败，请检查网络后重试。", ModMain.HintType.Red);
		}
		finally
		{
			_loggingIn = false;
			button.Text = "登录";
			if (IsLoaded) Refresh();
		}
	}

	private async void ExportClick(object sender, ModBase.RouteEventArgs e)
	{
		if (_exportingBackup) return;
		var selected = Selection;
		if (selected.Length == 0) return;

		string fileName = BackupFileName(selected.Select(session =>
		{
			string name = session.Get("Name");
			return name.Length == 0 && session.IsLegacy ? session.Id.Substring("legacy-".Length) : name;
		}));
		_exportingBackup = true;
		RefreshActions();
		try
		{
			string path = Dialogs.SaveFile("导出账号会话", fileName, filter: new[] { ("zip", "账号会话备份") });
			if (string.IsNullOrEmpty(path)) return;
			await Task.Run(() => AccountSessions.ExportZip(selected, path));
			ModMain.Hint($"已将 {selected.Length} 个账号导出为一个 ZIP。", ModMain.HintType.Green);
		}
		catch (Exception)
		{
			ModMain.Hint("导出失败，请确认所选会话仍存在，且保存位置可写。", ModMain.HintType.Red);
		}
		finally
		{
			_exportingBackup = false;
			RefreshActions();
		}
	}

	internal static string BackupFileName(IEnumerable<string> playerNames)
	{
		const int maxStemLength = 230;
		var parts = playerNames.Select(playerName =>
		{
			if (string.IsNullOrWhiteSpace(playerName) || Guid.TryParse(playerName, out _)) return "Player";
			// Keep ordinary Minecraft names verbatim and give non-ASCII characters a stable ASCII spelling.
			string name = Regex.Replace(playerName.Trim(), "[^A-Za-z0-9_-]",
				match => "u" + ((int)match.Value[0]).ToString("x4", CultureInfo.InvariantCulture));
			return name.Length <= maxStemLength ? name : name.Substring(0, maxStemLength - 16);
		}).ToArray();
		string stem = parts.Length == 0 ? "Player" : string.Join(",", parts);
		if (stem.Length > maxStemLength)
		{
			int count = 0;
			int length = 0;
			while (count < parts.Length && length + parts[count].Length + 1 <= maxStemLength - 16)
			{
				length += parts[count].Length + 1;
				count++;
			}
			stem = count == 0 ? parts[0].Substring(0, maxStemLength - 16) : string.Join(",", parts.Take(count));
			stem += $",plus-{parts.Length - Math.Max(count, 1)}";
		}
		if (new ValidateFileName().Validate(stem).Length != 0) stem = "_" + stem;
		return stem + ".zip";
	}

	private void DeleteClick(object sender, ModBase.RouteEventArgs e)
	{
		var selected = Selection;
		if (selected.Length == 0) return;
		string target = selected.Length == 1 ? selected[0].Name : $"选中的 {selected.Length} 个账号";
		if (ModMain.MyMsgBox($"删除 {target} 的本地会话？如需再次使用，可以重新登录。",
			"删除账号会话", "删除", "取消", "", IsWarn: true) != 1) return;
		if (_loggingIn || LaunchOrLoginBusy())
		{
			ModMain.Hint("请等待当前登录或游戏启动结束后再删除会话。");
			return;
		}
		int removed = 0;
		foreach (var session in selected)
		{
			try
			{
				if (AccountSessions.Delete(session.Id, session.Provider))
				{
					ModLaunch.McLoginLoader.State = ModBase.LoadState.Waiting;
					switch (session.Provider)
					{
						case "Ms": ModLaunch.McLoginMsLoader.State = ModBase.LoadState.Waiting; break;
						case "Nide": ModLaunch.McLoginNideLoader.State = ModBase.LoadState.Waiting; break;
						case "Auth": ModLaunch.McLoginAuthLoader.State = ModBase.LoadState.Waiting; break;
					}
				}
				removed++;
			}
			catch (IOException) { }
			catch (UnauthorizedAccessException) { }
		}
		ModMain.FrmLaunchLeft?.RefreshSavedSessions();
		Refresh();
		ModMain.Hint(removed == selected.Length ? $"已删除 {removed} 个账号会话。" :
			$"已删除 {removed} 个，{selected.Length - removed} 个无法删除。",
			removed == selected.Length ? ModMain.HintType.Green : ModMain.HintType.Red);
	}

	private static bool LaunchOrLoginBusy() =>
		ModLaunch.McLaunchLoader.State == ModBase.LoadState.Loading ||
		ModLaunch.McLoginLoader.State == ModBase.LoadState.Loading ||
		ModLaunch.McLoginMsLoader.State == ModBase.LoadState.Loading ||
		ModLaunch.McLoginAuthLoader.State == ModBase.LoadState.Loading ||
		ModLaunch.McLoginNideLoader.State == ModBase.LoadState.Loading;

	private void RefreshActions(FrameworkElement selectedRow = null)
	{
		int count = VisibleItems.Count(item => item.Checked);
		BtnSelectAll.IsEnabled = Rows.Children.Count != 0;
		BtnSelectAll.Text = count > 0 && count == Rows.Children.Count ? "取消全选" : "全选";
		BtnExport.IsEnabled = count > 0 && !_exportingBackup;
		BtnCancel.IsEnabled = count > 0;
		BtnDelete.IsEnabled = count > 0 && !_loggingIn;
		foreach (var row in _rows) row.Login.IsEnabled = !_loggingIn;
		if (count > 0) LabSelect.Text = $"已选择 {count} 个账号";
		ModAnimation.RefreshModSelectionBar(CardSelect, TransSelect, PanBack, SelectionClearance, count, ref _shownSelectionCount,
			SelectionBarAnimation, selectedRow);
	}

	private void ChangeSelection(bool selected)
	{
		_changingSelection = true;
		try
		{
			foreach (var item in VisibleItems) item.SetChecked(selected, user: false, anime: true);
		}
		finally
		{
			_changingSelection = false;
		}
		RefreshActions();
	}

	private void AccountPreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.A && Keyboard.Modifiers == ModifierKeys.Control &&
			(e.OriginalSource is not TextBoxBase || SearchAccounts.Text.Length == 0))
		{
			ChangeSelection(true);
			e.Handled = true;
		}
		else if (e.Key == Key.Escape && _shownSelectionCount != 0)
		{
			ChangeSelection(false);
			e.Handled = true;
		}
	}

	private void SearchChanged(object sender, EventArgs e) => RefreshVisibleRows();

	private void SelectAllClick(object sender, MouseButtonEventArgs e) => ChangeSelection(VisibleItems.Any(item => !item.Checked));

	private void CancelSelectionClick(object sender, ModBase.RouteEventArgs e) => ChangeSelection(false);

	private void RefreshClick(object sender, MouseButtonEventArgs e) => Refresh(retryLegacy: true);

	void IRefreshable.Refresh() => Refresh(retryLegacy: true);

	private async void ImportClick(object sender, MouseButtonEventArgs e)
	{
		if (_importingBackup) return;
		_importingBackup = true;
		BtnImport.IsEnabled = false;
		try
		{
			string path = Dialogs.SelectFile("导入账号会话", multiselect: false,
				filter: "账号会话备份 (*.zip;*.ini)|*.zip;*.ini").FirstOrDefault();
			if (string.IsNullOrEmpty(path)) return;
			var result = await Task.Run(() => AccountSessions.ImportBackup(path));
			if (result.Imported > 0)
			{
				if (IsLoaded) Refresh(retryLegacy: true);
				if (!LaunchOrLoginBusy()) ModMain.FrmLaunchLeft?.RefreshSavedSessions();
			}
			string message = $"已导入 {result.Imported} 个账号";
			if (result.Skipped > 0) message += $"，跳过 {result.Skipped} 个已有账号";
			if (result.Failed > 0) message += $"，{result.Failed} 个账号写入失败";
			ModMain.Hint(message + "。", result.Failed > 0 ? ModMain.HintType.Red : ModMain.HintType.Green);
		}
		catch (InvalidDataException)
		{
			ModMain.Hint("导入失败。请选择 PCL 导出的账号会话 ZIP 或 INI。", ModMain.HintType.Red);
		}
		catch (Exception)
		{
			ModMain.Hint("导入失败，请确认备份可读取且会话目录可写。", ModMain.HintType.Red);
		}
		finally
		{
			_importingBackup = false;
			BtnImport.IsEnabled = true;
		}
	}
}
