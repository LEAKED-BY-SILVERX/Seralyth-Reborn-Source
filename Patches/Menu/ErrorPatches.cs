using System;
using System.Collections.Generic;
using GorillaNetworking;
using PlayFab;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000051 RID: 81
	public class ErrorPatches
	{
		// Token: 0x06000208 RID: 520 RVA: 0x00010EB8 File Offset: 0x0000F0B8
		public static bool ErrorCall(PlayFabError error)
		{
			if (!ErrorPatches.enabled)
			{
				return true;
			}
			if (!error.ErrorMessage.Contains("is currently banned"))
			{
				return true;
			}
			bool result;
			using (Dictionary<string, List<string>>.Enumerator enumerator = error.ErrorDetails.GetEnumerator())
			{
				if (!enumerator.MoveNext())
				{
					result = false;
				}
				else
				{
					KeyValuePair<string, List<string>> keyValuePair = enumerator.Current;
					bool flag = keyValuePair.Value[0] == "Indefinite";
					DateTime d = flag ? DateTime.MaxValue : DateTime.Parse(keyValuePair.Value[0]);
					TimeSpan time = d - DateTime.UtcNow;
					string text = string.Concat(new string[]
					{
						"Your account ",
						PlayFabAuthenticator.instance.GetPlayFabPlayerId(),
						" has been banned.\nBan Reason: ",
						keyValuePair.Key,
						"\nTime Left: ",
						flag ? "Indefinite" : ErrorPatches.FormatTimeLeft(time),
						"\nUnban Date: ",
						flag ? "Never" : d.ToString("MMMM dd, yyyy h:mm tt")
					});
					GorillaComputer.instance.GeneralFailureMessage(text);
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00010FF0 File Offset: 0x0000F1F0
		private static string FormatTimeLeft(TimeSpan time)
		{
			if (time <= TimeSpan.Zero)
			{
				return "Expired";
			}
			List<string> list = new List<string>();
			int num = time.Days / 30;
			int num2 = time.Days % 30 / 7;
			int num3 = time.Days % 30 % 7;
			if (num > 0)
			{
				list.Add(string.Format("{0} months", num));
			}
			if (num2 > 0)
			{
				list.Add(string.Format("{0} weeks", num2));
			}
			if (num3 > 0)
			{
				list.Add(string.Format("{0} days", num3));
			}
			if (time.Hours > 0)
			{
				list.Add(string.Format("{0} hours", time.Hours));
			}
			if (time.Minutes > 0)
			{
				list.Add(string.Format("{0} minutes", time.Minutes));
			}
			if (time.Seconds > 0)
			{
				list.Add(string.Format("{0} seconds", time.Seconds));
			}
			return string.Join(" ", list);
		}

		// Token: 0x0400011D RID: 285
		public static bool enabled;
	}
}
