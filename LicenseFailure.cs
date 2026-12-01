using System;

namespace MiniGameHelper
{
	// Token: 0x02000028 RID: 40
	internal sealed class LicenseFailure : Exception
	{
		// Token: 0x060000AE RID: 174 RVA: 0x0000AD34 File Offset: 0x00008F34
		internal LicenseFailure(string message)
			: base(message)
		{
		}
	}
}
