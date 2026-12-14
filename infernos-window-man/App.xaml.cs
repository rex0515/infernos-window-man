using System;
using System.Windows;

namespace infernos_window_man
{
	/// <summary>
	/// Interaction logic for App.xaml
	/// </summary>
	/// 

	public partial class App : Application
	{
		private WindowManager windowManager;
		App()
		{
			string[] args = Environment.GetCommandLineArgs();
			ArgParse argParse = new ArgParse(args);
			argParse.Parse();

			windowManager = new WindowManager();

			var mainWindow = new MainWindow(windowManager, argParse);
			mainWindow.Show();
		}
	}
}
