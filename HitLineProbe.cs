using System;

namespace MiniGameHelper
{
	// Token: 0x0200000E RID: 14
	public sealed class HitLineProbe
	{
		// Token: 0x04000046 RID: 70
		public int Lane;

		// Token: 0x04000047 RID: 71
		public double Edge;

		// Token: 0x04000048 RID: 72
		public double Upper;

		// Token: 0x04000049 RID: 73
		public double Lower;

		// Token: 0x0400004A RID: 74
		public double Gradient;

		// Token: 0x0400004B RID: 75
		public double Spread;

		// Token: 0x0400004C RID: 76
		public double Border;

		// Token: 0x0400004D RID: 77
		public double Bottom;

		// Token: 0x0400004E RID: 78
		public double Score;

		// Token: 0x0400004F RID: 79
		public bool Red;

		// Token: 0x04000050 RID: 80
		public bool Matched;

		// Token: 0x04000051 RID: 81
		public string Reason = "bounds";
	}
}
