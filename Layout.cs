using System;
using System.Drawing;

namespace MiniGameHelper
{
	// Token: 0x02000014 RID: 20
	public sealed class Layout
	{
		// Token: 0x06000051 RID: 81 RVA: 0x000062C0 File Offset: 0x000044C0
		public Layout Offset(Point p)
		{
			Layout layout = new Layout
			{
				Kind = this.Kind,
				Region = new Rectangle(this.Region.X + p.X, this.Region.Y + p.Y, this.Region.Width, this.Region.Height),
				NoteWidth = this.NoteWidth,
				NoteHeight = this.NoteHeight
			};
			if (this.Lines != null)
			{
				layout.Lines = new Point[3];
				layout.Buttons = new Point[3];
				for (int i = 0; i < 3; i++)
				{
					layout.Lines[i] = new Point(this.Lines[i].X + p.X, this.Lines[i].Y + p.Y);
					layout.Buttons[i] = new Point(this.Buttons[i].X + p.X, this.Buttons[i].Y + p.Y);
				}
			}
			return layout;
		}

		// Token: 0x0400007C RID: 124
		public GameKind Kind;

		// Token: 0x0400007D RID: 125
		public Rectangle Region;

		// Token: 0x0400007E RID: 126
		public Point[] Lines;

		// Token: 0x0400007F RID: 127
		public Point[] Buttons;

		// Token: 0x04000080 RID: 128
		public int NoteWidth;

		// Token: 0x04000081 RID: 129
		public int NoteHeight;
	}
}
