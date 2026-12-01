using System;
using System.Net;
using System.Threading;
using System.Windows.Forms;

namespace MiniGameHelper
{
	// Token: 0x0200000B RID: 11
	internal static class Program
	{
		// Token: 0x0600003D RID: 61 RVA: 0x00004B34 File Offset: 0x00002D34
		[STAThread]
		private static int Main()
		{
			Native.SetProcessDPIAware();
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			bool flag;
			using (new Mutex(true, "Local\\MiniGameHelper-v2", out flag))
			{
				if (!flag)
				{
					MessageBox.Show("Một bản công cụ đang mở. Đóng bản cũ trước khi mở công cụ mới.", "Izen x 3666");
					return 1;
				}
				ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
				Application.Run(new LicenceHome());
			}
			return 0;
		}
	}
}
