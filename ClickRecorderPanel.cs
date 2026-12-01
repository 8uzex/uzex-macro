using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace MiniGameHelper
{
	// Token: 0x0200002F RID: 47
	internal sealed class ClickRecorderPanel : UserControl
	{
		// Token: 0x060000CF RID: 207
		[DllImport("user32.dll", SetLastError = true)]
		private static extern IntPtr SetWindowsHookEx(int type, ClickRecorderPanel.HookProc proc, IntPtr module, uint thread);

		// Token: 0x060000D0 RID: 208
		[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
		private static extern IntPtr GetModuleHandle(string name);

		// Token: 0x060000D1 RID: 209
		[DllImport("user32.dll")]
		private static extern bool UnhookWindowsHookEx(IntPtr handle);

		// Token: 0x060000D2 RID: 210
		[DllImport("user32.dll")]
		private static extern IntPtr CallNextHookEx(IntPtr h, int code, IntPtr msg, IntPtr data);

		// Token: 0x060000D3 RID: 211
		[DllImport("user32.dll")]
		private static extern bool GetClientRect(IntPtr h, out Native.RECT rect);

		// Token: 0x060000D4 RID: 212
		[DllImport("user32.dll")]
		private static extern bool ClientToScreen(IntPtr h, ref Point p);

		// Token: 0x060000D5 RID: 213 RVA: 0x0000CF3C File Offset: 0x0000B13C
		public ClickRecorderPanel(Func<IntPtr> chooseWindow, Func<bool> licence)
		{
			this.valid = licence;
			this.choose = chooseWindow;
			this.mouseCallback = new ClickRecorderPanel.HookProc(this.OnMouse);
			this.keyboardCallback = new ClickRecorderPanel.HookProc(this.OnKeyboard);
			this.Font = JessTheme.Body;
			this.BackColor = JessTheme.Canvas;
			base.AutoScaleMode = AutoScaleMode.Inherit;
			base.Size = new Size(536, 242);
			this.AddLabel("Ghi chuột trái và phím kỹ năng Z X C V B F, 0–9 trong Roblox.", 0, 0, 534, 28);
			this.AddLabel("Số vòng (0 = liên tục)", 0, 36, 245, 24);
			this.AddLabel("Nghỉ giữa vòng (ms)", 276, 36, 250, 24);
			this.SetupNumber(this.loops, 0, 9999, 0);
			this.SetupNumber(this.gap, 276, 3600000, 500);
			this.AddButton("Ghi (F5)", 0, 102, delegate
			{
				this.Begin(false);
			}, true);
			this.AddButton("Phát (F6)", 182, 102, delegate
			{
				this.Begin(true);
			}, true);
			this.AddButton("Dừng (F9)", 364, 102, delegate
			{
				this.End("Đã dừng.");
			}, false);
			this.AddButton("Lưu tệp…", 0, 149, delegate
			{
				this.FileAction(true);
			}, true);
			this.AddButton("Nạp tệp…", 182, 149, delegate
			{
				this.FileAction(false);
			}, true);
			this.info.SetBounds(0, 203, 536, 36);
			this.info.Font = JessTheme.Action;
			this.info.ForeColor = JessTheme.Muted;
			this.info.TextAlign = ContentAlignment.MiddleCenter;
			base.Controls.Add(this.info);
			this.info.Text = "Chưa có điểm click.";
			this.timer.Interval = 15;
			this.timer.Tick += delegate(object param0, EventArgs param1)
			{
				this.Advance();
			};
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0000D1DC File Offset: 0x0000B3DC
		private void AddLabel(string value, int x, int y, int w, int h)
		{
			Label label = new Label
			{
				Text = value
			};
			label.SetBounds(x, y, w, h);
			base.Controls.Add(label);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000D210 File Offset: 0x0000B410
		private void SetupNumber(NumericUpDown n, int x, int max, int value)
		{
			n.Maximum = max;
			n.Value = value;
			n.SetBounds(x, 63, 250, 31);
			base.Controls.Add(n);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000D290 File Offset: 0x0000B490
		private void AddButton(string label, int x, int y, Action act, bool idle)
		{
			Button button = new Button
			{
				Text = label
			};
			button.SetBounds(x, y, 172, 40);
			button.FlatStyle = FlatStyle.Flat;
			button.FlatAppearance.BorderColor = JessTheme.Border;
			button.BackColor = JessTheme.Surface;
			button.ForeColor = JessTheme.Text;
			base.Controls.Add(button);
			button.Click += delegate(object param0, EventArgs param1)
			{
				try
				{
					act();
				}
				catch (Exception ex)
				{
					this.End(ex.Message);
				}
			};
			if (idle)
			{
				this.idleButtons.Add(button);
			}
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000D32C File Offset: 0x0000B52C
		private Rectangle Area()
		{
			Point empty = Point.Empty;
			Native.RECT rect;
			if (!ClickRecorderPanel.GetClientRect(this.target, out rect) || !ClickRecorderPanel.ClientToScreen(this.target, ref empty))
			{
				return Rectangle.Empty;
			}
			return new Rectangle(empty, rect.Rect.Size);
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060000DA RID: 218 RVA: 0x0000D378 File Offset: 0x0000B578
		internal bool Active
		{
			get
			{
				return this.timer.Enabled;
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x0000D388 File Offset: 0x0000B588
		internal void StartShortcut(bool play)
		{
			if (this.Active && this.playing == play)
			{
				return;
			}
			if (this.Active)
			{
				this.End(this.playing ? "Đã dừng phát." : "Đã dừng ghi.");
			}
			try
			{
				this.Begin(play);
			}
			catch (Exception ex)
			{
				this.End(ex.Message);
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0000D3F4 File Offset: 0x0000B5F4
		private void Begin(bool play)
		{
			if (!this.valid())
			{
				throw new InvalidOperationException("Hết thời gian sử dụng.");
			}
			if (play && this.track.Steps.Count == 0)
			{
				throw new InvalidOperationException("Hãy ghi hoặc nạp điểm trước.");
			}
			this.target = this.choose();
			if (Native.IsIconic(this.target))
			{
				Native.ShowWindow(this.target, 9);
			}
			Native.SetForegroundWindow(this.target);
			this.clock.Restart();
			this.index = 0;
			this.round = 1;
			this.down = false;
			this.playing = play;
			this.waiting = true;
			foreach (Button button in this.idleButtons)
			{
				button.Enabled = false;
			}
			this.loops.Enabled = (this.gap.Enabled = false);
			this.info.Text = "Chuyển sang cửa sổ game trong 15 giây. F9 để hủy.";
			this.timer.Start();
			this.Advance();
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000D534 File Offset: 0x0000B734
		private void StartFocused()
		{
			this.waiting = false;
			this.clock.Restart();
			bool flag = this.playing;
			if (flag)
			{
				this.playbackTimer = new ReplayAlarm(this.clock, this.ui, delegate(ReplayAlarm session)
				{
					if (this.playbackTimer == session)
					{
						this.PlayStep();
					}
				});
				this.scheduledPress = (long)this.track.Steps[0].Delay;
				this.Schedule(this.scheduledPress);
			}
			else
			{
				this.recorded = new List<ClickTrack.Step>();
				IntPtr moduleHandle = ClickRecorderPanel.GetModuleHandle(null);
				this.mouseHook = ClickRecorderPanel.SetWindowsHookEx(14, this.mouseCallback, moduleHandle, 0U);
				this.keyboardHook = ClickRecorderPanel.SetWindowsHookEx(13, this.keyboardCallback, moduleHandle, 0U);
				if (this.mouseHook == IntPtr.Zero || this.keyboardHook == IntPtr.Zero)
				{
					this.End("Không thể bắt đầu ghi chuột và phím.");
					return;
				}
			}
			this.info.ForeColor = (flag ? JessTheme.Text : JessTheme.Muted);
			this.info.Text = (flag ? "Đang phát · F9 dừng" : "Đang ghi · F9 dừng");
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0000D652 File Offset: 0x0000B852
		private bool RecordingTarget()
		{
			return this.recorded != null && this.valid() && Native.GetForegroundWindow() == this.target;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000D67C File Offset: 0x0000B87C
		private bool Append(ClickTrack.Step step, uint time, int pendingReleases)
		{
			uint num = ((this.recorded.Count == 0) ? 0U : (time - this.lastRecordTime));
			if (this.recorded.Count + 1 + pendingReleases > 10000 || num > 3600000U)
			{
				this.End("Đã đạt giới hạn ghi.");
				return false;
			}
			this.recorded.Add(new ClickTrack.Step((int)num, step.Type, step.X, step.Y, step.Vk, step.Scan, step.Extended));
			this.lastRecordTime = time;
			return true;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0000D710 File Offset: 0x0000B910
		private IntPtr OnMouse(int code, IntPtr msg, IntPtr data)
		{
			int num = msg.ToInt32();
			if (code >= 0 && (num == 513 || num == 514) && this.RecordingTarget())
			{
				bool flag = num == 513;
				if (flag != this.down)
				{
					ClickRecorderPanel.MouseSample mouseSample = (ClickRecorderPanel.MouseSample)Marshal.PtrToStructure(data, typeof(ClickRecorderPanel.MouseSample));
					Rectangle rectangle = this.Area();
					bool flag2 = rectangle.Contains(mouseSample.point) && Native.GetAncestor(Native.WindowFromPoint(mouseSample.point), 2U) == this.target;
					if (flag2 || !flag)
					{
						int num2 = (flag2 ? ClickRecorderPanel.Scale(mouseSample.point.X - rectangle.X, rectangle.Width) : this.mousePress.X);
						int num3 = (flag2 ? ClickRecorderPanel.Scale(mouseSample.point.Y - rectangle.Y, rectangle.Height) : this.mousePress.Y);
						ClickTrack.Step step = new ClickTrack.Step(0, flag ? ClickTrack.Kind.MouseDown : ClickTrack.Kind.MouseUp, num2, num3, 0, 0, false);
						if (this.Append(step, mouseSample.time, this.heldKeys.Count + (flag ? 1 : 0)))
						{
							this.down = flag;
							if (flag)
							{
								this.mousePress = step;
							}
						}
					}
				}
			}
			return ClickRecorderPanel.CallNextHookEx(IntPtr.Zero, code, msg, data);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000D878 File Offset: 0x0000BA78
		private IntPtr OnKeyboard(int code, IntPtr msg, IntPtr data)
		{
			int num = msg.ToInt32();
			if (code >= 0 && (num == 256 || num == 257 || num == 261) && this.RecordingTarget())
			{
				ClickRecorderPanel.KeySample keySample = (ClickRecorderPanel.KeySample)Marshal.PtrToStructure(data, typeof(ClickRecorderPanel.KeySample));
				int vk = (int)keySample.vk;
				bool flag = num == 256;
				if (ClickTrack.SkillKey(vk) && this.heldKeys.ContainsKey(vk) != flag && (!flag || !Native.ShortcutModifierDown()))
				{
					ClickTrack.Step step = new ClickTrack.Step(0, flag ? ClickTrack.Kind.KeyDown : ClickTrack.Kind.KeyUp, 0, 0, vk, (int)(keySample.scan & 127U), false);
					if (this.Append(step, keySample.time, this.heldKeys.Count + (flag ? 1 : (-1)) + (this.down ? 1 : 0)))
					{
						if (flag)
						{
							this.heldKeys.Add(vk, step);
						}
						else
						{
							this.heldKeys.Remove(vk);
						}
					}
				}
			}
			return ClickRecorderPanel.CallNextHookEx(IntPtr.Zero, code, msg, data);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000D980 File Offset: 0x0000BB80
		private static int Scale(int n, int size)
		{
			return (int)Math.Round((double)n * 10000.0 / (double)Math.Max(1, size - 1));
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000D9A0 File Offset: 0x0000BBA0
		internal void End(string status)
		{
			this.timer.Stop();
			if (this.playbackTimer != null)
			{
				this.playbackTimer.Dispose();
				this.playbackTimer = null;
			}
			if (this.mouseHook != IntPtr.Zero)
			{
				ClickRecorderPanel.UnhookWindowsHookEx(this.mouseHook);
				this.mouseHook = IntPtr.Zero;
			}
			if (this.keyboardHook != IntPtr.Zero)
			{
				ClickRecorderPanel.UnhookWindowsHookEx(this.keyboardHook);
				this.keyboardHook = IntPtr.Zero;
			}
			if (this.recorded != null && this.recorded.Count > 0)
			{
				int num = (int)Math.Min(3600000U, (uint)(Environment.TickCount - (int)this.lastRecordTime));
				if (this.down)
				{
					this.recorded.Add(new ClickTrack.Step(num, ClickTrack.Kind.MouseUp, this.mousePress.X, this.mousePress.Y, 0, 0, false));
					num = 0;
				}
				foreach (ClickTrack.Step step in this.heldKeys.Values)
				{
					this.recorded.Add(new ClickTrack.Step(num, ClickTrack.Kind.KeyUp, 0, 0, step.Vk, step.Scan, step.Extended));
					num = 0;
				}
				this.track.Steps.Clear();
				this.track.Steps.AddRange(this.recorded);
			}
			else if (this.playing)
			{
				if (this.down)
				{
					Native.Mouse(Point.Empty, true);
				}
				foreach (ClickTrack.Step step2 in this.heldKeys.Values)
				{
					Native.MacroKey((ushort)step2.Vk, (ushort)step2.Scan, step2.Extended, true);
				}
			}
			this.down = false;
			this.heldKeys.Clear();
			this.recorded = null;
			this.playing = false;
			this.waiting = false;
			foreach (Button button in this.idleButtons)
			{
				button.Enabled = true;
			}
			this.loops.Enabled = (this.gap.Enabled = true);
			this.info.ForeColor = JessTheme.Muted;
			this.info.Text = string.Concat(new object[]
			{
				status,
				" · ",
				this.track.Steps.Count,
				" thao tác"
			});
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000DC80 File Offset: 0x0000BE80
		private void Advance()
		{
			if (!this.waiting)
			{
				if (!this.valid() || Native.GetForegroundWindow() != this.target)
				{
					this.End("Đã dừng khi rời game hoặc hết giờ.");
				}
				return;
			}
			if (!this.valid() || !Native.IsWindow(this.target) || this.clock.ElapsedMilliseconds > 15000L)
			{
				this.End("Đã hủy chờ game.");
				return;
			}
			if (Native.GetForegroundWindow() == this.target)
			{
				this.StartFocused();
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x0000DD11 File Offset: 0x0000BF11
		private void Schedule(long deadline)
		{
			this.due = deadline;
			this.playbackTimer.Set(deadline);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0000DD28 File Offset: 0x0000BF28
		private void PlayStep()
		{
			if (!this.valid() || Native.GetForegroundWindow() != this.target)
			{
				this.End("Đã dừng khi rời game hoặc hết giờ.");
				return;
			}
			if (this.clock.ElapsedMilliseconds < this.due)
			{
				this.Schedule(this.due);
				return;
			}
			ClickTrack.Step step = this.track.Steps[this.index];
			if (step.Type == ClickTrack.Kind.Click && this.down)
			{
				if (!Native.Mouse(Point.Empty, true))
				{
					this.End("Không gửi được thao tác nhả chuột.");
					return;
				}
				this.down = false;
			}
			else
			{
				if (!this.SendStep(step))
				{
					this.End("Đã dừng vì không gửi được thao tác hoặc điểm bị che.");
					return;
				}
				long elapsedMilliseconds = this.clock.ElapsedMilliseconds;
				if (this.index == 0 || elapsedMilliseconds - this.scheduledPress > 60L)
				{
					this.scheduledPress = elapsedMilliseconds;
				}
				if (step.Type == ClickTrack.Kind.Click)
				{
					this.Schedule(elapsedMilliseconds + 15L);
					return;
				}
			}
			this.index++;
			if (this.index == this.track.Steps.Count)
			{
				if (this.loops.Value > 0m && this.round >= this.loops.Value)
				{
					this.End("Đã phát xong " + this.round + " vòng.");
					return;
				}
				this.round++;
				this.index = 0;
				this.scheduledPress = this.clock.ElapsedMilliseconds + (long)this.gap.Value;
			}
			this.scheduledPress += (long)this.track.Steps[this.index].Delay;
			this.Schedule(this.scheduledPress);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000DF08 File Offset: 0x0000C108
		private bool SendStep(ClickTrack.Step step)
		{
			if (step.Type == ClickTrack.Kind.KeyDown || step.Type == ClickTrack.Kind.KeyUp)
			{
				bool flag = step.Type == ClickTrack.Kind.KeyUp;
				if (!flag && Native.ShortcutModifierDown())
				{
					return false;
				}
				if (!Native.MacroKey((ushort)step.Vk, (ushort)step.Scan, step.Extended, flag))
				{
					return false;
				}
				if (flag)
				{
					this.heldKeys.Remove(step.Vk);
				}
				else
				{
					this.heldKeys[step.Vk] = step;
				}
				return true;
			}
			else
			{
				Rectangle rectangle = this.Area();
				if (rectangle.IsEmpty)
				{
					return false;
				}
				Point point = new Point(rectangle.X + (int)Math.Round((double)(step.X * (rectangle.Width - 1)) / 10000.0), rectangle.Y + (int)Math.Round((double)(step.Y * (rectangle.Height - 1)) / 10000.0));
				if (Native.GetAncestor(Native.WindowFromPoint(point), 2U) != this.target)
				{
					return false;
				}
				if (step.Type == ClickTrack.Kind.MouseUp)
				{
					if ((this.mousePress.X != step.X || this.mousePress.Y != step.Y) && !Native.Move(point))
					{
						return false;
					}
					if (!Native.Mouse(Point.Empty, true))
					{
						return false;
					}
					this.down = false;
				}
				else
				{
					if (!Native.Mouse(point, false))
					{
						return false;
					}
					this.down = true;
					this.mousePress = step;
				}
				return true;
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000E084 File Offset: 0x0000C284
		private void LoadTrack(string path)
		{
			this.track = ClickTrack.Read(path);
			this.loops.Value = this.track.Loops;
			this.gap.Value = this.track.Gap;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		private void FileAction(bool save)
		{
			if (save && this.track.Steps.Count == 0)
			{
				this.info.Text = "Chưa có điểm để lưu.";
				return;
			}
			using (FileDialog fileDialog = (save ? new SaveFileDialog() : new OpenFileDialog()))
			{
				fileDialog.Filter = "Tệp điểm JESS (*.jclick)|*.jclick";
				fileDialog.DefaultExt = "jclick";
				fileDialog.FileName = (save ? "Diem-click" : "");
				if (fileDialog.ShowDialog(this) == DialogResult.OK)
				{
					if (save)
					{
						this.track.Loops = (int)this.loops.Value;
						this.track.Gap = (int)this.gap.Value;
						string text = Path.Combine(Path.GetDirectoryName(fileDialog.FileName), Path.GetRandomFileName());
						try
						{
							File.WriteAllText(text, this.track.Encode(), new UTF8Encoding(false));
							if (File.Exists(fileDialog.FileName))
							{
								File.Replace(text, fileDialog.FileName, null);
							}
							else
							{
								File.Move(text, fileDialog.FileName);
							}
							goto IL_011E;
						}
						finally
						{
							if (File.Exists(text))
							{
								File.Delete(text);
							}
						}
					}
					this.LoadTrack(fileDialog.FileName);
					IL_011E:
					this.End(save ? "Đã lưu tệp." : "Đã nạp tệp.");
				}
			}
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000E23C File Offset: 0x0000C43C
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.End("Đã dừng.");
				this.timer.Dispose();
				this.ui.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x04000114 RID: 276
		private readonly NumericUpDown loops = new NumericUpDown();

		// Token: 0x04000115 RID: 277
		private readonly NumericUpDown gap = new NumericUpDown();

		// Token: 0x04000116 RID: 278
		private readonly Label info = new Label();

		// Token: 0x04000117 RID: 279
		private readonly Timer timer = new Timer();

		// Token: 0x04000118 RID: 280
		private ReplayAlarm playbackTimer;

		// Token: 0x04000119 RID: 281
		private readonly WindowsFormsSynchronizationContext ui = new WindowsFormsSynchronizationContext();

		// Token: 0x0400011A RID: 282
		private readonly List<Button> idleButtons = new List<Button>();

		// Token: 0x0400011B RID: 283
		private readonly Stopwatch clock = new Stopwatch();

		// Token: 0x0400011C RID: 284
		private readonly Func<bool> valid;

		// Token: 0x0400011D RID: 285
		private readonly Func<IntPtr> choose;

		// Token: 0x0400011E RID: 286
		private readonly ClickRecorderPanel.HookProc mouseCallback;

		// Token: 0x0400011F RID: 287
		private readonly ClickRecorderPanel.HookProc keyboardCallback;

		// Token: 0x04000120 RID: 288
		private readonly Dictionary<int, ClickTrack.Step> heldKeys = new Dictionary<int, ClickTrack.Step>();

		// Token: 0x04000121 RID: 289
		private ClickTrack.Step mousePress;

		// Token: 0x04000122 RID: 290
		private ClickTrack track = new ClickTrack();

		// Token: 0x04000123 RID: 291
		private List<ClickTrack.Step> recorded;

		// Token: 0x04000124 RID: 292
		private IntPtr mouseHook;

		// Token: 0x04000125 RID: 293
		private IntPtr keyboardHook;

		// Token: 0x04000126 RID: 294
		private IntPtr target;

		// Token: 0x04000127 RID: 295
		private uint lastRecordTime;

		// Token: 0x04000128 RID: 296
		private long due;

		// Token: 0x04000129 RID: 297
		private long scheduledPress;

		// Token: 0x0400012A RID: 298
		private int index;

		// Token: 0x0400012B RID: 299
		private int round;

		// Token: 0x0400012C RID: 300
		private bool playing;

		// Token: 0x0400012D RID: 301
		private bool down;

		// Token: 0x0400012E RID: 302
		private bool waiting;

		// Token: 0x02000030 RID: 48
		private struct KeySample
		{
			// Token: 0x0400012F RID: 303
			public uint vk;

			// Token: 0x04000130 RID: 304
			public uint scan;

			// Token: 0x04000131 RID: 305
			public uint flags;

			// Token: 0x04000132 RID: 306
			public uint time;

			// Token: 0x04000133 RID: 307
			public UIntPtr extra;
		}

		// Token: 0x02000031 RID: 49
		// (Invoke) Token: 0x060000F3 RID: 243
		private delegate IntPtr HookProc(int code, IntPtr message, IntPtr data);

		// Token: 0x02000032 RID: 50
		private struct MouseSample
		{
			// Token: 0x04000134 RID: 308
			public Point point;

			// Token: 0x04000135 RID: 309
			public uint data;

			// Token: 0x04000136 RID: 310
			public uint flags;

			// Token: 0x04000137 RID: 311
			public uint time;

			// Token: 0x04000138 RID: 312
			public UIntPtr extra;
		}
	}
}
