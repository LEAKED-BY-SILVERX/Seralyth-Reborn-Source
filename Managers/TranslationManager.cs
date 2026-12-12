using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SeralythReborn.Managers
{
	// Token: 0x020000C8 RID: 200
	public class TranslationManager
	{
		// Token: 0x06000BA7 RID: 2983 RVA: 0x000AB128 File Offset: 0x000A9328
		public static string TranslateText(string input, Action<string> onTranslated = null)
		{
			string result;
			if (TranslationManager.translateCache.TryGetValue(input, out result))
			{
				return result;
			}
			if (!TranslationManager.waitingForTranslate.ContainsKey(input))
			{
				TranslationManager.waitingForTranslate.Add(input, Time.time + 10f);
				CoroutineManager.instance.StartCoroutine(TranslationManager.GetTranslation(input, onTranslated));
			}
			else
			{
				if (Time.time <= TranslationManager.waitingForTranslate[input])
				{
					return "Loading...";
				}
				TranslationManager.waitingForTranslate.Remove(input);
				TranslationManager.waitingForTranslate.Add(input, Time.time + 10f);
				CoroutineManager.instance.StartCoroutine(TranslationManager.GetTranslation(input, onTranslated));
			}
			return "Loading...";
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x000AB1CE File Offset: 0x000A93CE
		public static IEnumerator GetTranslation(string text, Action<string> onTranslated = null)
		{
			TranslationManager.<GetTranslation>d__4 <GetTranslation>d__ = new TranslationManager.<GetTranslation>d__4(0);
			<GetTranslation>d__.text = text;
			<GetTranslation>d__.onTranslated = onTranslated;
			return <GetTranslation>d__;
		}

		// Token: 0x040006A3 RID: 1699
		public static readonly Dictionary<string, float> waitingForTranslate = new Dictionary<string, float>();

		// Token: 0x040006A4 RID: 1700
		public static readonly Dictionary<string, string> translateCache = new Dictionary<string, string>();

		// Token: 0x040006A5 RID: 1701
		public static string language;
	}
}
