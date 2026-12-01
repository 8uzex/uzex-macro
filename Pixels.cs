using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace MiniGameHelper
{
	// Token: 0x0200000C RID: 12
	public sealed class Pixels
	{
		// Token: 0x0600003E RID: 62 RVA: 0x00004BAC File Offset: 0x00002DAC
		public Pixels(Pixels source, Rectangle area)
		{
			if (area.Left < 0 || area.Top < 0 || area.Right > source.Width || area.Bottom > source.Height)
			{
				throw new ArgumentException("Crop outside frame.");
			}
			this.Width = area.Width;
			this.Height = area.Height;
			this.data = new byte[this.Width * this.Height * 4];
			for (int i = 0; i < this.Height; i++)
			{
				Buffer.BlockCopy(source.data, ((area.Y + i) * source.Width + area.X) * 4, this.data, i * this.Width * 4, this.Width * 4);
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00004C80 File Offset: 0x00002E80
		public Pixels(Bitmap bitmap)
		{
			this.Width = bitmap.Width;
			this.Height = bitmap.Height;
			this.data = new byte[this.Width * this.Height * 4];
			this.Update(bitmap);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00004CCC File Offset: 0x00002ECC
		public void Update(Bitmap bitmap)
		{
			if (bitmap.Width != this.Width || bitmap.Height != this.Height)
			{
				throw new ArgumentException("Frame size changed.");
			}
			BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, this.Width, this.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
			try
			{
				for (int i = 0; i < this.Height; i++)
				{
					Marshal.Copy(IntPtr.Add(bitmapData.Scan0, i * bitmapData.Stride), this.data, i * this.Width * 4, this.Width * 4);
				}
			}
			finally
			{
				bitmap.UnlockBits(bitmapData);
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00004D7C File Offset: 0x00002F7C
		public Color At(int x, int y)
		{
			x = Math.Max(0, Math.Min(this.Width - 1, x));
			y = Math.Max(0, Math.Min(this.Height - 1, y));
			int num = (y * this.Width + x) * 4;
			return Color.FromArgb((int)this.data[num + 2], (int)this.data[num + 1], (int)this.data[num]);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00004DE4 File Offset: 0x00002FE4
		public double L(int x, int y)
		{
			x = Math.Max(0, Math.Min(this.Width - 1, x));
			y = Math.Max(0, Math.Min(this.Height - 1, y));
			int num = (y * this.Width + x) * 4;
			return (double)this.data[num + 2] * 0.299 + (double)this.data[num + 1] * 0.587 + (double)this.data[num] * 0.114;
		}

		// Token: 0x0400003F RID: 63
		public readonly int Width;

		// Token: 0x04000040 RID: 64
		public readonly int Height;

		// Token: 0x04000041 RID: 65
		private readonly byte[] data;
	}
}
