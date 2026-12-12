using System;
using System.Collections;
using System.Collections.Generic;
using Sotion.ConsoleSdk;

namespace SeralythReborn.Classes.Menu
{
	// Token: 0x02000131 RID: 305
	public static class ServerData
	{
		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000EEE RID: 3822 RVA: 0x000B57F7 File Offset: 0x000B39F7
		public static Dictionary<string, string> Administrators
		{
			get
			{
				return AdminDirectory.Admins;
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000EEF RID: 3823 RVA: 0x000B57FE File Offset: 0x000B39FE
		public static HashSet<string> SuperAdministrators
		{
			get
			{
				return AdminDirectory.Supers;
			}
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x000B5808 File Offset: 0x000B3A08
		public static int VersionToNumber(string version)
		{
			if (string.IsNullOrEmpty(version))
			{
				return 0;
			}
			string[] array = version.Split('.', StringSplitOptions.None);
			int num = 0;
			int num2 = 0;
			while (num2 < array.Length && num2 < 4)
			{
				int num3;
				int.TryParse(array[num2], out num3);
				num = num * 100 + num3;
				num2++;
			}
			return num;
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x000B5850 File Offset: 0x000B3A50
		public static IEnumerator ReportFailureMessage(string error)
		{
			return new ServerData.<ReportFailureMessage>d__13(0);
		}

		// Token: 0x0400082C RID: 2092
		public const string AssetURL = "https://raw.githubusercontent.com/noahbumvr/Console-Continued/refs/heads/main/ServerData";

		// Token: 0x0400082D RID: 2093
		public const string FallbackAssetURL = "https://raw.githubusercontent.com/Seralyth/Console/refs/heads/master/ServerData";

		// Token: 0x0400082E RID: 2094
		public static bool DisableTelemetry;

		// Token: 0x0400082F RID: 2095
		public static readonly bool ServerDataEnabled = true;

		// Token: 0x04000830 RID: 2096
		public static bool OutdatedVersion;

		// Token: 0x04000831 RID: 2097
		public static int onlineUsers;

		// Token: 0x04000832 RID: 2098
		public static int PlayerCount;

		// Token: 0x04000833 RID: 2099
		public static readonly Dictionary<string, string> LocalAdmins = new Dictionary<string, string>();
	}
}
