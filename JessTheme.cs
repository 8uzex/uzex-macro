using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MiniGameHelper
{
	// Token: 0x02000005 RID: 5
	public static class JessTheme
	{
		// Token: 0x06000008 RID: 8 RVA: 0x00002518 File Offset: 0x00000718
		public static GraphicsPath Rounded(RectangleF r, float radius)
		{
			float num = radius * 2f;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(r.X, r.Y, num, num, 180f, 90f);
			graphicsPath.AddArc(r.Right - num, r.Y, num, num, 270f, 90f);
			graphicsPath.AddArc(r.Right - num, r.Bottom - num, num, num, 0f, 90f);
			graphicsPath.AddArc(r.X, r.Bottom - num, num, num, 90f, 90f);
			graphicsPath.CloseFigure();
			return graphicsPath;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000025C4 File Offset: 0x000007C4
		public static void Fill(Graphics g, RectangleF r, float radius, Color color)
		{
			using (GraphicsPath graphicsPath = JessTheme.Rounded(r, radius))
			{
				using (Brush brush = new SolidBrush(color))
				{
					g.FillPath(brush, graphicsPath);
				}
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x0000261C File Offset: 0x0000081C
		public static void Outline(Graphics g, RectangleF r, float radius, Color color, float width)
		{
			using (GraphicsPath graphicsPath = JessTheme.Rounded(r, radius))
			{
				using (Pen pen = new Pen(color, width))
				{
					g.DrawPath(pen, graphicsPath);
				}
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002678 File Offset: 0x00000878
		public static void TextAt(Graphics g, string text, Font font, Color color, Rectangle r, TextFormatFlags flags)
		{
			TextRenderer.DrawText(g, text, font, r, color, flags | TextFormatFlags.NoPadding);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002690 File Offset: 0x00000890
		public static void GameIcon(Graphics g, GameKind kind, RectangleF bounds, bool selected)
		{
			GraphicsState graphicsState = g.Save();
			g.TranslateTransform(bounds.X, bounds.Y);
			g.ScaleTransform(bounds.Width / 112f, bounds.Height / 72f);
			Color color = (selected ? JessTheme.Ink : JessTheme.Text);
			using (Pen pen = new Pen(color, 2.7f))
			{
				pen.StartCap = (pen.EndCap = LineCap.Round);
				pen.LineJoin = LineJoin.Round;
				if (kind == GameKind.Turtle)
				{
					GraphicsState turtleState = g.Save();
					g.TranslateTransform(2f, 15f);
					g.ScaleTransform(0.62f, 0.62f);
					pen.Width = 4.2f;
					g.DrawEllipse(pen, 34, 14, 44, 46);
					g.DrawEllipse(pen, 48, 2, 16, 11);
					g.DrawLine(pen, 29, 23, 20, 17);
					g.DrawLine(pen, 29, 45, 20, 52);
					g.DrawLine(pen, 83, 23, 92, 17);
					g.DrawLine(pen, 83, 45, 92, 52);
					g.DrawLine(pen, 56, 61, 56, 68);
					PointF[] array = new PointF[]
					{
						new PointF(56f, 24f),
						new PointF(66f, 30f),
						new PointF(66f, 42f),
						new PointF(56f, 49f),
						new PointF(46f, 42f),
						new PointF(46f, 30f)
					};
					g.DrawPolygon(pen, array);
					g.DrawLine(pen, 56, 24, 56, 15);
					g.DrawLine(pen, 66, 30, 75, 25);
					g.DrawLine(pen, 66, 42, 74, 49);
					g.DrawLine(pen, 46, 30, 37, 25);
					g.DrawLine(pen, 46, 42, 38, 49);
					g.DrawLine(pen, 56, 49, 56, 59);
					g.Restore(turtleState);
					GraphicsState squidState = g.Save();
					g.TranslateTransform(64f, 4f);
					g.ScaleTransform(0.8f, 0.8f);
					pen.Width = 3.4f;
					g.DrawPolygon(pen, new PointF[] { new PointF(22f, 0f), new PointF(36f, 20f), new PointF(8f, 20f) });
					g.DrawPolygon(pen, new PointF[] { new PointF(4f, 12f), new PointF(14f, 14f), new PointF(12f, 22f) });
					g.DrawPolygon(pen, new PointF[] { new PointF(40f, 12f), new PointF(30f, 14f), new PointF(32f, 22f) });
					g.DrawEllipse(pen, 8f, 16f, 28f, 14f);
					g.DrawEllipse(pen, 14f, 20f, 5f, 5f);
					g.DrawEllipse(pen, 25f, 20f, 5f, 5f);
					foreach (int dx in new int[] { 10, 17, 27, 34 })
					{
						g.DrawCurve(pen, new PointF[] { new PointF(dx, 30f), new PointF(dx + (dx - 22) / 4, 40f), new PointF(dx - (dx - 22) / 6, 50f) });
					}
					g.Restore(squidState);
				}
				else
				{
					using (Pen bar = new Pen(color, 2.7f))
					{
						g.DrawRectangle(bar, 6f, 23f, 100f, 28f);
					}
					JessTheme.Fill(g, new RectangleF(40f, 29f, 32f, 16f), 0f, color);
					JessTheme.Fill(g, new RectangleF(20f, 13f, 5f, 48f), 2f, color);
					g.DrawLine(pen, 36, 6, 47, 6);
					g.DrawLine(pen, 47, 6, 43, 2);
					g.DrawLine(pen, 75, 67, 64, 67);
					g.DrawLine(pen, 64, 67, 68, 71);
				}
			}
			g.Restore(graphicsState);
		}

		// Token: 0x04000009 RID: 9
		public static readonly Color Canvas = Color.FromArgb(10, 10, 10);

		// Token: 0x0400000A RID: 10
		public static readonly Color Surface = Color.FromArgb(21, 21, 21);

		// Token: 0x0400000B RID: 11
		public static readonly Color Hover = Color.FromArgb(35, 35, 35);

		// Token: 0x0400000C RID: 12
		public static readonly Color Selected = Color.FromArgb(255, 255, 255);

		// Token: 0x0400000D RID: 13
		public static readonly Color Border = Color.FromArgb(42, 42, 42);

		// Token: 0x0400000E RID: 14
		public static readonly Color Text = Color.FromArgb(255, 255, 255);

		// Token: 0x0400000F RID: 15
		public static readonly Color Muted = Color.FromArgb(138, 138, 138);

		// Token: 0x04000010 RID: 16
		public static readonly Color Green = Color.FromArgb(74, 196, 130);

		// Token: 0x04000011 RID: 17
		public static readonly Color Rose = Color.FromArgb(232, 96, 110);

		// Token: 0x04000012 RID: 18
		public static readonly Color Blue = Color.FromArgb(255, 255, 255);

		// Token: 0x04000013 RID: 19
		public static readonly Color Ink = Color.FromArgb(10, 10, 10);

		// Token: 0x04000014 RID: 20
		public static readonly Font Title = new Font("Segoe UI", 22f, FontStyle.Bold);

		// Token: 0x04000015 RID: 21
		public static readonly Font Game = new Font("Segoe UI", 14f, FontStyle.Bold);

		// Token: 0x04000016 RID: 22
		public static readonly Font Body = new Font("Segoe UI", 10.5f);

		// Token: 0x04000017 RID: 23
		public static readonly Font Small = new Font("Segoe UI", 9f);

		// Token: 0x04000018 RID: 24
		public static readonly Font Action = new Font("Segoe UI", 11f, FontStyle.Bold);

		// Token: 0x04000019 RID: 25
		public static readonly Font State = new Font("Segoe UI", 14f, FontStyle.Bold);
	}
}
