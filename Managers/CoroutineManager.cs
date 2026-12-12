using System;
using System.Collections;
using UnityEngine;

namespace SeralythReborn.Managers
{
	// Token: 0x020000BE RID: 190
	public class CoroutineManager : MonoBehaviour
	{
		// Token: 0x06000B29 RID: 2857 RVA: 0x000A3969 File Offset: 0x000A1B69
		private void Awake()
		{
			CoroutineManager.instance = this;
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x000A3971 File Offset: 0x000A1B71
		[Obsolete("RunCoroutine is obsolete. Use StartCoroutine directly on MonoBehaviour instances instead.")]
		public static Coroutine RunCoroutine(IEnumerator enumerator)
		{
			return CoroutineManager.instance.StartCoroutine(enumerator);
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x000A397E File Offset: 0x000A1B7E
		[Obsolete("EndCoroutine is obsolete. Use StopCoroutine directly on MonoBehaviour instances instead.")]
		public static void EndCoroutine(Coroutine enumerator)
		{
			CoroutineManager.instance.StopCoroutine(enumerator);
		}

		// Token: 0x0400063D RID: 1597
		public static CoroutineManager instance;
	}
}
