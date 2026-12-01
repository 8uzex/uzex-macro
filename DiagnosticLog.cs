using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;

namespace MiniGameHelper
{
	// Token: 0x02000024 RID: 36
	public sealed class DiagnosticLog : IDisposable
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600009A RID: 154 RVA: 0x000095EE File Offset: 0x000077EE
		public static string Root
		{
			get
			{
				return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Izen3666Tool", "Logs");
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00009608 File Offset: 0x00007808
		public DiagnosticLog(string metadata, string root = null)
		{
			this.DirectoryPath = Path.Combine(root ?? DiagnosticLog.Root, DateTime.Now.ToString("yyyyMMdd-HHmmss-fff", CultureInfo.InvariantCulture) + "-" + Process.GetCurrentProcess().Id);
			Directory.CreateDirectory(Path.Combine(this.DirectoryPath, "images"));
			File.WriteAllText(Path.Combine(this.DirectoryPath, "session.txt"), string.Concat(new string[]
			{
				"Izen x 3666 4.1\r\nlocal_started=",
				DateTime.Now.ToString("o"),
				"\r\nutc_started=",
				DateTime.UtcNow.ToString("o"),
				"\r\n",
				metadata,
				"\r\nOnly the selected mini-game ROI is captured. No upload. Windows input acceptance is not game confirmation.\r\n"
			}), new UTF8Encoding(true));
			File.WriteAllText(Path.Combine(this.DirectoryPath, "frames.csv"), "frame,time_ms,capture_ms,vision_ms,frame_gap_ms,note_count,frame_age_ms,effective_lead_ms\r\n");
			File.WriteAllText(Path.Combine(this.DirectoryPath, "tracking.csv"), "frame,time_ms,track,lane,center_y,line_y,error_px,speed_px_s,predicted_y,score,observed_red,red_sticky,seen,reason\r\n");
			File.WriteAllText(Path.Combine(this.DirectoryPath, "events.csv"), "time_ms,event,detail\r\n");
			File.WriteAllText(Path.Combine(this.DirectoryPath, "hit-line-probes.csv"), "frame,time_ms,lane,matched,red,side_edge,upper_luma,lower_luma,gradient,fill_spread,top_edge,bottom_edge,reason\r\n");
			this.writer = new Thread(new ThreadStart(this.WriteLoop));
			this.writer.IsBackground = true;
			this.writer.Priority = ThreadPriority.BelowNormal;
			this.writer.Name = "Izen x 3666 diagnostic writer";
			this.writer.Start();
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000097DA File Offset: 0x000079DA
		private static string N(double v)
		{
			return v.ToString("0.000", CultureInfo.InvariantCulture);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000097F0 File Offset: 0x000079F0
		private static string Q(string s)
		{
			return "\"" + (s ?? "").Replace("\"", "\"\"").Replace("\r", " ").Replace("\n", " ") + "\"";
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00009844 File Offset: 0x00007A44
		private void Add(DiagnosticLog.Item item)
		{
			lock (this.gate)
			{
				if (this.closing || this.Error != "")
				{
					if (item.Image != null)
					{
						item.Image.Dispose();
						this.pendingImages--;
					}
					return;
				}
				if (this.queue.Count >= 4096)
				{
					if (item.Image != null)
					{
						item.Image.Dispose();
						this.pendingImages--;
						this.droppedImages++;
					}
					else
					{
						this.Error = "Log queue overflow";
					}
					return;
				}
				this.queue.Enqueue(item);
			}
			this.wake.Set();
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00009928 File Offset: 0x00007B28
		public void Event(double now, string name, string detail)
		{
			this.Add(new DiagnosticLog.Item
			{
				File = "events.csv",
				Text = string.Concat(new string[]
				{
					DiagnosticLog.N(now * 1000.0),
					",",
					DiagnosticLog.Q(name),
					",",
					DiagnosticLog.Q(detail),
					"\r\n"
				})
			});
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x000099A0 File Offset: 0x00007BA0
		public void Probes(long frame, double now, List<HitLineProbe> probes)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (HitLineProbe hitLineProbe in probes)
			{
				stringBuilder.Append(frame).Append(',').Append(DiagnosticLog.N(now * 1000.0))
					.Append(',')
					.Append("ASD"[hitLineProbe.Lane])
					.Append(',')
					.Append(hitLineProbe.Matched ? 1 : 0)
					.Append(',')
					.Append(hitLineProbe.Red ? 1 : 0)
					.Append(',')
					.Append(DiagnosticLog.N(hitLineProbe.Edge))
					.Append(',')
					.Append(DiagnosticLog.N(hitLineProbe.Upper))
					.Append(',')
					.Append(DiagnosticLog.N(hitLineProbe.Lower))
					.Append(',')
					.Append(DiagnosticLog.N(hitLineProbe.Gradient))
					.Append(',')
					.Append(DiagnosticLog.N(hitLineProbe.Spread))
					.Append(',')
					.Append(DiagnosticLog.N(hitLineProbe.Border))
					.Append(',')
					.Append(DiagnosticLog.N(hitLineProbe.Bottom))
					.Append(',')
					.Append(DiagnosticLog.Q(hitLineProbe.Reason))
					.Append("\r\n");
			}
			this.Add(new DiagnosticLog.Item
			{
				File = "hit-line-probes.csv",
				Text = stringBuilder.ToString()
			});
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00009B58 File Offset: 0x00007D58
		public void Frame(long frame, double now, double capture, double vision, double gap, List<TrackDecision> decisions, int count, double frameAge = 0.0, double effectiveLead = 0.0)
		{
			this.Add(new DiagnosticLog.Item
			{
				Record = new DiagnosticLog.FrameRecord
				{
					Index = frame,
					Now = now,
					Capture = capture,
					Vision = vision,
					Gap = gap,
					Count = count,
					Age = frameAge,
					Lead = effectiveLead,
					Decisions = decisions.ToArray()
				}
			});
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00009BCC File Offset: 0x00007DCC
		private void WriteText(Dictionary<string, StreamWriter> files, string name, string value)
		{
			if (this.textBytes >= 33554432L)
			{
				return;
			}
			StreamWriter streamWriter;
			if (!files.TryGetValue(name, out streamWriter))
			{
				streamWriter = new StreamWriter(Path.Combine(this.DirectoryPath, name), true, new UTF8Encoding(false));
				files.Add(name, streamWriter);
			}
			streamWriter.Write(value);
			this.textBytes += (long)Encoding.UTF8.GetByteCount(value);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00009C34 File Offset: 0x00007E34
		public void Image(Bitmap source, long frame, double now, bool important)
		{
			if (!important && now - this.lastImage < 0.25)
			{
				return;
			}
			lock (this.gate)
			{
				if (this.closing || this.pendingImages >= 8 || this.imageBytes >= 67108864L)
				{
					this.droppedImages++;
					return;
				}
				this.pendingImages++;
			}
			this.lastImage = now;
			this.Add(new DiagnosticLog.Item
			{
				Image = (Bitmap)source.Clone(),
				Frame = frame,
				Time = now
			});
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00009CF8 File Offset: 0x00007EF8
		private void WriteLoop()
		{
			Dictionary<string, StreamWriter> dictionary = new Dictionary<string, StreamWriter>();
			ImageCodecInfo imageCodecInfo = null;
			foreach (ImageCodecInfo imageCodecInfo2 in ImageCodecInfo.GetImageEncoders())
			{
				if (imageCodecInfo2.MimeType == "image/jpeg")
				{
					imageCodecInfo = imageCodecInfo2;
				}
			}
			try
			{
				for (;;)
				{
					DiagnosticLog.Item item = null;
					lock (this.gate)
					{
						if (this.queue.Count > 0)
						{
							item = this.queue.Dequeue();
						}
						else if (this.closing)
						{
							break;
						}
					}
					if (item == null)
					{
						foreach (StreamWriter streamWriter in dictionary.Values)
						{
							streamWriter.Flush();
						}
						this.wake.WaitOne(200);
					}
					else if (item.Record != null)
					{
						DiagnosticLog.FrameRecord record = item.Record;
						this.WriteText(dictionary, "frames.csv", string.Concat(new object[]
						{
							record.Index,
							",",
							DiagnosticLog.N(record.Now * 1000.0),
							",",
							DiagnosticLog.N(record.Capture * 1000.0),
							",",
							DiagnosticLog.N(record.Vision * 1000.0),
							",",
							DiagnosticLog.N(record.Gap * 1000.0),
							",",
							record.Count,
							",",
							DiagnosticLog.N(record.Age * 1000.0),
							",",
							DiagnosticLog.N(record.Lead),
							"\r\n"
						}));
						StringBuilder stringBuilder = new StringBuilder();
						foreach (TrackDecision trackDecision in record.Decisions)
						{
							stringBuilder.Append(record.Index).Append(',').Append(DiagnosticLog.N(record.Now * 1000.0))
								.Append(',')
								.Append(trackDecision.Id)
								.Append(',')
								.Append("ASD"[trackDecision.Lane])
								.Append(',')
								.Append(DiagnosticLog.N(trackDecision.Y))
								.Append(',')
								.Append(DiagnosticLog.N(trackDecision.Line))
								.Append(',')
								.Append(DiagnosticLog.N(trackDecision.Y - trackDecision.Line))
								.Append(',')
								.Append(DiagnosticLog.N(trackDecision.Speed))
								.Append(',')
								.Append(DiagnosticLog.N(trackDecision.Predicted))
								.Append(',')
								.Append(DiagnosticLog.N(trackDecision.Score))
								.Append(',')
								.Append(trackDecision.ObservedRed ? 1 : 0)
								.Append(',')
								.Append(trackDecision.Red ? 1 : 0)
								.Append(',')
								.Append(trackDecision.Seen)
								.Append(',')
								.Append(DiagnosticLog.Q(trackDecision.Reason))
								.Append("\r\n");
						}
						if (stringBuilder.Length > 0)
						{
							this.WriteText(dictionary, "tracking.csv", stringBuilder.ToString());
						}
					}
					else
					{
						if (item.Image != null)
						{
							try
							{
								if (this.imageBytes < 67108864L)
								{
									using (MemoryStream memoryStream = new MemoryStream())
									{
										using (EncoderParameters encoderParameters = new EncoderParameters(1))
										{
											encoderParameters.Param[0] = new EncoderParameter(global::System.Drawing.Imaging.Encoder.Quality, 65L);
											item.Image.Save(memoryStream, imageCodecInfo, encoderParameters);
											string text = string.Format(CultureInfo.InvariantCulture, "{0:D7}-{1:0000000}ms.jpg", item.Frame, item.Time * 1000.0);
											byte[] array = memoryStream.ToArray();
											File.WriteAllBytes(Path.Combine(this.DirectoryPath, "images", text), array);
											this.imageBytes += (long)array.Length;
										}
									}
								}
								continue;
							}
							finally
							{
								item.Image.Dispose();
								lock (this.gate)
								{
									this.pendingImages--;
								}
							}
						}
						this.WriteText(dictionary, item.File, item.Text);
					}
				}
			}
			catch (Exception ex)
			{
				this.Error = ex.Message;
			}
			finally
			{
				foreach (StreamWriter streamWriter2 in dictionary.Values)
				{
					streamWriter2.Dispose();
				}
				lock (this.gate)
				{
					while (this.queue.Count > 0)
					{
						DiagnosticLog.Item item2 = this.queue.Dequeue();
						if (item2.Image != null)
						{
							item2.Image.Dispose();
						}
					}
				}
				try
				{
					File.WriteAllText(Path.Combine(this.DirectoryPath, "writer-summary.txt"), string.Concat(new object[] { "image_bytes=", this.imageBytes, "\r\ntext_bytes=", this.textBytes, "\r\ndropped_images=", this.droppedImages, "\r\nerror=", this.Error, "\r\n" }), new UTF8Encoding(true));
				}
				catch
				{
				}
			}
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000A434 File Offset: 0x00008634
		public void Dispose()
		{
			lock (this.gate)
			{
				this.closing = true;
			}
			this.wake.Set();
			if (this.writer != Thread.CurrentThread && this.writer.Join(3000))
			{
				this.wake.Dispose();
			}
		}

		// Token: 0x040000BC RID: 188
		private readonly Queue<DiagnosticLog.Item> queue = new Queue<DiagnosticLog.Item>();

		// Token: 0x040000BD RID: 189
		private readonly object gate = new object();

		// Token: 0x040000BE RID: 190
		private readonly AutoResetEvent wake = new AutoResetEvent(false);

		// Token: 0x040000BF RID: 191
		private readonly Thread writer;

		// Token: 0x040000C0 RID: 192
		private volatile bool closing;

		// Token: 0x040000C1 RID: 193
		private int pendingImages;

		// Token: 0x040000C2 RID: 194
		private int droppedImages;

		// Token: 0x040000C3 RID: 195
		private long imageBytes;

		// Token: 0x040000C4 RID: 196
		private long textBytes;

		// Token: 0x040000C5 RID: 197
		private double lastImage = -1.0;

		// Token: 0x040000C6 RID: 198
		public readonly string DirectoryPath;

		// Token: 0x040000C7 RID: 199
		public string Error = "";

		// Token: 0x02000025 RID: 37
		private sealed class FrameRecord
		{
			// Token: 0x040000C8 RID: 200
			public long Index;

			// Token: 0x040000C9 RID: 201
			public double Now;

			// Token: 0x040000CA RID: 202
			public double Capture;

			// Token: 0x040000CB RID: 203
			public double Vision;

			// Token: 0x040000CC RID: 204
			public double Gap;

			// Token: 0x040000CD RID: 205
			public double Age;

			// Token: 0x040000CE RID: 206
			public double Lead;

			// Token: 0x040000CF RID: 207
			public int Count;

			// Token: 0x040000D0 RID: 208
			public TrackDecision[] Decisions;
		}

		// Token: 0x02000026 RID: 38
		private sealed class Item
		{
			// Token: 0x040000D1 RID: 209
			public string File;

			// Token: 0x040000D2 RID: 210
			public string Text;

			// Token: 0x040000D3 RID: 211
			public Bitmap Image;

			// Token: 0x040000D4 RID: 212
			public double Time;

			// Token: 0x040000D5 RID: 213
			public long Frame;

			// Token: 0x040000D6 RID: 214
			public DiagnosticLog.FrameRecord Record;
		}
	}
}
