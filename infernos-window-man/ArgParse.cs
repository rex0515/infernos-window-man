using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace infernos_window_man
{
	public class ArgParse
	{
		public string Color
		{
			get
			{
				if (field == null || !field.StartsWith("#") || field.Length != 7)
					return null;
				return field;
			}

			private set;
		}

		public double? Opacity
		{
			get
			{
				if (field < 0.0d || field > 1.0d)
					return null;
				return field;
			}

			private set;
		}

		public int? Thickness
		{
			get
			{
				if (field < 0)
					return null;
				return field;
			}

			private set;
		}

		private string[] argv;


		public ArgParse(string[] argv)
		{
			this.argv = argv;
		}

		public void Parse()
		{
			for (int i = 0; i < argv.Length; i++)
			{
				switch (argv[i])
				{
					case "--color":
						if (i + 1 < argv.Length)
						{
							Color = argv[i + 1];
							i++;
						}
						break;
					case "--opacity":
						if (i + 1 < argv.Length && double.TryParse(argv[i + 1], out double opacity))
						{
							Opacity = opacity;
							i++;
						}
						break;
					case "--line-thickness":
						if (i + 1 < argv.Length && int.TryParse(argv[i + 1], out int thickness))
						{
							Thickness = thickness;
							i++;
						}
						break;
				}
			}
		}
	}
}
