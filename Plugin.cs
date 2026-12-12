using System;
using SeralythReborn.Managers;
using SeralythReborn.Menu;
using UnityEngine;

namespace SeralythReborn
{
	// Token: 0x0200002D RID: 45
	public static class Plugin
	{
		// Token: 0x0600017D RID: 381 RVA: 0x0000E622 File Offset: 0x0000C822
		public static void Inject()
		{
			new GameObject("SeralythReborn").AddComponent<Plugin.Injector>();
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000E634 File Offset: 0x0000C834
		public static void InjectDontDestroy()
		{
			GameObject gameObject = new GameObject("SeralythReborn");
			Object.DontDestroyOnLoad(gameObject);
			gameObject.AddComponent<Plugin.Injector>();
		}

		// Token: 0x02000153 RID: 339
		private sealed class Injector : MonoBehaviour
		{
			// Token: 0x06000F51 RID: 3921 RVA: 0x000B8583 File Offset: 0x000B6783
			private void Awake()
			{
				LogManager.SetLogger(delegate(Level level, string msg)
				{
					if (level == Level.Warning)
					{
						Debug.LogWarning(msg);
						return;
					}
					if (level == Level.Error)
					{
						Debug.LogError(msg);
						return;
					}
					Debug.Log(msg);
				});
				Bootstrapper.Initialize();
			}

			// Token: 0x06000F52 RID: 3922 RVA: 0x000B85AE File Offset: 0x000B67AE
			private void OnDestroy()
			{
				Main.UnloadMenu();
			}
		}
	}
}
