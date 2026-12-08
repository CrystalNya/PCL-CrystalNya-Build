using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using CrystalNyaCore.Extensions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace PCL;

[DesignerGenerated]
public partial class PageLoginNide : Grid, IComponentConnector
{
	private bool IsFirstLoad;

	public PageLoginNide()
	{
		IsFirstLoad = true;
		InitializeComponent();
		WireEvents();
	}

	public void Reload(bool KeepInput)
	{
		CheckRemember.Checked = Settings.Get<bool>("LoginRemember");
		if (KeepInput && !IsFirstLoad)
		{
			string text = ComboName.Text;
			ComboName.ItemsSource = ((Operators.CompareString(Settings.Get<string>("LoginNideEmail"), "", TextCompare: false) == 0) ? null : StringExtensions.Split(Settings.Get<string>("LoginNideEmail").ToString(), "\u00a8", false));
			ComboName.Text = text;
		}
		else if (Operators.CompareString(Settings.Get<string>("LoginNideEmail"), "", TextCompare: false) == 0)
		{
			ComboName.ItemsSource = null;
		}
		else
		{
			ComboName.ItemsSource = StringExtensions.Split(Settings.Get<string>("LoginNideEmail"), "\u00a8", false);
			ComboName.Text = StringExtensions.BeforeFirst(Settings.Get<string>("LoginNideEmail"), "\u00a8", false);
			if (Settings.Get<bool>("LoginRemember"))
			{
				TextPass.Password = StringExtensions.BeforeFirst(Settings.Get<string>("LoginNidePass"), "\u00a8", false).Trim();
			}
		}
		IsFirstLoad = false;
	}

	public static ModLaunch.McLoginServer GetLoginData()
	{
		string text = (Information.IsNothing(ModMinecraft.McInstanceSelected) ? Settings.Get<string>("CacheNideServer") : Settings.Get<string>("VersionServerNide", ModMinecraft.McInstanceSelected));
		if (ModMain.FrmLoginNide == null)
		{
			return new ModLaunch.McLoginServer(ModLaunch.McLoginType.Nide)
			{
				Token = "Nide",
				UserName = "",
				Password = "",
				Description = "统一通行证",
				Type = ModLaunch.McLoginType.Nide,
				BaseUrl = "https://auth.mc-user.com:233/" + text + "/authserver"
			};
		}
		return new ModLaunch.McLoginServer(ModLaunch.McLoginType.Nide)
		{
			Token = "Nide",
			UserName = ModMain.FrmLoginNide.ComboName.Text.Replace("\u00a8", "").Trim(),
			Password = ModMain.FrmLoginNide.TextPass.Password.Replace("\u00a8", "").Trim(),
			Description = "统一通行证",
			Type = ModLaunch.McLoginType.Nide,
			BaseUrl = "https://auth.mc-user.com:233/" + text + "/authserver"
		};
	}

	public static string IsVaild(ModLaunch.McLoginServer LoginData)
	{
		if (Operators.CompareString(LoginData.UserName, "", TextCompare: false) == 0)
		{
			return "账号不能为空！";
		}
		if (Operators.CompareString(LoginData.Password, "", TextCompare: false) == 0)
		{
			return "密码不能为空！";
		}
		return "";
	}

	public string IsVaild()
	{
		return IsVaild(GetLoginData());
	}

	private void ComboName_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "Text", new object[0], null, null, null), "", TextCompare: false))
		{
			TextPass.Password = "";
		}
		if (ModAnimation.AniControlEnabled == 0)
		{
			Settings.Set("CacheNideAccess", "");
		}
	}

	private void TextPass_PasswordChanged(object sender, RoutedEventArgs e)
	{
		if (ModAnimation.AniControlEnabled == 0)
		{
			Settings.Set("CacheNideAccess", "");
		}
	}

	private void ComboName_SelectionChanged(MyComboBox sender, SelectionChangedEventArgs e)
	{
		if (sender.SelectedIndex == -1 || !Settings.Get<bool>("LoginRemember"))
		{
			TextPass.Password = "";
		}
		else
		{
			TextPass.Password = StringExtensions.Split(Settings.Get<string>("LoginNidePass"), "\u00a8", false)[sender.SelectedIndex].Trim();
		}
	}

	private void CheckBoxChange(MyCheckBox sender, object e)
	{
		if (ModAnimation.AniControlEnabled == 0)
		{
			Settings.Set(Conversions.ToString(sender.Tag), sender.Checked);
		}
	}

	private void ComboName_TextChanged()
	{
		BtnLink.Content = ((Operators.CompareString(ComboName.Text, "", TextCompare: false) == 0) ? "注册账号" : "找回密码");
	}

	private void Btn_Click(object sender, EventArgs e)
	{
		if (Operators.ConditionalCompareObjectEqual(BtnLink.Content, "注册账号", TextCompare: false))
		{
			ModBase.OpenWebsite("https://login.mc-user.com:233/" + Settings.Get<string>("VersionServerNide", ModMinecraft.McInstanceSelected) + "/register");
		}
		else
		{
			ModBase.OpenWebsite("https://login.mc-user.com:233/account/login");
		}
	}
	[CompilerGenerated]
	private void WireEvents()
	{
		if (ComboName != null)
		{
			MyComboBox.TextChangedEventHandler obj = ComboName_TextChanged;
			SelectionChangedEventHandler value2 = (object a0, SelectionChangedEventArgs a1) =>
			{
				ComboName_SelectionChanged((MyComboBox)a0, a1);
			};
			ComboName.TextChanged += obj;
			ComboName.SelectionChanged += value2;
			MyComboBox.TextChangedEventHandler obj2 = (object a0, TextChangedEventArgs a1) =>
			{
				ComboName_TextChanged();
			};
			ComboName.TextChanged += obj2;;
		}
		if (TextPass != null)
		{
			RoutedEventHandler value2 = TextPass_PasswordChanged;
			TextPass.PasswordChanged += value2;
		}
		if (CheckRemember != null)
		{
			MyCheckBox.ChangeEventHandler obj = (object a0, bool a1) =>
			{
				CheckBoxChange((MyCheckBox)a0, a1);
			};
			CheckRemember.Change += obj;
		}
		if (BtnLink != null)
		{
			MyTextButton.ClickEventHandler obj = Btn_Click;
			BtnLink.Click += obj;
		}
	}
}
