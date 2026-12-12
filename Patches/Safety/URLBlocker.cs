using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using HarmonyLib;
using SeralythReborn.Managers;
using UnityEngine.Networking;

namespace SeralythReborn.Patches.Safety
{
	// Token: 0x0200003E RID: 62
	public class URLBlocker
	{
		// Token: 0x060001D6 RID: 470 RVA: 0x00010224 File Offset: 0x0000E424
		static URLBlocker()
		{
			URLBlocker.LoadBanList();
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00010254 File Offset: 0x0000E454
		private static void LoadBanList()
		{
			URLBlocker.<LoadBanList>d__5 <LoadBanList>d__;
			<LoadBanList>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<LoadBanList>d__.<>1__state = -1;
			<LoadBanList>d__.<>t__builder.Start<URLBlocker.<LoadBanList>d__5>(ref <LoadBanList>d__);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00010284 File Offset: 0x0000E484
		[PatchHandler.SecurityPatch]
		private static void Notify(string url, string reason)
		{
			string text = "Unknown";
			string text2 = "Unknown";
			try
			{
				StackTrace stackTrace = new StackTrace();
				for (int i = 0; i < stackTrace.FrameCount; i++)
				{
					StackFrame frame = stackTrace.GetFrame(i);
					MethodBase methodBase = (frame != null) ? frame.GetMethod() : null;
					Assembly assembly;
					if (methodBase == null)
					{
						assembly = null;
					}
					else
					{
						Type declaringType = methodBase.DeclaringType;
						assembly = ((declaringType != null) ? declaringType.Assembly : null);
					}
					Assembly assembly2 = assembly;
					if (!(assembly2 == null))
					{
						string name = assembly2.GetName().Name;
						if (!name.StartsWith("Unity") && !name.StartsWith("System") && !name.StartsWith("Mono") && !name.StartsWith("mscorlib") && !name.StartsWith("Harmony"))
						{
							text = name;
							try
							{
								text2 = Path.GetFileName(assembly2.Location);
								break;
							}
							catch
							{
								break;
							}
						}
					}
				}
			}
			catch
			{
			}
			object obj = URLBlocker.notifyLocker;
			bool flag2;
			lock (obj)
			{
				flag2 = URLBlocker.notifiedAssemblies.Add(text);
			}
			if (flag2)
			{
				LogManager.Log(string.Concat(new string[]
				{
					"HEY!! Seralyth Reborn blocked a potentionally DANGEROUS REQUEST to: ",
					url,
					" | Reason: ",
					reason,
					" | Assumed Assembly: ",
					text,
					" | Assumed File: ",
					text2
				}));
			}
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x000103FC File Offset: 0x0000E5FC
		private static string NormalizeHost(string host)
		{
			if (string.IsNullOrEmpty(host))
			{
				return host;
			}
			string text = host;
			try
			{
				text = new IdnMapping().GetAscii(text);
			}
			catch
			{
			}
			return text.ToLowerInvariant();
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0001043C File Offset: 0x0000E63C
		private static bool IsBanned(string url, out string reason)
		{
			reason = null;
			if (string.IsNullOrEmpty(url))
			{
				return false;
			}
			try
			{
				string text = URLBlocker.NormalizeHost(new Uri(url).Host);
				object obj = URLBlocker.locker;
				Dictionary<string, string> dictionary;
				lock (obj)
				{
					dictionary = URLBlocker.banned;
				}
				foreach (KeyValuePair<string, string> keyValuePair in dictionary)
				{
					string text2 = URLBlocker.NormalizeHost(keyValuePair.Key);
					if (text == text2 || text.EndsWith("." + text2))
					{
						reason = keyValuePair.Value;
						return true;
					}
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00010520 File Offset: 0x0000E720
		private static List<string> ExtractUrls(string input)
		{
			List<string> list = new List<string>();
			if (string.IsNullOrEmpty(input))
			{
				return list;
			}
			string[] array = input.Split(new char[]
			{
				' ',
				'\t',
				'\n',
				'\r',
				'"',
				'\'',
				'(',
				')',
				'[',
				']',
				'^'
			}, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim(new char[]
				{
					'"',
					'\''
				});
				if (text.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || text.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
				{
					list.Add(text);
				}
			}
			return list;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x000105A4 File Offset: 0x0000E7A4
		private static bool IsBase64String(string s)
		{
			if (string.IsNullOrEmpty(s) || s.Length % 4 != 0)
			{
				return false;
			}
			foreach (char c in s)
			{
				if (!char.IsLetterOrDigit(c) && c != '+' && c != '/' && c != '=')
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x000105FC File Offset: 0x0000E7FC
		private static List<string> ExtractAndDecodeBase64(string input)
		{
			List<string> list = new List<string>();
			if (string.IsNullOrEmpty(input))
			{
				return list;
			}
			string[] array = input.Split(' ', StringSplitOptions.None);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim('"');
				if (text.Length > 20 && URLBlocker.IsBase64String(text))
				{
					try
					{
						byte[] bytes = Convert.FromBase64String(text);
						string @string = Encoding.Unicode.GetString(bytes);
						list.Add(@string);
						string string2 = Encoding.UTF8.GetString(bytes);
						if (string2 != @string)
						{
							list.Add(string2);
						}
					}
					catch
					{
					}
				}
			}
			return list;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x000106A4 File Offset: 0x0000E8A4
		private static bool IsBlockedProcess(string args, IEnumerable<string> argList = null)
		{
			if (URLBlocker.<IsBlockedProcess>g__Check|12_0(args))
			{
				return true;
			}
			if (argList != null)
			{
				using (IEnumerator<string> enumerator = argList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (URLBlocker.<IsBlockedProcess>g__Check|12_0(enumerator.Current))
						{
							return true;
						}
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00010708 File Offset: 0x0000E908
		[CompilerGenerated]
		internal static bool <IsBlockedProcess>g__Check|12_0(string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			foreach (string url in URLBlocker.ExtractUrls(text))
			{
				string reason;
				if (URLBlocker.IsBanned(url, out reason))
				{
					URLBlocker.Notify(url, reason);
					return true;
				}
			}
			foreach (string input in URLBlocker.ExtractAndDecodeBase64(text))
			{
				foreach (string url2 in URLBlocker.ExtractUrls(input))
				{
					string reason2;
					if (URLBlocker.IsBanned(url2, out reason2))
					{
						URLBlocker.Notify(url2, reason2);
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x040000FF RID: 255
		private static Dictionary<string, string> banned = new Dictionary<string, string>();

		// Token: 0x04000100 RID: 256
		private static readonly object locker = new object();

		// Token: 0x04000101 RID: 257
		private static readonly HashSet<string> notifiedAssemblies = new HashSet<string>();

		// Token: 0x04000102 RID: 258
		private static readonly object notifyLocker = new object();

		// Token: 0x02000181 RID: 385
		private class BanResponse
		{
			// Token: 0x0400091E RID: 2334
			public Dictionary<string, string> banned = new Dictionary<string, string>();
		}

		// Token: 0x02000182 RID: 386
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(UnityWebRequest), "SendWebRequest")]
		private class Patch_UnityWebRequest
		{
			// Token: 0x06000FBA RID: 4026 RVA: 0x000B8BA4 File Offset: 0x000B6DA4
			private static bool Prefix(UnityWebRequest __instance)
			{
				string reason;
				if (URLBlocker.IsBanned(__instance.url, out reason))
				{
					URLBlocker.Notify(__instance.url, reason);
					__instance.Abort();
					return false;
				}
				return true;
			}
		}

		// Token: 0x02000183 RID: 387
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(HttpClient), "SendAsync", new Type[]
		{
			typeof(HttpRequestMessage),
			typeof(CancellationToken)
		})]
		private class Patch_HttpClient
		{
			// Token: 0x06000FBC RID: 4028 RVA: 0x000B8BE0 File Offset: 0x000B6DE0
			private static bool Prefix(HttpRequestMessage request, ref Task<HttpResponseMessage> __result)
			{
				string reason;
				if (((request != null) ? request.RequestUri : null) != null && URLBlocker.IsBanned(request.RequestUri.ToString(), out reason))
				{
					URLBlocker.Notify(request.RequestUri.ToString(), reason);
					HttpResponseMessage result = new HttpResponseMessage(403)
					{
						Content = new StringContent("This request has been blocked by Seralyth Reborn, as it has been marked as a unsafe site.")
					};
					__result = Task.FromResult<HttpResponseMessage>(result);
					return false;
				}
				return true;
			}
		}

		// Token: 0x02000184 RID: 388
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(WebRequest), "Create", new Type[]
		{
			typeof(string)
		})]
		private class Patch_WebRequest
		{
			// Token: 0x06000FBE RID: 4030 RVA: 0x000B8C54 File Offset: 0x000B6E54
			private static bool Prefix(string requestUriString, ref WebRequest __result)
			{
				string reason;
				if (URLBlocker.IsBanned(requestUriString, out reason))
				{
					URLBlocker.Notify(requestUriString, reason);
					__result = null;
					return false;
				}
				return true;
			}
		}

		// Token: 0x02000185 RID: 389
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(Process), "Start", new Type[]
		{
			typeof(string),
			typeof(string)
		})]
		private class Patch_ProcessStart_String
		{
			// Token: 0x06000FC0 RID: 4032 RVA: 0x000B8C80 File Offset: 0x000B6E80
			private static bool Prefix(string fileName, string arguments)
			{
				return !URLBlocker.IsBlockedProcess(arguments, null);
			}
		}

		// Token: 0x02000186 RID: 390
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(Process), "Start", new Type[]
		{
			typeof(ProcessStartInfo)
		})]
		private class Patch_ProcessStart_Info
		{
			// Token: 0x06000FC2 RID: 4034 RVA: 0x000B8C96 File Offset: 0x000B6E96
			private static bool Prefix(ProcessStartInfo startInfo)
			{
				return startInfo == null || !URLBlocker.IsBlockedProcess(startInfo.Arguments, startInfo.ArgumentList);
			}
		}

		// Token: 0x02000187 RID: 391
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(WebClient), "DownloadString", new Type[]
		{
			typeof(string)
		})]
		private class Patch_WebClient_DownloadString_String
		{
			// Token: 0x06000FC4 RID: 4036 RVA: 0x000B8CBC File Offset: 0x000B6EBC
			private static bool Prefix(string address, ref string __result)
			{
				string reason;
				if (URLBlocker.IsBanned(address, out reason))
				{
					URLBlocker.Notify(address, reason);
					__result = string.Empty;
					return false;
				}
				return true;
			}
		}

		// Token: 0x02000188 RID: 392
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(WebClient), "DownloadString", new Type[]
		{
			typeof(Uri)
		})]
		private class Patch_WebClient_DownloadString_Uri
		{
			// Token: 0x06000FC6 RID: 4038 RVA: 0x000B8CEC File Offset: 0x000B6EEC
			private static bool Prefix(Uri address, ref string __result)
			{
				string reason;
				if (address != null && URLBlocker.IsBanned(address.ToString(), out reason))
				{
					URLBlocker.Notify(address.ToString(), reason);
					__result = string.Empty;
					return false;
				}
				return true;
			}
		}

		// Token: 0x02000189 RID: 393
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(WebClient), "DownloadFile", new Type[]
		{
			typeof(string),
			typeof(string)
		})]
		private class Patch_WebClient_DownloadFile_String
		{
			// Token: 0x06000FC8 RID: 4040 RVA: 0x000B8D30 File Offset: 0x000B6F30
			private static bool Prefix(string address, string fileName)
			{
				string reason;
				if (URLBlocker.IsBanned(address, out reason))
				{
					URLBlocker.Notify(address, reason);
					return false;
				}
				return true;
			}
		}

		// Token: 0x0200018A RID: 394
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(WebClient), "DownloadFile", new Type[]
		{
			typeof(Uri),
			typeof(string)
		})]
		private class Patch_WebClient_DownloadFile_Uri
		{
			// Token: 0x06000FCA RID: 4042 RVA: 0x000B8D5C File Offset: 0x000B6F5C
			private static bool Prefix(Uri address, string fileName)
			{
				string reason;
				if (address != null && URLBlocker.IsBanned(address.ToString(), out reason))
				{
					URLBlocker.Notify(address.ToString(), reason);
					return false;
				}
				return true;
			}
		}

