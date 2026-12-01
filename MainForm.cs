using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading;
using System.Windows.Forms;

namespace MiniGameHelper
{
	// Token: 0x0200000A RID: 10
	public sealed class MainForm : Form
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000025 RID: 37 RVA: 0x000034EC File Offset: 0x000016EC
		private GameKind Kind
		{
			get
			{
				if (!this.turtle.Checked)
				{
					return GameKind.Slider;
				}
				return GameKind.Turtle;
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000034FE File Offset: 0x000016FE
		public MainForm()
			: this(true)
		{
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00003594 File Offset: 0x00001794
		internal MainForm(bool registerShortcuts)
		{
			this.shortcuts = registerShortcuts;
			this.Text = "Izen x 3666";
			base.Icon = this.stoppedIcon;
			this.Font = JessTheme.Body;
			this.BackColor = JessTheme.Canvas;
			this.ForeColor = JessTheme.Text;
			base.AutoScaleDimensions = new SizeF(96f, 96f);
			base.AutoScaleMode = AutoScaleMode.Dpi;
			base.ClientSize = new Size(592, 612);
			base.FormBorderStyle = FormBorderStyle.FixedSingle;
			base.MaximizeBox = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.DoubleBuffered = true;
			Label label = new Label
			{
				Text = "Izen x 3666",
				Font = JessTheme.Title,
				ForeColor = JessTheme.Text,
				BackColor = JessTheme.Canvas
			};
			label.SetBounds(28, 24, 500, 44);
			base.Controls.Add(label);
			Label label2 = new Label
			{
				Text = "Mỗi chế độ có một tab riêng. Chọn tab rồi bấm Chạy hoặc dùng phím tắt.",
				Font = JessTheme.Body,
				ForeColor = JessTheme.Muted
			};
			label2.SetBounds(30, 75, 530, 24);
			base.Controls.Add(label2);
			Label label3 = new Label
			{
				Text = "1.0",
				Font = JessTheme.Small,
				ForeColor = JessTheme.Muted,
				TextAlign = ContentAlignment.MiddleRight
			};
			label3.SetBounds(511, 36, 53, 24);
			base.Controls.Add(label3);
			this.turtle.SetBounds(28, 111, 172, 112);
			this.slider.SetBounds(210, 111, 172, 112);
			this.macroTab.SetBounds(392, 111, 172, 112);
			base.Controls.Add(this.turtle);
			base.Controls.Add(this.slider);
			base.Controls.Add(this.macroTab);
			this.turtle.Checked = true;
			this.turtle.TabIndex = 0;
			this.slider.TabIndex = 1;
			this.macroTab.TabIndex = 2;
			this.recorder = new ClickRecorderPanel(new Func<IntPtr>(this.ChooseClickWindow), () => License.Valid);
			this.recorder.SetBounds(28, 310, 536, 244);
			base.Controls.Add(this.recorder);
			this.recorder.Visible = false;
			GameChoice[] array = new GameChoice[] { this.turtle, this.slider, this.macroTab };
			for (int i = 0; i < array.Length; i++)
			{
				GameChoice card = array[i];
				card.CheckedChanged += delegate(object param0, EventArgs param1)
				{
					if (card.Checked)
					{
						this.SelectMode();
					}
				};
			}
			this.remaining.Font = JessTheme.Title;
			this.remaining.ForeColor = JessTheme.Text;
			this.remaining.TextAlign = ContentAlignment.MiddleCenter;
			this.remaining.SetBounds(28, 239, 536, 48);
			base.Controls.Add(this.remaining);
			this.RefreshLicence();
			this.update.Text = "Cập nhật phiên bản";
			this.update.SetBounds(28, 577, 160, 30);
			this.update.Click += delegate(object param0, EventArgs param1)
			{
				License.DownloadUpdate();
			};
			base.Controls.Add(this.update);
			this.state.SetBounds(28, 379, 536, 92);
			base.Controls.Add(this.state);
			this.run.SetBounds(28, 482, 260, 54);
			this.stop.SetBounds(304, 482, 260, 54);
			this.run.TabIndex = 2;
			this.stop.TabIndex = 3;
			this.run.Click += delegate(object param0, EventArgs param1)
			{
				if (this.runner.Active || this.pendingGame != IntPtr.Zero)
				{
					this.Stop("Đã dừng. Bấm Chạy khi bạn sẵn sàng.");
					return;
				}
				this.BeginExternal();
			};
			this.stop.Click += delegate(object param0, EventArgs param1)
			{
				this.Stop("Đã dừng. Bấm Chạy khi bạn sẵn sàng.");
			};
			base.Controls.Add(this.run);
			base.Controls.Add(this.stop);
			this.keys.Text = "F5 ghi   ·   F6 phát   ·   F7 Enzo   ·   F8 Rùa   ·   F9 dừng";
			this.keys.Font = JessTheme.Small;
			this.keys.ForeColor = JessTheme.Muted;
			this.keys.SetBounds(28, 550, 536, 23);
			base.Controls.Add(this.keys);
			this.calibrateButton.Text = "Chọn vùng…";
			this.calibrateButton.SetBounds(212, 323, 168, 34);
			this.calibrateButton.Click += delegate(object param0, EventArgs param1)
			{
				this.Calibrate();
			};
			base.Controls.Add(this.calibrateButton);
			Label label4 = new Label
			{
				Text = "Tool by Izen x 3666",
				Font = JessTheme.Small,
				ForeColor = JessTheme.Muted,
				TextAlign = ContentAlignment.MiddleRight
			};
			label4.SetBounds(268, 583, 296, 21);
			base.Controls.Add(label4);
			this.timer.Interval = 100;
			this.timer.Tick += this.Tick;
			this.timer.Start();
			this.runner.PreviewEnabled = false;
			this.ApplyState(ToolState.Stopped, "Rùa dùng ASD. Tắt bộ gõ tiếng Việt trước khi chơi.");
			base.FormClosing += delegate(object param0, FormClosingEventArgs param1)
			{
				this.runner.Stop("window_closed");
			};
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003CA0 File Offset: 0x00001EA0
		private void SelectMode()
		{
			bool @checked = this.macroTab.Checked;
			if (this.recorder.Active)
			{
				this.recorder.End("Đã dừng khi đổi chế độ.");
			}
			this.Stop(@checked ? "Đã chọn Ghi / Phát." : ((this.Kind == GameKind.Turtle) ? "Rùa + bạch tuột dùng ASD." : "Bấm khi thanh xanh dương vào ô xanh lá."));
			if (!@checked && this.lastGame != this.Kind)
			{
				this.layout = null;
				this.target = null;
				this.lastGame = new GameKind?(this.Kind);
			}
			base.Icon = this.stoppedIcon;
			this.state.Visible = (this.run.Visible = (this.stop.Visible = (this.calibrateButton.Visible = !@checked)));
			this.recorder.Visible = @checked;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003D98 File Offset: 0x00001F98
		internal void ApplyState(ToolState value, string detail)
		{
			string text = ((this.Kind == GameKind.Slider) ? "F7" : "F8");
			this.state.State = value;
			this.state.Heading = ((value == ToolState.Running) ? "Đang chạy" : ((value == ToolState.Waiting) ? "Đã bật — đang chờ mini game" : "Đã dừng"));
			this.state.Detail = detail;
			this.state.AccessibleName = this.state.Heading;
			this.state.AccessibleDescription = detail;
			this.state.Invalidate();
			this.run.Highlighted = value != ToolState.Stopped;
			this.stop.Highlighted = value == ToolState.Stopped;
			this.run.Text = ((value == ToolState.Running) ? "Đang chạy" : ((value == ToolState.Waiting) ? "Đang chờ" : ("Chạy (" + text + ")")));
			this.stop.Text = "Dừng ngay (F9)";
			this.run.Invalidate();
			this.stop.Invalidate();
			this.calibrateButton.Enabled = value == ToolState.Stopped;
			this.Text = "Izen x 3666 — " + this.state.Heading;
			if (this.shownState != value)
			{
				base.Icon = ((value == ToolState.Stopped) ? this.stoppedIcon : this.activeIcon);
				this.shownState = value;
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00003F04 File Offset: 0x00002104
		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			if (this.shortcuts)
			{
				foreach (int num in new int[] { 5, 6, 7, 8, 9 })
				{
					if (!Native.RegisterHotKey(base.Handle, num, 16384U, (uint)(111 + num)))
					{
						this.message = "Phím F" + num + " đang được ứng dụng khác dùng. Hãy dùng nút trong cửa sổ.";
					}
				}
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00003F8C File Offset: 0x0000218C
		protected override void OnHandleDestroyed(EventArgs e)
		{
			if (this.shortcuts)
			{
				foreach (int num in new int[] { 5, 6, 7, 8, 9 })
				{
					Native.UnregisterHotKey(base.Handle, num);
				}
			}
			base.OnHandleDestroyed(e);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00003FDC File Offset: 0x000021DC
		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 786 && this.recorder != null)
			{
				int num = m.WParam.ToInt32();
				if (num == 9)
				{
					if (this.activeCalibration != null)
					{
						this.activeCalibration.DialogResult = DialogResult.Cancel;
					}
					if (this.recorder.Active)
					{
						this.recorder.End("Đã dừng bằng F9.");
					}
					this.Stop("Đã dừng bằng F9.");
					return;
				}
				if (!Native.IsWindowEnabled(base.Handle) || this.calibrating || !License.Valid)
				{
					return;
				}
				if (num == 5 || num == 6)
				{
					this.macroTab.Checked = true;
					this.recorder.StartShortcut(num == 6);
					return;
				}
				if (num == 7 || num == 8)
				{
					GameChoice gameChoice = ((num == 7) ? this.slider : this.turtle);
					if (gameChoice.Checked && (this.runner.Active || this.pendingGame != IntPtr.Zero))
					{
						return;
					}
					gameChoice.Checked = true;
					this.BeginExternal();
					return;
				}
			}
			base.WndProc(ref m);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000040F0 File Offset: 0x000022F0
		private IntPtr ChooseClickWindow()
		{
			return GameWindowChoice.Choose(Native.GetForegroundWindow(), base.Handle, (this.target != null && Native.IsWindow(this.target.Handle)) ? this.target.Handle : IntPtr.Zero, MainForm.RobloxWindows());
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00004140 File Offset: 0x00002340
		private static List<IntPtr> RobloxWindows()
		{
			List<IntPtr> list = new List<IntPtr>();
			foreach (string text in new string[] { "RobloxPlayerBeta", "RobloxPlayer" })
			{
				foreach (Process process in Process.GetProcessesByName(text))
				{
					using (process)
					{
						try
						{
							IntPtr mainWindowHandle = process.MainWindowHandle;
							if (mainWindowHandle != IntPtr.Zero && !list.Contains(mainWindowHandle))
							{
								list.Add(mainWindowHandle);
							}
						}
						catch (InvalidOperationException)
						{
						}
					}
				}
			}
			return list;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00004204 File Offset: 0x00002404
		private void BeginExternal()
		{
			if (!License.Valid)
			{
				return;
			}
			try
			{
				IntPtr intPtr = this.ChooseClickWindow();
				if (Native.IsIconic(intPtr))
				{
					Native.ShowWindow(intPtr, 9);
				}
				this.pendingGame = intPtr;
				this.focusDeadline = DateTime.UtcNow.AddSeconds(5.0);
				this.scanAt = DateTime.MinValue;
				this.message = "";
				this.runner.LastMessage = "";
				this.ApplyState(ToolState.Waiting, "Công cụ sẽ bắt đầu khi mini game xuất hiện.");
				base.WindowState = FormWindowState.Minimized;
				Native.SetForegroundWindow(intPtr);
				this.TryPending();
			}
			catch (Exception ex)
			{
				this.Stop(ex.Message);
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000042BC File Offset: 0x000024BC
		private void TryPending()
		{
			if (this.pendingGame == IntPtr.Zero || DateTime.UtcNow < this.scanAt)
			{
				return;
			}
			if (!Native.IsWindow(this.pendingGame))
			{
				this.Stop("Game đã đóng. Mở Roblox rồi bấm Chạy.");
				return;
			}
			if (Native.GetForegroundWindow() != this.pendingGame)
			{
				if (DateTime.UtcNow > this.focusDeadline)
				{
					this.Stop("Game chưa ở phía trước. Quay lại Roblox rồi bấm Chạy.");
				}
				return;
			}
			this.focusDeadline = DateTime.UtcNow;
			this.scanAt = DateTime.UtcNow.AddMilliseconds(400.0);
			this.StartExternal();
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00004364 File Offset: 0x00002564
		private void StartExternal()
		{
			if (!License.Valid)
			{
				this.Stop("Hết thời gian sử dụng.");
				return;
			}
			try
			{
				IntPtr foregroundWindow = Native.GetForegroundWindow();
				TargetWindow targetWindow = TargetWindow.Bind(foregroundWindow);
				if (!(foregroundWindow == base.Handle) && !(foregroundWindow == IntPtr.Zero) && targetWindow != null)
				{
					Rectangle rectangle = Rectangle.Intersect(targetWindow.Bounds, SystemInformation.VirtualScreen);
					if (this.Kind == GameKind.Turtle && this.layout != null && this.target != null && this.target.Handle == foregroundWindow && this.target.Valid())
					{
						using (Bitmap bitmap = new Bitmap(rectangle.Width, rectangle.Height, PixelFormat.Format32bppArgb))
						{
							using (Graphics graphics = Graphics.FromImage(bitmap))
							{
								graphics.CopyFromScreen(rectangle.Location, Point.Empty, rectangle.Size);
							}
							if (!LayoutFinder.ConfirmsTurtle(new Pixels(bitmap), this.layout.Offset(new Point(-rectangle.X, -rectangle.Y))))
							{
								this.layout = null;
								this.target = null;
							}
						}
					}
					if (this.layout == null || this.target == null || this.target.Handle != foregroundWindow || !this.target.Valid())
					{
						using (Bitmap bitmap2 = new Bitmap(rectangle.Width, rectangle.Height, PixelFormat.Format32bppArgb))
						{
							using (Graphics graphics2 = Graphics.FromImage(bitmap2))
							{
								graphics2.CopyFromScreen(rectangle.Location, Point.Empty, rectangle.Size);
							}
							Layout layout = LayoutFinder.Find(new Pixels(bitmap2), this.Kind);
							if (layout == null)
							{
								return;
							}
							this.layout = layout.Offset(rectangle.Location);
							this.target = targetWindow;
						}
					}
					this.runner.PreviewEnabled = false;
					this.runner.Start(this.target, this.layout, 8.0);
					this.pendingGame = IntPtr.Zero;
					this.ApplyState(ToolState.Running, "Giữ game ở phía trước. Nhấn F9 để dừng ngay.");
				}
			}
			catch (Exception ex)
			{
				this.Stop(ex.Message);
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00004634 File Offset: 0x00002834
		private void Stop(string text)
		{
			this.pendingGame = IntPtr.Zero;
			this.runner.Stop(text);
			this.message = text;
			this.ApplyState(ToolState.Stopped, text);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x0000465C File Offset: 0x0000285C
		private void Calibrate()
		{
			if (this.calibrating)
			{
				return;
			}
			this.calibrating = true;
			this.Stop("Đang chọn vùng...");
			base.Hide();
			Thread.Sleep(180);
			try
			{
				using (CalibrationForm calibrationForm = new CalibrationForm(this.Kind))
				{
					this.activeCalibration = calibrationForm;
					if (calibrationForm.ShowDialog() != DialogResult.OK)
					{
						this.message = "Đã hủy chọn vùng.";
					}
					else
					{
						Point[] array = calibrationForm.Points.ToArray();
						calibrationForm.Hide();
						Application.DoEvents();
						Thread.Sleep(80);
						IntPtr ancestor = Native.GetAncestor(Native.WindowFromPoint(array[0]), 2U);
						foreach (Point point in array)
						{
							if (Native.GetAncestor(Native.WindowFromPoint(point), 2U) != ancestor)
							{
								throw new InvalidOperationException("Các điểm phải nằm trong cùng cửa sổ game.");
							}
						}
						if (ancestor == IntPtr.Zero || ancestor == base.Handle)
						{
							throw new InvalidOperationException("Hãy chọn bên trong cửa sổ game.");
						}
						if (this.Kind == GameKind.Turtle)
						{
							int num = Math.Min(array[1].X - array[0].X, array[2].X - array[1].X);
							if (num < 35 || (double)Math.Abs(array[0].Y - array[2].Y) > (double)num * 0.15)
							{
								throw new InvalidOperationException("Chọn tâm ba vạch theo thứ tự A, S, D.");
							}
							this.layout = LayoutFinder.MakeTurtle(array, (int)((double)num * 0.44), (int)((double)num * 0.44));
						}
						else
						{
							Rectangle rectangle = Rectangle.FromLTRB(array[0].X, array[0].Y, array[1].X, array[1].Y);
							if (rectangle.Width < 100 || rectangle.Height < 25 || rectangle.Height > 220)
							{
								throw new InvalidOperationException("Chọn cả thanh trượt và phần con trượt nhô ra.");
							}
							this.layout = new Layout
							{
								Kind = this.Kind,
								Region = rectangle
							};
						}
						this.target = TargetWindow.Bind(ancestor);
						this.message = "Đã chọn vùng. Quay lại game rồi bấm Chạy.";
					}
				}
			}
			catch (Exception ex)
			{
				this.layout = null;
				this.target = null;
				this.message = ex.Message;
			}
			finally
			{
				this.activeCalibration = null;
				base.Show();
				base.Activate();
				this.calibrating = false;
				this.ApplyState(ToolState.Stopped, this.message);
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00004958 File Offset: 0x00002B58
		private void RefreshLicence()
		{
			long remainingSeconds = License.RemainingSeconds;
			string text = string.Format("Còn {0:00}:{1:00}:{2:00}", remainingSeconds / 3600L, remainingSeconds / 60L % 60L, remainingSeconds % 60L);
			if (this.remaining.Text != text)
			{
				this.remaining.Text = text;
			}
			this.update.Visible = License.UpdateAvailable;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000049CC File Offset: 0x00002BCC
		private void Tick(object sender, EventArgs e)
		{
			this.RefreshLicence();
			if (this.macroTab.Checked)
			{
				Icon icon = (this.recorder.Active ? this.activeIcon : this.stoppedIcon);
				if (base.Icon != icon)
				{
					base.Icon = icon;
				}
				return;
			}
			if (this.pendingGame != IntPtr.Zero)
			{
				this.TryPending();
			}
			if (this.runner.Active)
			{
				if (this.shownState != ToolState.Running)
				{
					this.ApplyState(ToolState.Running, "Giữ game ở phía trước. Nhấn F9 để dừng ngay.");
					return;
				}
			}
			else if (this.pendingGame != IntPtr.Zero)
			{
				if (this.shownState != ToolState.Waiting)
				{
					this.ApplyState(ToolState.Waiting, "Công cụ sẽ bắt đầu khi mini game xuất hiện.");
					return;
				}
			}
			else
			{
				if (this.runner.LastMessage != "")
				{
					this.message = this.runner.LastMessage;
					this.runner.LastMessage = "";
				}
				if (this.shownState != ToolState.Stopped || (this.message != "" && this.state.Detail != this.message))
				{
					this.ApplyState(ToolState.Stopped, this.message);
				}
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00004AF9 File Offset: 0x00002CF9
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.timer.Dispose();
				this.runner.Dispose();
				this.stoppedIcon.Dispose();
				this.activeIcon.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x04000023 RID: 35
		private readonly Label remaining = new Label();

		// Token: 0x04000024 RID: 36
		private readonly ClickRecorderPanel recorder;

		// Token: 0x04000025 RID: 37
		private readonly GameChoice macroTab = new GameChoice(null);

		// Token: 0x04000026 RID: 38
		private readonly Button calibrateButton = new Button();

		// Token: 0x04000027 RID: 39
		private readonly Label keys = new Label();

		// Token: 0x04000028 RID: 40
		private GameKind? lastGame = new GameKind?(GameKind.Turtle);

		// Token: 0x04000029 RID: 41
		private readonly Button update = new Button();

		// Token: 0x0400002A RID: 42
		private readonly GameChoice turtle = new GameChoice(new GameKind?(GameKind.Turtle));

		// Token: 0x0400002B RID: 43
		private readonly GameChoice slider = new GameChoice(new GameKind?(GameKind.Slider));

		// Token: 0x0400002C RID: 44
		private readonly ActionButton run = new ActionButton(false);

		// Token: 0x0400002D RID: 45
		private readonly ActionButton stop = new ActionButton(true);

		// Token: 0x0400002E RID: 46
		private readonly StateView state = new StateView();

		// Token: 0x0400002F RID: 47
		private readonly global::System.Windows.Forms.Timer timer = new global::System.Windows.Forms.Timer();

		// Token: 0x04000030 RID: 48
		private readonly Runner runner = new Runner();

		// Token: 0x04000031 RID: 49
		private readonly bool shortcuts;

		// Token: 0x04000032 RID: 50
		private readonly Icon stoppedIcon = JessIcon.Create(JessTheme.Rose);

		// Token: 0x04000033 RID: 51
		private readonly Icon activeIcon = JessIcon.Create(JessTheme.Green);

		// Token: 0x04000034 RID: 52
		private ToolState shownState = (ToolState)(-1);

		// Token: 0x04000035 RID: 53
		private string message = "";

		// Token: 0x04000036 RID: 54
		private IntPtr pendingGame;

		// Token: 0x04000037 RID: 55
		private DateTime scanAt;

		// Token: 0x04000038 RID: 56
		private DateTime focusDeadline;

		// Token: 0x04000039 RID: 57
		private Layout layout;

		// Token: 0x0400003A RID: 58
		private TargetWindow target;

		// Token: 0x0400003B RID: 59
		private bool calibrating;

		// Token: 0x0400003C RID: 60
		private CalibrationForm activeCalibration;
	}
}
