using System;
using System.Runtime.InteropServices;

namespace infernos_window_man
{
	public class WindowManager
	{
		private IntPtr handle;

		public WindowManager()
		{
			handle = GetForegroundWindow();
		}

		[StructLayout(LayoutKind.Sequential)]
		public struct RECT
		{
			public int Left;
			public int Top;
			public int Right;
			public int Bottom;
		}

		[DllImport("user32.dll")]
		private static extern IntPtr GetForegroundWindow();

		[DllImport("user32.dll", SetLastError = true)]
		private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

		[DllImport("user32.dll", SetLastError = true)]
		private static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);

		[DllImport("user32.dll", SetLastError = true)]
		private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

		[DllImport("user32.dll")]
		private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

		public void ResizeFocusedWindow(int x, int y, int w, int h)
		{
			if (handle != IntPtr.Zero)
			{
				SetWindowLong(handle, -16, GetWindowLong(handle, -16) & ~0x01000000);
				MoveWindow(handle, x, y, w, h, true);
			}
		}
	}
}
