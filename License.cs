using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace MiniGameHelper
{
	// Token: 0x02000027 RID: 39
	internal static class License
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x0000A4C0 File Offset: 0x000086C0
		internal static long RemainingSeconds
		{
			get
			{
				return Math.Max(0L, Interlocked.Read(ref License.entitlementEnd) - License.GetTickCount64() + 999L) / 1000L;
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000A4E8 File Offset: 0x000086E8
		internal static void DownloadUpdate()
		{
			try
			{
				Process.Start(new ProcessStartInfo("https://toolcaucavancan.click/download/windows")
				{
					UseShellExecute = true
				});
			}
			catch (Exception)
			{
				MessageBox.Show("Mở toolcaucavancan.click để tải bản mới.");
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x060000AA RID: 170 RVA: 0x0000A530 File Offset: 0x00008730
		internal static bool Valid
		{
			get
			{
				return License.GetTickCount64() < Interlocked.Read(ref License.deadline);
			}
		}

		// Token: 0x060000AB RID: 171
		[DllImport("kernel32.dll")]
		private static extern long GetTickCount64();

		// Token: 0x060000AC RID: 172 RVA: 0x0000A544 File Offset: 0x00008744
		private static Dictionary<string, object> Request(string path, object payload)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("https://toolcaucavancan.click" + path);
			httpWebRequest.Timeout = 8000;
			httpWebRequest.ReadWriteTimeout = 8000;
			httpWebRequest.AllowAutoRedirect = false;
			httpWebRequest.UserAgent = "JessGuild/5.0 Windows";
			if (payload != null)
			{
				byte[] bytes = Encoding.UTF8.GetBytes(new JavaScriptSerializer().Serialize(payload));
				httpWebRequest.Method = "POST";
				httpWebRequest.ContentType = "application/json";
				httpWebRequest.ContentLength = (long)bytes.Length;
				using (Stream requestStream = httpWebRequest.GetRequestStream())
				{
					requestStream.Write(bytes, 0, bytes.Length);
				}
			}
			Dictionary<string, object> dictionary;
			try
			{
				using (HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse())
				{
					using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream()))
					{
						dictionary = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(streamReader.ReadToEnd());
					}
				}
			}
			catch (WebException ex)
			{
				if (ex.Response != null)
				{
					using (WebResponse response = ex.Response)
					{
						using (StreamReader streamReader2 = new StreamReader(response.GetResponseStream()))
						{
							Dictionary<string, object> dictionary2 = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(streamReader2.ReadToEnd());
							object obj;
							if (dictionary2.TryGetValue("detail", out obj) && obj is string)
							{
								throw new LicenseFailure((string)obj);
							}
						}
					}
				}
				throw;
			}
			return dictionary;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000A990 File Offset: 0x00008B90
		internal static LicenseResult Check(int hours, string voucher = null)
		{
			if (voucher != null)
			{
				voucher = voucher.Trim().ToUpperInvariant();
			}
			string text = (string)License.Request("/api/challenge", null)["challenge"];
			CspParameters cspParameters = new CspParameters(24)
			{
				KeyContainerName = "VietAPI.ToolJessGuild.Device.v1",
				Flags = CspProviderFlags.UseNonExportableKey
			};
			string text2 = ((voucher != null) ? "redeem" : ((hours == 0) ? "status" : "order"));
			byte[] bytes = Encoding.ASCII.GetBytes(string.Concat(new string[]
			{
				"JESS1\n",
				text,
				"\n",
				text2,
				"\n",
				hours.ToString(CultureInfo.InvariantCulture),
				(voucher == null) ? "" : ("\n" + voucher),
				"\nwindows"
			}));
			long tickCount = License.GetTickCount64();
			Dictionary<string, object> dictionary;
			using (RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider(2048, cspParameters))
			{
				rsacryptoServiceProvider.PersistKeyInCsp = true;
				dictionary = License.Request("/api/device/" + text2, new
				{
					hours = hours,
					challenge = text,
					voucher = voucher,
					platform = "windows",
					modulus = Convert.ToBase64String(rsacryptoServiceProvider.ExportParameters(false).Modulus),
					signature = Convert.ToBase64String(rsacryptoServiceProvider.SignData(bytes, CryptoConfig.MapNameToOID("SHA256")))
				});
			}
			long num = Convert.ToInt64(dictionary["expires"]);
			long num2 = Convert.ToInt64(dictionary["now"]);
			long num3 = Math.Max(0L, num - num2);
			object obj;
			Dictionary<string, object> dictionary2 = (dictionary.TryGetValue("release", out obj) ? (obj as Dictionary<string, object>) : null);
			object obj2;
			Version version;
			License.UpdateAvailable = dictionary2 != null && dictionary2.TryGetValue("windows", out obj2) && Version.TryParse(obj2 as string, out version) && version > typeof(License).Assembly.GetName().Version;
			Interlocked.Exchange(ref License.entitlementEnd, tickCount + num3 * 1000L);
			Interlocked.Exchange(ref License.deadline, tickCount + Math.Min(55L, num3) * 1000L);
			LicenseResult licenseResult = new LicenseResult
			{
				Device = (string)dictionary["device"],
				Seconds = num3,
				Expires = num
			};
			if (voucher != null)
			{
				licenseResult.VoucherMessage = (Convert.ToBoolean(dictionary["already_redeemed"]) ? "Voucher đã được dùng trên thiết bị này." : ("Đã cộng " + dictionary["credited_hours"] + " giờ từ voucher."));
			}
			if (hours != 0)
			{
				Uri uri = new Uri((string)dictionary["checkout"]);
				if (uri.GetLeftPart(UriPartial.Authority) != "https://toolcaucavancan.click" || !uri.AbsolutePath.StartsWith("/pay/", StringComparison.Ordinal))
				{
					throw new InvalidDataException();
				}
				licenseResult.Checkout = uri;
				licenseResult.Hours = Convert.ToInt32(dictionary["hours"]);
				licenseResult.Amount = Convert.ToInt32(dictionary["amount"]);
				licenseResult.Memo = (string)dictionary["memo"];
				licenseResult.QrUrl = new Uri((string)dictionary["qr"]);
				if (licenseResult.QrUrl.Scheme != "https" || licenseResult.QrUrl.Host != "qr.sepay.vn")
				{
					throw new InvalidDataException("QR address is invalid.");
				}
			}
			return licenseResult;
		}

		// Token: 0x040000D7 RID: 215
		private const string Origin = "https://toolcaucavancan.click";

		// Token: 0x040000D8 RID: 216
		private static long deadline;

		// Token: 0x040000D9 RID: 217
		private static long entitlementEnd;

		// Token: 0x040000DA RID: 218
		internal static bool UpdateAvailable;
	}
}
