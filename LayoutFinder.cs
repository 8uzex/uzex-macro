using System;
using System.Collections.Generic;
using System.Drawing;

namespace MiniGameHelper
{
	// Token: 0x02000019 RID: 25
	public static class LayoutFinder
	{
		// Token: 0x0600005F RID: 95 RVA: 0x00006CA4 File Offset: 0x00004EA4
		private static bool White(Color c)
		{
			return c.R > 210 && c.G > 210 && c.B > 210 && Math.Max(c.R, Math.Max(c.G, c.B)) - Math.Min(c.R, Math.Min(c.G, c.B)) < 38;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00006D20 File Offset: 0x00004F20
		public static Layout Find(Pixels p, GameKind kind)
		{
			if (kind != GameKind.Turtle)
			{
				return LayoutFinder.Slider(p);
			}
			return LayoutFinder.Turtle(p);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00006D34 File Offset: 0x00004F34
		private static Layout Turtle(Pixels p)
		{
			Layout layout = null;
			double num = 0.0;
			int num2 = Math.Max(5, p.Height / 5);
			while ((double)num2 < (double)p.Height * 0.88)
			{
				bool[] array = new bool[p.Width];
				for (int i = 0; i < p.Width; i++)
				{
					array[i] = LayoutFinder.White(p.At(i, num2));
				}
				LayoutFinder.CloseGaps(array, Math.Max(8, p.Width / 200));
				List<SpanX> list = SliderDetector.Runs(array, Math.Max(25, p.Width / 45));
				for (int j = 0; j < list.Count - 2; j++)
				{
					for (int k = j + 1; k < list.Count - 1; k++)
					{
						for (int l = k + 1; l < list.Count; l++)
						{
							SpanX spanX = list[j];
							SpanX spanX2 = list[k];
							SpanX spanX3 = list[l];
							double num3 = spanX2.Center - spanX.Center;
							double num4 = spanX3.Center - spanX2.Center;
							if (num3 >= 55.0 && Math.Abs(num3 - num4) <= num3 * 0.09 && (double)spanX.Width / num3 >= 0.45 && (double)spanX.Width / num3 <= 0.78 && (double)Math.Abs(spanX.Width - spanX2.Width) <= (double)spanX.Width * 0.18 && (double)Math.Abs(spanX.Width - spanX3.Width) <= (double)spanX.Width * 0.18)
							{
								double num5 = (double)(spanX.Width + spanX2.Width + spanX3.Width) - Math.Abs(num3 - num4) * 3.0;
								if (num5 > num)
								{
									int num6 = (int)Math.Round((num3 + num4) * 0.22);
									Point[] array2 = new Point[]
									{
										new Point((int)spanX.Center, LayoutFinder.LineCenterY(p, spanX, num2)),
										new Point((int)spanX2.Center, LayoutFinder.LineCenterY(p, spanX2, num2)),
										new Point((int)spanX3.Center, LayoutFinder.LineCenterY(p, spanX3, num2))
									};
									if (LayoutFinder.ButtonBelow(p, array2[0], num3) && LayoutFinder.ButtonBelow(p, array2[1], num3) && LayoutFinder.ButtonBelow(p, array2[2], num3))
									{
										layout = LayoutFinder.MakeTurtle(array2, num6, num6);
										num = num5;
									}
								}
							}
						}
					}
				}
				num2 += 2;
			}
			return layout;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00007088 File Offset: 0x00005288
		private static bool ButtonBelow(Pixels p, Point line, double gap)
		{
			if ((double)line.Y + gap * 0.38 >= (double)p.Height)
			{
				return false;
			}
			int num = 0;
			int num2 = 0;
			foreach (double num3 in new double[] { 0.24, 0.3, 0.36 })
			{
				foreach (double num4 in new double[] { -0.22, -0.13, 0.13, 0.22 })
				{
					Color color = p.At(line.X + (int)(gap * num4), line.Y + (int)(gap * num3));
					int num5 = (int)Math.Max(color.R, Math.Max(color.G, color.B));
					int num6 = (int)Math.Min(color.R, Math.Min(color.G, color.B));
					num2++;
					if (num5 - num6 < 38 && num5 > 12 && num5 < 195)
					{
						num++;
					}
				}
			}
			return (double)num >= (double)num2 * 0.6;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000071D8 File Offset: 0x000053D8
		public static bool ConfirmsTurtle(Pixels p, Layout layout)
		{
			if (layout == null || layout.Lines == null || layout.Lines.Length != 3)
			{
				return false;
			}
			double num = (double)(layout.Lines[2].X - layout.Lines[0].X) * 0.5;
			if (num < 35.0)
			{
				return false;
			}
			Point[] lines = layout.Lines;
			int i = 0;
			while (i < lines.Length)
			{
				Point point = lines[i];
				bool flag;
				if ((double)point.X - num * 0.3 < 0.0 || (double)point.X + num * 0.3 >= (double)p.Width || point.Y < 2 || point.Y >= p.Height - 2 || !LayoutFinder.ButtonBelow(p, point, num))
				{
					flag = false;
				}
				else
				{
					int num2 = 0;
					foreach (double num3 in new double[] { -0.22, -0.12, 0.12, 0.22 })
					{
						for (int k = -1; k <= 1; k++)
						{
							if (LayoutFinder.White(p.At(point.X + (int)(num * num3), point.Y + k)))
							{
								num2++;
							}
						}
					}
					if (num2 >= 8)
					{
						i++;
						continue;
					}
					flag = false;
				}
				return flag;
			}
			return true;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00007348 File Offset: 0x00005548
		public static Layout MakeTurtle(Point[] lines, int w, int h)
		{
			int num = (lines[2].X - lines[0].X) / 2;
			Point[] array = new Point[3];
			for (int i = 0; i < 3; i++)
			{
				array[i] = new Point(lines[i].X, lines[i].Y + (int)((double)num * 0.3));
			}
			return new Layout
			{
				Kind = GameKind.Turtle,
				Lines = lines,
				Buttons = array,
				NoteWidth = w,
				NoteHeight = h,
				Region = Rectangle.FromLTRB(lines[0].X - w / 2 - 8, lines[0].Y - h * 4, lines[2].X + w / 2 + 8, Math.Max(lines[2].Y + (int)((double)h * 0.7), array[2].Y + 5))
			};
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00007454 File Offset: 0x00005654
		private static Layout Slider(Pixels p)
		{
			int num = (int)((double)p.Height * 0.4);
			while ((double)num < (double)p.Height * 0.91)
			{
				bool[] array = new bool[p.Width];
				bool[] array2 = new bool[p.Width];
				bool[] array3 = new bool[p.Width];
				for (int i = 0; i < p.Width; i++)
				{
					Color color = p.At(i, num);
					array[i] = SliderDetector.Green(color);
					array2[i] = SliderDetector.Red(color);
					array3[i] = SliderDetector.Blue(color);
				}
				List<SpanX> list = SliderDetector.Runs(array, 16);
				SliderDetector.Runs(array2, 16);
				List<SpanX> list2 = SliderDetector.Runs(array3, 3);
				foreach (SpanX spanX in list)
				{
					if ((double)spanX.Width <= (double)p.Width * 0.18)
					{
						foreach (SpanX spanX2 in list2)
						{
							if (spanX2.Width <= 30 && Math.Abs(spanX2.Center - spanX.Center) <= (double)p.Width * 0.7)
							{
								SpanX spanX3 = new SpanX
								{
									Left = -100,
									Right = -100
								};
								int num2 = Math.Min(spanX.Left, spanX2.Left);
								int num3 = Math.Max(spanX.Right, spanX2.Right);
								num2 = LayoutFinder.WalkEdge(p, num2, num, -1, spanX, spanX3, spanX2);
								num3 = LayoutFinder.WalkEdge(p, num3, num, 1, spanX, spanX3, spanX2);
								if (num3 - num2 >= spanX.Width * 4 && (double)(num3 - num2) <= (double)p.Width * 0.9)
								{
									int j = num;
									int num4 = num;
									int num5 = (int)spanX2.Center;
									while (j > 0)
									{
										if (!SliderDetector.Blue(p.At(num5, j - 1)))
										{
											break;
										}
										j--;
									}
									while (num4 < p.Height - 1 && SliderDetector.Blue(p.At(num5, num4 + 1)))
									{
										num4++;
									}
									if (num4 - j >= 20 && num4 - j <= 120)
									{
										int num6 = (j + num4) / 2;
										int num7 = Math.Max(25, (num4 - j) / 2 + 7);
										num2 = LayoutFinder.WalkEdge(p, num2, num6, -1, spanX, spanX3, spanX2);
										num3 = LayoutFinder.WalkEdge(p, num3, num6, 1, spanX, spanX3, spanX2);
										Rectangle rectangle = Rectangle.FromLTRB(num2 - 3, num6 - num7, num3 + 4, num6 + num7 + 1);
										rectangle = Rectangle.Intersect(rectangle, new Rectangle(0, 0, p.Width, p.Height));
										SliderView sliderView = SliderDetector.Find(new Pixels(p, rectangle));
										if (sliderView != null)
										{
											int num8 = 0;
											for (int k = num2; k <= num3; k++)
											{
												if (SliderDetector.DarkBar(p.At(k, num6)))
												{
													num8++;
												}
											}
											if ((double)num8 >= (double)(num3 - num2) * 0.55)
											{
												return new Layout
												{
													Kind = GameKind.Slider,
													Region = rectangle
												};
											}
										}
									}
								}
							}
						}
					}
				}
				num += 3;
			}
			return null;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00007800 File Offset: 0x00005A00
		private static int WalkEdge(Pixels p, int x, int y, int direction, SpanX green, SpanX red, SpanX blue)
		{
			int num = x;
			int num2 = 0;
			int num3 = x + direction;
			while (num3 > 0 && num3 < p.Width - 1)
			{
				bool flag = (num3 >= green.Left - 3 && num3 <= green.Right + 3) || (num3 >= red.Left - 3 && num3 <= red.Right + 3) || (num3 >= blue.Left - 3 && num3 <= blue.Right + 3);
				if (SliderDetector.DarkBar(p.At(num3, y)) || SliderDetector.Red(p.At(num3, y)) || flag)
				{
					num = num3;
					num2 = 0;
				}
				else if (++num2 > 4)
				{
					break;
				}
				num3 += direction;
			}
			return num;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x000078B4 File Offset: 0x00005AB4
		private static void CloseGaps(bool[] row, int max)
		{
			int num = -1;
			for (int i = 0; i < row.Length; i++)
			{
				if (row[i])
				{
					if (num >= 0 && i - num <= max + 1)
					{
						for (int j = num + 1; j < i; j++)
						{
							row[j] = true;
						}
					}
					num = i;
				}
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000078F8 File Offset: 0x00005AF8
		private static int LineCenterY(Pixels p, SpanX run, int y)
		{
			List<int> list = new List<int>();
			foreach (int num in new int[]
			{
				run.Left + 4,
				run.Right - 4
			})
			{
				if (LayoutFinder.White(p.At(num, y)))
				{
					int num2 = y;
					int num3 = y;
					int num4 = Math.Max(4, run.Width / 20);
					while (num2 > y - num4 && num2 > 0)
					{
						if (!LayoutFinder.White(p.At(num, num2 - 1)))
						{
							break;
						}
						num2--;
					}
					while (num3 < y + num4 && num3 < p.Height - 1 && LayoutFinder.White(p.At(num, num3 + 1)))
					{
						num3++;
					}
					list.Add((num2 + num3) / 2);
				}
			}
			if (list.Count != 0)
			{
				return list[0] + ((list.Count == 2) ? ((list[1] - list[0]) / 2) : 0);
			}
			return y;
		}
	}
}
