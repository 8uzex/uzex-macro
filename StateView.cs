using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniGameHelper
{
	// Token: 0x02000008 RID: 8
	public sealed class StateView : Control
	{
		// Token: 0x06000020 RID: 32 RVA: 0x00003288 File Offset: 0x00001488
		public StateView()
		{
			this.DoubleBuffered = true;
			base.AccessibleRole = AccessibleRole.StaticText;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000032B8 File Offset: 0x000014B8
		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			graphics.Clear(JessTheme.Surface);
			using (Pen pen = new Pen(JessTheme.Border, 1f))
			{
				graphics.DrawRectangle(pen, 0, 0, base.Width - 1, base.Height - 1);
			}
			float num = (float)base.Height / 92f;
			Color color = JessTheme.Text;
			JessTheme.TextAt(graphics, this.Heading, JessTheme.State, color, new Rectangle(0, (int)(8f * num), base.Width, (int)(30f * num)), TextFormatFlags.HorizontalCenter | TextFormatFlags.SingleLine);
			JessTheme.TextAt(graphics, this.Detail, JessTheme.Body, JessTheme.Muted, new Rectangle((int)(12f * num), (int)(44f * num), base.Width - (int)(24f * num), (int)(52f * num)), TextFormatFlags.EndEllipsis | TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak);
		}

		// Token: 0x04000020 RID: 32
		public ToolState State;

		// Token: 0x04000021 RID: 33
		public string Heading = "Đã dừng";

		// Token: 0x04000022 RID: 34
		public string Detail = "Chọn mini game rồi bấm Chạy để bắt đầu.";
	}
}
