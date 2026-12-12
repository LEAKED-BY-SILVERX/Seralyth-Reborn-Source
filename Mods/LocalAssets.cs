using System;
using System.Collections;
using System.Collections.Generic;
using SeralythReborn.Managers;
using Sotion.ConsoleSdk;
using UnityEngine;
using UnityEngine.Video;

namespace SeralythReborn.Mods
{
	// Token: 0x020000A4 RID: 164
	public static class LocalAssets
	{
		// Token: 0x060005AA RID: 1450 RVA: 0x0002EC3D File Offset: 0x0002CE3D
		public static string BundleUrl(string bundle)
		{
			return ConsoleAssets.AssetBaseUrl.TrimEnd('/') + "/" + bundle;
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x0002EC58 File Offset: 0x0002CE58
		public static Transform Anchor(int anchor)
		{
			VRRig localRig = VRRig.LocalRig;
			if (localRig == null)
			{
				return null;
			}
			switch (anchor)
			{
			case 0:
				if (!(localRig.headMesh != null))
				{
					return null;
				}
				return localRig.headMesh.transform;
			case 1:
				if (!(localRig.leftHandTransform != null))
				{
					return null;
				}
				return localRig.leftHandTransform.parent;
			case 2:
				if (!(localRig.rightHandTransform != null))
				{
					return null;
				}
				return localRig.rightHandTransform.parent;
			case 3:
				if (!(GorillaTagger.Instance != null) || !(GorillaTagger.Instance.bodyCollider != null))
				{
					return localRig.transform;
				}
				return GorillaTagger.Instance.bodyCollider.transform;
			default:
				return null;
			}
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x0002ED1C File Offset: 0x0002CF1C
		public static void Spawn(string bundle, string prefab, Func<Transform> parent, Vector3 localPosition, Vector3 localEuler, Action<GameObject> onSpawned)
		{
			LocalAssets.Spawn(bundle, prefab, parent, localPosition, localEuler, Vector3.one, onSpawned);
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0002ED30 File Offset: 0x0002CF30
		public static void Spawn(string bundle, string prefab, Func<Transform> parent, Vector3 localPosition, Vector3 localEuler, Vector3 localScale, Action<GameObject> onSpawned)
		{
			if (string.IsNullOrEmpty(bundle) || string.IsNullOrEmpty(prefab))
			{
				if (onSpawned != null)
				{
					onSpawned(null);
				}
				return;
			}
			if (CoroutineManager.instance == null)
			{
				if (onSpawned != null)
				{
					onSpawned(null);
				}
				return;
			}
			CoroutineManager.instance.StartCoroutine(LocalAssets.SpawnRoutine(bundle, prefab, parent, localPosition, localEuler, localScale, false, Vector3.zero, Vector3.zero, onSpawned));
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x0002ED9C File Offset: 0x0002CF9C
		public static void SpawnWorld(string bundle, string prefab, Vector3 position, Vector3 euler, Vector3 scale, Action<GameObject> onSpawned)
		{
			if (string.IsNullOrEmpty(bundle) || string.IsNullOrEmpty(prefab))
			{
				if (onSpawned != null)
				{
					onSpawned(null);
				}
				return;
			}
			if (CoroutineManager.instance == null)
			{
				if (onSpawned != null)
				{
					onSpawned(null);
				}
				return;
			}
			CoroutineManager.instance.StartCoroutine(LocalAssets.SpawnRoutine(bundle, prefab, null, position, euler, scale, true, position, euler, onSpawned));
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0002EDFC File Offset: 0x0002CFFC
		private static IEnumerator SpawnRoutine(string bundle, string prefab, Func<Transform> parent, Vector3 localPosition, Vector3 localEuler, Vector3 localScale, bool world, Vector3 worldPosition, Vector3 worldEuler, Action<GameObject> onSpawned)
		{
			LocalAssets.<SpawnRoutine>d__7 <SpawnRoutine>d__ = new LocalAssets.<SpawnRoutine>d__7(0);
			<SpawnRoutine>d__.bundle = bundle;
			<SpawnRoutine>d__.prefab = prefab;
			<SpawnRoutine>d__.parent = parent;
			<SpawnRoutine>d__.localPosition = localPosition;
			<SpawnRoutine>d__.localEuler = localEuler;
			<SpawnRoutine>d__.localScale = localScale;
			<SpawnRoutine>d__.world = world;
			<SpawnRoutine>d__.worldPosition = worldPosition;
			<SpawnRoutine>d__.worldEuler = worldEuler;
			<SpawnRoutine>d__.onSpawned = onSpawned;
			return <SpawnRoutine>d__;
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x0002EE5C File Offset: 0x0002D05C
		private static GameObject LoadPrefab(AssetBundle bundle, string name)
		{
			GameObject gameObject = bundle.LoadAsset<GameObject>(name);
			if (gameObject != null)
			{
				return gameObject;
			}
			string value = "/" + name.ToLowerInvariant() + ".prefab";
			foreach (string text in bundle.GetAllAssetNames())
			{
				if (text.EndsWith(value, StringComparison.OrdinalIgnoreCase))
				{
					return bundle.LoadAsset<GameObject>(text);
				}
			}
			return null;
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x0002EEC4 File Offset: 0x0002D0C4
		private static void ConfigureAnimators(GameObject instance)
		{
			foreach (Animator animator in instance.GetComponentsInChildren<Animator>(true))
			{
				animator.enabled = true;
				animator.applyRootMotion = false;
				animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
				if (!(animator.runtimeAnimatorController == null))
				{
					try
					{
						animator.Rebind();
						animator.Play(0, 0, 0f);
						animator.Update(0f);
					}
					catch
					{
					}
				}
			}
			foreach (Animation animation in instance.GetComponentsInChildren<Animation>(true))
			{
				animation.enabled = true;
				if (!(animation.clip == null))
				{
					try
					{
						animation.Play();
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0002EF90 File Offset: 0x0002D190
		public static void SetVideo(GameObject instance, string path, string url)
		{
			if (instance == null || string.IsNullOrEmpty(url))
			{
				return;
			}
			Transform transform = instance.transform;
			if (!string.IsNullOrEmpty(path))
			{
				Transform transform2 = instance.transform.Find(path);
				if (transform2 != null)
				{
					transform = transform2;
				}
			}
			VideoPlayer videoPlayer = transform.GetComponent<VideoPlayer>() ?? transform.GetComponentInChildren<VideoPlayer>(true);
			if (videoPlayer == null)
			{
				LogManager.LogError("[LocalAssets] No VideoPlayer found at '" + path + "'.");
				return;
			}
			try
			{
				videoPlayer.url = url;
				videoPlayer.playOnAwake = true;
				videoPlayer.isLooping = true;
				videoPlayer.Play();
			}
			catch (Exception ex)
			{
				LogManager.LogError("[LocalAssets] Video playback failed: " + ex.Message);
			}
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0002F050 File Offset: 0x0002D250
		public static void PlayAnimation(GameObject instance, string state)
		{
			if (instance == null || string.IsNullOrEmpty(state))
			{
				return;
			}
			Animator componentInChildren = instance.GetComponentInChildren<Animator>(true);
			if (componentInChildren == null)
			{
				return;
			}
			try
			{
				componentInChildren.Play(state);
			}
			catch
			{
			}
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0002F0A0 File Offset: 0x0002D2A0
		public static void Destroy(GameObject instance)
		{
			if (instance != null)
			{
				Object.Destroy(instance);
			}
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x0002F0B4 File Offset: 0x0002D2B4
		public static void UnloadAll()
		{
			foreach (KeyValuePair<string, AssetBundle> keyValuePair in LocalAssets.bundles)
			{
				if (keyValuePair.Value != null)
				{
					keyValuePair.Value.Unload(true);
				}
			}
			LocalAssets.bundles.Clear();
			LocalAssets.loaded.Clear();
		}

		// Token: 0x04000266 RID: 614
		private static readonly Dictionary<string, AssetBundle> bundles = new Dictionary<string, AssetBundle>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04000267 RID: 615
		private static readonly Dictionary<string, GameObject> loaded = new Dictionary<string, GameObject>(StringComparer.OrdinalIgnoreCase);
	}
}
