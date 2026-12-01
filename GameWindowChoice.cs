using System;
using System.Collections.Generic;

namespace MiniGameHelper
{
	// Token: 0x02000002 RID: 2
	public static class GameWindowChoice
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static IntPtr Choose(IntPtr foreground, IntPtr helper, IntPtr calibrated, List<IntPtr> roblox)
		{
			if (foreground != helper && roblox.Contains(foreground))
			{
				return foreground;
			}
			if (calibrated != IntPtr.Zero && foreground == calibrated)
			{
				return calibrated;
			}
			if (roblox.Count == 1)
			{
				return roblox[0];
			}
			if (roblox.Count > 1)
			{
				throw new InvalidOperationException("Có nhiều cửa sổ Roblox. Chuyển sang đúng cửa sổ rồi bấm Chạy.");
			}
			if (calibrated != IntPtr.Zero)
			{
				return calibrated;
			}
			throw new InvalidOperationException("Chưa thấy Roblox. Mở game hoặc bấm Chọn vùng trước, rồi bấm Chạy.");
		}
	}
}
