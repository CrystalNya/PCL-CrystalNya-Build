using System;
using System.Threading;
using CrystalNyaCore;
using CrystalNyaCore.Extensions;
using Microsoft.VisualBasic;

namespace PCL;

public class PclLogger : FileLogger
{
	private int _handlingBehavior;
	private bool _fatalDialogShown;

	internal static volatile bool FilterEnabled;

	public override void HandleBehavior(string rawMessage, string formattedMessage, LogBehavior behavior, Exception exception)
	{
		if (!FilterEnabled || ModBase.IsProgramEnding || behavior == LogBehavior.None ||
			Interlocked.Exchange(ref _handlingBehavior, 1) != 0)
		{
			return;
		}

		try
		{
			switch (behavior)
			{
			case LogBehavior.ToastIfDebug when ModBase.ModeDebug:
				ModMain.Hint("[调试模式] " + FormatUserMessage(rawMessage, exception, includeDetails: false),
					ModMain.HintType.Blue, Log: false);
				break;
			case LogBehavior.Toast:
				ModMain.Hint(FormatUserMessage(rawMessage, exception, includeDetails: false),
					ModMain.HintType.Red, Log: false);
				break;
			case LogBehavior.Alert:
			case LogBehavior.AlertThenFeedback:
				ModMain.MyMsgBox(FormatUserMessage(rawMessage, exception, includeDetails: true),
					"错误", "确定", "", "", IsWarn: true);
				break;
			case LogBehavior.AlertThenCrash:
				if (_fatalDialogShown)
				{
					Thread.Sleep(2000);
				}
				else
				{
					string message = FormatUserMessage(rawMessage, exception, includeDetails: true);
					_fatalDialogShown = true;
					Interaction.MsgBox(message, MsgBoxStyle.OkOnly | MsgBoxStyle.Critical, "错误");
				}
				FormMain.EndProgramForce(ModBase.ProcessReturnValues.Exception);
				break;
			}
		}
		finally
		{
			Volatile.Write(ref _handlingBehavior, 0);
		}
	}

	private static string FormatUserMessage(string rawMessage, Exception exception, bool includeDetails)
	{
		string message = rawMessage ?? string.Empty;
		if (exception != null)
		{
			message = (rawMessage == null ? string.Empty : $"{rawMessage}：") +
				ExceptionExtensions.GetDisplay(exception, includeDetails);
		}
		return ModMinecraft.FilterUserName(ModMinecraft.FilterAccessToken(message, '*'), '*');
	}
}
