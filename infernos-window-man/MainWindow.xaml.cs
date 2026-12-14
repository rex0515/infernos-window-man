using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Shapes;

namespace infernos_window_man
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		private int clicks = 0;
		private Point[] pos = new Point[2];

		private WindowManager wm;

		[DllImport("user32.dll")]
		private static extern bool SetForegroundWindow(IntPtr hWnd);

		[DllImport("user32.dll")]
		private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

		public MainWindow(WindowManager wm, ArgParse argParse)
		{
			InitializeComponent();

			if (argParse.Color != null)
			{
				BoundsRect.Stroke = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFromString(argParse.Color);
			}

			if (argParse.Opacity is double opacity)
			{
				this.Opacity = opacity;
			}

			if (argParse.Thickness is int thickness)
			{
				BoundsRect.StrokeThickness = thickness;
			}
			
			this.wm = wm;
			this.ContentRendered += (s, e) =>
			{
				keybd_event(0x12, 0, 0x0001 | 0, UIntPtr.Zero);
				keybd_event(0x12, 0, 0x0001 | 0x0002, UIntPtr.Zero);

				var handle = new WindowInteropHelper(this).Handle;
				SetForegroundWindow(handle);

				this.Activate();
				this.Focus();
			};
		}

		private void Window_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.Escape)
			{
				this.Close();
			}
		}

		private void Window_MouseDown(object sender, MouseButtonEventArgs e)
		{
			pos[clicks] = e.GetPosition(this);
			clicks++;

			switch (clicks)
			{
				case 1:
					BoundsRect.Visibility = Visibility.Visible;

					Canvas.SetLeft(BoundsRect, pos[clicks - 1].X);
					Canvas.SetTop(BoundsRect, pos[clicks - 1].Y);
					break;
				case 2:
					Point p0 = this.PointToScreen(pos[0]);
					Point p1 = this.PointToScreen(pos[1]);

					wm.ResizeFocusedWindow((int)p0.X, (int)p0.Y, (int)Math.Abs(p1.X - p0.X), (int)Math.Abs(p1.Y - p0.Y));

					this.Close();
					break;
			}

			
		}

		private void Window_MouseMove(object sender, MouseEventArgs e)
		{
			if (clicks == 0) return;

			Point current_pos = e.GetPosition(this);

			double calc_w = current_pos.X - pos[0].X;
			if (calc_w < 0.0d)
			{
				Canvas.SetLeft(BoundsRect, current_pos.X);
				calc_w *= -1;
			}

			double calc_h = current_pos.Y - pos[0].Y;
			if (calc_h < 0.0d)
			{
				Canvas.SetTop(BoundsRect, current_pos.Y);
				calc_h *= -1;
			}

			BoundsRect.Width = calc_w;
			BoundsRect.Height = calc_h;
		}
	}
}
