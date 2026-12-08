using System;
using System.CodeDom.Compiler;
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
public partial class MyMsgText : Grid, IComponentConnector
{
	private readonly ModMain.MyMsgBoxConverter MyConverter;

	private readonly int Uuid;

	public MyMsgText(ModMain.MyMsgBoxConverter Converter)
	{
		Loaded += Load;
		Uuid = ModBase.GetUuid();
		try
		{
			InitializeComponent();
			WireEvents();
			Btn1.Name += Conversions.ToString(ModBase.GetUuid());
			Btn2.Name += Conversions.ToString(ModBase.GetUuid());
			Btn3.Name += Conversions.ToString(ModBase.GetUuid());
			MyConverter = Converter;
			LabTitle.Text = Converter.Title;
			LabCaption.Text = Converter.Text;
			Btn1.Text = Converter.Button1;
			if (Converter.IsWarn)
			{
				Btn1.ColorType = MyButton.ColorState.Red;
				LabTitle.SetResourceReference(TextBlock.ForegroundProperty, "ColorBrushRedLight");
			}
			Btn2.Text = Converter.Button2;
			Btn3.Text = Converter.Button3;
			Btn2.Visibility = ((Operators.CompareString(Converter.Button2, "", TextCompare: false) == 0) ? Visibility.Collapsed : Visibility.Visible);
			Btn3.Visibility = ((Operators.CompareString(Converter.Button3, "", TextCompare: false) == 0) ? Visibility.Collapsed : Visibility.Visible);
			ShapeLine.StrokeThickness = ModBase.GetWPFSize(1.0);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Error(ex2, "普通弹窗初始化失败", (LogBehavior)2, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Controls\\MyMsg\\MyMsgText.xaml.vb");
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
			Btn1.Focus();
			ModAnimation.ShowDialog(this, TransformRotate, TransformPos, Uuid, MyConverter.IsWarn);
			Logger.Info(string.Format("普通弹窗：{0}{1}{2}", LabTitle.Text, "\r\n", LabCaption.Text), (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Controls\\MyMsg\\MyMsgText.xaml.vb");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Error(ex2, "普通弹窗加载失败", (LogBehavior)2, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Controls\\MyMsg\\MyMsgText.xaml.vb");
			ProjectData.ClearProjectError();
		}
	}

	private void Close()
	{
		if (MyConverter.ForceWait || Operators.CompareString(MyConverter.Button2, "", TextCompare: false) != 0)
		{
			MyConverter.WaitFrame.Continue = false;
		}
		ModAnimation.CloseDialog(this, TransformRotate, TransformPos, Uuid);
	}

	public void Btn1_Click()
	{
		if (!MyConverter.IsExited)
		{
			if (MyConverter.Button1Action != null)
			{
				MyConverter.Button1Action();
				return;
			}
			MyConverter.IsExited = true;
			MyConverter.Result = 1;
			Close();
		}
	}

	public void Btn2_Click()
	{
		if (!MyConverter.IsExited)
		{
			if (MyConverter.Button2Action != null)
			{
				MyConverter.Button2Action();
				return;
			}
			MyConverter.IsExited = true;
			MyConverter.Result = 2;
			Close();
		}
	}

	public void Btn3_Click()
	{
		if (!MyConverter.IsExited)
		{
			if (MyConverter.Button3Action != null)
			{
				MyConverter.Button3Action();
				return;
			}
			MyConverter.IsExited = true;
			MyConverter.Result = 3;
			Close();
		}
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
			continue;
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
		if (Btn3 != null)
		{
			MyButton.ClickEventHandler obj = (object a0, MouseButtonEventArgs a1) =>
			{
				Btn3_Click();
			};
			Btn3.Click += obj;
		}
	}
}
