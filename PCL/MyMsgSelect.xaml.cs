using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using CrystalNyaCore;
using Microsoft.VisualBasic.CompilerServices;

namespace PCL;

[DesignerGenerated]
public partial class MyMsgSelect : Grid, IComponentConnector
{
	private readonly ModMain.MyMsgBoxConverter MyConverter;

	private readonly int Uuid;

	private int SelectedIndex;

	public MyMsgSelect(ModMain.MyMsgBoxConverter Converter)
	{
		Loaded += Load;
		Uuid = ModBase.GetUuid();
		SelectedIndex = -1;
		try
		{
			InitializeComponent();
			WireEvents();
			Btn1.Name += Conversions.ToString(ModBase.GetUuid());
			Btn2.Name += Conversions.ToString(ModBase.GetUuid());
			MyConverter = Converter;
			LabTitle.Text = Converter.Title;
			Btn1.Text = Converter.Button1;
			if (Converter.IsWarn)
			{
				Btn1.ColorType = MyButton.ColorState.Red;
				LabTitle.SetResourceReference(TextBlock.ForegroundProperty, "ColorBrushRedLight");
			}
			Btn2.Text = Converter.Button2;
			Btn2.Visibility = ((Operators.CompareString(Converter.Button2, "", TextCompare: false) == 0) ? Visibility.Collapsed : Visibility.Visible);
			ShapeLine.StrokeThickness = ModBase.GetWPFSize(1.0);
			if (Converter.Content is System.Windows.Controls.StackPanel panel)
			{
				// 2.14 特性：组件版本列表直接内嵌一个填好的列表，点条目即选中并关闭，不再显示单选按钮
				Btn1.IsEnabled = true;
				int index = 0;
				foreach (UIElement child in panel.Children)
				{
					if (child is StackPanel innerPanel)
					{
						// 「展开全部 N 个版本」折叠起来的其余版本
						foreach (UIElement inner in innerPanel.Children)
						{
							WireSelectItem(inner, ref index);
						}
						continue;
					}
					WireSelectItem(child, ref index);
				}
				PanSelection.Children.Add(panel);
			}
			else
			{
				foreach (object item in (IEnumerable)Converter.Content)
				{
					IMyRadio myRadio = (IMyRadio)MyVirtualizingElement.TryInit((FrameworkElement)RuntimeHelpers.GetObjectValue(item));
					PanSelection.Children.Add((UIElement)myRadio);
					myRadio.Check += (object a0, ModBase.RouteEventArgs a1) =>
					{
						OnChecked((IMyRadio)a0, a1);
					};
					if (myRadio is MyListItem)
					{
						((MyListItem)myRadio).Type = MyListItem.CheckType.RadioBox;
						((MyListItem)myRadio).MinHeight = 24.0;
					}
					else
					{
						((MyRadioBox)myRadio).MinHeight = 24.0;
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Error(ex2, "选择弹窗初始化失败", (LogBehavior)2, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Controls\\MyMsg\\MyMsgSelect.xaml.vb");
			ProjectData.ClearProjectError();
		}
	}

	private void Load(object sender, EventArgs e)
	{
		try
		{
			if (Btn2.IsVisible && Btn1.ColorType != MyButton.ColorState.Red)
			{
				Btn1.ColorType = MyButton.ColorState.Highlight;
			}
			ModAnimation.ShowDialog(this, TransformRotate, TransformPos, Uuid, MyConverter.IsWarn);
			Logger.Info($"选择弹窗：{LabTitle.Text}", (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Controls\\MyMsg\\MyMsgSelect.xaml.vb");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Error(ex2, "选择弹窗加载失败", (LogBehavior)2, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Controls\\MyMsg\\MyMsgSelect.xaml.vb");
			ProjectData.ClearProjectError();
		}
	}

	private void Close()
	{
		MyConverter.WaitFrame.Continue = false;
		ModAnimation.CloseDialog(this, TransformRotate, TransformPos, Uuid);
	}

	public void Btn1_Click()
	{
		// 2.14 特性：内嵌列表型弹窗只有一个取消按钮，没有选中项也要能关掉
		if (!MyConverter.IsExited && (SelectedIndex != -1 || MyConverter.CloseOnSelect))
		{
			MyConverter.IsExited = true;
			MyConverter.Result = SelectedIndex >= 0 ? (int?)SelectedIndex : null;
			Close();
		}
	}

	public void Btn2_Click()
	{
		if (!MyConverter.IsExited)
		{
			MyConverter.IsExited = true;
			MyConverter.Result = null;
			Close();
		}
	}

	private void OnChecked(IMyRadio sender, EventArgs e)
	{
		Btn1.IsEnabled = true;
		SelectedIndex = PanSelection.Children.IndexOf((UIElement)sender);
	}

	// 2.14 特性：内嵌列表里的条目按出现顺序编号，点一下即选中并关闭弹窗；「展开全部 N 个版本」这类没有 Tag 的条目不参与编号
	private void WireSelectItem(UIElement Item, ref int Index)
	{
		FrameworkElement element = MyVirtualizingElement.TryInit((FrameworkElement)Item);
		// 「展开全部 N 个版本」这类没有 Tag 的条目只是折叠开关，不参与编号
		if (element is MyListItem list && !(list.Tag is string))
		{
			return;
		}
		if (!(element is MyListItem || element is MyRadioBox))
		{
			return;
		}
		int index = Index;
		if (element is MyListItem listItem)
		{
			// 内嵌列表的条目是 Clickable 的 MyListItem，点击只会触发 Click，不会触发 Check
			listItem.MinHeight = 24.0;
			void SelectItem()
			{
				if (!MyConverter.IsExited)
				{
					MyConverter.IsExited = true;
					SelectedIndex = index;
					MyConverter.Result = index;
					Close();
				}
			}
			listItem.Click += (_, _) => SelectItem();
			listItem.KeyDown += (_, e) =>
			{
				if (!listItem.IsKeyboardFocused || e.Key is not (Key.Return or Key.Space)) return;
				e.Handled = true;
				if (!e.IsRepeat) SelectItem();
			};
		}
		else if (element is MyRadioBox radioBox)
		{
			radioBox.MinHeight = 24.0;
			((IMyRadio)radioBox).Check += (object a0, ModBase.RouteEventArgs a1) =>
			{
				if (!MyConverter.IsExited)
				{
					MyConverter.IsExited = true;
					SelectedIndex = index;
					MyConverter.Result = index;
					Close();
				}
			};
		}
		else
		{
			return;
		}
		Index++;
	}


	private void Drag(object sender, MouseButtonEventArgs e)
	{
		int try0000_dispatch = -1;
		int num3 = default;
		int num = default;
		int num2 = default;
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0000_dispatch)
				{
				default:
					ProjectData.ClearProjectError();
					num3 = 1;
					goto IL_0007;
				case 86:
					{
						num = num2;
						switch (num3)
						{
						case 1:
							break;
						default:
							goto end_IL_0000;
						}
						int num4 = num + 1;
						num = 0;
						switch (num4)
						{
						case 1:
							break;
						case 2:
							goto IL_0007;
						case 3:
							goto end_IL_0000_2;
						default:
							goto end_IL_0000;
						case 4:
							goto end_IL_0000_3;
						}
						goto default;
					}
					IL_0007:
					num2 = 2;
					if (!(e.GetPosition(ShapeLine).Y <= 2.0))
					{
						goto end_IL_0000_3;
					}
					break;
					end_IL_0000_2:
					break;
				}
				num2 = 3;
				ModMain.FrmMain.DragMove();
				break;
				end_IL_0000:;
			}
			catch (Exception ex) when ((num3 != 0) & (num == 0))
			{
				ProjectData.SetProjectError(ex);
				try0000_dispatch = 86;
				continue;
			}
			throw ProjectData.CreateProjectError(-2146828237);
			end_IL_0000_3:
			break;
		}
		if (num != 0)
		{
			ProjectData.ClearProjectError();
		}
	}
	[CompilerGenerated]
	private void WireEvents()
	{
		if (PanBorder != null)
		{
			MouseButtonEventHandler value2 = Drag;
			PanBorder.MouseLeftButtonDown += value2;
		}
		if (LabTitle != null)
		{
			MouseButtonEventHandler value2 = Drag;
			LabTitle.MouseLeftButtonDown += value2;
		}
		if (Btn1 != null)
		{
			MyButton.ClickEventHandler obj = (object a0, MouseButtonEventArgs a1) =>
			{
				Btn1_Click();
			};
			Btn1.Click += obj;
		}
		if (Btn2 != null)
		{
			MyButton.ClickEventHandler obj = (object a0, MouseButtonEventArgs a1) =>
			{
				Btn2_Click();
			};
			Btn2.Click += obj;
		}
	}
}
