using System;

namespace MiniGameHelper
{
	// Token: 0x02000018 RID: 24
	public sealed class SliderTracker
	{
		// Token: 0x0600005D RID: 93 RVA: 0x00006984 File Offset: 0x00004B84
		public bool Step(SliderView view, double now, double leadMs)
		{
			if (view == null)
			{
				this.seen = 0;
				return false;
			}
			double center = view.Blue.Center;
			bool flag = this.previous == null || Math.Abs(this.previous.Center - view.Green.Center) > Math.Max(12.0, (double)view.Green.Width * 0.3);
			if (flag)
			{
				this.armed = true;
				this.seen = 0;
				this.speed = 0.0;
			}
			if (this.seen > 0 && now - this.lastTime > 0.002 && now - this.lastTime < 0.15)
			{
				double num = (center - this.lastX) / (now - this.lastTime);
				this.speed = this.speed * 0.25 + num * 0.75;
			}
			this.seen++;
			this.lastX = center;
			this.lastTime = now;
			this.previous = view.Green;
			double num2 = Math.Max(3.0, (double)view.Green.Width * 0.12);
			double num3 = center + this.speed * leadMs / 1000.0;
			bool flag2 = (double)view.Blue.Left >= (double)view.Green.Left + num2 && (double)view.Blue.Right <= (double)view.Green.Right - num2;
			bool flag3 = num3 - (double)view.Blue.Width / 2.0 >= (double)view.Green.Left + num2 && num3 + (double)view.Blue.Width / 2.0 <= (double)view.Green.Right - num2;
			foreach (SpanX spanX in view.Reds)
			{
				if (view.Blue.Right >= spanX.Left - 3 && view.Blue.Left <= spanX.Right + 3)
				{
					flag2 = false;
				}
			}
			if (center < (double)(view.Green.Left - view.Blue.Width) || center > (double)(view.Green.Right + view.Blue.Width))
			{
				this.outside++;
				if (this.outside >= 2)
				{
					this.armed = true;
				}
			}
			else
			{
				this.outside = 0;
			}
			if (this.armed && this.seen >= 2 && flag2 && flag3 && now - this.lastHit > 0.18)
			{
				this.armed = false;
				this.lastHit = now;
				return true;
			}
			return false;
		}

		// Token: 0x04000088 RID: 136
		private bool armed = true;

		// Token: 0x04000089 RID: 137
		private int seen;

		// Token: 0x0400008A RID: 138
		private int outside;

		// Token: 0x0400008B RID: 139
		private double lastTime;

		// Token: 0x0400008C RID: 140
		private double lastX;

		// Token: 0x0400008D RID: 141
		private double speed;

		// Token: 0x0400008E RID: 142
		private double lastHit = -100.0;

		// Token: 0x0400008F RID: 143
		private SpanX previous;
	}
}
