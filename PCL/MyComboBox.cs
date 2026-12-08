using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.ComponentModel;
using CrystalNyaCore;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace PCL;

public class MyComboBox : ComboBox, ISettingControl
{
	public delegate void TextChangedEventHandler(object sender, TextChangedEventArgs e);

	public int Uuid;

	private MyTextBox TextBox;

	private string _Text;

	private bool IsMouseDown;

	private bool IsTextChanging;



	public string HintText { get; set; }

	public new string Text
	{
		get
		{
			if (IsEditable)
			{
				if (TextBox == null)
				{
					return _Text ?? "";
				}
				return TextBox.Text ?? "";
			}
			return (SelectedItem ?? "").ToString();
		}
		set
		{
			if (IsEditable)
			{
				if (Information.IsNothing(TextBox))
				{
					_Text = value;
				}
				else
				{
					TextBox.Text = value;
				}
				return;
			}
			throw new NotSupportedException("该 ComboBox 不支持修改文本。");
		}
	}

	public ContentPresenter ContentPresenter => (ContentPresenter)Template.FindName("PART_Content", this);

	public event TextChangedEventHandler TextChanged;

	public MyComboBox()
	{
		PreviewMouseLeftButtonDown += MyComboBox_PreviewMouseLeftButtonDown;
		PreviewMouseLeftButtonUp += MyComboBox_PreviewMouseLeftButtonUp;
		MouseLeave += MyComboBox_PreviewMouseLeftButtonUp;
		IsEnabledChanged += (object a0, DependencyPropertyChangedEventArgs a1) =>
		{
			RefreshColor();
		};
		MouseEnter += (object a0, MouseEventArgs a1) =>
		{
			RefreshColor();
		};
		MouseLeave += (object a0, MouseEventArgs a1) =>
		{
			RefreshColor();
		};
		PreviewMouseLeftButtonDown += (object a0, MouseButtonEventArgs a1) =>
		{
			RefreshColor();
		};
		PreviewMouseLeftButtonUp += (object a0, MouseButtonEventArgs a1) =>
		{
			RefreshColor();
		};
		IsKeyboardFocusWithinChanged += (_, _) => RefreshColor();
		DropDownOpened += MyComboBox_DropDownOpened;
		DropDownClosed += (_, _) => RefreshColor();
		TextChanged += MyComboBox_TextChanged;
		SelectionChanged += MyComboBox_SelectionChanged;
		SelectionChanged += (object a0, SelectionChangedEventArgs a1) =>
		{
			SaveSetting();
		};
		Uuid = ModBase.GetUuid();
		HintText = "";
		_Text = Conversions.ToString(SelectedItem);
		IsMouseDown = false;
		IsTextChanging = false;
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (!IsEditable)
		{
			return;
		}
		try
		{
			TextBox = (MyTextBox)Template.FindName("PART_EditableTextBox", this);
			TextBox.AddHandler(UIElement.LostFocusEvent, (RoutedEventHandler)((object a0, RoutedEventArgs a1) =>
			{
				RefreshColor();
			}));
			TextBox.ChangedEventList.Add((object sender, RoutedEventArgs e) =>
			{
				TextChanged?.Invoke(RuntimeHelpers.GetObjectValue(sender), (TextChangedEventArgs)e);
			});
			TextBox.Tag = RuntimeHelpers.GetObjectValue(Tag);
			if (Operators.CompareString(Text, "", TextCompare: false) == 0)
			{
				TextBox.Text = _Text;
			}
			else
			{
				TextChanged?.Invoke(this, null);
			}
			if (HintText.Length > 0)
			{
				TextBox.HintText = HintText;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Error(ex2, string.Format("初始化可编辑文本框失败（{0}）", Name ?? ""), (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Controls\\MyComboBox.vb");
			ProjectData.ClearProjectError();
		}
	}

	private void MyComboBox_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		IsMouseDown = true;
	}

	private void MyComboBox_PreviewMouseLeftButtonUp(object sender, EventArgs e)
	{
		IsMouseDown = false;
	}

	public void RefreshColor()
	{
		string text;
		string text2;
		int time;
		if (IsEnabled)
		{
			if (IsMouseDown || IsDropDownOpen || IsKeyboardFocusWithin)
			{
				text = "ColorBrush3";
				text2 = "ColorBrush7";
				time = 10;
			}
			else if (IsMouseOver)
			{
				text = "ColorBrush4";
				text2 = "ColorBrush7";
				time = 100;
			}
			else
			{
				text = "ColorBrushBg0";
				text2 = "ColorBrushHalfWhite";
				time = 100;
			}
		}
		else
		{
			text = "ColorBrushGray5";
			text2 = "ColorBrushGray6";
			time = 200;
		}
		if (IsLoaded && ModAnimation.AniControlEnabled == 0)
		{
			ModAnimation.AniStart(new ModAnimation.AniData[2]
			{
				ModAnimation.AaColor(this, Control.ForegroundProperty, text, time),
				ModAnimation.AaColor(this, Control.BackgroundProperty, text2, time)
			}, "MyComboBox Color " + Conversions.ToString(Uuid));
		}
		else
		{
			ModAnimation.AniStop("MyComboBox Color " + Conversions.ToString(Uuid));
			SetResourceReference(Control.ForegroundProperty, text);
			SetResourceReference(Control.BackgroundProperty, text2);
		}
	}

	private void MyComboBox_DropDownOpened(object sender, EventArgs e)
	{
		try
		{
			if (Template?.FindName("PanPopup", this) is Grid popup)
			{
				popup.Opacity = ModMain.FrmMain?.Opacity ?? 1.0;
			}
			RefreshColor();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Error(ex2, "设置下拉框透明度失败", (LogBehavior)4, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Controls\\MyComboBox.vb");
			ProjectData.ClearProjectError();
		}
	}

	private void MyComboBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (!IsTextChanging && IsEditable && SelectedItem != null && Operators.CompareString(Text, SelectedItem.ToString(), TextCompare: false) != 0)
		{
			string text = Text;
			int selectionStart = TextBox.SelectionStart;
			IsTextChanging = true;
			SelectedItem = null;
			Text = text;
			TextBox.SelectionStart = selectionStart;
			IsTextChanging = false;
		}
	}

	private void MyComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (IsLoaded && ModAnimation.AniControlEnabled == 0)
		{
			ModMain.RaiseCustomEvent(this);
		}
	}

	private void RefreshSetting(string NewValue)
	{
		DependencyObject dependencyObject = Items.OfType<DependencyObject>().FirstOrDefault((DependencyObject i) => ModBase.Val(RuntimeHelpers.GetObjectValue(SettingService.GetValue(i) ?? ((object)(-1)))) == Conversions.ToDouble(NewValue));
		if (dependencyObject != null)
		{
			SelectedItem = dependencyObject;
			return;
		}
		if ((double)Items.Count > Conversions.ToDouble(NewValue))
		{
			SelectedIndex = Conversions.ToInteger(NewValue);
			return;
		}
		Logger.Warn($"尝试显示设置 {SettingService.GetKey(this)}，但没有找到设置值 {NewValue} 的对应项", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Controls\\MyComboBox.vb");
		SelectedIndex = -1;
		SelectedItem = null;
	}

	void ISettingControl.RefreshSetting(string NewValue)
	{
		//ILSpy generated this explicit interface implementation from .override directive in RefreshSetting
		this.RefreshSetting(NewValue);
	}

	private string GetCurrentSetting()
	{
		if (SelectedItem == null)
		{
			return null;
		}
		if (SelectedItem is DependencyObject)
		{
			return Conversions.ToString(SettingService.GetValue((DependencyObject)SelectedItem) ?? ((object)SelectedIndex));
		}
		return Conversions.ToString(SelectedIndex);
	}

	string ISettingControl.GetCurrentSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetCurrentSetting
		return this.GetCurrentSetting();
	}

	private void SaveSetting()
	{
		if (SelectedItem != null)
		{
			SettingService.SaveSetting(this);
		}
	}
}
