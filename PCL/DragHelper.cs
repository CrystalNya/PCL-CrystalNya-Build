using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Interop;

namespace PCL;

public class DragHelper
{
	public struct POINT
	{
		public int X;

		public int Y;
	}

	private struct CHANGEFILTERSTRUCT
	{
		public uint cbSize;

		public uint ExtStatus;
	}

	private const uint WM_COPYGLOBALDATA = 73u;

	private const uint WM_COPYDATA = 74u;

	private const uint WM_DROPFILES = 563u;

	private const uint MSGFLT_ALLOW = 1u;

	private const uint MSGFLT_ADD = 1u;

	private const int MAX_PATH = 260;

	public string[] DropFilePaths { get; private set; }

	public POINT DropPoint { get; private set; }

	public HwndSource HwndIntPtrSource { get; set; }

	public event EventHandler DragDrop;

	public void AddHook()
	{
		RemoveDragHook();
		HwndIntPtrSource.AddHook(WndProc);
		IntPtr handle = HwndIntPtrSource.Handle;
		if (IsUserAnAdmin())
		{
			RevokeDragDrop(handle);
		}
		DragAcceptFiles(handle, fAccept: true);
		ChangeMessageFilter(handle);
	}

	public void RemoveDragHook()
	{
		HwndIntPtrSource.RemoveHook(WndProc);
		DragAcceptFiles(HwndIntPtrSource.Handle, fAccept: false);
	}

	private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
	{
		string[] dropFilePaths = null;
		POINT dropPoint = default;
		if (TryGetDropInfo(msg, wParam, ref dropFilePaths, ref dropPoint))
		{
			DropPoint = dropPoint;
			DropFilePaths = dropFilePaths;
			DragDrop?.Invoke(this, EventArgs.Empty);
			handled = true;
		}
		return IntPtr.Zero;
	}

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool ChangeWindowMessageFilterEx(IntPtr hWnd, uint msg, uint action, ref CHANGEFILTERSTRUCT pChangeFilterStruct);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool ChangeWindowMessageFilter(uint msg, uint flags);

	[DllImport("shell32.dll")]
	private static extern void DragAcceptFiles(IntPtr hWnd, bool fAccept);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
	private static extern uint DragQueryFile(IntPtr hWnd, uint iFile, StringBuilder lpszFile, int cch);

	[DllImport("shell32.dll")]
	private static extern bool DragQueryPoint(IntPtr hDrop, ref POINT lppt);

	[DllImport("shell32.dll")]
	private static extern void DragFinish(IntPtr hDrop);

	[DllImport("ole32.dll")]
	private static extern int RevokeDragDrop(IntPtr hWnd);

	[DllImport("shell32.dll")]
	private static extern bool IsUserAnAdmin();

	private static void ChangeMessageFilter(IntPtr handle)
	{
		Version version = Environment.OSVersion.Version;
		if (version < new Version(6, 0))
		{
			return;
		}
		bool supportsWindowFilter = version >= new Version(6, 1);
		var filter = new CHANGEFILTERSTRUCT { cbSize = 8u };
		foreach (uint message in new[] { WM_DROPFILES, WM_COPYGLOBALDATA, WM_COPYDATA })
		{
			bool changed = supportsWindowFilter
				? ChangeWindowMessageFilterEx(handle, message, MSGFLT_ALLOW, ref filter)
				: ChangeWindowMessageFilter(message, MSGFLT_ADD);
			if (!changed)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
		}
	}

	private static bool TryGetDropInfo(int msg, IntPtr wParam, ref string[] dropFilePaths, ref POINT dropPoint)
	{
		dropFilePaths = null;
		dropPoint = default;
		if (msg != WM_DROPFILES)
		{
			return false;
		}
		uint num = DragQueryFile(wParam, uint.MaxValue, null, 0);
		checked
		{
			dropFilePaths = new string[(int)num - 1 + 1];
			uint num2 = (uint)((int)num - 1);
			for (uint num3 = 0u; num3 <= num2; num3++)
			{
				StringBuilder stringBuilder = new StringBuilder(MAX_PATH);
				if (unchecked((long)DragQueryFile(wParam, num3, stringBuilder, stringBuilder.Capacity)) > 0L)
				{
					dropFilePaths[(int)num3] = stringBuilder.ToString();
				}
			}
			DragQueryPoint(wParam, ref dropPoint);
			DragFinish(wParam);
			return true;
		}
	}
}
