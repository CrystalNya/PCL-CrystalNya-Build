using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using CrystalNyaCore;
using CrystalNyaCore.Extensions;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json.Linq;

namespace PCL;

[DesignerGenerated]
public partial class MyMsgLogin : Grid, IComponentConnector
{
	private JObject Data;

	private string UserCode;

	private string DeviceCode;

	private string Website;

	private readonly ModMain.MyMsgBoxConverter MyConverter;

	private readonly int Uuid;

	public MyMsgLogin(ModMain.MyMsgBoxConverter Converter)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected Obj, but got Unknown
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
			ShapeLine.StrokeThickness = ModBase.GetWPFSize(1.0);
			Data = (JObject)Converter.Content;
			Init();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Error(ex2, "登录弹窗初始化失败", (LogBehavior)2, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageLaunch\\MyMsgLogin.xaml.vb");
			ProjectData.ClearProjectError();
		}
	}

	private void Load(object sender, EventArgs e)
	{
		try
		{
			ModAnimation.ShowDialog(this, TransformRotate, TransformPos, Uuid, MyConverter.IsWarn);
			Logger.Info(string.Format("登录弹窗：{0}{1}{2}", LabTitle.Text, "\r\n", LabCaption.Text), (LogBehavior)0, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageLaunch\\MyMsgLogin.xaml.vb");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Logger.Error(ex2, "登录弹窗加载失败", (LogBehavior)2, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageLaunch\\MyMsgLogin.xaml.vb");
			ProjectData.ClearProjectError();
		}
	}

	private void Close()
	{
		ModAnimation.CloseDialog(this, TransformRotate, TransformPos, Uuid);
	}

	public void Btn1_Click()
	{
	}

	public void Btn3_Click()
	{
		Finished(new OperationCanceledException());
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

	private void Finished(object Result)
	{
		if (!MyConverter.IsExited)
		{
			MyConverter.IsExited = true;
			MyConverter.Result = RuntimeHelpers.GetObjectValue(Result);
			ModBase.RunInUi(Close);
			Thread.Sleep(200);
			ModMain.FrmMain.ShowWindowToTop();
		}
	}

	private void Init()
	{
		UserCode = (string)Data["user_code"];
		DeviceCode = (string)Data["device_code"];
		Website = (string)Data["verification_uri"];
		LabTitle.Text = "登录 Minecraft";
		LabCaption.Text = $"登录网页将自动开启，请在网页中输入 {UserCode}（已自动复制）。" + "\r\n\r\n如果网络环境不佳，网页可能一直加载不出来，届时请使用加速器或 VPN 改善网络环境。\r\n" + $"你也可以用其他设备打开 {Website} 并输入上述代码。";
		CustomEventService.SetEventData(Btn1, Website);
		CustomEventService.SetEventData(Btn2, UserCode);
		ModBase.RunInNewThread(WorkThread, "MyMsgLogin");
	}

	private void WorkThread()
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected Obj, but got Unknown
		Thread.Sleep(2000);
		if (MyConverter.IsExited)
		{
			return;
		}
		ModBase.OpenWebsite(Website);
		ModBase.ClipboardSet(UserCode);
		checked
		{
			Thread.Sleep((Data["interval"].ToObject<int>() - 1) * 1000);
			int num = 0;
			while (!MyConverter.IsExited)
			{
				try
				{
					JObject val = (JObject)StringExtensions.DeserializeJson(ModNet.NetRequestByClient("https://login.microsoftonline.com/consumers/oauth2/v2.0/token", HttpMethod.Post, "grant_type=urn:ietf:params:oauth:grant-type:device_code&client_id=fe72edc2-3a6f-4280-90e8-e2beb64ce7e1&device_code=" + DeviceCode + "&scope=XboxLive.signin%20offline_access", "application/x-www-form-urlencoded", "*/*", 5000 + num * 5000, null, RequireJson: true, null, SimulateBrowserHeaders: false, MakeLog: false));
					ModLaunch.McLaunchLog(string.Format("令牌过期时间：{0} 秒", val["expires_in"]), (LogLevel)1);
					ModMain.Hint("网页登录成功！", ModMain.HintType.Green);
					Finished(new string[2]
					{
						val["access_token"].ToString(),
						val["refresh_token"].ToString()
					});
					break;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					if (!(ex2 is HttpRequestCodeException))
					{
						goto IL_01fb;
					}
					string response = ((HttpRequestCodeException)ex2).Response;
					if (response.Contains("authorization_declined"))
					{
						Finished(new Exception("$你拒绝了 PCL 申请的权限……"));
						ProjectData.ClearProjectError();
						break;
					}
					if (response.Contains("expired_token"))
					{
						Finished(new Exception("$登录用时太长啦，重新试试吧！"));
						ProjectData.ClearProjectError();
						break;
					}
					if (response.Contains("Account security interrupt"))
					{
						Finished(new Exception("$该账号由于安全问题无法登陆，请前往微软账户页获取更多信息。"));
						ProjectData.ClearProjectError();
						break;
					}
					if (response.Contains("service abuse"))
					{
						Finished(new Exception("$非常抱歉，该账号已被微软封禁，无法登录。"));
						ProjectData.ClearProjectError();
						break;
					}
					if (response.Contains("AADSTS70000"))
					{
						Finished(new ModBase.RestartException());
						ProjectData.ClearProjectError();
						break;
					}
					if (!response.Contains("authorization_pending"))
					{
						goto IL_01fb;
					}
					Thread.Sleep(2000);
					ProjectData.ClearProjectError();
					goto end_IL_0104;
					IL_01fb:
					if (num <= 2)
					{
						num++;
						Logger.Warn(ex2, $"登录轮询第 {num} 次失败", (LogBehavior)1, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Pages\\PageLaunch\\MyMsgLogin.xaml.vb");
						Thread.Sleep(2000);
						ProjectData.ClearProjectError();
						continue;
					}
					Finished(new Exception("登录轮询失败", ex2));
					ProjectData.ClearProjectError();
					break;
					end_IL_0104:;
				}
			}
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