		// Token: 0x0200018B RID: 395
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(WebClient), "OpenRead", new Type[]
		{
			typeof(string)
		})]
		private class Patch_WebClient_OpenRead_String
		{
			// Token: 0x06000FCC RID: 4044 RVA: 0x000B8D98 File Offset: 0x000B6F98
			private static bool Prefix(string address, ref Stream __result)
			{
				string reason;
				if (URLBlocker.IsBanned(address, out reason))
				{
					URLBlocker.Notify(address, reason);
					__result = null;
					return false;
				}
				return true;
			}
		}

		// Token: 0x0200018C RID: 396
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(WebClient), "OpenRead", new Type[]
		{
			typeof(Uri)
		})]
		private class Patch_WebClient_OpenRead_Uri
		{
			// Token: 0x06000FCE RID: 4046 RVA: 0x000B8DC4 File Offset: 0x000B6FC4
			private static bool Prefix(Uri address, ref Stream __result)
			{
				string reason;
				if (address != null && URLBlocker.IsBanned(address.ToString(), out reason))
				{
					URLBlocker.Notify(address.ToString(), reason);
					__result = null;
					return false;
				}
				return true;
			}
		}

		// Token: 0x0200018D RID: 397
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(WebClient), "DownloadData", new Type[]
		{
			typeof(string)
		})]
		private class Patch_WebClient_DownloadData_String
		{
			// Token: 0x06000FD0 RID: 4048 RVA: 0x000B8E04 File Offset: 0x000B7004
			private static bool Prefix(string address)
			{
				string reason;
				if (URLBlocker.IsBanned(address, out reason))
				{
					URLBlocker.Notify(address, reason);
					return false;
				}
				return true;
			}
		}

		// Token: 0x0200018E RID: 398
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(WebClient), "DownloadData", new Type[]
		{
			typeof(Uri)
		})]
		private class Patch_WebClient_DownloadData_Uri
		{
			// Token: 0x06000FD2 RID: 4050 RVA: 0x000B8E30 File Offset: 0x000B7030
			private static bool Prefix(Uri address)
			{
				string reason;
				if (address != null && URLBlocker.IsBanned(address.ToString(), out reason))
				{
					URLBlocker.Notify(address.ToString(), reason);
					return false;
				}
				return true;
			}
		}

		// Token: 0x0200018F RID: 399
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(WebClient), "UploadString", new Type[]
		{
			typeof(string),
			typeof(string)
		})]
		private class Patch_WebClient_UploadString_String
		{
			// Token: 0x06000FD4 RID: 4052 RVA: 0x000B8E6C File Offset: 0x000B706C
			private static bool Prefix(string address, ref string __result)
			{
				string reason;
				if (URLBlocker.IsBanned(address, out reason))
				{
					URLBlocker.Notify(address, reason);
					__result = string.Empty;
					return false;
				}
				return true;
			}
		}

		// Token: 0x02000190 RID: 400
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(WebClient), "UploadString", new Type[]
		{
			typeof(Uri),
			typeof(string)
		})]
		private class Patch_WebClient_UploadString_Uri
		{
			// Token: 0x06000FD6 RID: 4054 RVA: 0x000B8E9C File Offset: 0x000B709C
			private static bool Prefix(Uri address, ref string __result)
			{
				string reason;
				if (address != null && URLBlocker.IsBanned(address.ToString(), out reason))
				{
					URLBlocker.Notify(address.ToString(), reason);
					__result = string.Empty;
					return false;
				}
				return true;
			}
		}

		// Token: 0x02000191 RID: 401
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(WebClient), "UploadData", new Type[]
		{
			typeof(string),
			typeof(byte[])
		})]
		private class Patch_WebClient_UploadData_String
		{
			// Token: 0x06000FD8 RID: 4056 RVA: 0x000B8EE0 File Offset: 0x000B70E0
			private static bool Prefix(string address)
			{
				string reason;
				if (URLBlocker.IsBanned(address, out reason))
				{
					URLBlocker.Notify(address, reason);
					return false;
				}
				return true;
			}
		}

		// Token: 0x02000192 RID: 402
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(WebClient), "UploadData", new Type[]
		{
			typeof(Uri),
			typeof(byte[])
		})]
		private class Patch_WebClient_UploadData_Uri
		{
			// Token: 0x06000FDA RID: 4058 RVA: 0x000B8F0C File Offset: 0x000B710C
			private static bool Prefix(Uri address)
			{
				string reason;
				if (address != null && URLBlocker.IsBanned(address.ToString(), out reason))
				{
					URLBlocker.Notify(address.ToString(), reason);
					return false;
				}
				return true;
			}
		}

		// Token: 0x02000193 RID: 403
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(WebClient), "UploadFile", new Type[]
		{
			typeof(string),
			typeof(string)
		})]
		private class Patch_WebClient_UploadFile_String
		{
			// Token: 0x06000FDC RID: 4060 RVA: 0x000B8F48 File Offset: 0x000B7148
			private static bool Prefix(string address)
			{
				string reason;
				if (URLBlocker.IsBanned(address, out reason))
				{
					URLBlocker.Notify(address, reason);
					return false;
				}
				return true;
			}
		}

		// Token: 0x02000194 RID: 404
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(WebClient), "UploadFile", new Type[]
		{
			typeof(Uri),
			typeof(string)
		})]
		private class Patch_WebClient_UploadFile_Uri
		{
			// Token: 0x06000FDE RID: 4062 RVA: 0x000B8F74 File Offset: 0x000B7174
			private static bool Prefix(Uri address)
			{
				string reason;
				if (address != null && URLBlocker.IsBanned(address.ToString(), out reason))
				{
					URLBlocker.Notify(address.ToString(), reason);
					return false;
				}
				return true;
			}
		}

		// Token: 0x02000195 RID: 405
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(WebClient), "UploadValues", new Type[]
		{
			typeof(string),
			typeof(NameValueCollection)
		})]
		private class Patch_WebClient_UploadValues_String
		{
			// Token: 0x06000FE0 RID: 4064 RVA: 0x000B8FB0 File Offset: 0x000B71B0
			private static bool Prefix(string address)
			{
				string reason;
				if (URLBlocker.IsBanned(address, out reason))
				{
					URLBlocker.Notify(address, reason);
					return false;
				}
				return true;
			}
		}

		// Token: 0x02000196 RID: 406
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(WebClient), "UploadValues", new Type[]
		{
			typeof(Uri),
			typeof(NameValueCollection)
		})]
		private class Patch_WebClient_UploadValues_Uri
		{
			// Token: 0x06000FE2 RID: 4066 RVA: 0x000B8FDC File Offset: 0x000B71DC
			private static bool Prefix(Uri address)
			{
				string reason;
				if (address != null && URLBlocker.IsBanned(address.ToString(), out reason))
				{
					URLBlocker.Notify(address.ToString(), reason);
					return false;
				}
				return true;
			}
		}
	}
}
