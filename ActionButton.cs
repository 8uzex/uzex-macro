using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MiniGameHelper
{
	// Token: 0x02000007 RID: 7
	public sealed class ActionButton : Button
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000017 RID: 23 RVA: 0x0000304C File Offset: 0x0000124C
		protected override bool ShowFocusCues
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000304F File Offset: 0x0000124F
		public ActionButton(bool stop)
		{
			this.StopAction = stop;
			this.AutoSize = false;
			base.FlatStyle = FlatStyle.Flat;
			this.Font = JessTheme.Action;
			this.Cursor = Cursors.Hand;
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x0000308E File Offset: 0x0000128E
		protected override void OnMouseEnter(EventArgs e)
		{
			this.hover = true;
			base.Invalidate();
			base.OnMouseEnter(e);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000030A4 File Offset: 0x000012A4
		protected override void OnMouseLeave(EventArgs e)
		{
			this.hover = (this.pressed = false);
			base.Invalidate();
			base.OnMouseLeave(e);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000030CE File Offset: 0x000012CE
		protected override void OnMouseDown(MouseEventArgs e)
		{
			this.pressed = true;
			base.Invalidate();
			base.OnMouseDown(e);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000030E4 File Offset: 0x000012E4
		protected override void OnMouseUp(MouseEventArgs e)
		{
			this.pressed = false;
			base.Invalidate();
			base.OnMouseUp(e);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000030FA File Offset: 0x000012FA
		protected override void OnGotFocus(EventArgs e)
		{
			base.Invalidate();
			base.OnGotFocus(e);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00003109 File Offset: 0x00001309
		protected override void OnLostFocus(EventArgs e)
		{
			base.Invalidate();
			base.OnLostFocus(e);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00003118 File Offset: 0x00001318
		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			graphics.Clear(JessTheme.Canvas);
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			Color color = JessTheme.Text;
			Color color2 = (this.Highlighted ? (this.hover ? Color.FromArgb(217, 217, 217) : color) : (this.hover ? JessTheme.Hover : JessTheme.Surface));
			if (this.pressed)
			{
				color2 = Color.FromArgb(190, 190, 190);
			}
			JessTheme.Fill(graphics, new RectangleF(1f, 1f, (float)(base.Width - 3), (float)(base.Height - 3)), 2f, color2);
			if (!this.Highlighted)
			{
				JessTheme.Outline(graphics, new RectangleF(1f, 1f, (float)(base.Width - 3), (float)(base.Height - 3)), 2f, JessTheme.Border, 1f);
			}
			Color color3 = (this.Highlighted ? JessTheme.Ink : JessTheme.Text);
			JessTheme.TextAt(graphics, this.Text, this.Font, color3, new Rectangle(12, 0, base.Width - 24, base.Height), TextFormatFlags.HorizontalCenter | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
			if (this.Focused && this.ShowFocusCues)
			{
				JessTheme.Outline(graphics, new RectangleF(5f, 5f, (float)(base.Width - 11), (float)(base.Height - 11)), 2f, color3, 1f);
			}
		}

		// Token: 0x0400001C RID: 28
		public bool Highlighted;

		// Token: 0x0400001D RID: 29
		public bool StopAction;

		// Token: 0x0400001E RID: 30
		private bool hover;

		// Token: 0x0400001F RID: 31
		private bool pressed;
	}
}
