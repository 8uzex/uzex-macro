using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniGameHelper
{
	// Token: 0x0200002A RID: 42
	internal sealed class LicenceHome : Form
	{
		// Token: 0x060000B0 RID: 176 RVA: 0x0000B524 File Offset: 0x00009724
		internal LicenceHome()
		{
			this.Text = "Izen x 3666";
			base.Icon = JessIcon.Create(JessTheme.Blue);
			this.BackColor = JessTheme.Canvas;
			this.ForeColor = JessTheme.Text;
			this.Font = JessTheme.Body;
			base.AutoScaleDimensions = new SizeF(96f, 96f);
			base.AutoScaleMode = AutoScaleMode.Dpi;
			base.StartPosition = FormStartPosition.CenterScreen;
			base.FormBorderStyle = FormBorderStyle.FixedSingle;
			base.MaximizeBox = false;
			base.ClientSize = new Size(490, 668);
			Label label = new Label
			{
				Text = "Thời gian sử dụng",
				Font = JessTheme.Title
			};
			label.SetBounds(24, 21, 280, 46);
			this.update.Text = "Cập nhật phiên bản";
			this.update.SetBounds(309, 24, 152, 38);
			this.update.Visible = false;
			this.update.Click += delegate(object param0, EventArgs param1)
			{
				License.DownloadUpdate();
			};
			base.Controls.Add(this.update);
			this.status.Text = "Đang kiểm tra hạn trên máy chủ…";
			this.status.SetBounds(26, 75, 437, 55);
			this.key.SetBounds(26, 130, 437, 24);
			this.key.ForeColor = JessTheme.Muted;
			Label label2 = new Label
			{
				Text = "Voucher",
				Font = JessTheme.Small
			};
			label2.SetBounds(26, 158, 65, 24);
			this.voucher.SetBounds(93, 154, 221, 32);
			this.voucher.AccessibleName = "Mã voucher cộng giờ";
			this.redeem.Text = "Dùng mã";
			this.redeem.SetBounds(330, 150, 131, 38);
			this.redeem.Click += async delegate(object param0, EventArgs param1)
			{
				if (string.IsNullOrWhiteSpace(this.voucher.Text))
				{
					this.status.Text = "Nhập mã voucher trước khi bấm Dùng mã.";
					this.voucher.Focus();
				}
				else
				{
					await this.UpdateLicense(0, this.voucher.Text);
				}
			};
			base.Controls.AddRange(new Control[] { label2, this.voucher, this.redeem });
			Label label3 = new Label
			{
				Text = "Chọn giờ sử dụng"
			};
			label3.SetBounds(26, 193, 437, 22);
			base.Controls.Add(label3);
			string[] array = new string[] { "3.000 ₫", "5.000 ₫", "15.000 ₫" };
			for (int i = 0; i < this.hours.Length; i++)
			{
				int index = i;
				RadioButton choice = new RadioButton
				{
					Appearance = Appearance.Button,
					AutoCheck = true,
					Text = this.hours[i] + " giờ\n" + array[i],
					TextAlign = ContentAlignment.MiddleCenter,
					FlatStyle = FlatStyle.Flat,
					BackColor = JessTheme.Surface,
					TabIndex = i
				};
				choice.FlatAppearance.BorderColor = JessTheme.Border;
				choice.SetBounds(26 + i * 150, 219, 137, 55);
				choice.CheckedChanged += async delegate(object param0, EventArgs param1)
				{
					choice.BackColor = (choice.Checked ? JessTheme.Selected : JessTheme.Surface);
					choice.ForeColor = (choice.Checked ? JessTheme.Ink : JessTheme.Text);
					if (choice.Checked)
					{
						this.selectedHours = this.hours[index];
						this.ClearQr("Đang tạo mã QR cho gói " + this.selectedHours + " giờ…");
						if (!this.busy)
						{
							await this.UpdateLicense(this.selectedHours, null);
						}
					}
				};
				this.plans[i] = choice;
				base.Controls.Add(choice);
			}
			this.qr.BackColor = Color.White;
			this.qr.SizeMode = PictureBoxSizeMode.Zoom;
			this.qr.AccessibleName = "Mã QR thanh toán cho gói đã chọn";
			this.qr.SetBounds(125, 291, 240, 240);
			this.qrStatus.Text = "Đang tải mã QR…";
			this.qrStatus.TextAlign = ContentAlignment.MiddleCenter;
			this.qrStatus.ForeColor = JessTheme.Muted;
			this.qrStatus.SetBounds(26, 538, 437, 25);
			this.memo.TextAlign = ContentAlignment.MiddleCenter;
			this.memo.SetBounds(26, 566, 437, 24);
			this.refresh.Text = "Kiểm tra lại";
			this.refresh.SetBounds(26, 612, 190, 42);
			this.refresh.Click += async delegate(object param0, EventArgs param1)
			{
				await this.UpdateLicense((this.shownQrHours == this.selectedHours) ? 0 : this.selectedHours, null);
			};
			this.play.Text = "Vào mini game";
			this.play.SetBounds(240, 612, 221, 42);
			this.play.BackColor = JessTheme.Blue;
			this.play.ForeColor = JessTheme.Ink;
			this.play.Enabled = false;
			this.play.Click += delegate(object param0, EventArgs param1)
			{
				if (License.Valid)
				{
					this.OpenGame();
				}
			};
			base.Controls.AddRange(new Control[] { label, this.status, this.key, this.qr, this.qrStatus, this.memo, this.refresh, this.play });
			this.heartbeat.Interval = 250;
			this.heartbeat.Tick += async delegate(object param0, EventArgs param1)
			{
				if (this.game != null && !License.Valid)
				{
					this.ReturnHome("Đã dừng tool. Đang kiểm tra lại thời gian sử dụng…");
				}
				if (!this.busy && this.clock.ElapsedMilliseconds >= this.nextCheck)
				{
					await this.UpdateLicense((this.shownQrHours != this.selectedHours && this.game == null) ? this.selectedHours : 0, null);
				}
			};
			base.Shown += async delegate(object param0, EventArgs param1)
			{
				this.busy = true;
				this.plans[0].Checked = true;
				this.busy = false;
				this.heartbeat.Start();
				await this.UpdateLicense(0, null);
			};
			base.FormClosing += delegate(object param0, FormClosingEventArgs param1)
			{
				this.closing = true;
				this.heartbeat.Stop();
				if (this.game != null)
				{
					this.game.Close();
				}
			};
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000C298 File Offset: 0x0000A498
		private async Task UpdateLicense(int packageHours, string voucherCode = null)
		{
			if (!this.busy && !this.closing)
			{
				bool needsOrder = false;
				this.busy = true;
				this.refresh.Enabled = (this.redeem.Enabled = false);
				try
				{
					LicenseResult result = await Task.Run<LicenseResult>(delegate
					{
						LicenseResult licenseResult = License.Check(packageHours, voucherCode);
						if (licenseResult.QrUrl != null && (!License.Valid || !this.launchOnActivation))
						{
							licenseResult.Qr = LicenceHome.LoadQr(licenseResult.QrUrl);
						}
						return licenseResult;
					});
					if (this.closing)
					{
						if (result.Qr != null)
						{
							result.Qr.Dispose();
						}
					}
					else
					{
						this.update.Visible = License.UpdateAvailable;
						this.key.Text = "Mã thiết bị   " + result.Device;
						if (!License.Valid)
						{
							this.ReturnHome((result.Expires == 0L) ? "Thiết bị chưa có giờ sử dụng. Chọn gói để bắt đầu." : "Gói giờ đã hết hạn. Chọn gói mới để chơi tiếp.");
						}
						else
						{
							DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds((double)result.Expires).ToLocalTime();
							this.status.Text = "Còn giờ chơi đến " + dateTime.ToString("HH:mm:ss dd/MM/yyyy") + ".";
							if (this.game == null && (this.launchOnActivation || voucherCode != null))
							{
								this.OpenGame();
							}
						}
						needsOrder = packageHours == 0 && this.shownQrHours == 0 && this.game == null;
						if (result.VoucherMessage != null)
						{
							this.status.Text = result.VoucherMessage;
						}
						if (result.Qr != null)
						{
							if (result.Hours == this.selectedHours)
							{
								Image image = this.qr.Image;
								this.qr.Image = result.Qr;
								if (image != null)
								{
									image.Dispose();
								}
								this.qrStatus.Text = string.Concat(new object[]
								{
									"Quét để mua ",
									result.Hours,
									" giờ · ",
									result.Amount.ToString("N0", CultureInfo.GetCultureInfo("vi-VN")),
									" ₫"
								});
								this.memo.Text = result.Memo;
								this.qr.AccessibleDescription = this.qrStatus.Text + " — nội dung " + result.Memo;
								this.shownQrHours = result.Hours;
							}
							else
							{
								result.Qr.Dispose();
							}
						}
					}
				}
				catch (LicenseFailure licenseFailure)
				{
					if (!this.closing)
					{
						this.status.Text = licenseFailure.Message;
					}
				}
				catch (Exception)
				{
					if (!this.closing)
					{
						if (!License.Valid)
						{
							this.ReturnHome("Chưa xác minh được hạn. Kiểm tra kết nối mạng rồi bấm Kiểm tra lại.");
						}
						else
						{
							this.status.Text = "Mất kết nối. Tool đang thử kiểm tra lại hạn.";
						}
						if (this.shownQrHours != this.selectedHours)
						{
							this.qrStatus.Text = "Chưa tải được QR. Bấm Kiểm tra lại để thử lại.";
						}
					}
				}
				finally
				{
					this.busy = false;
					if (!this.closing)
					{
						this.nextCheck = this.clock.ElapsedMilliseconds + (License.Valid ? 18000L : 4500L);
						if (needsOrder || (packageHours != 0 && packageHours != this.selectedHours))
						{
							this.nextCheck = 0L;
						}
						Control control = this.refresh;
						Control control2 = this.redeem;
						int num = 1;
						control2.Enabled = num != 0;
						control.Enabled = num != 0;
						this.play.Enabled = License.Valid;
					}
				}
			}
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000C2F0 File Offset: 0x0000A4F0
		private static Bitmap LoadQr(Uri url)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
			httpWebRequest.Timeout = 8000;
			httpWebRequest.ReadWriteTimeout = 8000;
			httpWebRequest.AllowAutoRedirect = false;
			Bitmap bitmap;
			using (HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse())
			{
				using (Stream responseStream = httpWebResponse.GetResponseStream())
				{
					using (MemoryStream memoryStream = new MemoryStream())
					{
						byte[] array = new byte[4096];
						int num;
						while ((num = responseStream.Read(array, 0, array.Length)) > 0)
						{
							if (memoryStream.Length + (long)num > 524288L)
							{
								throw new InvalidDataException("QR too large.");
							}
							memoryStream.Write(array, 0, num);
						}
						memoryStream.Position = 0L;
						using (Image image = Image.FromStream(memoryStream))
						{
							if (image.Width > 2048 || image.Height > 2048)
							{
								throw new InvalidDataException();
							}
							bitmap = new Bitmap(image);
						}
					}
				}
			}
			return bitmap;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000C428 File Offset: 0x0000A628
		private void ClearQr(string text)
		{
			this.shownQrHours = 0;
			this.memo.Text = "";
			this.qrStatus.Text = text;
			Image image = this.qr.Image;
			this.qr.Image = null;
			if (image != null)
			{
				image.Dispose();
			}
			this.nextCheck = 0L;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000C4A8 File Offset: 0x0000A6A8
		private void OpenGame()
		{
			if (!License.Valid || this.game != null || this.closing)
			{
				return;
			}
			this.launchOnActivation = false;
			this.game = new MainForm();
			this.game.FormClosed += delegate(object param0, FormClosedEventArgs param1)
			{
				this.game = null;
				if (!this.closing)
				{
					base.Show();
					base.WindowState = FormWindowState.Normal;
					base.Activate();
				}
			};
			base.Hide();
			this.game.Show();
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000C507 File Offset: 0x0000A707
		private void ReturnHome(string reason)
		{
			this.launchOnActivation = true;
			if (this.game != null)
			{
				this.ClearQr("Đang tải mã QR…");
				this.game.Close();
			}
			this.play.Enabled = false;
			this.status.Text = reason;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0000C546 File Offset: 0x0000A746
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.heartbeat.Dispose();
				if (this.qr.Image != null)
				{
					this.qr.Image.Dispose();
					this.qr.Image = null;
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x040000E5 RID: 229
		private readonly Label status = new Label();

		// Token: 0x040000E6 RID: 230
		private readonly Label key = new Label();

		// Token: 0x040000E7 RID: 231
		private readonly RadioButton[] plans = new RadioButton[3];

		// Token: 0x040000E8 RID: 232
		private readonly Button refresh = new Button();

		// Token: 0x040000E9 RID: 233
		private readonly Button play = new Button();

		// Token: 0x040000EA RID: 234
		private readonly PictureBox qr = new PictureBox();

		// Token: 0x040000EB RID: 235
		private readonly Label qrStatus = new Label();

		// Token: 0x040000EC RID: 236
		private readonly Label memo = new Label();

		// Token: 0x040000ED RID: 237
		private readonly TextBox voucher = new TextBox
		{
			CharacterCasing = CharacterCasing.Upper,
			MaxLength = 32
		};

		// Token: 0x040000EE RID: 238
		private readonly Button redeem = new Button();

		// Token: 0x040000EF RID: 239
		private readonly Button update = new Button();

		// Token: 0x040000F0 RID: 240
		private int selectedHours = 3;

		// Token: 0x040000F1 RID: 241
		private int shownQrHours;

		// Token: 0x040000F2 RID: 242
		private readonly Timer heartbeat = new Timer();

		// Token: 0x040000F3 RID: 243
		private readonly Stopwatch clock = Stopwatch.StartNew();

		// Token: 0x040000F4 RID: 244
		private readonly int[] hours = new int[] { 3, 6, 24 };

		// Token: 0x040000F5 RID: 245
		private MainForm game;

		// Token: 0x040000F6 RID: 246
		private bool busy;

		// Token: 0x040000F7 RID: 247
		private bool closing;

		// Token: 0x040000F8 RID: 248
		private bool launchOnActivation = true;

		// Token: 0x040000F9 RID: 249
		private long nextCheck;
	}
}
