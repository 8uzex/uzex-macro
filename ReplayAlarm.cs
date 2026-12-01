using System;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;

namespace MiniGameHelper
{
	// Token: 0x0200002E RID: 46
	internal sealed class ReplayAlarm : IDisposable
	{
		// Token: 0x060000CA RID: 202 RVA: 0x0000CCF8 File Offset: 0x0000AEF8
		internal ReplayAlarm(Stopwatch clock, WindowsFormsSynchronizationContext ui, Action<ReplayAlarm> tick)
		{
			this.clock = clock;
			this.ui = ui;
			this.tick = tick;
			new Thread(new ThreadStart(this.Run))
			{
				IsBackground = true,
				Name = "JESS playback timer"
			}.Start();
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000CD58 File Offset: 0x0000AF58
		internal void Set(long when)
		{
			lock (this.gate)
			{
				this.deadline = when;
				this.armed = true;
				Monitor.Pulse(this.gate);
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000CDBC File Offset: 0x0000AFBC
		private void Run()
		{
			using (PrecisionWait precisionWait = new PrecisionWait())
			{
				for (;;)
				{
					long num;
					lock (this.gate)
					{
						while (!this.stopped && !this.armed)
						{
							Monitor.Wait(this.gate);
						}
						if (this.stopped)
						{
							break;
						}
						num = this.deadline - this.clock.ElapsedMilliseconds;
						if (num > 35L)
						{
							Monitor.Wait(this.gate, (int)(num - 25L));
							continue;
						}
						if (num <= 0L)
						{
							this.armed = false;
							this.ui.Post(delegate(object param0)
							{
								this.tick(this);
							}, null);
							continue;
						}
					}
					precisionWait.Pause((double)num / 1000.0);
				}
			}
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0000CEB4 File Offset: 0x0000B0B4
		public void Dispose()
		{
			lock (this.gate)
			{
				this.stopped = true;
				Monitor.Pulse(this.gate);
			}
		}

		// Token: 0x0400010D RID: 269
		private readonly object gate = new object();

		// Token: 0x0400010E RID: 270
		private readonly Stopwatch clock;

		// Token: 0x0400010F RID: 271
		private readonly WindowsFormsSynchronizationContext ui;

		// Token: 0x04000110 RID: 272
		private readonly Action<ReplayAlarm> tick;

		// Token: 0x04000111 RID: 273
		private bool stopped;

		// Token: 0x04000112 RID: 274
		private bool armed;

		// Token: 0x04000113 RID: 275
		private long deadline;
	}
}
