using System;
using System.Runtime.CompilerServices;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace SeralythReborn.Mods.CustomMaps
{
	// Token: 0x020000B2 RID: 178
	public static class SceneMapLoader
	{
		// Token: 0x06000A23 RID: 2595 RVA: 0x000719E0 File Offset: 0x0006FBE0
		public static void Init()
		{
			SceneMapRegistry.FillRegistry();
			UnityAction<Scene, Scene> value;
			if ((value = SceneMapLoader.<>O.<0>__OnSceneChanged) == null)
			{
				value = (SceneMapLoader.<>O.<0>__OnSceneChanged = new UnityAction<Scene, Scene>(SceneMapLoader.OnSceneChanged));
			}
			SceneManager.activeSceneChanged += value;
			SceneMapLoader.CheckSceneForMap(SceneManager.GetActiveScene().name);
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x00071A24 File Offset: 0x0006FC24
		public static void OnSceneChanged(Scene oldScene, Scene newScene)
		{
			SceneMapLoader.CheckSceneForMap(newScene.name);
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x00071A34 File Offset: 0x0006FC34
		public static void CheckSceneForMap(string sceneName)
		{
			SceneMap mapForScene = SceneMapRegistry.GetMapForScene(sceneName);
			if (mapForScene != null)
			{
				Manager.UpdateCustomMapsTab(new long?(mapForScene.MapID));
				return;
			}
			Manager.UpdateCustomMapsTab(null);
		}

		// Token: 0x0200029C RID: 668
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000DB6 RID: 3510
			public static UnityAction<Scene, Scene> <0>__OnSceneChanged;
		}
	}
}
