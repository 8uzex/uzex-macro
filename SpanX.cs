using System;

namespace MiniGameHelper
{
	// Token: 0x02000015 RID: 21
	public sealed class SpanX
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000053 RID: 83 RVA: 0x0000640E File Offset: 0x0000460E
		public int Width
		{
			get
			{
				return this.Right - this.Left + 1;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000054 RID: 84 RVA: 0x0000641F File Offset: 0x0000461F
		public double Center
		{
			get
			{
				return (double)(this.Left + this.Right) / 2.0;
			}
		}

		// Token: 0x04000082 RID: 130
		public int Left;

		// Token: 0x04000083 RID: 131
		public int Right;
	}
}
