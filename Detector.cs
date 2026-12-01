using System;
using System.Collections.Generic;
using System.Drawing;

namespace MiniGameHelper
{
	// Token: 0x0200000F RID: 15
	public static class Detector
	{
		// Token: 0x06000045 RID: 69 RVA: 0x00004E98 File Offset: 0x00003098
		public static List<Note> Find(Pixels p, Point[] lanes, int width, int height)
		{
			List<Note> list = new List<Note>();
			for (int i = 0; i < 3; i++)
			{
				List<Note> list2 = new List<Note>();
				for (int j = 1; j < p.Height - (int)((double)height * 0.78) - 3; j += 2)
				{
					double num = (double)j + (double)height / 2.0;
					if (num <= (double)lanes[i].Y + (double)height * 0.22)
					{
						for (int k = -2; k <= 2; k += 2)
						{
							int num2 = lanes[i].X + k;
							double num3;
							bool flag;
							if (Detector.Match(p, num2, j, width, height, lanes[i].Y, out num3, out flag, null))
							{
								list2.Add(new Note
								{
									Lane = i,
									Y = num,
									Score = num3,
									Red = flag
								});
							}
						}
					}
				}
				list2.Sort((Note a, Note b) => b.Score.CompareTo(a.Score));
				foreach (Note note in list2)
				{
					bool flag2 = false;
					foreach (Note note2 in list)
					{
						if (note2.Lane == i && Math.Abs(note2.Y - note.Y) < (double)height * 0.6)
						{
							flag2 = true;
							break;
						}
					}
					if (!flag2)
					{
						list.Add(note);
					}
				}
			}
			return list;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00005064 File Offset: 0x00003264
		public static List<HitLineProbe> InspectHitLine(Pixels p, Point[] lanes, int w, int h)
		{
			List<HitLineProbe> list = new List<HitLineProbe>();
			for (int i = 0; i < 3; i++)
			{
				HitLineProbe hitLineProbe = new HitLineProbe
				{
					Lane = i
				};
				double num;
				bool flag;
				hitLineProbe.Matched = Detector.Match(p, lanes[i].X, lanes[i].Y - h / 2, w, h, lanes[i].Y, out num, out flag, hitLineProbe);
				hitLineProbe.Score = num;
				hitLineProbe.Red = flag;
				list.Add(hitLineProbe);
			}
			return list;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000050E8 File Offset: 0x000032E8
		private static bool Match(Pixels p, int cx, int top, int w, int h, int line, out double score, out bool red, HitLineProbe probe = null)
		{
			score = 0.0;
			red = false;
			int num = cx - w / 2;
			int num2 = num + w;
			if (num < 2 || num2 >= p.Width - 2)
			{
				return false;
			}
			double num3 = 0.0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			int num8 = 0;
			double num9 = 0.0;
			double num10 = 0.0;
			int num11 = 0;
			int num12 = 0;
			double num13 = 0.0;
			int num14 = 0;
			foreach (double num15 in Detector.rows)
			{
				int num16 = top + (int)((double)h * num15);
				if ((double)Math.Abs(num16 - line) > Math.Max(3.0, (double)h * 0.055))
				{
					double num17 = p.L(num + Math.Max(3, w / 14), num16);
					double num18 = p.L(num2 - Math.Max(3, w / 14), num16);
					double num19 = num17 - Math.Min(p.L(num - 1, num16), p.L(num, num16));
					double num20 = num18 - Math.Min(p.L(num2, num16), p.L(num2 + 1, num16));
					num3 += Math.Min(100.0, num19) + Math.Min(100.0, num20);
					num4 += 2;
					if (num19 > 20.0)
					{
						num5++;
					}
					if (num20 > 20.0)
					{
						num5++;
					}
					double num21 = 255.0;
					double num22 = 0.0;
					foreach (double num23 in Detector.columns)
					{
						int num24 = cx + (int)((double)w * num23);
						Color color = p.At(num24, num16);
						double num25 = p.L(num24, num16);
						num21 = Math.Min(num21, num25);
						num22 = Math.Max(num22, num25);
						if (color.R > 95 && (double)color.R > (double)color.G * 1.23 && (double)color.R > (double)color.B * 1.16)
						{
							num6++;
							if (num15 >= 0.52)
							{
								num7++;
							}
						}
						num8++;
						if (num15 < 0.4)
						{
							num9 += num25;
							num11++;
						}
						if (num15 > 0.6)
						{
							num10 += num25;
							num12++;
						}
					}
					num13 += num22 - num21;
					num14++;
				}
			}
			if (probe != null)
			{
				probe.Reason = "not_enough_visible_rows";
			}
			if (num4 < 6 || num12 == 0 || num11 == 0)
			{
				return false;
			}
			red = (double)num6 >= Math.Max(3.0, (double)num8 * 0.18) && num7 >= 2 && Detector.HasRedLowerFill(p, cx, top, w, h, line);
			num3 /= (double)num4;
			num9 /= (double)num11;
			num10 /= (double)num12;
			num13 /= (double)num14;
			if (probe != null)
			{
				probe.Edge = num3;
				probe.Upper = num9;
				probe.Lower = num10;
				probe.Gradient = num10 - num9;
				probe.Spread = num13;
				probe.Reason = "side_edges_weak";
			}
			if (num3 < 25.0 || (double)num5 < (double)num4 * 0.66)
			{
				return false;
			}
			if (probe != null)
			{
				probe.Reason = "fill_too_variable";
			}
			if (num13 > 80.0)
			{
				return false;
			}
			if (probe != null)
			{
				probe.Reason = "lower_body_too_dark";
			}
			if (!red && num10 < 135.0)
			{
				return false;
			}
			if (probe != null)
			{
				probe.Reason = "gradient_too_weak";
			}
			if (!red && num10 - num9 < 36.0)
			{
				return false;
			}
			if (probe != null)
			{
				probe.Reason = "red_body_too_dark";
			}
			if (red && num10 < 65.0)
			{
				return false;
			}
			double num26 = 0.0;
			int num27 = 0;
			foreach (double num28 in Detector.topColumns)
			{
				int num29 = cx + (int)((double)w * num28);
				double num30 = Math.Min(p.L(num29, top - 1), Math.Min(p.L(num29, top), p.L(num29, top + 1)));
				double num31 = Math.Max(p.L(num29, top + 2), p.L(num29, top + 3));
				num26 += num31 - num30;
				num27++;
			}
			num26 /= (double)num27;
			double num32 = 0.0;
			int num33 = top + h;
			foreach (double num34 in Detector.topColumns)
			{
				int num35 = cx + (int)((double)w * num34);
				double num36 = 255.0;
				for (int m = -3; m <= 3; m++)
				{
					num36 = Math.Min(num36, p.L(num35, num33 + m));
				}
				num32 += p.L(num35, num33 - Math.Max(5, h / 18)) - num36;
			}
			num32 /= (double)Detector.topColumns.Length;
			bool flag = (double)num33 <= (double)line + (double)h * 0.3 && num33 + 3 < p.Height;
			if (probe != null)
			{
				probe.Border = num26;
				probe.Bottom = num32;
				probe.Reason = "bottom_edge_weak";
			}
			if (flag && num32 < 28.0)
			{
				return false;
			}
			if (probe != null)
			{
				probe.Reason = "top_edge_weak";
			}
			if (num26 < 17.0 && (!flag || num32 < 35.0))
			{
				return false;
			}
			score = num3 + num26 * 0.7 + Math.Min(130.0, num10 - num9) * 0.2 - num13 * 0.3;
			if (probe != null)
			{
				probe.Reason = ((score >= 52.0) ? "matched" : "score_low");
			}
			return score >= 52.0;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00005724 File Offset: 0x00003924
		private static bool HasRedLowerFill(Pixels p, int cx, int top, int w, int h, int line)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			foreach (double num5 in Detector.redFillRows)
			{
				int num6 = top + (int)((double)h * num5);
				if (num6 < p.Height && (double)Math.Abs(num6 - line) > Math.Max(3.0, (double)h * 0.055))
				{
					int num7 = 0;
					num4++;
					foreach (double num8 in Detector.redFillColumns)
					{
						Color color = p.At(cx + (int)((double)w * num8), num6);
						num++;
						if (color.R > 110 && (double)color.R > (double)color.G * 1.55 && (double)color.R > (double)color.B * 1.45)
						{
							num2++;
							num7++;
						}
					}
					if (num7 >= 3)
					{
						num3++;
					}
				}
			}
			return num4 >= 2 && num3 >= 2 && (double)num2 >= (double)num * 0.6;
		}

		// Token: 0x04000052 RID: 82
		private static readonly double[] rows = new double[] { 0.18, 0.34, 0.52, 0.68, 0.79 };

		// Token: 0x04000053 RID: 83
		private static readonly double[] columns = new double[] { -0.28, -0.14, 0.0, 0.14, 0.28 };

		// Token: 0x04000054 RID: 84
		private static readonly double[] topColumns = new double[] { -0.3, -0.15, 0.0, 0.15, 0.3 };

		// Token: 0x04000055 RID: 85
		private static readonly double[] redFillRows = new double[] { 0.73, 0.82, 0.9 };

		// Token: 0x04000056 RID: 86
		private static readonly double[] redFillColumns = new double[] { -0.32, -0.16, 0.0, 0.16, 0.32 };
	}
}
