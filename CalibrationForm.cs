using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace MiniGameHelper
{
	// Token: 0x02000003 RID: 3
	internal sealed class CalibrationForm : Form
	{
		// Token: 0x06000002 RID: 2 RVA: 0x000020C8 File Offset: 0x000002C8
		public CalibrationForm(GameKind kind)
		{
			this.kind = kind;
			this.desktop = SystemInformation.VirtualScreen;
			this.image = new Bitmap(this.desktop.Width, this.desktop.Height, PixelFormat.Format32bppArgb);
			using (Graphics graphics = Graphics.FromImage(this.image))
			{
				graphics.CopyFromScreen(this.desktop.Location, Point.Empty, this.desktop.Size);
			}
			base.FormBorderStyle = FormBorderStyle.None;
			base.StartPosition = FormStartPosition.Manual;
			base.Bounds = this.desktop;
			base.TopMost = true;
			this.DoubleBuffered = true;
			base.KeyPreview = true;
			this.Cursor = Cursors.Cross;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000021A4 File Offset: 0x000003A4
		protected override void OnPaint(PaintEventArgs e)
		{
			e.Graphics.DrawImageUnscaled(this.image, 0, 0);
			string text;
			if (this.kind == GameKind.Slider)
			{
				text = ((this.Points.Count == 0) ? "Chọn góc trên trái của thanh trượt (gồm phần nhô lên của con trượt blue)." : "Chọn góc dưới phải của thanh trượt (gồm phần nhô xuống của con trượt blue).");
			}
			else
			{
				text = "Chọn tâm vạch trắng ngang làn " + (new string[] { "A", "S", "D" })[this.Points.Count] + ".";
			}
			using (Brush brush = new SolidBrush(Color.FromArgb(225, 22, 28, 35)))
			{
				e.Graphics.FillRectangle(brush, 12, 12, Math.Min(1000, base.Width - 24), 80);
			}
			using (Font font = new Font("Segoe UI", 13f, FontStyle.Bold))
			{
				e.Graphics.DrawString(text + "\nChuột phải: lùi một điểm. Esc: hủy.", font, Brushes.White, 24f, 22f);
			}
			foreach (Point point in this.Points)
			{
				int num = point.X - this.desktop.X;
				int num2 = point.Y - this.desktop.Y;
				e.Graphics.DrawEllipse(Pens.Lime, num - 8, num2 - 8, 16, 16);
				e.Graphics.DrawLine(Pens.Lime, num - 20, num2, num + 20, num2);
			}
			if (this.kind == GameKind.Slider && this.Points.Count == 1)
			{
				Point point2 = this.Points[0];
				Point point3 = base.PointToClient(Cursor.Position);
				e.Graphics.DrawRectangle(Pens.Lime, point2.X - this.desktop.X, point2.Y - this.desktop.Y, Math.Max(1, point3.X - (point2.X - this.desktop.X)), Math.Max(1, point3.Y - (point2.Y - this.desktop.Y)));
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002438 File Offset: 0x00000638
		protected override void OnMouseMove(MouseEventArgs e)
		{
			if (this.kind == GameKind.Slider)
			{
				base.Invalidate();
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000244C File Offset: 0x0000064C
		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right)
			{
				if (this.Points.Count > 0)
				{
					this.Points.RemoveAt(this.Points.Count - 1);
				}
				base.Invalidate();
				return;
			}
			if (e.Button != MouseButtons.Left)
			{
				return;
			}
			this.Points.Add(base.PointToScreen(e.Location));
			if (this.Points.Count == ((this.kind == GameKind.Slider) ? 2 : 3))
			{
				base.DialogResult = DialogResult.OK;
				base.Close();
				return;
			}
			base.Invalidate();
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000024E6 File Offset: 0x000006E6
		protected override void OnKeyDown(KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				base.DialogResult = DialogResult.Cancel;
				base.Close();
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000024FF File Offset: 0x000006FF
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.image.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x04000001 RID: 1
		private readonly Bitmap image;

		// Token: 0x04000002 RID: 2
		private readonly Rectangle desktop;

		// Token: 0x04000003 RID: 3
		private readonly GameKind kind;

		// Token: 0x04000004 RID: 4
		public readonly List<Point> Points = new List<Point>();
	}
}
