using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace MiniGameHelper
{
	// Token: 0x02000023 RID: 35
	public sealed class PrecisionWait : IDisposable
	{
		// Token: 0x06000092 RID: 146
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		private static extern IntPtr CreateWaitableTimerEx(IntPtr attributes, string name, uint flags, uint access);

		// Token: 0x06000093 RID: 147
		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern bool SetWaitableTimer(IntPtr timer, ref long due, int period, IntPtr callback, IntPtr argument, bool resume);

		// Token: 0x06000094 RID: 148
		[DllImport("kernel32.dll")]
		private static extern uint WaitForSingleObject(IntPtr handle, uint milliseconds);

		// Token: 0x06000095 RID: 149
		[DllImport("kernel32.dll")]
		private static extern bool CloseHandle(IntPtr handle);

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000096 RID: 150 RVA: 0x000094DB File Offset: 0x000076DB
		public bool HighResolution
		{
			get
			{
				return this.handle != IntPtr.Zero;
			}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000094F0 File Offset: 0x000076F0
		public PrecisionWait()
		{
			try
			{
				this.handle = PrecisionWait.CreateWaitableTimerEx(IntPtr.Zero, null, 2U, 2031619U);
			}
			catch (EntryPointNotFoundException)
			{
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00009530 File Offset: 0x00007730
		public void Pause(double seconds)
		{
			seconds = Math.Max(0.0005, Math.Min(0.05, seconds));
			if (this.handle != IntPtr.Zero)
			{
				long num = -(long)(seconds * 10000000.0);
				if (PrecisionWait.SetWaitableTimer(this.handle, ref num, 0, IntPtr.Zero, IntPtr.Zero, false) && PrecisionWait.WaitForSingleObject(this.handle, 100U) == 0U)
				{
					return;
				}
			}
			Thread.Sleep(Math.Max(1, (int)Math.Ceiling(seconds * 1000.0)));
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000095C3 File Offset: 0x000077C3
		public void Dispose()
		{
			if (this.handle != IntPtr.Zero)
			{
				PrecisionWait.CloseHandle(this.handle);
				this.handle = IntPtr.Zero;
			}
		}

		// Token: 0x040000BB RID: 187
		private IntPtr handle;
	}
}
