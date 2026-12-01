using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace MiniGameHelper
{
	// Token: 0x02000022 RID: 34
	public sealed class Runner : IDisposable
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00007EA9 File Offset: 0x000060A9
		public bool Active
		{
			get
			{
				return this.active;
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00007EB3 File Offset: 0x000060B3
		public bool MarkFault()
		{
			if (!this.active || !this.turtleLogging)
			{
				return false;
			}
			Interlocked.Increment(ref this.markers);
			return true;
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000088 RID: 136 RVA: 0x00007ED8 File Offset: 0x000060D8
		// (remove) Token: 0x06000089 RID: 137 RVA: 0x00007F10 File Offset: 0x00006110
		public event Action<FrameUpdate> Updated;

		// Token: 0x0600008A RID: 138 RVA: 0x00007F48 File Offset: 0x00006148
		private static string KeyboardHelpers()
		{
			List<string> list = new List<string>();
			foreach (string text in new string[] { "UniKeyNT", "UniKey", "EVKey", "VietKey" })
			{
				foreach (Process process in Process.GetProcessesByName(text))
				{
					using (process)
					{
						list.Add(process.ProcessName + ":" + process.Id);
					}
				}
			}
			if (list.Count != 0)
			{
				return string.Join(";", list.ToArray()) + " (presence only; V/E state unknown)";
			}
			return "none";
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00008054 File Offset: 0x00006254
		public void Start(TargetWindow target, Layout layout, double lead)
		{
			this.Stop("user_stop");
			if (this.thread != null && this.thread.IsAlive)
			{
				throw new InvalidOperationException("Tác vụ trước đang dừng. Chờ một chút rồi chạy lại.");
			}
			if (!target.Focused())
			{
				throw new InvalidOperationException("Trở lại cửa sổ game rồi bấm Chạy.");
			}
			this.active = true;
			this.LastMessage = "";
			this.LastLogError = "";
			this.Hits = new int[3];
			this.Clicks = 0;
			this.Frames = 0L;
			this.markers = 0;
			this.turtleLogging = layout.Kind == GameKind.Turtle;
			this.stopReason = "user_stop";
			this.thread = new Thread(delegate
			{
				this.Run(target, layout, lead);
			});
			this.thread.IsBackground = true;
			this.thread.Start();
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00008154 File Offset: 0x00006354
		public void Stop(string reason = "user_stop")
		{
			this.stopReason = reason;
			this.active = false;
			if (this.thread != null && this.thread != Thread.CurrentThread)
			{
				this.thread.Join(1200);
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000081CC File Offset: 0x000063CC
		private void Run(TargetWindow target, Layout layout, double lead)
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			double[] array = new double[] { -1.0, -1.0, -1.0 };
			double[] array2 = new double[] { -1.0, -1.0, -1.0 };
			bool flag = false;
			DiagnosticLog diagnosticLog = null;
			double num = -1.0;
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = -1.0;
			long num5 = 0L;
			try
			{
				Rectangle rectangle = Rectangle.Intersect(layout.Region, SystemInformation.VirtualScreen);
				if (rectangle.Width < 20 || rectangle.Height < 20)
				{
					throw new InvalidOperationException("Vùng nhận diện quá nhỏ. Bấm Chọn vùng để chọn lại.");
				}
				Point[] array3 = null;
				if (layout.Kind == GameKind.Turtle)
				{
					array3 = new Point[3];
					for (int i = 0; i < 3; i++)
					{
						array3[i] = new Point(layout.Lines[i].X - rectangle.X, layout.Lines[i].Y - rectangle.Y);
					}
				}
				if (layout.Kind == GameKind.Turtle)
				{
					try
					{
						string text = string.Concat(new object[]
						{
							"kind=turtle\r\ntarget_pid=",
							target.Process,
							"\r\ntarget_process=",
							Process.GetProcessById((int)target.Process).ProcessName,
							"\r\ninput=ASD\r\nlead_ms=",
							lead.ToString(CultureInfo.InvariantCulture),
							"\r\ntiming=frame timestamp estimated at capture midpoint; measured capture/vision age added to configured input lead\r\nwindow=",
							target.Bounds,
							"\r\nroi_screen=",
							rectangle,
							"\r\nnote_width=",
							layout.NoteWidth,
							"\r\nnote_height=",
							layout.NoteHeight,
							"\r\n"
						});
						for (int j = 0; j < 3; j++)
						{
							object obj = text;
							text = string.Concat(new object[]
							{
								obj,
								"lane_",
								"ASD"[j],
								"_roi=",
								array3[j],
								" button_screen=",
								layout.Buttons[j],
								"\r\n"
							});
						}
						text = text + "keyboard_helpers=" + Runner.KeyboardHelpers() + "\r\n";
						diagnosticLog = new DiagnosticLog(text, null);
						this.LastLogDirectory = diagnosticLog.DirectoryPath;
						diagnosticLog.Event(0.0, "session_start", "focus=true; targets are tile CENTER and line CENTER");
					}
					catch (Exception ex)
					{
						this.LastLogError = ex.Message;
					}
				}
				RhythmTracker rhythmTracker = new RhythmTracker();
				SliderTracker sliderTracker = new SliderTracker();
				double num6 = -1.0;
				double num7 = 0.0;
				double num8 = 0.0;
				int num9 = 0;
				using (PrecisionWait precisionWait = new PrecisionWait())
				{
					using (Bitmap bitmap = new Bitmap(rectangle.Width, rectangle.Height, PixelFormat.Format32bppArgb))
					{
						using (Graphics graphics = Graphics.FromImage(bitmap))
						{
							if (diagnosticLog != null)
							{
								diagnosticLog.Event(stopwatch.Elapsed.TotalSeconds, "scheduler", precisionWait.HighResolution ? "high_resolution_waitable_timer; target_period_ms=8.33" : "fallback_sleep; high resolution timer unavailable");
							}
							Pixels pixels = new Pixels(bitmap);
							while (this.active && License.Valid)
							{
								double num10 = stopwatch.Elapsed.TotalSeconds;
								double num11 = num10;
								double num12 = ((num < 0.0) ? 0.0 : (num11 - num));
								num = num11;
								num2 = Math.Max(num2, num12);
								if (!target.Focused())
								{
									this.LastMessage = "Đã dừng: cửa sổ game mất focus hoặc đổi vị trí. Bấm Chạy để thử lại hoặc Chọn vùng để chỉnh.";
									if (diagnosticLog != null)
									{
										diagnosticLog.Event(num10, "focus_or_bounds_lost", string.Concat(new object[]
										{
											"foreground_handle=",
											Native.GetForegroundWindow(),
											" window_valid=",
											target.Valid()
										}));
										break;
									}
									break;
								}
								else
								{
									if (((int)Native.GetAsyncKeyState(120) & 32768) != 0)
									{
										this.LastMessage = "Đã dừng bằng F9.";
										break;
									}
									for (int k = 0; k < 3; k++)
									{
										if (array[k] >= 0.0 && num10 >= array[k])
										{
											bool flag2 = Native.Key(k, true);
											if (diagnosticLog != null)
											{
												diagnosticLog.Event(stopwatch.Elapsed.TotalSeconds, flag2 ? "key_up" : "key_up_failed", string.Concat(new object[]
												{
													"lane=",
													"ASD"[k],
													" held_ms=",
													((stopwatch.Elapsed.TotalSeconds - array2[k]) * 1000.0).ToString("0.0", CultureInfo.InvariantCulture)
												}));
											}
											if (!flag2)
											{
												throw new InvalidOperationException("Windows không nhận lệnh nhả phím.");
											}
											array[k] = -1.0;
										}
									}
									double totalSeconds = stopwatch.Elapsed.TotalSeconds;
									graphics.CopyFromScreen(rectangle.Location, Point.Empty, rectangle.Size, CopyPixelOperation.SourceCopy);
									double num13 = stopwatch.Elapsed.TotalSeconds - totalSeconds;
									double totalSeconds2 = stopwatch.Elapsed.TotalSeconds;
									pixels.Update(bitmap);
									num10 = stopwatch.Elapsed.TotalSeconds;
									List<Note> list = null;
									SliderView sliderView = null;
									int num14 = 0;
									if (layout.Kind == GameKind.Turtle)
									{
										list = Detector.Find(pixels, array3, layout.NoteWidth, layout.NoteHeight);
										foreach (Note note in list)
										{
											if (note.Red)
											{
												num14++;
											}
										}
										double totalSeconds3 = stopwatch.Elapsed.TotalSeconds;
										double num15 = totalSeconds + num13 * 0.5;
										double num16 = totalSeconds3 - num15;
										double num17 = lead + num16 * 1000.0;
										List<int> list2;
										if (num16 > 0.08)
										{
											list2 = new List<int>();
											rhythmTracker.Decisions.Clear();
											if (diagnosticLog != null)
											{
												diagnosticLog.Event(totalSeconds3, "stale_frame_skipped", "age_ms=" + (num16 * 1000.0).ToString("0.0", CultureInfo.InvariantCulture));
											}
										}
										else
										{
											list2 = rhythmTracker.Step(list, array3, layout.NoteHeight, num15, num17);
										}
										num10 = num15;
										double num18 = totalSeconds3 - totalSeconds2;
										num3 = Math.Max(num3, num18);
										if (list.Count == 0)
										{
											num5 += 1L;
										}
										foreach (int num19 in list2)
										{
											if (!this.active || !License.Valid || !target.Focused())
											{
												if (diagnosticLog != null)
												{
													diagnosticLog.Event(stopwatch.Elapsed.TotalSeconds, "press_cancelled_focus", "lane=" + "ASD"[num19]);
													break;
												}
												break;
											}
											else if (((int)Native.GetAsyncKeyState((new int[] { 65, 83, 68 })[num19]) & 32768) != 0)
											{
												if (diagnosticLog != null)
												{
													diagnosticLog.Event(stopwatch.Elapsed.TotalSeconds, "skip_key_held", "lane=" + "ASD"[num19]);
												}
											}
											else
											{
												bool flag3 = Native.Key(num19, false);
												int num20 = (flag3 ? 0 : Marshal.GetLastWin32Error());
												if (diagnosticLog != null)
												{
													diagnosticLog.Event(stopwatch.Elapsed.TotalSeconds, flag3 ? "key_down_sent" : "key_down_failed", string.Concat(new object[]
													{
														"lane=",
														"ASD"[num19],
														" win32_error=",
														num20
													}));
												}
												if (!flag3)
												{
													throw Runner.InputError();
												}
												array2[num19] = stopwatch.Elapsed.TotalSeconds;
												array[num19] = array2[num19] + 0.022;
												Interlocked.Increment(ref this.Hits[num19]);
											}
										}
										if (diagnosticLog != null)
										{
											bool flag4 = list2.Count > 0;
											foreach (TrackDecision trackDecision in rhythmTracker.Decisions)
											{
												if (trackDecision.Reason == "lost_unpressed" && Math.Abs(trackDecision.Y - trackDecision.Line) < (double)layout.NoteHeight * 0.75)
												{
													diagnosticLog.Event(num10, "suspected_lost_white", string.Concat(new object[]
													{
														"track=",
														trackDecision.Id,
														" lane=",
														"ASD"[trackDecision.Lane],
														" last_error_px=",
														(trackDecision.Y - trackDecision.Line).ToString("0.0", CultureInfo.InvariantCulture)
													}));
													flag4 = true;
												}
											}
											int num21 = Interlocked.Exchange(ref this.markers, 0);
											if (num21 > 0)
											{
												diagnosticLog.Event(num10, "USER_MARKED_MISS", "F7; markers=" + num21);
												flag4 = true;
											}
											diagnosticLog.Frame(this.Frames, num10, num13, num18, num12, rhythmTracker.Decisions, list.Count, num16, num17);
											diagnosticLog.Image(bitmap, this.Frames, num10, flag4);
											if (diagnosticLog.Error != "")
											{
												this.LastLogError = diagnosticLog.Error;
											}
											if (num10 - num4 > 0.1 || num21 > 0)
											{
												diagnosticLog.Probes(this.Frames, num10, Detector.InspectHitLine(pixels, array3, layout.NoteWidth, layout.NoteHeight));
												num4 = num10;
											}
										}
									}
									else
									{
										sliderView = SliderDetector.Find(pixels);
										if (sliderView != null)
										{
											num14 = sliderView.Reds.Count;
										}
										this.LastVisual = ((sliderView == null) ? "khong-thay" : string.Concat(new object[]
										{
											"B=",
											(int)sliderView.Blue.Center,
											" G=",
											sliderView.Green.Left,
											"..",
											sliderView.Green.Right
										}));
										if (sliderTracker.Step(sliderView, num10, lead) && this.active && License.Valid && target.Focused())
										{
											if (((int)Native.GetAsyncKeyState(1) & 32768) != 0 || !this.Click(target, new Point(rectangle.X + (int)sliderView.Green.Center, rectangle.Y + sliderView.Row), ref flag))
											{
												continue;
											}
											if (this.active && target.Focused())
											{
												Point point = new Point(rectangle.X + (int)sliderView.Green.Center, Math.Max(target.Bounds.Top + 35, rectangle.Top - 25));
												if (!Native.Move(point))
												{
													throw Runner.InputError();
												}
											}
											Interlocked.Increment(ref this.Clicks);
										}
									}
									this.Frames += 1L;
									num9++;
									if (num10 - num7 > 1.0)
									{
										num8 = (double)num9 / (num10 - num7);
										num9 = 0;
										num7 = num10;
									}
									if (this.PreviewEnabled && this.Updated != null && num10 - num6 > 0.25)
									{
										Bitmap bitmap2 = (Bitmap)bitmap.Clone();
										using (Graphics graphics2 = Graphics.FromImage(bitmap2))
										{
											if (list != null)
											{
												foreach (Note note2 in list)
												{
													using (Pen pen = new Pen(note2.Red ? Color.OrangeRed : Color.Lime, 2f))
													{
														graphics2.DrawRectangle(pen, array3[note2.Lane].X - layout.NoteWidth / 2, (int)(note2.Y - (double)(layout.NoteHeight / 2)), layout.NoteWidth, layout.NoteHeight);
													}
												}
											}
											if (sliderView != null)
											{
												graphics2.DrawRectangle(Pens.Lime, sliderView.Green.Left, sliderView.Row - 12, sliderView.Green.Width, 24);
												graphics2.DrawLine(Pens.Cyan, (int)sliderView.Blue.Center, 0, (int)sliderView.Blue.Center, bitmap2.Height);
											}
										}
										Action<FrameUpdate> updated = this.Updated;
										if (updated != null)
										{
											updated(new FrameUpdate
											{
												Image = bitmap2,
												Hits = (int[])this.Hits.Clone(),
												Clicks = this.Clicks,
												RedVisible = num14,
												Fps = num8
											});
										}
										else
										{
											bitmap2.Dispose();
										}
										num6 = num10;
									}
									precisionWait.Pause(0.0083333333333333332 - (stopwatch.Elapsed.TotalSeconds - num11));
								}
							}
						}
					}
				}
			}
			catch (Exception ex2)
			{
				this.LastMessage = "Đã dừng: " + ex2.Message;
				if (diagnosticLog != null)
				{
					diagnosticLog.Event(stopwatch.Elapsed.TotalSeconds, "exception", ex2.ToString());
				}
			}
			finally
			{
				for (int l = 0; l < 3; l++)
				{
					if (array[l] >= 0.0)
					{
						bool flag5 = Native.Key(l, true);
						if (diagnosticLog != null)
						{
							diagnosticLog.Event(stopwatch.Elapsed.TotalSeconds, "final_key_up", string.Concat(new object[]
							{
								"lane=",
								"ASD"[l],
								" accepted=",
								flag5,
								" held_ms=",
								((stopwatch.Elapsed.TotalSeconds - array2[l]) * 1000.0).ToString("0.0", CultureInfo.InvariantCulture)
							}));
						}
					}
				}
				if (flag)
				{
					Native.Mouse(Point.Empty, true);
				}
				this.active = false;
				if (diagnosticLog != null)
				{
					if (Interlocked.Exchange(ref this.markers, 0) > 0)
					{
						diagnosticLog.Event(stopwatch.Elapsed.TotalSeconds, "USER_MARKED_MISS", "F7 immediately before stop; preceding ROI images retained");
					}
					diagnosticLog.Event(stopwatch.Elapsed.TotalSeconds, "session_stop", string.Concat(new object[]
					{
						(this.LastMessage != "") ? this.LastMessage : this.stopReason,
						"; frames=",
						this.Frames,
						" empty_frames=",
						num5,
						" A=",
						this.Hits[0],
						" S=",
						this.Hits[1],
						" D=",
						this.Hits[2],
						" max_gap_ms=",
						(num2 * 1000.0).ToString("0.0", CultureInfo.InvariantCulture),
						" max_vision_ms=",
						(num3 * 1000.0).ToString("0.0", CultureInfo.InvariantCulture)
					}));
					diagnosticLog.Dispose();
					if (diagnosticLog.Error != "")
					{
						this.LastLogError = diagnosticLog.Error;
					}
				}
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000093F8 File Offset: 0x000075F8
		private static InvalidOperationException InputError()
		{
			return new InvalidOperationException("Windows từ chối input. Kiểm tra game và công cụ chạy cùng quyền.");
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00009404 File Offset: 0x00007604
		private bool Click(TargetWindow target, Point point, ref bool down)
		{
			if (!this.active || !License.Valid || !target.Focused())
			{
				return false;
			}
			if (!Native.Mouse(point, false))
			{
				throw Runner.InputError();
			}
			down = true;
			try
			{
				Thread.Sleep(14);
			}
			finally
			{
				if (!Native.Mouse(point, true))
				{
					throw Runner.InputError();
				}
				down = false;
			}
			return true;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0000946C File Offset: 0x0000766C
		public void Dispose()
		{
			this.Stop("user_stop");
		}

		// Token: 0x040000AD RID: 173
		private volatile bool active;

		// Token: 0x040000AE RID: 174
		private Thread thread;

		// Token: 0x040000AF RID: 175
		public string LastMessage = "";

		// Token: 0x040000B0 RID: 176
		public string LastVisual = "";

		// Token: 0x040000B1 RID: 177
		public int[] Hits = new int[3];

		// Token: 0x040000B2 RID: 178
		public int Clicks;

		// Token: 0x040000B3 RID: 179
		public long Frames;

		// Token: 0x040000B4 RID: 180
		public string LastLogDirectory = "";

		// Token: 0x040000B5 RID: 181
		public string LastLogError = "";

		// Token: 0x040000B6 RID: 182
		private int markers;

		// Token: 0x040000B7 RID: 183
		private bool turtleLogging;

		// Token: 0x040000B8 RID: 184
		private string stopReason = "user_stop";

		// Token: 0x040000B9 RID: 185
		public volatile bool PreviewEnabled = true;
	}
}
