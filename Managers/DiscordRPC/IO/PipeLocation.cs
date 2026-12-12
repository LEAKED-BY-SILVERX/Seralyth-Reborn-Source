using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace SeralythReborn.Managers.DiscordRPC.IO
{
	// Token: 0x020000FF RID: 255
	public static class PipeLocation
	{
		// Token: 0x06000DBD RID: 3517 RVA: 0x000B1464 File Offset: 0x000AF664
		public static IEnumerable<string> GetPipes(int startPipe = 0)
		{
			PipeLocation.IsOSUnix();
			if (!PipeLocation.IsOSUnix())
			{
				IEnumerable<int> enumerable = Enumerable.Range(startPipe, 10);
				Func<int, IEnumerable<string>> func;
				if ((func = PipeLocation.<>O.<1>__GetWindowsPipes) == null)
				{
					func = (PipeLocation.<>O.<1>__GetWindowsPipes = new Func<int, IEnumerable<string>>(PipeLocation.GetWindowsPipes));
				}
				return Enumerable.SelectMany<int, string>(enumerable, func);
			}
			IEnumerable<int> enumerable2 = Enumerable.Range(startPipe, 10);
			Func<int, IEnumerable<string>> func2;
			if ((func2 = PipeLocation.<>O.<0>__GetUnixPipes) == null)
			{
				func2 = (PipeLocation.<>O.<0>__GetUnixPipes = new Func<int, IEnumerable<string>>(PipeLocation.GetUnixPipes));
			}
			return Enumerable.SelectMany<int, string>(enumerable2, func2);
		}

		// Token: 0x06000DBE RID: 3518 RVA: 0x000B14CF File Offset: 0x000AF6CF
		private static IEnumerable<string> GetWindowsPipes(int index)
		{
			PipeLocation.<GetWindowsPipes>d__4 <GetWindowsPipes>d__ = new PipeLocation.<GetWindowsPipes>d__4(-2);
			<GetWindowsPipes>d__.<>3__index = index;
			return <GetWindowsPipes>d__;
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x000B14DF File Offset: 0x000AF6DF
		private static IEnumerable<string> GetUnixPipes(int index)
		{
			PipeLocation.<GetUnixPipes>d__5 <GetUnixPipes>d__ = new PipeLocation.<GetUnixPipes>d__5(-2);
			<GetUnixPipes>d__.<>3__index = index;
			return <GetUnixPipes>d__;
		}

		// Token: 0x06000DC0 RID: 3520 RVA: 0x000B14EF File Offset: 0x000AF6EF
		private static IEnumerable<string> TemporaryDirectories()
		{
			return new PipeLocation.<TemporaryDirectories>d__6(-2);
		}

		// Token: 0x06000DC1 RID: 3521 RVA: 0x000B14F8 File Offset: 0x000AF6F8
		private static bool IsOSUnix()
		{
			return Environment.OSVersion.Platform == PlatformID.Unix;
		}

		// Token: 0x040007A8 RID: 1960
		private const string DiscordPipePrefix = "discord-ipc-";

		// Token: 0x040007A9 RID: 1961
		private const int MaximumPipeVariations = 10;

		// Token: 0x040007AA RID: 1962
		private static readonly string[] LinuxPackageManagers = new string[]
		{
			"app/com.discordapp.Discord/",
			"snap.discord/"
		};

		// Token: 0x02000305 RID: 773
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000F8F RID: 3983
			public static Func<int, IEnumerable<string>> <0>__GetUnixPipes;

			// Token: 0x04000F90 RID: 3984
			public static Func<int, IEnumerable<string>> <1>__GetWindowsPipes;
		}
	}
}
