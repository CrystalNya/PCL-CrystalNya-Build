using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Authentication;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using CrystalNyaCore;
using CrystalNyaCore.Extensions;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json.Linq;

namespace PCL;

[DesignerGenerated]
public partial class PageLoginMs : StackPanel, IComponentConnector
{

	public PageLoginMs()
	{
		InitializeComponent();
		WireEvents();
	}

	public void Reload(bool KeepInput)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		string selectedId = (ComboAccounts.SelectedItem as MyListItem)?.Tag as string;
		selectedId = AccountSessions.ResolveId(selectedId, "Ms");
		ComboAccounts.Items.Clear();
		ComboAccounts.Items.Add(new MyComboBoxItem
		{
			Content = "添加新账号"
		});
		try
		{
			foreach (var session in AccountSessions.List().Where(item => item.Provider == "Ms" && item.Get("OAuthRefresh").Length > 0))
			{
				MyListItem myListItem = (MyListItem)((DataTemplate)FindResource("ComboBoxItemTemplateWithDelete")).LoadContent();
				myListItem.Tag = session.Id;
				myListItem.Title = session.Name;
				myListItem.Buttons.ElementAtOrDefault(0).Tag = session.Id;
				ComboAccounts.Items.Add(myListItem);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Warn("读取已保存的微软账号失败。");
			ProjectData.ClearProjectError();
		}
		ComboAccounts.SelectedItem = (KeepInput ? ComboAccounts.Items.OfType<MyListItem>().FirstOrDefault(item => Equals(item.Tag, selectedId)) : null)
			?? ComboAccounts.Items[0];
	}

	internal void DeleteSavedAccount(string id)
	{
		if (string.IsNullOrEmpty(id)) return;
		if (ModLaunch.McLoginMsLoader.State == ModBase.LoadState.Loading)
		{
			ModMain.Hint("请等待微软登录结束后再删除会话。");
			return;
		}
		try
		{
			AccountSessions.Delete(id, "Ms");
			Reload(KeepInput: true);
		}
		catch (System.IO.IOException)
		{
			ModMain.Hint("无法删除账号会话。", ModMain.HintType.Red);
		}
		catch (UnauthorizedAccessException)
		{
			ModMain.Hint("没有删除账号会话的权限。", ModMain.HintType.Red);
		}
	}

	private void ComboAccounts_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (ModAnimation.AniControlEnabled == 0 && ComboAccounts.SelectedItem != null && ComboAccounts.ContentPresenter != null)
		{
			if (ComboAccounts.SelectedItem is MyListItem)
			{
				ComboAccounts.ContentPresenter.Content = ((MyListItem)ComboAccounts.SelectedItem).Title;
			}
			else if (ComboAccounts.SelectedItem is MyComboBoxItem)
			{
				ComboAccounts.ContentPresenter.Content = RuntimeHelpers.GetObjectValue(((MyComboBoxItem)ComboAccounts.SelectedItem).Content);
			}
		}
	}

	public static ModLaunch.McLoginMs GetLoginData()
	{
		if (ModMain.FrmLoginMs == null)
		{
			if (AccountSessions.GetActive("Ms") is AccountSessions.Session active)
				return AccountSessions.MicrosoftInput(active);
			return new ModLaunch.McLoginMs
			{
				OAuthRefreshToken = Settings.Get<string>("CacheMsV2OAuthRefresh"),
				UserName = Settings.Get<string>("CacheMsV2Name")
			};
		}
		ModLaunch.McLoginMs result = null;
		ModBase.RunInUiWait(() =>
		{
			result = new ModLaunch.McLoginMs();
			if (ModMain.FrmLoginMs.ComboAccounts.SelectedItem is MyListItem item && item.Tag is string id &&
			    AccountSessions.Get(id, "Ms") is AccountSessions.Session session)
			{
				result = AccountSessions.MicrosoftInput(session);
			}
		});
		return result;
	}

	public static string IsVaild(ModLaunch.McLoginMs LoginData)
	{
		if (Operators.CompareString(LoginData.OAuthRefreshToken, "", TextCompare: false) == 0)
		{
			return "请在登录账号后再启动游戏！";
		}
		return "";
	}

	public string IsVaild()
	{
		return IsVaild(GetLoginData());
	}

	private void BtnLogin_Click(object sender, EventArgs e)
	{
		if (ModLaunch.McLoginMsLoader.State == ModBase.LoadState.Loading)
		{
			ModMain.Hint("请等待当前微软账号登录结束。");
			return;
		}
		ComboAccounts.IsEnabled = false;
		BtnLogin.IsEnabled = false;
		BtnLogin.Text = "0%";
		ModBase.RunInNewThread(() =>
		{
			try
			{
				ModLaunch.McLoginMsLoader.Start(GetLoginData(), IsForceRestart: true);
				while (ModLaunch.McLoginMsLoader.State == ModBase.LoadState.Loading)
				{
					ModBase.RunInUi(() =>
					{
						BtnLogin.Text = Conversions.ToString(Math.Round(ModLaunch.McLoginMsLoader.Progress * 100.0)) + "%";
					});
					Thread.Sleep(50);
				}
				if (ModLaunch.McLoginMsLoader.State == ModBase.LoadState.Finished)
				{
					ModBase.RunInUi(() =>
					{
						ModMain.FrmLaunchLeft.RefreshPage(KeepInput: false, Anim: true);
					});
					return;
				}
				if (ModLaunch.McLoginMsLoader.State == ModBase.LoadState.Canceled)
				{
					throw new OperationCanceledException();
				}
				if (ModLaunch.McLoginMsLoader.Error == null)
				{
					throw new Exception("未知错误！");
				}
				throw new Exception(ModLaunch.McLoginMsLoader.Error.Message, ModLaunch.McLoginMsLoader.Error);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (!ExceptionExtensions.IsCanceled(ex2))
				{
					if (StringExtensions.StartsWithF(ex2.Message, "$", false))
					{
						ModMain.Hint(ex2.Message.TrimStart('$'), ModMain.HintType.Red);
					}
					else if (ex2 is AuthenticationException && ex2.Message.Contains("SSL/TLS"))
					{
						Logger.Error(ex2, string.Format("正版登录验证失败，请考虑在 [设置 → 其他] 中关闭 [在正版登录时验证 SSL 证书]，然后再试。{0}{1}原始错误信息：", "\r\n", "\r\n"), (LogBehavior)3, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageLaunch\\PageLoginMs.xaml.vb");
					}
					else
					{
						Logger.Error(ex2, "正版登录尝试失败", (LogBehavior)3, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageLaunch\\PageLoginMs.xaml.vb");
					}
				}
				ProjectData.ClearProjectError();
			}
			finally
			{
				ModBase.RunInUi(() =>
				{
					ComboAccounts.IsEnabled = true;
					BtnLogin.IsEnabled = true;
					BtnLogin.Text = "登录";
				});
			}
		}, "Ms Login");
	}
	[CompilerGenerated]
	private void WireEvents()
	{
		if (ComboAccounts != null)
		{
			SelectionChangedEventHandler value2 = ComboAccounts_SelectionChanged;
			ComboAccounts.SelectionChanged += value2;
		}
		if (BtnLogin != null)
		{
			MyButton.ClickEventHandler obj = BtnLogin_Click;
			BtnLogin.Click += obj;
		}
	}
}
