using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using Microsoft.VisualBasic.CompilerServices;

namespace PCL;

[DesignerGenerated]
public partial class MySearchBox : MyCard, IComponentConnector
{
	public delegate void TextChangedEventHandler(object sender, EventArgs e);

	public string HintText
	{
		get
		{
			return TextBox.HintText;
		}
		set
		{
			TextBox.HintText = value;
		}
	}

	public string Text
	{
		get
		{
			return TextBox.Text;
		}
		set
		{
			TextBox.Text = value;
		}
	}

	public event TextChangedEventHandler TextChanged;

	public MySearchBox()
	{
		Loaded += MySearchBox_Loaded;
		KeyDown += MySearchBox_KeyDown;
		KeyUp += MySearchBox_KeyUp;
		InitializeComponent();
		WireEvents();
	}

	private void MySearchBox_Loaded(object sender, RoutedEventArgs e)
	{
		TextBox.Focus();
	}

	private void Text_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (string.IsNullOrEmpty(TextBox.Text))
		{
			ModAnimation.AniStart(ModAnimation.AaOpacity(BtnClear, 0.0 - BtnClear.Opacity, 90), "MySearchBox ClearBtn " + Conversions.ToString(Uuid));
			BtnClear.IsHitTestVisible = false;
		}
		else
		{
			ModAnimation.AniStart(ModAnimation.AaOpacity(BtnClear, 1.0 - BtnClear.Opacity, 90), "MySearchBox ClearBtn " + Conversions.ToString(Uuid));
			BtnClear.IsHitTestVisible = true;
		}
		TextChanged?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
	}

	private void BtnClear_Click(object sender, EventArgs e)
	{
		TextBox.Text = "";
		TextBox.Focus();
	}

	private void MySearchBox_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape && TextBox.Text.Length > 0)
		{
			TextBox.Clear();
			e.Handled = true;
		}
	}

	private void MySearchBox_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			ModMain.RaiseCustomEvent(this);
		}
	}
	[CompilerGenerated]
	private void WireEvents()
	{
		if (TextBox != null)
		{
			System.Windows.Controls.TextChangedEventHandler value2 = Text_TextChanged;
			TextBox.TextChanged += value2;
		}
		if (BtnClear != null)
		{
			MyIconButton.ClickEventHandler obj = BtnClear_Click;
			BtnClear.Click += obj;
		}
	}
}
