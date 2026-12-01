using System;
using System.Drawing;

namespace MiniGameHelper
{
	// Token: 0x02000020 RID: 32
	public sealed class TargetWindow
	{
		// Token: 0x06000081 RID: 129 RVA: 0x00007DC8 File Offset: 0x00005FC8
		public static TargetWindow Bind(IntPtr h)
		{
			Native.RECT rect;
			if (h == IntPtr.Zero || !Native.GetWindowRect(h, out rect))
			{
				return null;
			}
			uint num;
			Native.GetWindowThreadProcessId(h, out num);
			return new TargetWindow
			{
				Handle = h,
				Process = num,
				Bounds = rect.Rect
			};
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00007E1C File Offset: 0x0000601C
		public bool Valid()
		{
			uint num;
			Native.GetWindowThreadProcessId(this.Handle, out num);
			Native.RECT rect;
			return Native.IsWindow(this.Handle) && !Native.IsIconic(this.Handle) && num == this.Process && Native.GetWindowRect(this.Handle, out rect) && rect.Rect == this.Bounds;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00007E7D File Offset: 0x0000607D
		public bool Focused()
		{
			return this.Valid() && Native.GetForegroundWindow() == this.Handle;
		}

		// Token: 0x040000A5 RID: 165
		public IntPtr Handle;

		// Token: 0x040000A6 RID: 166
		public uint Process;

		// Token: 0x040000A7 RID: 167
		public Rectangle Bounds;
	}
}
