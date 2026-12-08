using System;
using System.Runtime.CompilerServices;
using System.Threading;
using CrystalNyaCore;
using CrystalNyaCore.Extensions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace PCL;

public class PclLogger : FileLogger
{
	private bool _0024STATIC_0024HandleBehavior_00242041EE1181E11280D1_0024FirstTrigger;

	private StaticLocalInitFlag _0024STATIC_0024HandleBehavior_00242041EE1181E11280D1_0024FirstTrigger_0024Init;

	private volatile bool _inFormat;

	internal static volatile bool FilterEnabled;

	public override void HandleBehavior(string RawMessage, string FormattedMessage, LogBehavior Behavior, Exception Ex)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected I4, but got Unknown
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Invalid comparison between Unknown and I4
		if (ModBase.IsProgramEnding)
		{
			return;
		}
		if (InHandleBehavior || !FilterEnabled)
		{
			return;
		}
		InHandleBehavior = true;
		try
		{
			HandleBehaviorInternal(RawMessage, FormattedMessage, Behavior, Ex);
		}
		finally
		{
			InHandleBehavior = false;
		}
	}

	private volatile bool InHandleBehavior;

	private void HandleBehaviorInternal(string RawMessage, string FormattedMessage, LogBehavior Behavior, Exception Ex)
	{
		((BaseLogger)this).HandleBehavior(RawMessage, FormattedMessage, Behavior, Ex);
		string raw = ((Ex == null) ? RawMessage : (((RawMessage == null) ? "" : $"{RawMessage}：") + ExceptionExtensions.GetDisplay(Ex, false)));
		raw = ModMinecraft.FilterUserName(ModMinecraft.FilterAccessToken(raw, '*'), '*');
		string raw2 = ((Ex == null) ? RawMessage : (((RawMessage == null) ? "" : $"{RawMessage}：") + ExceptionExtensions.GetDisplay(Ex, true)));
		raw2 = ModMinecraft.FilterUserName(ModMinecraft.FilterAccessToken(raw2, '*'), '*');
		switch ((int)Behavior)
		{
		case 1:
			if (ModBase.ModeDebug)
			{
				ModMain.Hint("[调试模式] " + raw, ModMain.HintType.Blue, Log: false);
			}
			break;
		case 2:
			ModMain.Hint(raw, ModMain.HintType.Red, Log: false);
			break;
		case 3:
			ModMain.MyMsgBox(raw2, "错误", "确定", "", "", IsWarn: true);
			break;
		case 4:
			// 2.14：按需求去掉「反馈」按钮、跳转链接和求助反馈的文案，只弹一个「确定」的错误提示
			ModMain.MyMsgBox(raw2, "错误", "确定", "", "", IsWarn: true);
			break;
		case 5:
		{
			if (_0024STATIC_0024HandleBehavior_00242041EE1181E11280D1_0024FirstTrigger_0024Init == null)
			{
				Interlocked.CompareExchange(ref _0024STATIC_0024HandleBehavior_00242041EE1181E11280D1_0024FirstTrigger_0024Init, new StaticLocalInitFlag(), null);
			}
			bool lockTaken = false;
			try
			{
				Monitor.Enter(_0024STATIC_0024HandleBehavior_00242041EE1181E11280D1_0024FirstTrigger_0024Init, ref lockTaken);
				if (_0024STATIC_0024HandleBehavior_00242041EE1181E11280D1_0024FirstTrigger_0024Init.State == 0)
				{
					_0024STATIC_0024HandleBehavior_00242041EE1181E11280D1_0024FirstTrigger_0024Init.State = 2;
					_0024STATIC_0024HandleBehavior_00242041EE1181E11280D1_0024FirstTrigger = true;
				}
				else if (_0024STATIC_0024HandleBehavior_00242041EE1181E11280D1_0024FirstTrigger_0024Init.State == 2)
				{
					throw new IncompleteInitialization();
				}
			}
			finally
			{
				_0024STATIC_0024HandleBehavior_00242041EE1181E11280D1_0024FirstTrigger_0024Init.State = 1;
				if (lockTaken)
				{
					Monitor.Exit(_0024STATIC_0024HandleBehavior_00242041EE1181E11280D1_0024FirstTrigger_0024Init);
				}
			}
			if (_0024STATIC_0024HandleBehavior_00242041EE1181E11280D1_0024FirstTrigger)
			{
				_0024STATIC_0024HandleBehavior_00242041EE1181E11280D1_0024FirstTrigger = false;
				// 2.14：按需求去掉「反馈」询问与跳转链接，只提示错误本身
				Interaction.MsgBox(raw2, MsgBoxStyle.OkOnly | MsgBoxStyle.Critical, "错误");
			}
			else
			{
				Thread.Sleep(2000);
			}
			FormMain.EndProgramForce(ModBase.ProcessReturnValues.Exception);
			break;
		}
		}
	}
}
