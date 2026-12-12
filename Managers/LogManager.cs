using System;
using UnityEngine;

namespace SeralythReborn.Managers
{
	// Token: 0x020000C2 RID: 194
	public static class LogManager
	{
		// Token: 0x06000B62 RID: 2914 RVA: 0x000A7869 File Offset: 0x000A5A69
		public static void SetLogger(Action<Level, string> sink)
		{
			LogManager._sink = sink;
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x000A7874 File Offset: 0x000A5A74
		private static void Write(Level level, object log)
		{
			string text = ((log != null) ? log.ToString() : null) ?? string.Empty;
			if (LogManager._sink == null)
			{
				Debug.Log(string.Format("[{0}] {1}", level, text));
				return;
			}
			LogManager._sink(level, text);
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x000A78C1 File Offset: 0x000A5AC1
		public static void Log(object log)
		{
			LogManager.Write(Level.Info, log);
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x000A78CA File Offset: 0x000A5ACA
		public static void Log(object log, object[] args)
		{
			LogManager.Write(Level.Info, string.Format(((log != null) ? log.ToString() : null) ?? "", args));
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x000A78ED File Offset: 0x000A5AED
		public static void LogError(object log)
		{
			LogManager.Write(Level.Error, log);
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x000A78F6 File Offset: 0x000A5AF6
		public static void LogError(object log, object[] args)
		{
			LogManager.Write(Level.Error, string.Format(((log != null) ? log.ToString() : null) ?? "", args));
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x000A7919 File Offset: 0x000A5B19
		public static void LogWarning(object log)
		{
			LogManager.Write(Level.Warning, log);
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x000A7922 File Offset: 0x000A5B22
		public static void LogWarning(object log, object[] args)
		{
			LogManager.Write(Level.Warning, string.Format(((log != null) ? log.ToString() : null) ?? "", args));
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x000A7945 File Offset: 0x000A5B45
		public static void LogDebug(object log)
		{
			LogManager.Write(Level.Debug, log);
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x000A794E File Offset: 0x000A5B4E
		public static void LogDebug(object log, object[] args)
		{
			LogManager.Write(Level.Debug, string.Format(((log != null) ? log.ToString() : null) ?? "", args));
		}

		// Token: 0x04000679 RID: 1657
		private static Action<Level, string> _sink;
	}
}
