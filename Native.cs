using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MiniGameHelper
{
	// Token: 0x0200001A RID: 26
	internal static class Native
	{
		// Token: 0x06000069 RID: 105
		[DllImport("user32.dll")]
		public static extern bool SetProcessDPIAware();

		// Token: 0x0600006A RID: 106
		[DllImport("user32.dll")]
		public static extern IntPtr GetForegroundWindow();

		// Token: 0x0600006B RID: 107
		[DllImport("user32.dll")]
		public static extern bool SetForegroundWindow(IntPtr h);

		// Token: 0x0600006C RID: 108
		[DllImport("user32.dll")]
		public static extern bool ShowWindow(IntPtr h, int command);

		// Token: 0x0600006D RID: 109
		[DllImport("user32.dll")]
		public static extern IntPtr WindowFromPoint(Point p);

		// Token: 0x0600006E RID: 110
		[DllImport("user32.dll")]
		public static extern IntPtr GetAncestor(IntPtr h, uint flags);

		// Token: 0x0600006F RID: 111
		[DllImport("user32.dll")]
		public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);

		// Token: 0x06000070 RID: 112
		[DllImport("user32.dll")]
		public static extern bool GetWindowRect(IntPtr h, out Native.RECT r);

		// Token: 0x06000071 RID: 113
		[DllImport("user32.dll")]
		public static extern bool IsWindow(IntPtr h);

		// Token: 0x06000072 RID: 114
		[DllImport("user32.dll")]
		public static extern bool IsWindowEnabled(IntPtr h);

		// Token: 0x06000073 RID: 115
		[DllImport("user32.dll")]
		public static extern bool IsIconic(IntPtr h);

		// Token: 0x06000074 RID: 116
		[DllImport("user32.dll")]
		public static extern bool RegisterHotKey(IntPtr h, int id, uint mods, uint key);

		// Token: 0x06000075 RID: 117
		[DllImport("user32.dll")]
		public static extern bool UnregisterHotKey(IntPtr h, int id);

		// Token: 0x06000076 RID: 118
		[DllImport("user32.dll")]
		public static extern short GetAsyncKeyState(int key);

		// Token: 0x06000077 RID: 119
		[DllImport("user32.dll", SetLastError = true)]
		public static extern uint SendInput(uint n, Native.INPUT[] input, int size);

		// Token: 0x06000078 RID: 120 RVA: 0x000079F8 File Offset: 0x00005BF8
		public static bool Key(int lane, bool up)
		{
			Native.INPUT input = default(Native.INPUT);
			input.type = 1U;
			input.u.ki.scan = Native.scans[lane];
			input.u.ki.flags = 8U | (up ? 2U : 0U);
			return Native.SendInput(1U, new Native.INPUT[] { input }, Marshal.SizeOf(typeof(Native.INPUT))) == 1U;
		}

		// Token: 0x06000079 RID: 121
		[DllImport("user32.dll")]
		private static extern IntPtr GetKeyboardLayout(uint thread);

		// Token: 0x0600007A RID: 122
		[DllImport("user32.dll")]
		private static extern uint MapVirtualKeyEx(uint code, uint mapType, IntPtr layout);

		// Token: 0x0600007B RID: 123 RVA: 0x00007A74 File Offset: 0x00005C74
		public static bool ShortcutModifierDown()
		{
			return Native.GetAsyncKeyState(17) < 0 || Native.GetAsyncKeyState(18) < 0 || Native.GetAsyncKeyState(91) < 0 || Native.GetAsyncKeyState(92) < 0;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00007AA0 File Offset: 0x00005CA0
		public static bool MacroKey(ushort vk, ushort recordedScan, bool extended, bool up)
		{
			if (!ClickTrack.SkillKey((int)vk) || extended)
			{
				return false;
			}
			ushort num;
			if (up)
			{
				if (!Native.macroScans.TryGetValue(vk, out num))
				{
					return false;
				}
			}
			else
			{
				uint num2;
				uint windowThreadProcessId = Native.GetWindowThreadProcessId(Native.GetForegroundWindow(), out num2);
				num = (ushort)Native.MapVirtualKeyEx((uint)vk, 0U, Native.GetKeyboardLayout(windowThreadProcessId));
			}
			Native.INPUT input = default(Native.INPUT);
			input.type = 1U;
			input.u.ki.scan = num;
			input.u.ki.vk = ((num == 0) ? vk : 0);
			input.u.ki.flags = ((num == 0) ? 0U : 8U) | (up ? 2U : 0U);
			if (Native.SendInput(1U, new Native.INPUT[] { input }, Marshal.SizeOf(typeof(Native.INPUT))) != 1U)
			{
				return false;
			}
			if (up)
			{
				Native.macroScans.Remove(vk);
			}
			else
			{
				Native.macroScans[vk] = num;
			}
			return true;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00007B94 File Offset: 0x00005D94
		public static bool Mouse(Point point, bool up)
		{
			Native.INPUT input = default(Native.INPUT);
			input.type = 0U;
			if (up)
			{
				input.u.mi.flags = 4U;
			}
			else
			{
				Rectangle virtualScreen = SystemInformation.VirtualScreen;
				input.u.mi.x = (int)Math.Round((double)(point.X - virtualScreen.Left) * 65535.0 / (double)Math.Max(1, virtualScreen.Width - 1));
				input.u.mi.y = (int)Math.Round((double)(point.Y - virtualScreen.Top) * 65535.0 / (double)Math.Max(1, virtualScreen.Height - 1));
				input.u.mi.flags = 49155U;
			}
			return Native.SendInput(1U, new Native.INPUT[] { input }, Marshal.SizeOf(typeof(Native.INPUT))) == 1U;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00007C98 File Offset: 0x00005E98
		public static bool Move(Point point)
		{
			Rectangle virtualScreen = SystemInformation.VirtualScreen;
			Native.INPUT input = default(Native.INPUT);
			input.u.mi.x = (int)Math.Round((double)(point.X - virtualScreen.Left) * 65535.0 / (double)Math.Max(1, virtualScreen.Width - 1));
			input.u.mi.y = (int)Math.Round((double)(point.Y - virtualScreen.Top) * 65535.0 / (double)Math.Max(1, virtualScreen.Height - 1));
			input.u.mi.flags = 49153U;
			return Native.SendInput(1U, new Native.INPUT[] { input }, Marshal.SizeOf(typeof(Native.INPUT))) == 1U;
		}

		// Token: 0x04000090 RID: 144
		private static readonly ushort[] scans = new ushort[] { 30, 31, 32 };

		// Token: 0x04000091 RID: 145
		private static readonly Dictionary<ushort, ushort> macroScans = new Dictionary<ushort, ushort>();

		// Token: 0x0200001B RID: 27
		public struct RECT
		{
			// Token: 0x17000006 RID: 6
			// (get) Token: 0x06000080 RID: 128 RVA: 0x00007DA8 File Offset: 0x00005FA8
			public Rectangle Rect
			{
				get
				{
					return Rectangle.FromLTRB(this.L, this.T, this.R, this.B);
				}
			}

			// Token: 0x04000092 RID: 146
			public int L;

			// Token: 0x04000093 RID: 147
			public int T;

			// Token: 0x04000094 RID: 148
			public int R;

			// Token: 0x04000095 RID: 149
			public int B;
		}

		// Token: 0x0200001C RID: 28
		public struct INPUT
		{
			// Token: 0x04000096 RID: 150
			public uint type;

			// Token: 0x04000097 RID: 151
			public Native.UNION u;
		}

		// Token: 0x0200001D RID: 29
		[StructLayout(LayoutKind.Explicit)]
		public struct UNION
		{
			// Token: 0x04000098 RID: 152
			[FieldOffset(0)]
			public Native.KEYBOARD ki;

			// Token: 0x04000099 RID: 153
			[FieldOffset(0)]
			public Native.MOUSE mi;
		}

		// Token: 0x0200001E RID: 30
		public struct KEYBOARD
		{
			// Token: 0x0400009A RID: 154
			public ushort vk;

			// Token: 0x0400009B RID: 155
			public ushort scan;

			// Token: 0x0400009C RID: 156
			public uint flags;

			// Token: 0x0400009D RID: 157
			public uint time;

			// Token: 0x0400009E RID: 158
			public UIntPtr extra;
		}

		// Token: 0x0200001F RID: 31
		public struct MOUSE
		{
			// Token: 0x0400009F RID: 159
			public int x;

			// Token: 0x040000A0 RID: 160
			public int y;

			// Token: 0x040000A1 RID: 161
			public uint data;

			// Token: 0x040000A2 RID: 162
			public uint flags;

			// Token: 0x040000A3 RID: 163
			public uint time;

			// Token: 0x040000A4 RID: 164
			public UIntPtr extra;
		}
	}
}
