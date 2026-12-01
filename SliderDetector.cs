using System;
using System.Collections.Generic;
using System.Drawing;

namespace MiniGameHelper
{
	// Token: 0x02000017 RID: 23
	public static class SliderDetector
	{
		// Token: 0x06000057 RID: 87 RVA: 0x00006454 File Offset: 0x00004654
		public static bool Green(Color c)
		{
			return c.G > 145 && (double)c.G > (double)c.R * 1.4 && (double)c.G > (double)c.B * 1.25;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000064AC File Offset: 0x000046AC
		public static bool Red(Color c)
		{
			return c.R > 200 && c.G < 125 && c.B < 150 && (double)c.R > (double)c.G * 1.55 && (double)c.R > (double)c.B * 1.35;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x0000651C File Offset: 0x0000471C
		public static bool Blue(Color c)
		{
			return c.B > 130 && (double)c.B > (double)c.R * 1.45 && (double)c.B > (double)c.G * 1.12 && c.G > 45;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x0000657C File Offset: 0x0000477C
		public static bool DarkBar(Color c)
		{
			return Math.Max(c.R, Math.Max(c.G, c.B)) - Math.Min(c.R, Math.Min(c.G, c.B)) < 32 && (double)c.R * 0.299 + (double)c.G * 0.587 + (double)c.B * 0.114 < 100.0;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00006614 File Offset: 0x00004814
		public static List<SpanX> Runs(bool[] columns, int min)
		{
			List<SpanX> list = new List<SpanX>();
			int num = -1;
			for (int i = 0; i <= columns.Length; i++)
			{
				if (i < columns.Length && columns[i])
				{
					if (num < 0)
					{
						num = i;
					}
				}
				else if (num >= 0)
				{
					if (i - num >= min)
					{
						list.Add(new SpanX
						{
							Left = num,
							Right = i - 1
						});
					}
					num = -1;
				}
			}
			return list;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000066C8 File Offset: 0x000048C8
		public static SliderView Find(Pixels p)
		{
			int num = p.Height / 2;
			bool[] array = new bool[p.Width];
			bool[] array2 = new bool[p.Width];
			bool[] array3 = new bool[p.Width];
			for (int i = 0; i < p.Width; i++)
			{
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				for (int j = -8; j <= 8; j += 4)
				{
					Color color = p.At(i, num + j);
					if (SliderDetector.Green(color))
					{
						num2++;
					}
					if (SliderDetector.Red(color))
					{
						num3++;
					}
					if (SliderDetector.Blue(color))
					{
						num4++;
					}
				}
				array[i] = num2 >= 3;
				array2[i] = num3 >= 3;
				array3[i] = num4 >= 3;
			}
			List<SpanX> list = SliderDetector.Runs(array3, 2);
			list.RemoveAll((SpanX s) => s.Left < 3 || s.Right >= p.Width - 3);
			if (list.Count != 1 || (double)list[0].Width > Math.Max(30.0, (double)p.Width * 0.08))
			{
				return null;
			}
			SpanX spanX = list[0];
			List<SpanX> list2 = SliderDetector.Runs(array, 4);
			list2.RemoveAll((SpanX s) => s.Left < 3 || s.Right >= p.Width - 3);
			for (int k = 0; k < list2.Count - 1; k++)
			{
				if (list2[k + 1].Left - list2[k].Right <= Math.Max(22, spanX.Width * 2 + 8) && spanX.Center > (double)list2[k].Right && spanX.Center < (double)list2[k + 1].Left)
				{
					list2[k].Right = list2[k + 1].Right;
					list2.RemoveAt(k + 1);
					k--;
				}
			}
			if (list2.Count != 1 || list2[0].Width < 12 || (double)list2[0].Width > (double)p.Width * 0.48)
			{
				return null;
			}
			return new SliderView
			{
				Blue = spanX,
				Green = list2[0],
				Row = num,
				Reds = SliderDetector.Runs(array2, 5)
			};
		}
	}
}
