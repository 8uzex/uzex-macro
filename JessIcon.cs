using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace MiniGameHelper
{
	// Token: 0x02000009 RID: 9
	public static class JessIcon
	{
		// Token: 0x06000022 RID: 34
		[DllImport("user32.dll")]
		private static extern bool DestroyIcon(IntPtr icon);

		// Token: 0x06000023 RID: 35 RVA: 0x0000336C File Offset: 0x0000156C
		public static Bitmap Bitmap(int size, Color accent)
		{
			Bitmap bitmap = new Bitmap(size, size, PixelFormat.Format32bppArgb);
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				graphics.ScaleTransform((float)size / 64f, (float)size / 64f);
				JessTheme.Fill(graphics, new RectangleF(1f, 1f, 62f, 62f), 15f, accent);
				using (Pen pen = new Pen(JessTheme.Ink, 6f))
				{
					pen.StartCap = (pen.EndCap = LineCap.Round);
					graphics.DrawLines(pen, new PointF[]
					{
						new PointF(18f, 19f),
						new PointF(32f, 46f),
						new PointF(46f, 19f)
					});
				}
			}
			return bitmap;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x0000348C File Offset: 0x0000168C
		public static Icon Create(Color accent)
		{
			Icon icon;
			using (Bitmap bitmap = JessIcon.Bitmap(64, accent))
			{
				IntPtr hicon = bitmap.GetHicon();
				try
				{
					icon = (Icon)Icon.FromHandle(hicon).Clone();
				}
				finally
				{
					JessIcon.DestroyIcon(hicon);
				}
			}
			return icon;
		}
	}
}
