using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace MiniGameHelper
{
	// Token: 0x0200002B RID: 43
	internal sealed class ClickTrack
	{
		// Token: 0x060000BF RID: 191 RVA: 0x0000C586 File Offset: 0x0000A786
		internal static bool SkillKey(int vk)
		{
			return (vk >= 48 && vk <= 57) || vk == 90 || vk == 88 || vk == 67 || vk == 86 || vk == 66 || vk == 70;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0000C5B2 File Offset: 0x0000A7B2
		private static InvalidDataException Invalid()
		{
			return new InvalidDataException("Dữ liệu ghi/phát không hợp lệ.");
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x0000C5C0 File Offset: 0x0000A7C0
		private static int Number(string value, int max)
		{
			int num;
			if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out num) || num < 0 || num > max)
			{
				throw ClickTrack.Invalid();
			}
			return num;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0000C5EC File Offset: 0x0000A7EC
		private static string[] Split(string line)
		{
			if (line == null)
			{
				throw ClickTrack.Invalid();
			}
			return line.Split(new char[] { ' ' });
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000C618 File Offset: 0x0000A818
		private static ClickTrack.Step Parse(string line, bool legacy)
		{
			string[] array = ClickTrack.Split(line);
			if (legacy)
			{
				if (array.Length != 3)
				{
					throw ClickTrack.Invalid();
				}
				return new ClickTrack.Step(ClickTrack.Number(array[0], 3600000), ClickTrack.Number(array[1], 10000), ClickTrack.Number(array[2], 10000));
			}
			else
			{
				if (array.Length < 2)
				{
					throw ClickTrack.Invalid();
				}
				int num = ClickTrack.Number(array[0], 3600000);
				string text;
				if ((text = array[1]) != null)
				{
					if (!(text == "MD") && !(text == "MU"))
					{
						if (text == "KD" || text == "KU")
						{
							if (array.Length != 5 || array[4] != "0")
							{
								throw ClickTrack.Invalid();
							}
							return new ClickTrack.Step(num, (array[1] == "KD") ? ClickTrack.Kind.KeyDown : ClickTrack.Kind.KeyUp, 0, 0, ClickTrack.Number(array[2], 255), ClickTrack.Number(array[3], 127), false);
						}
					}
					else
					{
						if (array.Length != 4)
						{
							throw ClickTrack.Invalid();
						}
						return new ClickTrack.Step(num, (array[1] == "MD") ? ClickTrack.Kind.MouseDown : ClickTrack.Kind.MouseUp, ClickTrack.Number(array[2], 10000), ClickTrack.Number(array[3], 10000), 0, 0, false);
					}
				}
				throw ClickTrack.Invalid();
			}
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000C75C File Offset: 0x0000A95C
		private void Validate(bool legacy)
		{
			if (this.Steps.Count == 0 || this.Steps.Count > 10000 || this.Loops < 0 || this.Loops > 9999 || this.Gap < 0 || this.Gap > 3600000)
			{
				throw ClickTrack.Invalid();
			}
			bool flag = false;
			HashSet<int> hashSet = new HashSet<int>();
			foreach (ClickTrack.Step step in this.Steps)
			{
				if (step.Delay < 0 || step.Delay > 3600000 || step.Type == ClickTrack.Kind.Click != legacy)
				{
					throw ClickTrack.Invalid();
				}
				switch (step.Type)
				{
				case ClickTrack.Kind.Click:
				case ClickTrack.Kind.MouseDown:
				case ClickTrack.Kind.MouseUp:
					if (step.X < 0 || step.X > 10000 || step.Y < 0 || step.Y > 10000)
					{
						throw ClickTrack.Invalid();
					}
					if (step.Type != ClickTrack.Kind.Click)
					{
						bool flag2 = step.Type == ClickTrack.Kind.MouseDown;
						if (flag == flag2)
						{
							throw ClickTrack.Invalid();
						}
						flag = flag2;
					}
					break;
				case ClickTrack.Kind.KeyDown:
				case ClickTrack.Kind.KeyUp:
					if (!ClickTrack.SkillKey(step.Vk) || step.Extended || step.Scan < 0 || step.Scan > 127)
					{
						throw ClickTrack.Invalid();
					}
					if (!((step.Type == ClickTrack.Kind.KeyDown) ? hashSet.Add(step.Vk) : hashSet.Remove(step.Vk)))
					{
						throw ClickTrack.Invalid();
					}
					break;
				default:
					throw ClickTrack.Invalid();
				}
			}
			if (flag || hashSet.Count != 0)
			{
				throw new InvalidDataException("Bản ghi kết thúc khi vẫn còn giữ phím hoặc chuột.");
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000C944 File Offset: 0x0000AB44
		internal static ClickTrack Read(string file)
		{
			ClickTrack clickTrack2;
			using (FileStream fileStream = File.OpenRead(file))
			{
				if (fileStream.Length > 512000L)
				{
					throw new InvalidDataException("Tệp ghi/phát quá lớn.");
				}
				using (StreamReader streamReader = new StreamReader(fileStream, new UTF8Encoding(false, true)))
				{
					string text = streamReader.ReadLine();
					bool flag = text == "JESS-CLICK 1";
					if (!flag && text != "JESS-CLICK 2")
					{
						throw new InvalidDataException("Tệp ghi/phát không tương thích.");
					}
					string[] array = ClickTrack.Split(streamReader.ReadLine());
					if (array.Length != 2)
					{
						throw ClickTrack.Invalid();
					}
					ClickTrack clickTrack = new ClickTrack
					{
						Loops = ClickTrack.Number(array[0], 9999),
						Gap = ClickTrack.Number(array[1], 3600000)
					};
					string text2;
					while ((text2 = streamReader.ReadLine()) != null)
					{
						if (clickTrack.Steps.Count >= 10000)
						{
							throw new InvalidDataException("Quá nhiều thao tác.");
						}
						clickTrack.Steps.Add(ClickTrack.Parse(text2, flag));
					}
					clickTrack.Validate(flag);
					clickTrack2 = clickTrack;
				}
			}
			return clickTrack2;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000CA7C File Offset: 0x0000AC7C
		internal string Encode()
		{
			bool flag = this.Steps.Count > 0 && this.Steps[0].Type == ClickTrack.Kind.Click;
			this.Validate(flag);
			string text;
			using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
			{
				stringWriter.WriteLine(flag ? "JESS-CLICK 1" : "JESS-CLICK 2");
				stringWriter.WriteLine("{0} {1}", this.Loops, this.Gap);
				foreach (ClickTrack.Step step in this.Steps)
				{
					switch (step.Type)
					{
					case ClickTrack.Kind.Click:
						stringWriter.WriteLine("{0} {1} {2}", step.Delay, step.X, step.Y);
						break;
					case ClickTrack.Kind.MouseDown:
					case ClickTrack.Kind.MouseUp:
						stringWriter.WriteLine("{0} {1} {2} {3}", new object[]
						{
							step.Delay,
							(step.Type == ClickTrack.Kind.MouseDown) ? "MD" : "MU",
							step.X,
							step.Y
						});
						break;
					case ClickTrack.Kind.KeyDown:
					case ClickTrack.Kind.KeyUp:
						stringWriter.WriteLine("{0} {1} {2} {3} 0", new object[]
						{
							step.Delay,
							(step.Type == ClickTrack.Kind.KeyDown) ? "KD" : "KU",
							step.Vk,
							step.Scan
						});
						break;
					}
				}
				text = stringWriter.ToString();
			}
			return text;
		}

		// Token: 0x040000FB RID: 251
		internal const int MaxPoints = 10000;

		// Token: 0x040000FC RID: 252
		internal const int MaxDelay = 3600000;

		// Token: 0x040000FD RID: 253
		internal readonly List<ClickTrack.Step> Steps = new List<ClickTrack.Step>();

		// Token: 0x040000FE RID: 254
		internal int Loops;

		// Token: 0x040000FF RID: 255
		internal int Gap = 500;

		// Token: 0x0200002C RID: 44
		internal enum Kind
		{
			// Token: 0x04000101 RID: 257
			Click,
			// Token: 0x04000102 RID: 258
			MouseDown,
			// Token: 0x04000103 RID: 259
			MouseUp,
			// Token: 0x04000104 RID: 260
			KeyDown,
			// Token: 0x04000105 RID: 261
			KeyUp
		}

		// Token: 0x0200002D RID: 45
		internal struct Step
		{
			// Token: 0x060000C8 RID: 200 RVA: 0x0000CCB2 File Offset: 0x0000AEB2
			internal Step(int delay, int x, int y)
			{
				this = new ClickTrack.Step(delay, ClickTrack.Kind.Click, x, y, 0, 0, false);
			}

			// Token: 0x060000C9 RID: 201 RVA: 0x0000CCC1 File Offset: 0x0000AEC1
			internal Step(int delay, ClickTrack.Kind kind, int x, int y, int vk, int scan, bool extended)
			{
				this.Delay = delay;
				this.Type = kind;
				this.X = x;
				this.Y = y;
				this.Vk = vk;
				this.Scan = scan;
				this.Extended = extended;
			}

			// Token: 0x04000106 RID: 262
			internal readonly int Delay;

			// Token: 0x04000107 RID: 263
			internal readonly int X;

			// Token: 0x04000108 RID: 264
			internal readonly int Y;

			// Token: 0x04000109 RID: 265
			internal readonly int Vk;

			// Token: 0x0400010A RID: 266
			internal readonly int Scan;

			// Token: 0x0400010B RID: 267
			internal readonly bool Extended;

			// Token: 0x0400010C RID: 268
			internal readonly ClickTrack.Kind Type;
		}
	}
}
