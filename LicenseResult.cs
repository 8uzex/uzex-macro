using System;
using System.Drawing;

namespace MiniGameHelper
{
	// Token: 0x02000029 RID: 41
	internal sealed class LicenseResult
	{
		// Token: 0x040000DB RID: 219
		internal string Device;

		// Token: 0x040000DC RID: 220
		internal long Seconds;

		// Token: 0x040000DD RID: 221
		internal long Expires;

		// Token: 0x040000DE RID: 222
		internal Uri Checkout;

		// Token: 0x040000DF RID: 223
		internal Uri QrUrl;

		// Token: 0x040000E0 RID: 224
		internal string Memo;

		// Token: 0x040000E1 RID: 225
		internal int Hours;

		// Token: 0x040000E2 RID: 226
		internal int Amount;

		// Token: 0x040000E3 RID: 227
		internal Bitmap Qr;

		// Token: 0x040000E4 RID: 228
		internal string VoucherMessage;
	}
}
