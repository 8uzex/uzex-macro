using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MiniGameHelper
{
	// Token: 0x02000006 RID: 6
	public sealed class GameChoice : RadioButton
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002B26 File Offset: 0x00000D26
		protected override bool ShowFocusCues
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002B2C File Offset: 0x00000D2C
		public GameChoice(GameKind? kind)
		{
			this.Kind = kind;
			base.Appearance = Appearance.Button;
			this.AutoSize = false;
			base.FlatStyle = FlatStyle.Flat;
			this.Font = JessTheme.Game;
			this.Cursor = Cursors.Hand;
			base.AccessibleName = ((kind == null) ? "Ghi / Phát" : ((kind == GameKind.Turtle) ? "Rùa + bạch tuột" : "Enzo + Long Điếu Hải"));
			base.AccessibleDescription = ((kind == null) ? "Ghi và phát chuột trái và phím kỹ năng. F5 để ghi, F6 để phát lại." : ((kind == GameKind.Turtle) ? "F8 bắt đầu Rùa và bạch tuột" : "F7 bắt đầu Enzo và Long Điếu Hải"));
			this.Text = base.AccessibleName;
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002BFB File Offset: 0x00000DFB
		protected override void OnMouseEnter(EventArgs e)
		{
			this.hover = true;
			base.Invalidate();
			base.OnMouseEnter(e);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002C11 File Offset: 0x00000E11
		protected override void OnMouseLeave(EventArgs e)
		{
			this.hover = false;
			base.Invalidate();
			base.OnMouseLeave(e);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002C27 File Offset: 0x00000E27
		protected override void OnCheckedChanged(EventArgs e)
		{
			base.Invalidate();
			base.OnCheckedChanged(e);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002C36 File Offset: 0x00000E36
		protected override void OnGotFocus(EventArgs e)
		{
			base.Invalidate();
			base.OnGotFocus(e);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002C45 File Offset: 0x00000E45
		protected override void OnLostFocus(EventArgs e)
		{
			base.Invalidate();
			base.OnLostFocus(e);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002C54 File Offset: 0x00000E54
		protected override void OnEnabledChanged(EventArgs e)
		{
			base.Invalidate();
			base.OnEnabledChanged(e);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002C64 File Offset: 0x00000E64
		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			graphics.Clear(JessTheme.Canvas);
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			float num = (float)base.Width / 254f;
			RectangleF rectangleF = new RectangleF(1f, 1f, (float)(base.Width - 3), (float)(base.Height - 3));
			JessTheme.Fill(graphics, rectangleF, 2f, base.Checked ? JessTheme.Selected : ((this.hover && base.Enabled) ? JessTheme.Hover : JessTheme.Surface));
			if (!base.Checked) { JessTheme.Outline(graphics, rectangleF, 2f, JessTheme.Border, 1f); }
			RectangleF rectangleF2 = new RectangleF(((float)base.Width - 94f * num) / 2f, 13f * num, 94f * num, 60f * num);
			if (this.Kind != null)
			{
				JessTheme.GameIcon(graphics, this.Kind.Value, rectangleF2, base.Checked);
			}
			else
			{
				GraphicsState graphicsState = graphics.Save();
				graphics.TranslateTransform(rectangleF2.X, rectangleF2.Y);
				graphics.ScaleTransform(rectangleF2.Width / 94f, rectangleF2.Height / 60f);
				using (Pen pen = new Pen(base.Checked ? JessTheme.Ink : JessTheme.Text, 3f))
				{
					graphics.DrawEllipse(pen, 6, 16, 28, 28);
					graphics.DrawEllipse(pen, 14, 24, 12, 12);
					graphics.DrawPolygon(pen, new PointF[]
					{
						new PointF(53f, 10f),
						new PointF(83f, 30f),
						new PointF(53f, 50f)
					});
				}
				graphics.Restore(graphicsState);
			}
			JessTheme.TextAt(graphics, base.AccessibleName, JessTheme.Action, base.Checked ? JessTheme.Ink : JessTheme.Text, new Rectangle(5, (int)(80f * num), base.Width - 10, (int)(39f * num)), TextFormatFlags.HorizontalCenter | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
			JessTheme.TextAt(graphics, (this.Kind == null) ? "F5 ghi · F6 phát" : ((this.Kind == GameKind.Turtle) ? "F8 · Chạy" : "F7 · Chạy"), JessTheme.Small, base.Checked ? JessTheme.Ink : JessTheme.Muted, new Rectangle(0, (int)(123f * num), base.Width, (int)(31f * num)), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
			if (this.Focused && this.ShowFocusCues)
			{
				JessTheme.Outline(graphics, new RectangleF(5f, 5f, (float)(base.Width - 11), (float)(base.Height - 11)), 2f, base.Checked ? JessTheme.Ink : JessTheme.Text, 1f);
			}
		}

		// Token: 0x0400001A RID: 26
		public readonly GameKind? Kind;

		// Token: 0x0400001B RID: 27
		private bool hover;
	}
}
