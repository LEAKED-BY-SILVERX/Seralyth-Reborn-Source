using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using ExitGames.Client.Photon;
using GorillaLocomotion;
using GorillaNetworking;
using GorillaTag;
using GorillaTagScripts.VirtualStumpCustomMaps;
using Photon.Pun;
using Photon.Realtime;
using SeralythReborn.Classes.Menu;
using SeralythReborn.Extensions;
using SeralythReborn.Managers;
using SeralythReborn.Menu;
using SeralythReborn.Patches.Menu;
using SeralythReborn.Utilities;
using Sotion.ConsoleSdk;
using TMPro;
using UnityEngine;

namespace SeralythReborn.Mods
{
	// Token: 0x0200009E RID: 158
	public static class Experimental
	{
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x000150F5 File Offset: 0x000132F5
		public static string ConcertVideoLabel
		{
			get
			{
				return "Concert Video: " + Experimental.ConcertVideoNames[Experimental.concertVideoIndex];
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x0001510C File Offset: 0x0001330C
		public static string VideoPlayerLabel
		{
			get
			{
				return "Video Player Video: " + Experimental.VideoNames[Experimental.videoIndex];
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x00015123 File Offset: 0x00013323
		public static string FlashEffectLabel
		{
			get
			{
				return "Flash Effect: " + Experimental.FlashEffectNames[Experimental.flashEffectIndex];
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x0001513A File Offset: 0x0001333A
		public static string CurrentVideoUrl
		{
			get
			{
				return Experimental.VideoUrls[Experimental.videoIndex];
			}
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00015147 File Offset: 0x00013347
		public static void ChangeConcertVideo()
		{
			Experimental.concertVideoIndex = (Experimental.concertVideoIndex + 1) % Experimental.ConcertVideoNames.Length;
			Experimental.SetSelectorLabel("Concert Video: ", Experimental.ConcertVideoLabel);
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0001516C File Offset: 0x0001336C
		public static void ChangeConcertVideoBack()
		{
			Experimental.concertVideoIndex--;
			if (Experimental.concertVideoIndex < 0)
			{
				Experimental.concertVideoIndex = Experimental.ConcertVideoNames.Length - 1;
			}
			Experimental.SetSelectorLabel("Concert Video: ", Experimental.ConcertVideoLabel);
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0001519F File Offset: 0x0001339F
		public static void ChangeVideo()
		{
			Experimental.videoIndex = (Experimental.videoIndex + 1) % Experimental.VideoNames.Length;
			Experimental.SetSelectorLabel("Video Player Video: ", Experimental.VideoPlayerLabel);
		}

		// Token: 0x060002ED RID: 749 RVA: 0x000151C4 File Offset: 0x000133C4
		public static void ChangeVideoBack()
		{
			Experimental.videoIndex--;
			if (Experimental.videoIndex < 0)
			{
				Experimental.videoIndex = Experimental.VideoNames.Length - 1;
			}
			Experimental.SetSelectorLabel("Video Player Video: ", Experimental.VideoPlayerLabel);
		}

		// Token: 0x060002EE RID: 750 RVA: 0x000151F7 File Offset: 0x000133F7
		public static void ChangeFlashEffect()
		{
			Experimental.flashEffectIndex = (Experimental.flashEffectIndex + 1) % Experimental.FlashEffectNames.Length;
			Experimental.SetSelectorLabel("Flash Effect: ", Experimental.FlashEffectLabel);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0001521C File Offset: 0x0001341C
		public static void ChangeFlashEffectBack()
		{
			Experimental.flashEffectIndex--;
			if (Experimental.flashEffectIndex < 0)
			{
				Experimental.flashEffectIndex = Experimental.FlashEffectNames.Length - 1;
			}
			Experimental.SetSelectorLabel("Flash Effect: ", Experimental.FlashEffectLabel);
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00015250 File Offset: 0x00013450
		private static void SetSelectorLabel(string buttonText, string label)
		{
			ButtonInfo index = Buttons.GetIndex(buttonText);
			if (index != null)
			{
				index.overlapText = label;
			}
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00015270 File Offset: 0x00013470
		private static void EnsureCleanupHook()
		{
			if (Experimental.cleanupHooked || NetworkSystem.Instance == null)
			{
				return;
			}
			NetworkSystem instance = NetworkSystem.Instance;
			DelegateListProcessorPlusMinus<DelegateListProcessor, Action> onReturnedToSinglePlayer = instance.OnReturnedToSinglePlayer;
			Action right;
			if ((right = Experimental.<>O.<0>__CleanupAllLocalProps) == null)
			{
				right = (Experimental.<>O.<0>__CleanupAllLocalProps = new Action(Experimental.CleanupAllLocalProps));
			}
			instance.OnReturnedToSinglePlayer = onReturnedToSinglePlayer + right;
			Experimental.cleanupHooked = true;
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x000152C8 File Offset: 0x000134C8
		private static void CleanupAllLocalProps()
		{
			NetworkedAssets.ClearAllLocal();
			foreach (KeyValuePair<string, Experimental.LocalPropState> keyValuePair in Experimental.localProps)
			{
				keyValuePair.Value.Cancelled = true;
				keyValuePair.Value.Loading = false;
				LocalAssets.Destroy(keyValuePair.Value.Instance);
				keyValuePair.Value.Instance = null;
			}
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x00015350 File Offset: 0x00013550
		private static void EnableProp(string key, string bundle, string prefab, int anchor, Vector3 position, Vector3 euler, Vector3 scale, Action<GameObject> configure = null, string videoPath = null, string videoUrl = null)
		{
			if (!NetworkedAssets.IsAdmin)
			{
				return;
			}
			Experimental.LocalPropState state;
			if (!Experimental.localProps.TryGetValue(key, out state))
			{
				state = new Experimental.LocalPropState();
				Experimental.localProps[key] = state;
			}
			if (state.Instance != null || state.Loading)
			{
				return;
			}
			state.Loading = true;
			state.Cancelled = false;
			Experimental.EnsureCleanupHook();
			Action<GameObject> onSpawned = delegate(GameObject instance)
			{
				state.Loading = false;
				if (state.Cancelled)
				{
					LocalAssets.Destroy(instance);
					return;
				}
				state.Instance = instance;
				if (instance == null)
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> Could not load the local asset <b>" + prefab + "</b>.", 5000, true);
					return;
				}
				try
				{
					Action<GameObject> configure2 = configure;
					if (configure2 != null)
					{
						configure2(instance);
					}
				}
				catch (Exception ex)
				{
					LogManager.LogError("[ConsoleAssets] Configure " + key + " failed: " + ex.Message);
				}
				NetworkedAssets.BroadcastAnchored(key, bundle, prefab, anchor, position, euler, scale, videoPath, videoUrl);
			};
			LocalAssets.Spawn(bundle, prefab, () => LocalAssets.Anchor(anchor), position, euler, scale, onSpawned);
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0001546C File Offset: 0x0001366C
		private static void EnableWorldProp(string key, string bundle, string prefab, Vector3 position, Vector3 euler, Vector3 scale, Action<GameObject> configure = null, string videoPath = null, string videoUrl = null)
		{
			if (!NetworkedAssets.IsAdmin)
			{
				return;
			}
			Experimental.LocalPropState state;
			if (!Experimental.localProps.TryGetValue(key, out state))
			{
				state = new Experimental.LocalPropState();
				Experimental.localProps[key] = state;
			}
			if (state.Instance != null || state.Loading)
			{
				return;
			}
			state.Loading = true;
			state.Cancelled = false;
			Experimental.EnsureCleanupHook();
			Action<GameObject> onSpawned = delegate(GameObject instance)
			{
				state.Loading = false;
				if (state.Cancelled)
				{
					LocalAssets.Destroy(instance);
					return;
				}
				state.Instance = instance;
				if (instance == null)
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> Could not load the local asset <b>" + prefab + "</b>.", 5000, true);
					return;
				}
				try
				{
					Action<GameObject> configure2 = configure;
					if (configure2 != null)
					{
						configure2(instance);
					}
				}
				catch (Exception ex)
				{
					LogManager.LogError("[ConsoleAssets] Configure " + key + " failed: " + ex.Message);
				}
				NetworkedAssets.BroadcastWorld(key, bundle, prefab, instance, videoPath, videoUrl);
			};
			LocalAssets.SpawnWorld(bundle, prefab, position, euler, scale, onSpawned);
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00015550 File Offset: 0x00013750
		private static void DisableProp(string key)
		{
			NetworkedAssets.Clear(key);
			Experimental.LocalPropState localPropState;
			if (!Experimental.localProps.TryGetValue(key, out localPropState))
			{
				return;
			}
			localPropState.Cancelled = true;
			localPropState.Loading = false;
			LocalAssets.Destroy(localPropState.Instance);
			localPropState.Instance = null;
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00015593 File Offset: 0x00013793
		private static Vector3 Scaled(float normal, float big)
		{
			return Vector3.one * (Experimental.bigAssetsEnabled ? big : normal);
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x000155AC File Offset: 0x000137AC
		private static Transform LocalHead()
		{
			if (GorillaTagger.Instance != null && GorillaTagger.Instance.headCollider != null)
			{
				return GorillaTagger.Instance.headCollider.transform;
			}
			if (!(VRRig.LocalRig != null))
			{
				return null;
			}
			return VRRig.LocalRig.transform;
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x00015604 File Offset: 0x00013804
		private static Vector3 FrontOfPlayer(float distance, float height = 0f)
		{
			Transform transform = Experimental.LocalHead();
			if (transform == null)
			{
				return new Vector3(0f, 2f + height, 3f);
			}
			Vector3 forward = transform.forward;
			forward.y = 0f;
			if (forward.sqrMagnitude < 0.001f)
			{
				forward = Vector3.forward;
			}
			return transform.position + forward.normalized * distance + Vector3.up * height;
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x00015688 File Offset: 0x00013888
		private static Vector3 RightOfPlayer()
		{
			Transform transform = Experimental.LocalHead();
			if (transform == null)
			{
				return Vector3.right;
			}
			Vector3 forward = transform.forward;
			forward.y = 0f;
			if (forward.sqrMagnitude < 0.001f)
			{
				forward = Vector3.forward;
			}
			return Vector3.Cross(Vector3.up, forward.normalized);
		}

		// Token: 0x060002FA RID: 762 RVA: 0x000156E4 File Offset: 0x000138E4
		private static Vector3 FacePlayer(Vector3 position)
		{
			Transform transform = Experimental.LocalHead();
			if (transform == null)
			{
				return Vector3.zero;
			}
			Vector3 forward = transform.position - position;
			forward.y = 0f;
			if (forward.sqrMagnitude < 0.001f)
			{
				return Vector3.zero;
			}
			return Quaternion.LookRotation(forward).eulerAngles;
		}

		// Token: 0x060002FB RID: 763 RVA: 0x00015741 File Offset: 0x00013941
		public static void BigAssets()
		{
			Experimental.bigAssetsEnabled = true;
		}

		// Token: 0x060002FC RID: 764 RVA: 0x00015749 File Offset: 0x00013949
		public static void NoBigAssets()
		{
			Experimental.bigAssetsEnabled = false;
		}

		// Token: 0x060002FD RID: 765 RVA: 0x00015754 File Offset: 0x00013954
		public static void TSEF()
		{
			Vector3 position = new Vector3(-65f, 2f, -55f);
			Experimental.EnableWorldProp("TSEF", "travis", "travisscott", position, new Vector3(0f, 20f, 0f), Vector3.one * (Experimental.bigAssetsEnabled ? 3.5f : 0.4f), null, null, null);
		}

		// Token: 0x060002FE RID: 766 RVA: 0x000157C0 File Offset: 0x000139C0
		public static void UTSEF()
		{
			Experimental.DisableProp("TSEF");
		}

		// Token: 0x060002FF RID: 767 RVA: 0x000157CC File Offset: 0x000139CC
		public static void RSword()
		{
			Experimental.EnableProp("RSword", "rbsword", "Sword", 2, Vector3.zero, Vector3.zero, Experimental.Scaled(1f, 5f), null, null, null);
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0001580A File Offset: 0x00013A0A
		public static void URSword()
		{
			Experimental.DisableProp("RSword");
		}

		// Token: 0x06000301 RID: 769 RVA: 0x00015818 File Offset: 0x00013A18
		public static void MySword()
		{
			Experimental.EnableProp("MySword", "console.main1", "Sword", 2, Vector3.zero, Vector3.zero, Experimental.Scaled(1f, 5f), null, null, null);
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00015856 File Offset: 0x00013A56
		public static void UMySword()
		{
			Experimental.DisableProp("MySword");
		}

		// Token: 0x06000303 RID: 771 RVA: 0x00015864 File Offset: 0x00013A64
		public static void DiamondSword()
		{
			Experimental.EnableProp("DiamondSword", "effects", "diamondsword", 2, Vector3.zero, Vector3.zero, Vector3.one, null, null, null);
		}

		// Token: 0x06000304 RID: 772 RVA: 0x00015898 File Offset: 0x00013A98
		public static void UDiamondSword()
		{
			Experimental.DisableProp("DiamondSword");
		}

		// Token: 0x06000305 RID: 773 RVA: 0x000158A4 File Offset: 0x00013AA4
		public static void HamburgerSword()
		{
			Experimental.EnableProp("HamburgerSword", "consolehamburburassets", "Sword", 2, new Vector3(0.1f, 0.1f, 0.2f), new Vector3(0f, 90f, 90f), Vector3.one * 0.1f, null, null, null);
		}

		// Token: 0x06000306 RID: 774 RVA: 0x00015900 File Offset: 0x00013B00
		public static void UHamburgerSword()
		{
			Experimental.DisableProp("HamburgerSword");
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0001590C File Offset: 0x00013B0C
		public static void Axe()
		{
			Experimental.EnableProp("Axe", "consolehamburburassets", "Axe", 2, new Vector3(0.05f, 0.03f, 0f), new Vector3(0f, 0f, 90f), Experimental.Scaled(1f, 5f), null, null, null);
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00015968 File Offset: 0x00013B68
		public static void UAxe()
		{
			Experimental.DisableProp("Axe");
		}

		// Token: 0x06000309 RID: 777 RVA: 0x00015974 File Offset: 0x00013B74
		public static void Karambit()
		{
			Experimental.EnableProp("Karambit", "karambit", "karambit", 2, new Vector3(0.045f, 0.065f, 0f), new Vector3(270f, 60f, 0f), Vector3.one, null, null, null);
		}

		// Token: 0x0600030A RID: 778 RVA: 0x000159C6 File Offset: 0x00013BC6
		public static void UKarambit()
		{
			Experimental.DisableProp("Karambit");
		}

		// Token: 0x0600030B RID: 779 RVA: 0x000159D4 File Offset: 0x00013BD4
		public static void BanHammer()
		{
			Experimental.EnableProp("BanHammer", "banhammer", "BanHammer", 2, Vector3.zero, Vector3.zero, Experimental.Scaled(1f, 5f), null, null, null);
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00015A12 File Offset: 0x00013C12
		public static void UBanHammer()
		{
			Experimental.DisableProp("BanHammer");
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00015A20 File Offset: 0x00013C20
		public static void BTools()
		{
			Experimental.EnableProp("BTools", "btools", "Btools", 2, Vector3.zero, Vector3.zero, Vector3.one, null, null, null);
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00015A54 File Offset: 0x00013C54
		public static void UBTools()
		{
			Experimental.DisableProp("BTools");
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00015A60 File Offset: 0x00013C60
		public static void Pistol()
		{
			Experimental.EnableProp("Pistol", "console.main1", "Pistol", 2, Vector3.zero, Vector3.zero, Experimental.Scaled(1f, 5f), delegate(GameObject instance)
			{
				if (instance != null && instance.GetComponent<ConsolePistolAnimator>() == null)
				{
					instance.AddComponent<ConsolePistolAnimator>();
				}
			}, null, null);
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00015ABC File Offset: 0x00013CBC
		public static void UPistol()
		{
			Experimental.DisableProp("Pistol");
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00015AC8 File Offset: 0x00013CC8
		public static void PhysicsGun()
		{
			Experimental.EnableProp("PhysicsGun", "console.main1", "PhysicsGun", 2, Vector3.zero, Vector3.zero, Experimental.Scaled(1f, 5f), null, null, null);
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00015B06 File Offset: 0x00013D06
		public static void UPhysicsGun()
		{
			Experimental.DisableProp("PhysicsGun");
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00015B14 File Offset: 0x00013D14
		public static void JailGun()
		{
			Vector3 position = Experimental.FrontOfPlayer(3f, 0f);
			Experimental.EnableWorldProp("JailGun", "jailcell", "jail", position, new Vector3(0f, Experimental.FacePlayer(position).y, 0f), Vector3.one, null, null, null);
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00015B68 File Offset: 0x00013D68
		public static void UJailGun()
		{
			Experimental.DisableProp("JailGun");
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00015B74 File Offset: 0x00013D74
		public static void RatGun()
		{
			Experimental.EnableProp("RatGun", "consolehamburburassets", "rat", 0, new Vector3(0f, 0f, 0.5f), new Vector3(0f, 180f, 0f), Vector3.one, null, null, null);
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00015BC6 File Offset: 0x00013DC6
		public static void URatGun()
		{
			Experimental.DisableProp("RatGun");
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00015BD4 File Offset: 0x00013DD4
		public static void NoliStar()
		{
			Experimental.EnableProp("NoliStar", "console.main1", "Star", 2, Vector3.zero, Vector3.zero, Vector3.one, null, null, null);
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00015C08 File Offset: 0x00013E08
		public static void UNoliStar()
		{
			Experimental.DisableProp("NoliStar");
		}

		// Token: 0x06000319 RID: 793 RVA: 0x00015C14 File Offset: 0x00013E14
		public static void TwerkingCarti()
		{
			Vector3 position = new Vector3(-76f, 1.7f, -80f);
			Experimental.EnableWorldProp("TwerkingCarti", "consolehamburburassets", "carti", position, new Vector3(0f, 40f, 0f), Vector3.one * (Experimental.bigAssetsEnabled ? 10f : 5f), null, null, null);
		}

		// Token: 0x0600031A RID: 794 RVA: 0x00015C80 File Offset: 0x00013E80
		public static void NoCarti()
		{
			Experimental.DisableProp("TwerkingCarti");
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00015C8C File Offset: 0x00013E8C
		public static void Shrek()
		{
			Vector3 position = new Vector3(-76f, 1.7f, -80f);
			Experimental.EnableWorldProp("Shrek", "consolehamburburassets", "shrek", position, new Vector3(0f, 40f, 0f), Vector3.one * 5f, null, null, null);
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00015CEA File Offset: 0x00013EEA
		public static void UShrek()
		{
			Experimental.DisableProp("Shrek");
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00015CF8 File Offset: 0x00013EF8
		public static void Concert()
		{
			GameObject gameObject = GameObject.Find("Environment Objects/LocalObjects_Prefab/Forest");
			bool flag = gameObject != null && gameObject.activeInHierarchy;
			Vector3 position = flag ? new Vector3(-27f, 2.4f, -49.9f) : new Vector3(-28.4873f, 15.5272f, -117.8634f);
			Vector3 euler = flag ? new Vector3(0f, 250f, 0f) : new Vector3(0f, 300f, 0f);
			Vector3 scale = Vector3.one * (flag ? 0.5f : 0.8f);
			Experimental.EnableWorldProp("Concert", "concert", "concert", position, euler, scale, delegate(GameObject instance)
			{
				Transform transform = instance.transform.Find("stage/Targetphoto");
				if (transform != null)
				{
					Object.Destroy(transform.gameObject);
				}
			}, null, null);
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00015DCA File Offset: 0x00013FCA
		public static void UConcert()
		{
			Experimental.DisableProp("Concert");
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00015DD8 File Offset: 0x00013FD8
		public static void DonationNuke()
		{
			Vector3 position = new Vector3(-64.16f, 2.99f, -82.07f);
			Experimental.EnableWorldProp("DonationNuke", "donationnuke", "plsdonatenuke", position, Vector3.zero, Vector3.one, null, null, null);
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00015E1D File Offset: 0x0001401D
		public static void UDonationNuke()
		{
			Experimental.DisableProp("DonationNuke");
		}

		// Token: 0x06000321 RID: 801 RVA: 0x00015E2C File Offset: 0x0001402C
		public static void Nuke()
		{
			Vector3 position = Experimental.FrontOfPlayer(2f, 30f);
			Experimental.EnableWorldProp("Nuke", "consolehamburburassets", "nuke", position, Vector3.zero, Vector3.one * 25f, delegate(GameObject instance)
			{
				if (CoroutineManager.instance != null)
				{
					CoroutineManager.instance.StartCoroutine(Experimental.NukeFall(instance));
				}
			}, null, null);
		}

		// Token: 0x06000322 RID: 802 RVA: 0x00015E93 File Offset: 0x00014093
		public static void UNuke()
		{
			Experimental.DisableProp("Nuke");
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00015E9F File Offset: 0x0001409F
		private static IEnumerator NukeFall(GameObject nuke)
		{
			Experimental.<NukeFall>d__76 <NukeFall>d__ = new Experimental.<NukeFall>d__76(0);
			<NukeFall>d__.nuke = nuke;
			return <NukeFall>d__;
		}

		// Token: 0x06000324 RID: 804 RVA: 0x00015EB0 File Offset: 0x000140B0
		public static void CherryBomb()
		{
			GorillaTagger instance2 = GorillaTagger.Instance;
			Transform transform;
			if (instance2 == null)
			{
				transform = null;
			}
			else
			{
				CapsuleCollider bodyCollider = instance2.bodyCollider;
				transform = ((bodyCollider != null) ? bodyCollider.transform : null);
			}
			Transform transform2 = transform;
			Vector3 position = (transform2 != null) ? (transform2.position + Vector3.up * 9.5f - transform2.forward * 0.25f) : Experimental.FrontOfPlayer(0f, 9.5f);
			Experimental.EnableWorldProp("CherryBomb", "cherrybomb", "beam", position, Vector3.zero, Vector3.one, delegate(GameObject instance)
			{
				if (CoroutineManager.instance != null)
				{
					CoroutineManager.instance.StartCoroutine(Experimental.CherryBombShow(instance));
				}
			}, null, null);
		}

		// Token: 0x06000325 RID: 805 RVA: 0x00015F65 File Offset: 0x00014165
		public static void UCherryBomb()
		{
			Experimental.DisableProp("CherryBomb");
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00015F71 File Offset: 0x00014171
		private static IEnumerator CherryBombShow(GameObject beam)
		{
			Experimental.<CherryBombShow>d__79 <CherryBombShow>d__ = new Experimental.<CherryBombShow>d__79(0);
			<CherryBombShow>d__.beam = beam;
			return <CherryBombShow>d__;
		}

		// Token: 0x06000327 RID: 807 RVA: 0x00015F80 File Offset: 0x00014180
		public static void TvSofa()
		{
			Vector3 position = new Vector3(-57.1f, 5.6f, -37f);
			Vector3 position2 = new Vector3(-51.8f, 4.2f, -37.4f);
			Experimental.EnableWorldProp("TvSofa_TV", "consolehamburburassets", "TV", position, new Vector3(270f, 0f, 0f), Vector3.one, delegate(GameObject instance)
			{
				LocalAssets.SetVideo(instance, "VideoPlayer", Experimental.CurrentVideoUrl);
			}, "VideoPlayer", Experimental.CurrentVideoUrl);
			Experimental.EnableWorldProp("TvSofa_Sofa", "consolehamburburassets", "sofa", position2, new Vector3(270f, 270f, 0f), Vector3.one, null, null, null);
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00016041 File Offset: 0x00014241
		public static void UTvSofa()
		{
			Experimental.DisableProp("TvSofa_TV");
			Experimental.DisableProp("TvSofa_Sofa");
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00016058 File Offset: 0x00014258
		public static void Arena()
		{
			Vector3 position = new Vector3(486f, 53f, 500f);
			Experimental.EnableWorldProp("Arena", "console.main1", "VideoPlayer", position, new Vector3(0f, 90f, 0f), Vector3.one * 0.6f, delegate(GameObject instance)
			{
				LocalAssets.SetVideo(instance, "Video", Experimental.VideoUrls[2]);
			}, "Video", Experimental.VideoUrls[2]);
		}

		// Token: 0x0600032A RID: 810 RVA: 0x000160DE File Offset: 0x000142DE
		public static void UArena()
		{
			Experimental.DisableProp("Arena");
		}

		// Token: 0x0600032B RID: 811 RVA: 0x000160EC File Offset: 0x000142EC
		public static void Heaven()
		{
			GorillaTagger instance = GorillaTagger.Instance;
			Transform transform;
			if (instance == null)
			{
				transform = null;
			}
			else
			{
				CapsuleCollider bodyCollider = instance.bodyCollider;
				transform = ((bodyCollider != null) ? bodyCollider.transform : null);
			}
			Transform transform2 = transform;
			Vector3 position = (transform2 != null) ? (transform2.position + Vector3.up * 9.5f - transform2.forward * 0.25f) : Experimental.FrontOfPlayer(0f, 9.5f);
			Experimental.EnableWorldProp("Heaven_Beam", "heaven", "beamv2", position, Vector3.zero, Vector3.one, null, null, null);
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00016183 File Offset: 0x00014383
		public static void destroyHeaven()
		{
			Experimental.DisableProp("Heaven_Beam");
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00016190 File Offset: 0x00014390
		public static void ScaryLarry()
		{
			Vector3 position = Experimental.FrontOfPlayer(4f, 0f);
			Experimental.EnableWorldProp("ScaryLarry", "scarylarry", "yes", position, Experimental.FacePlayer(position), Vector3.one, null, null, null);
		}

		// Token: 0x0600032E RID: 814 RVA: 0x000161D0 File Offset: 0x000143D0
		public static void UScaryLarry()
		{
			Experimental.DisableProp("ScaryLarry");
		}

		// Token: 0x0600032F RID: 815 RVA: 0x000161DC File Offset: 0x000143DC
		public static void IndustrysGoonenger()
		{
			Experimental.EnableProp("IndustrysGoonenger", "industrysravenger", "Claws", 3, Vector3.zero, Vector3.zero, Vector3.one, null, null, null);
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00016210 File Offset: 0x00014410
		public static void NoIndustrysGoonenger()
		{
			Experimental.DisableProp("IndustrysGoonenger");
		}

		// Token: 0x06000331 RID: 817 RVA: 0x0001621C File Offset: 0x0001441C
		public static void Basketball()
		{
			Experimental.EnableProp("Basketball", "basketball", "Basketball", 2, Vector3.zero, Vector3.zero, Vector3.one, null, null, null);
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00016250 File Offset: 0x00014450
		public static void UBasketball()
		{
			Experimental.DisableProp("Basketball");
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0001625C File Offset: 0x0001445C
		public static void VideoPlayer()
		{
			Experimental.EnableProp("VideoPlayer", "console.main1", "VideoPlayer", 1, new Vector3(0f, 0.04f, 0.12f), Vector3.zero, Vector3.one * 0.05f, delegate(GameObject instance)
			{
				LocalAssets.SetVideo(instance, "Video", Experimental.CurrentVideoUrl);
			}, "Video", Experimental.CurrentVideoUrl);
		}

		// Token: 0x06000334 RID: 820 RVA: 0x000162CF File Offset: 0x000144CF
		public static void UVideoPlayer()
		{
			Experimental.DisableProp("VideoPlayer");
		}

		// Token: 0x06000335 RID: 821 RVA: 0x000162DC File Offset: 0x000144DC
		public static void SamsungPhone()
		{
			Experimental.EnableProp("SamsungPhone", "consolehamburburassets", "samsungphone", 1, new Vector3(-0.075f, 0.1f, 0f), new Vector3(80f, 90f, 180f), Vector3.one * (Experimental.bigAssetsEnabled ? 1.5f : 0.3f), delegate(GameObject instance)
			{
				LocalAssets.SetVideo(instance, "VideoPlayer", Experimental.CurrentVideoUrl);
			}, "VideoPlayer", Experimental.CurrentVideoUrl);
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0001636C File Offset: 0x0001456C
		public static void USamsungPhone()
		{
			Experimental.DisableProp("SamsungPhone");
		}

		// Token: 0x06000337 RID: 823 RVA: 0x00016378 File Offset: 0x00014578
		public static void IPhone()
		{
			Experimental.EnableProp("IPhone", "iphone", "iPhone", 1, Vector3.zero, Vector3.zero, Experimental.Scaled(1f, 5f), delegate(GameObject instance)
			{
				LocalAssets.SetVideo(instance, "Model/Video", Experimental.CurrentVideoUrl);
			}, "Model/Video", Experimental.CurrentVideoUrl);
		}

		// Token: 0x06000338 RID: 824 RVA: 0x000163DC File Offset: 0x000145DC
		public static void UIPhone()
		{
			Experimental.DisableProp("IPhone");
		}

		// Token: 0x06000339 RID: 825 RVA: 0x000163E8 File Offset: 0x000145E8
		public static void ModMenu()
		{
			Experimental.EnableProp("ModMenu", "clickbaitmenu", "Mod Menu", 1, new Vector3(-0.09f, 0.125f, 0f), new Vector3(0f, 110f, 80f), Vector3.one, null, null, null);
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0001643A File Offset: 0x0001463A
		public static void UModMenu()
		{
			Experimental.DisableProp("ModMenu");
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00016448 File Offset: 0x00014648
		public static void Boombox()
		{
			Experimental.EnableProp("Boombox", "console.main1", "Boombox", 1, new Vector3(0f, 0f, 0.15f), new Vector3(0f, 90f, 90f), Vector3.one, null, null, null);
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0001649A File Offset: 0x0001469A
		public static void UBoombox()
		{
			Experimental.DisableProp("Boombox");
		}

		// Token: 0x0600033D RID: 829 RVA: 0x000164A8 File Offset: 0x000146A8
		public static void ImageRenderer()
		{
			GorillaTagger instance = GorillaTagger.Instance;
			Transform transform;
			if (instance == null)
			{
				transform = null;
			}
			else
			{
				CapsuleCollider bodyCollider = instance.bodyCollider;
				transform = ((bodyCollider != null) ? bodyCollider.transform : null);
			}
			Transform transform2 = transform;
			Vector3 position = (transform2 != null) ? (transform2.position + transform2.forward * 3f) : Experimental.FrontOfPlayer(3f, 0f);
			Vector3 euler = (transform2 != null) ? (transform2.rotation * Quaternion.Euler(0f, 180f, 0f)).eulerAngles : Experimental.FacePlayer(position);
			Experimental.EnableWorldProp("ImageRenderer", "console.main1", "imagerenderer", position, euler, Vector3.one * 0.3f, null, null, null);
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0001656A File Offset: 0x0001476A
		public static void DestroyImageRenderer()
		{
			Experimental.DisableProp("ImageRenderer");
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00016578 File Offset: 0x00014778
		public static void FlashEffects()
		{
			string prefab = Experimental.FlashEffectNames[Experimental.flashEffectIndex];
			Experimental.EnableProp("FlashEffects", "flasheffects", prefab, 3, Vector3.zero, Vector3.zero, Vector3.one, null, null, null);
		}

		// Token: 0x06000340 RID: 832 RVA: 0x000165B4 File Offset: 0x000147B4
		public static void UFlashEffects()
		{
			Experimental.DisableProp("FlashEffects");
		}

		// Token: 0x06000341 RID: 833 RVA: 0x000165C0 File Offset: 0x000147C0
		public static void Cheezburger()
		{
			Experimental.EnableProp("Cheezburger", "effects", "rblxcheezburger", 2, Vector3.zero, Vector3.zero, Vector3.one, null, null, null);
		}

		// Token: 0x06000342 RID: 834 RVA: 0x000165F4 File Offset: 0x000147F4
		public static void UCheezburger()
		{
			Experimental.DisableProp("Cheezburger");
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00016600 File Offset: 0x00014800
		public static void WiiRemote()
		{
			Experimental.EnableProp("WiiRemote", "consolehamburburassets", "wiiremote", 2, new Vector3(0.075f, 0.1f, 0.075f), new Vector3(80f, 5f, 0f), Vector3.one * 150f, null, null, null);
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0001665C File Offset: 0x0001485C
		public static void UWiiRemote()
		{
			Experimental.DisableProp("WiiRemote");
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00016668 File Offset: 0x00014868
		public static void McTorch()
		{
			Experimental.EnableProp("McTorch", "effects", "mctorch", 2, new Vector3(0f, 0.05f, 0f), Vector3.zero, Vector3.one, null, null, null);
		}

		// Token: 0x06000346 RID: 838 RVA: 0x000166AB File Offset: 0x000148AB
		public static void DestroyMcTorch()
		{
			Experimental.DisableProp("McTorch");
		}

		// Token: 0x06000347 RID: 839 RVA: 0x000166B8 File Offset: 0x000148B8
		public static void CoinFlip()
		{
			Experimental.EnableProp("CoinFlip", "console.main1", "Coin", 2, Vector3.zero, Vector3.zero, Vector3.one, null, null, null);
		}

		// Token: 0x06000348 RID: 840 RVA: 0x000166EC File Offset: 0x000148EC
		public static void UCoinFlip()
		{
			Experimental.DisableProp("CoinFlip");
		}

		// Token: 0x06000349 RID: 841 RVA: 0x000166F8 File Offset: 0x000148F8
		private static void ApplyFog(Color color, float density)
		{
			if (!Experimental.fogSaved)
			{
				Experimental.fogPreviousEnabled = RenderSettings.fog;
				Experimental.fogPreviousColor = RenderSettings.fogColor;
				Experimental.fogPreviousDensity = RenderSettings.fogDensity;
				Experimental.fogPreviousMode = RenderSettings.fogMode;
				Experimental.fogSaved = true;
			}
			RenderSettings.fog = true;
			RenderSettings.fogColor = color;
			RenderSettings.fogMode = FogMode.ExponentialSquared;
			RenderSettings.fogDensity = density;
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00016752 File Offset: 0x00014952
		private static void RestoreFog()
		{
			if (!Experimental.fogSaved)
			{
				return;
			}
			RenderSettings.fog = Experimental.fogPreviousEnabled;
			RenderSettings.fogColor = Experimental.fogPreviousColor;
			RenderSettings.fogDensity = Experimental.fogPreviousDensity;
			RenderSettings.fogMode = Experimental.fogPreviousMode;
			Experimental.fogSaved = false;
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0001678A File Offset: 0x0001498A
		public static void Fog()
		{
			Experimental.ApplyFog(Color.white, 0.6f);
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0001679B File Offset: 0x0001499B
		public static void UFog()
		{
			Experimental.RestoreFog();
		}

		// Token: 0x0600034D RID: 845 RVA: 0x000167A2 File Offset: 0x000149A2
		public static void DarkFog()
		{
			Experimental.ApplyFog(Color.black, 0.9f);
		}

		// Token: 0x0600034E RID: 846 RVA: 0x000167B3 File Offset: 0x000149B3
		public static void UDarkFog()
		{
			Experimental.RestoreFog();
		}

		// Token: 0x0600034F RID: 847 RVA: 0x000167BC File Offset: 0x000149BC
		public static void FixDuplicateButtons()
		{
			int num = 0;
			List<string> list = new List<string>();
			foreach (ButtonInfo[] array in Buttons.buttons)
			{
				foreach (ButtonInfo buttonInfo in array)
				{
					if (list.Contains(buttonInfo.buttonText))
					{
						string overlapText = buttonInfo.overlapText ?? buttonInfo.buttonText;
						buttonInfo.overlapText = overlapText;
						ButtonInfo buttonInfo2 = buttonInfo;
						buttonInfo2.buttonText += "X";
						num++;
					}
					list.Add(buttonInfo.buttonText);
				}
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Successfully fixed " + num.ToString() + " broken buttons.", -1, true);
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00016878 File Offset: 0x00014A78
		public static void BetterFPSBoost()
		{
			foreach (Renderer renderer in Resources.FindObjectsOfTypeAll<Renderer>())
			{
				try
				{
					if (renderer.material.shader.name == "GorillaTag/UberShader")
					{
						Experimental.oldMats.Add(renderer, renderer.material);
						Material material = new Material(Shader.Find("GorillaTag/UberShader"))
						{
							color = renderer.material.color
						};
						renderer.material = material;
					}
				}
				catch (Exception ex)
				{
					LogManager.LogError(string.Format("mat error {1} - {0}", ex.Message, ex.StackTrace));
				}
			}
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0001692C File Offset: 0x00014B2C
		public static void DisableBetterFPSBoost()
		{
			foreach (KeyValuePair<Renderer, Material> keyValuePair in Experimental.oldMats)
			{
				keyValuePair.Key.material = keyValuePair.Value;
			}
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0001698C File Offset: 0x00014B8C
		public static void OnlySerializeNecessary()
		{
			SerializePatch.OverrideSerialization = delegate()
			{
				Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), null, 0, 0f);
				return false;
			};
		}

		// Token: 0x06000353 RID: 851 RVA: 0x000169B4 File Offset: 0x00014BB4
		public static void DumpSoundData()
		{
			string text = "Handtap Sound Data\n(from GorillaLocomotion.GTPlayer.Instance.materialData)";
			int num = 0;
			foreach (GTPlayer.MaterialData materialData in GTPlayer.Instance.materialData)
			{
				try
				{
					text += "\n====================================\n";
					text = string.Concat(new string[]
					{
						text,
						num.ToString(),
						" ; ",
						materialData.matName,
						" ; ",
						materialData.slidePercent.ToString(),
						"% ; ",
						(materialData.audio == null) ? "none" : materialData.audio.name
					});
				}
				catch
				{
					LogManager.Log("Failed to log sound");
				}
				num++;
			}
			text += "\n====================================\n";
			text += "Text file generated with Seralyth Reborn";
			string text2 = "SeralythReborn/SoundData.txt";
			File.WriteAllText(text2, text);
			Process.Start(FileUtilities.GetGamePath() + "/" + text2);
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00016AEC File Offset: 0x00014CEC
		public static void DumpCosmeticData()
		{
			string text = "Cosmetic Data\n(from CosmeticsController.instance.allCosmetics)";
			foreach (CosmeticsController.CosmeticItem cosmeticItem in CosmeticsController.instance.allCosmetics)
			{
				try
				{
					text += "\n====================================\n";
					text = string.Concat(new string[]
					{
						text,
						cosmeticItem.itemName,
						" ; ",
						cosmeticItem.displayName,
						" (override ",
						cosmeticItem.overrideDisplayName,
						") ; ",
						cosmeticItem.cost.ToString(),
						"SR ; canTryOn = ",
						cosmeticItem.canTryOn.ToString()
					});
				}
				catch
				{
					LogManager.Log("Failed to log hat");
				}
			}
			text += "\n====================================\n";
			text += "Text file generated with Seralyth Reborn";
			string text2 = "SeralythReborn/CosmeticData.txt";
			File.WriteAllText(text2, text);
			Process.Start(FileUtilities.GetGamePath() + "/" + text2);
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00016C18 File Offset: 0x00014E18
		public static void DecryptableCosmeticData()
		{
			string text = "";
			foreach (CosmeticsController.CosmeticItem cosmeticItem in CosmeticsController.instance.allCosmetics)
			{
				try
				{
					text = string.Concat(new string[]
					{
						text,
						cosmeticItem.itemName,
						";;",
						cosmeticItem.overrideDisplayName,
						";;",
						cosmeticItem.cost.ToString(),
						"\n"
					});
				}
				catch
				{
					LogManager.Log("Failed to log hat");
				}
			}
			string text2 = "SeralythReborn/DecryptableCosmeticData.txt";
			File.WriteAllText(text2, text);
			Process.Start(FileUtilities.GetGamePath() + "/" + text2);
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00016CF8 File Offset: 0x00014EF8
		public static void DumpRPCData()
		{
			string text = "RPC Data\n(from PhotonNetwork.PhotonServerSettings.RpcList)";
			int num = 0;
			foreach (string str in PhotonNetwork.PhotonServerSettings.RpcList)
			{
				try
				{
					text += "\n====================================\n";
					text = text + num.ToString() + " ; " + str;
				}
				catch
				{
					LogManager.Log("Failed to log RPC");
				}
				num++;
			}
			text += "\n====================================\n";
			text += "Text file generated with Seralyth Reborn";
			string text2 = "SeralythReborn/RPCData.txt";
			File.WriteAllText(text2, text);
			Process.Start(FileUtilities.GetGamePath() + "/" + text2);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00016DCC File Offset: 0x00014FCC
		public static void BlankPage()
		{
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = Array.Empty<ButtonInfo>();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00016DF0 File Offset: 0x00014FF0
		public static void CopyCustomGamemodeScript()
		{
			string luaScript = CustomGameMode.LuaScript;
			if (string.IsNullOrEmpty(luaScript))
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=yellow>WARNING</color><color=grey>]</color> This map does not have a Lua script.", 5000, true);
				return;
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Copied map script to your clipboard.", 5000, true);
			GUIUtility.systemCopyBuffer = luaScript;
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00016E34 File Offset: 0x00015034
		public static void CopyCustomMapID()
		{
			string text = CustomMapManager.currentRoomMapModId._id.ToString();
			NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> " + text, 5000, true);
			GUIUtility.systemCopyBuffer = text;
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00016E70 File Offset: 0x00015070
		public static void SafeRestartGame()
		{
			string path = "SeralythReborn/RestartData.txt";
			switch (Experimental.restartIndex)
			{
			case 0:
				if (File.Exists(path))
				{
					string text = File.ReadAllText(path);
					Experimental.restartRoom = text.Split(";", StringSplitOptions.None)[0];
					List<string> list = Enumerable.ToList<string>(text.Split(";", StringSplitOptions.None)[1].Split(",", StringSplitOptions.None));
					Experimental.restartPosition = new Vector3(float.Parse(list[0]), float.Parse(list[1]), float.Parse(list[2]));
					Experimental.restartIndex = 3;
				}
				else
				{
					Experimental.restartRoom = (NetworkSystem.Instance.InRoom ? PhotonNetwork.CurrentRoom.Name : "");
					Experimental.restartPosition = GTPlayer.Instance.transform.position;
					Experimental.restartIndex = 1;
				}
				Experimental.restartDelay = Time.time + 6f;
				return;
			case 1:
				File.WriteAllText(path, Experimental.restartRoom + string.Format(";{0},{1},{2}", Experimental.restartPosition.x, Experimental.restartPosition.y, Experimental.restartPosition.z));
				Experimental.restartIndex = 2;
				return;
			case 2:
				if (File.Exists(path) && Time.time > Experimental.restartDelay)
				{
					Important.RestartGame();
					Experimental.restartIndex = 4;
					return;
				}
				break;
			case 3:
				if (!NetworkSystem.Instance.InRoom && Experimental.restartRoom != "")
				{
					if (Important.queueCoroutine == null && Time.time > Experimental.restartDelay)
					{
						Important.QueueRoom(Experimental.restartRoom);
						return;
					}
				}
				else
				{
					Main.TeleportPlayer(Experimental.restartPosition, false);
					File.Delete(path);
					NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Restarted game with information.", -1, true);
					Experimental.restartIndex = 4;
					Buttons.GetIndex("Safe Restart Game").SetEnabled(false, true);
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00017044 File Offset: 0x00015244
		public static void AdminKickGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Experimental.adminEventDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Experimental.adminEventDelay = Time.time + 0.1f;
						Player player = RigUtilities.NetPlayerToPlayer(RigUtilities.GetPlayerFromVRRig(componentInParent));
						if (player != null)
						{
							ConsoleEffects.Strike(player.UserId);
							ConsoleClient.Kick(player, false);
						}
					}
				}
			}
		}

		// Token: 0x0600035C RID: 860 RVA: 0x000170D4 File Offset: 0x000152D4
		public static void AdminPlatToggleGun(bool exclude)
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Experimental.adminEventDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						string userId = RigUtilities.GetPlayerFromVRRig(componentInParent).UserId;
						Experimental.adminEventDelay = Time.time + 0.1f;
						if (exclude)
						{
							if (!Experimental.platExcluded.Contains(userId))
							{
								Experimental.platExcluded.Add(userId);
								NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Player is now excluded.", -1, true);
								return;
							}
							NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> Player is already excluded!", -1, true);
							return;
						}
						else
						{
							if (Experimental.platExcluded.Contains(userId))
							{
								Experimental.platExcluded.Remove(userId);
								NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Player is now included.", -1, true);
								return;
							}
							NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> Player is already included!", -1, true);
						}
					}
				}
			}
		}

		// Token: 0x0600035D RID: 861 RVA: 0x000171C4 File Offset: 0x000153C4
		public static void AdminKickAll()
		{
			if (Time.time < Experimental.adminKickAllDelay)
			{
				return;
			}
			Experimental.adminKickAllDelay = Time.time + 1f;
			foreach (Player player in PhotonNetwork.PlayerList)
			{
				if (player != null && !player.IsLocal)
				{
					ConsoleEffects.Strike(player.UserId);
					ConsoleClient.Kick(player, false);
				}
			}
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00017224 File Offset: 0x00015424
		public static void AdminCrashGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Experimental.adminEventDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Experimental.adminEventDelay = Time.time + 0.1f;
						Console.ExecuteCommand("crash", RigUtilities.GetPlayerFromVRRig(componentInParent).ActorNumber, Array.Empty<object>());
					}
				}
			}
		}

		// Token: 0x0600035F RID: 863 RVA: 0x000172A9 File Offset: 0x000154A9
		public static void AdminCrashAll()
		{
			Console.ExecuteCommand("crash", ReceiverGroup.Others, Array.Empty<object>());
		}

		// Token: 0x06000360 RID: 864 RVA: 0x000172BC File Offset: 0x000154BC
		public static void AdminLagSpikeGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Experimental.adminEventDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Experimental.adminEventDelay = Time.time + 0.5f;
						Console.ExecuteCommand("sleep", RigUtilities.GetPlayerFromVRRig(componentInParent).ActorNumber, new object[]
						{
							1000
						});
					}
				}
			}
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00017350 File Offset: 0x00015550
		public static void AdminLagGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null && Time.time > Experimental.adminEventDelay)
				{
					Experimental.adminEventDelay = Time.time + 0.1f;
					Console.ExecuteCommand("sleep", Main.lockTarget.GetPlayer().ActorNumber, new object[]
					{
						50
					});
					Main.RPCProtection();
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else
			{
				Main.gunLocked = false;
			}
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00017413 File Offset: 0x00015613
		public static void AdminLagSpikeAll()
		{
			Console.ExecuteCommand("sleep", ReceiverGroup.Others, new object[]
			{
				1000
			});
		}

		// Token: 0x06000363 RID: 867 RVA: 0x00017433 File Offset: 0x00015633
		public static void AdminLagAll()
		{
			if (Time.time > Experimental.adminEventDelay)
			{
				Experimental.adminEventDelay = Time.time + 0.1f;
				Console.ExecuteCommand("sleep", ReceiverGroup.Others, new object[]
				{
					50
				});
				Main.RPCProtection();
			}
		}

		// Token: 0x06000364 RID: 868 RVA: 0x00017474 File Offset: 0x00015674
		public static void AdminGiveFlyGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null && Time.time > Experimental.adminEventDelay && Main.lockTarget.rightThumb.calcT > 0.5f)
				{
					Experimental.adminEventDelay = Time.time + 0.1f;
					Console.ExecuteCommand("vel", Main.lockTarget.GetPlayer().ActorNumber, new object[]
					{
						Main.lockTarget.headMesh.transform.forward * Movement._flySpeed
					});
					Main.RPCProtection();
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else
			{
				Main.gunLocked = false;
			}
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0001756C File Offset: 0x0001576C
		public static void AdminGivePlatforms()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null && Time.time > Experimental.adminEventDelay)
				{
					if (Main.lockTarget.leftMiddle.calcT > 0.5f && !Experimental.AdminPlatformsLastLeft)
					{
						Experimental.adminEventDelay = Time.time + 0.1f;
						Console.ExecuteCommand("platf", Main.lockTarget.GetPlayer().ActorNumber, new object[]
						{
							Main.lockTarget.leftHandTransform.position - new Vector3(0f, 0.2f, 0f),
							new Vector3(0.1f, 0.5f, 0.3f),
							Main.lockTarget.leftHandTransform.eulerAngles,
							Random.Range(0f, 1f),
							Random.Range(0f, 1f),
							Random.Range(0f, 1f),
							1f,
							10f
						});
						Main.RPCProtection();
					}
					if (Main.lockTarget.rightMiddle.calcT > 0.5f && !Experimental.AdminPlatformsLastRight)
					{
						Experimental.adminEventDelay = Time.time + 0.1f;
						Console.ExecuteCommand("platf", Main.lockTarget.GetPlayer().ActorNumber, new object[]
						{
							Main.lockTarget.rightHandTransform.position - new Vector3(0f, 0.2f, 0f),
							new Vector3(0.1f, 0.5f, 0.3f),
							Main.lockTarget.rightHandTransform.eulerAngles,
							Random.Range(0f, 1f),
							Random.Range(0f, 1f),
							Random.Range(0f, 1f),
							1f,
							10f
						});
						Main.RPCProtection();
					}
					Experimental.AdminPlatformsLastLeft = (Main.lockTarget.leftMiddle.calcT > 0.5f);
					Experimental.AdminPlatformsLastRight = (Main.lockTarget.rightMiddle.calcT > 0.5f);
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else
			{
				Main.gunLocked = false;
			}
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00017864 File Offset: 0x00015A64
		public static void AdminGiveTriggerFlyGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null && Time.time > Experimental.adminEventDelay && Main.lockTarget.rightIndex.calcT > 0.5f)
				{
					Experimental.adminEventDelay = Time.time + 0.1f;
					Console.ExecuteCommand("vel", Main.lockTarget.GetPlayer().ActorNumber, new object[]
					{
						Main.lockTarget.headMesh.transform.forward * Movement._flySpeed
					});
					Main.RPCProtection();
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else
			{
				Main.gunLocked = false;
			}
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0001795C File Offset: 0x00015B5C
		public static void AdminGiveSpeedGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null && Time.time > Experimental.adminEventDelay)
				{
					Experimental.adminEventDelay = Time.time + 0.2f;
					Console.ExecuteCommand("vel", Main.lockTarget.GetPlayer().ActorNumber, new object[]
					{
						(Main.lockTarget.bodyTransform.position - Experimental.speedLastVel) * 6f
					});
					Experimental.speedLastVel = Main.lockTarget.bodyTransform.position;
					Main.RPCProtection();
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Experimental.speedLastVel = componentInParent.bodyTransform.position;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else
			{
				Main.gunLocked = false;
			}
		}

		// Token: 0x06000368 RID: 872 RVA: 0x00017A68 File Offset: 0x00015C68
		public static void AdminGiveLowGravity()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null && Time.time > Experimental.adminEventDelay)
				{
					Experimental.adminEventDelay = Time.time + 0.2f;
					Console.ExecuteCommand("vel", Main.lockTarget.GetPlayer().ActorNumber, new object[]
					{
						(Main.lockTarget.bodyTransform.position - Experimental.speedLastVel) * 5f + Vector3.up * 0.5f
					});
					Experimental.speedLastVel = Main.lockTarget.bodyTransform.position;
					Main.RPCProtection();
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Experimental.speedLastVel = componentInParent.bodyTransform.position;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else
			{
				Main.gunLocked = false;
			}
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00017B90 File Offset: 0x00015D90
		public static void AdminVibrateGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Experimental.adminEventDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Experimental.adminEventDelay = Time.time + 0.2f;
						Console.ExecuteCommand("vibrate", RigUtilities.GetPlayerFromVRRig(componentInParent).ActorNumber, new object[]
						{
							3,
							1f
						});
					}
				}
			}
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00017C2F File Offset: 0x00015E2F
		public static void AdminVibrateAll()
		{
			Console.ExecuteCommand("vibrate", ReceiverGroup.Others, new object[]
			{
				3,
				1f
			});
		}

		// Token: 0x0600036B RID: 875 RVA: 0x00017C58 File Offset: 0x00015E58
		public static void AdminBMuteGun(bool mute)
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Experimental.adminEventDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Experimental.adminEventDelay = Time.time + 0.5f;
						Console.ExecuteCommand(mute ? "mute" : "unmute", ReceiverGroup.All, new object[]
						{
							RigUtilities.GetPlayerFromVRRig(componentInParent).UserId
						});
					}
				}
			}
		}

		// Token: 0x0600036C RID: 876 RVA: 0x00017CEC File Offset: 0x00015EEC
		public static void AdminBlockGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Experimental.adminEventDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Experimental.adminEventDelay = Time.time + 5f;
						Console.ExecuteCommand("block", RigUtilities.GetPlayerFromVRRig(componentInParent).ActorNumber, new object[]
						{
							300L
						});
					}
				}
			}
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00017D80 File Offset: 0x00015F80
		public static void AdminABlockGun(bool Silent)
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Experimental.adminEventDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Experimental.adminEventDelay = Time.time + 5f;
						Console.ExecuteCommand("notify", ReceiverGroup.All, new object[]
						{
							RigUtilities.GetPlayerFromVRRig(componentInParent).NickName + " has been blocked" + (Silent ? "" : (" by " + ServerData.Administrators[PhotonNetwork.LocalPlayer.UserId])) + "."
						});
						Console.ExecuteCommand("block", RigUtilities.GetPlayerFromVRRig(componentInParent).ActorNumber, new object[]
						{
							300L
						});
						Main.RPCProtection();
					}
				}
			}
		}

		// Token: 0x0600036E RID: 878 RVA: 0x00017E7E File Offset: 0x0001607E
		public static void AdminBMuteAll(bool mute)
		{
			Console.ExecuteCommand(mute ? "muteall" : "unmuteall", ReceiverGroup.All, Array.Empty<object>());
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00017E9C File Offset: 0x0001609C
		public static void AdminButtonPressGun(string key)
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Experimental.adminEventDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Experimental.adminEventDelay = Time.time + 0.8f;
						Console.ExecuteCommand("controller", RigUtilities.GetPlayerFromVRRig(componentInParent).ActorNumber, new object[]
						{
							key,
							1f,
							1f
						});
						Main.RPCProtection();
					}
				}
			}
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00017F48 File Offset: 0x00016148
		public static void FlipMenuGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Experimental.adminEventDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Experimental.adminEventDelay = Time.time + 0.1f;
						Console.ExecuteCommand("toggle", RigUtilities.GetPlayerFromVRRig(componentInParent).ActorNumber, new object[]
						{
							"Right Hand"
						});
					}
				}
			}
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00017FD8 File Offset: 0x000161D8
		public static void AdminEnableGun(bool enable, string mod)
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Experimental.adminEventDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Experimental.adminEventDelay = Time.time + 0.1f;
						Console.ExecuteCommand("forceenable", RigUtilities.GetPlayerFromVRRig(componentInParent).ActorNumber, new object[]
						{
							mod,
							enable
						});
					}
				}
			}
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0001806C File Offset: 0x0001626C
		public static void AdminJumpscareGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Experimental.jumpscareDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Experimental.jumpscareDelay = Time.time + 0.2f;
						Console.ExecuteCommand("toggle", RigUtilities.GetPlayerFromVRRig(componentInParent).ActorNumber, new object[]
						{
							"Jumpscare"
						});
					}
				}
			}
		}

		// Token: 0x06000373 RID: 883 RVA: 0x000180FA File Offset: 0x000162FA
		public static void AdminJumpscareAll()
		{
			Console.ExecuteCommand("toggle", ReceiverGroup.Others, new object[]
			{
				"Jumpscare"
			});
		}

		// Token: 0x06000374 RID: 884 RVA: 0x00018118 File Offset: 0x00016318
		public static void AdminMute()
		{
			if (Main.leftTrigger > 0.5f && !Experimental.muted)
			{
				Console.ExecuteCommand("forceenable", ReceiverGroup.Others, new object[]
				{
					"Mute Microphone",
					true
				});
				Experimental.muted = true;
				return;
			}
			if (Main.leftTrigger < 0.5f && Experimental.muted)
			{
				Console.ExecuteCommand("forceenable", ReceiverGroup.Others, new object[]
				{
					"Mute Microphone",
					false
				});
				Experimental.muted = false;
			}
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0001819C File Offset: 0x0001639C
		private static IEnumerator FreezeCoroutine(VRRig rig)
		{
			Experimental.<FreezeCoroutine>d__179 <FreezeCoroutine>d__ = new Experimental.<FreezeCoroutine>d__179(0);
			<FreezeCoroutine>d__.rig = rig;
			return <FreezeCoroutine>d__;
		}

		// Token: 0x06000376 RID: 886 RVA: 0x000181AC File Offset: 0x000163AC
		public static void AdminFreezeGun(bool freeze)
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Experimental.adminEventDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Experimental.adminEventDelay = Time.time + 0.1f;
						if (freeze)
						{
							if (!Experimental.freezePool.ContainsKey(componentInParent))
							{
								Experimental.freezePool.Add(componentInParent, CoroutineManager.instance.StartCoroutine(Experimental.FreezeCoroutine(componentInParent)));
								return;
							}
						}
						else if (Experimental.freezePool.ContainsKey(componentInParent))
						{
							CoroutineManager.instance.StopCoroutine(Experimental.freezePool[componentInParent]);
							Console.ExecuteCommand("forceenable", RigUtilities.GetPlayerFromVRRig(componentInParent).ActorNumber, new object[]
							{
								"Zero Gravity",
								false
							});
							Experimental.freezePool.Remove(componentInParent);
						}
					}
				}
			}
		}

		// Token: 0x06000377 RID: 887 RVA: 0x000182AC File Offset: 0x000164AC
		public static void AdminTeleportGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true) && Time.time > Experimental.adminEventDelay)
				{
					Experimental.adminEventDelay = Time.time + 0.1f;
					Console.ExecuteCommand("tp", ReceiverGroup.Others, new object[]
					{
						item.transform.position
					});
				}
			}
		}

		// Token: 0x06000378 RID: 888 RVA: 0x00018320 File Offset: 0x00016520
		public static void AdminFlingGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Experimental.adminEventDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Experimental.adminEventDelay = Time.time + 0.1f;
						Console.ExecuteCommand("vel", RigUtilities.GetPlayerFromVRRig(componentInParent).ActorNumber, new object[]
						{
							new Vector3(0f, 50f, 0f)
						});
					}
				}
			}
		}

		// Token: 0x06000379 RID: 889 RVA: 0x000183C8 File Offset: 0x000165C8
		public static void AdminCrashBypassGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Experimental.adminEventDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						if (ServerData.Administrators.ContainsKey(RigUtilities.GetPlayerFromVRRig(componentInParent).UserId))
						{
							return;
						}
						Experimental.adminEventDelay = Time.time + 0.1f;
						Console.ExecuteCommand("tp", RigUtilities.GetPlayerFromVRRig(componentInParent).ActorNumber, new object[]
						{
							new Vector3(0f, 1000000f, 0f)
						});
					}
				}
			}
		}

		// Token: 0x0600037A RID: 890 RVA: 0x00018488 File Offset: 0x00016688
		public static void AdminLockdownGun(bool enable)
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Experimental.adminEventDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Experimental.adminEventDelay = Time.time + 0.1f;
						Console.ExecuteCommand("togglemenu", RigUtilities.GetPlayerFromVRRig(componentInParent).ActorNumber, new object[]
						{
							enable
						});
					}
				}
			}
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00018518 File Offset: 0x00016718
		public static void FullToggleMenu(int actorNumber, bool enable)
		{
			if (enable)
			{
				if (!Experimental.FullActorNumbers.Contains(actorNumber))
				{
					Console.ExecuteCommand("forceenable", actorNumber, new object[]
					{
						"Disable Autosave",
						true
					});
					Console.ExecuteCommand("forceenable", actorNumber, new object[]
					{
						"Load Preferences"
					});
					Experimental.FullActorNumbers.Add(actorNumber);
				}
			}
			else if (Experimental.FullActorNumbers.Contains(actorNumber))
			{
				Console.ExecuteCommand("toggle", actorNumber, new object[]
				{
					"Save Preferences"
				});
				Console.ExecuteCommand("forceenable", actorNumber, new object[]
				{
					"Disable Autosave",
					true
				});
				Console.ExecuteCommand("forceenable", actorNumber, new object[]
				{
					"Panic",
					true
				});
				Experimental.FullActorNumbers.Remove(actorNumber);
			}
			Console.ExecuteCommand("togglemenu", actorNumber, new object[]
			{
				enable
			});
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00018610 File Offset: 0x00016810
		public static void AdminFullLockdownGun(bool enable)
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Experimental.adminEventDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Experimental.adminEventDelay = Time.time + 0.1f;
						Experimental.FullToggleMenu(RigUtilities.GetPlayerFromVRRig(componentInParent).ActorNumber, enable);
					}
				}
			}
		}

		// Token: 0x0600037D RID: 893 RVA: 0x0001868C File Offset: 0x0001688C
		public static void AdminLockdownAll(bool enable)
		{
			if (NetworkSystem.Instance.InRoom && (!Experimental.lastInRoom2 || PhotonNetwork.PlayerList.Length != Experimental.lastPlayerCount2))
			{
				Console.ExecuteCommand("togglemenu", ReceiverGroup.Others, new object[]
				{
					enable
				});
			}
			Experimental.lastInRoom2 = NetworkSystem.Instance.InRoom;
			Experimental.lastPlayerCount2 = PhotonNetwork.PlayerList.Length;
			if (!NetworkSystem.Instance.InRoom)
			{
				Experimental.lastPlayerCount2 = -1;
			}
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00018704 File Offset: 0x00016904
		public static void AdminFullLockdownAll(bool enable)
		{
			NetPlayer[] playerListOthers = NetworkSystem.Instance.PlayerListOthers;
			for (int i = 0; i < playerListOthers.Length; i++)
			{
				Experimental.FullToggleMenu(playerListOthers[i].ActorNumber, enable);
			}
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00018738 File Offset: 0x00016938
		public static void AdminStrangle()
		{
			if (Main.leftGrab)
			{
				if (Experimental.thestrangledleft == null)
				{
					using (IEnumerator<VRRig> enumerator = Enumerable.Where<VRRig>(Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.isLocal), (VRRig rig) => Vector3.Distance(rig.headMesh.transform.position, GorillaTagger.Instance.leftHandTransform.position) < 0.2f).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							VRRig vrrig = enumerator.Current;
							Experimental.thestrangledleft = vrrig;
							if (NetworkSystem.Instance.InRoom)
							{
								GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.All, new object[]
								{
									89,
									true,
									999999f
								});
							}
							else
							{
								VRRig.LocalRig.PlayHandTapLocal(89, true, 999999f);
							}
						}
						goto IL_234;
					}
				}
				if (Time.time > Experimental.stdell)
				{
					Experimental.stdell = Time.time + 0.05f;
					Console.ExecuteCommand("tp", RigUtilities.GetPlayerFromVRRig(Experimental.thestrangledleft).ActorNumber, new object[]
					{
						GorillaTagger.Instance.leftHandTransform.position
					});
				}
			}
			else if (Experimental.thestrangledleft != null)
			{
				try
				{
					Console.ExecuteCommand("tp", RigUtilities.GetPlayerFromVRRig(Experimental.thestrangledleft).ActorNumber, new object[]
					{
						GorillaTagger.Instance.leftHandTransform.position
					});
					Console.ExecuteCommand("vel", RigUtilities.GetPlayerFromVRRig(Experimental.thestrangledleft).ActorNumber, new object[]
					{
						GTPlayer.Instance.LeftHand.velocityTracker.GetAverageVelocity(true, 0f, false)
					});
				}
				catch
				{
				}
				Experimental.thestrangledleft = null;
				if (NetworkSystem.Instance.InRoom)
				{
					GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.All, new object[]
					{
						89,
						true,
						999999f
					});
				}
				else
				{
					VRRig.LocalRig.PlayHandTapLocal(89, true, 999999f);
				}
			}
			IL_234:
			if (Main.rightGrab)
			{
				if (Experimental.thestrangled == null)
				{
					using (IEnumerator<VRRig> enumerator = Enumerable.Where<VRRig>(Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.isLocal), (VRRig rig) => Vector3.Distance(rig.headMesh.transform.position, GorillaTagger.Instance.rightHandTransform.position) < 0.2f).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							VRRig vrrig2 = enumerator.Current;
							Experimental.thestrangled = vrrig2;
							if (NetworkSystem.Instance.InRoom)
							{
								GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.All, new object[]
								{
									89,
									false,
									999999f
								});
							}
							else
							{
								VRRig.LocalRig.PlayHandTapLocal(89, false, 999999f);
							}
						}
						return;
					}
				}
				if (Time.time > Experimental.adminEventDelay)
				{
					Experimental.adminEventDelay = Time.time + 0.05f;
					Console.ExecuteCommand("tp", RigUtilities.GetPlayerFromVRRig(Experimental.thestrangled).ActorNumber, new object[]
					{
						GorillaTagger.Instance.rightHandTransform.position
					});
					return;
				}
			}
			else if (Experimental.thestrangled != null)
			{
				try
				{
					Console.ExecuteCommand("tp", RigUtilities.GetPlayerFromVRRig(Experimental.thestrangled).ActorNumber, new object[]
					{
						GorillaTagger.Instance.rightHandTransform.position
					});
					Console.ExecuteCommand("vel", RigUtilities.GetPlayerFromVRRig(Experimental.thestrangled).ActorNumber, new object[]
					{
						GTPlayer.Instance.RightHand.velocityTracker.GetAverageVelocity(true, 0f, false)
					});
				}
				catch
				{
				}
				Experimental.thestrangled = null;
				if (NetworkSystem.Instance.InRoom)
				{
					GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.All, new object[]
					{
						89,
						false,
						999999f
					});
					return;
				}
				VRRig.LocalRig.PlayHandTapLocal(89, false, 999999f);
			}
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00018BDC File Offset: 0x00016DDC
		public static void AdminObjectGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true) && Time.time > Experimental.adminEventDelay)
				{
					Experimental.adminEventDelay = Time.time + 0.1f;
					Console.ExecuteCommand("platf", ReceiverGroup.All, new object[]
					{
						item.transform.position
					});
				}
			}
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00018C50 File Offset: 0x00016E50
		public static void AdminRandomObjectGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true) && Time.time > Experimental.adminEventDelay)
				{
					Experimental.adminEventDelay = Time.time + 0.1f;
					Console.ExecuteCommand("platf", ReceiverGroup.All, new object[]
					{
						item.transform.position,
						RandomUtilities.RandomVector3(1f),
						RandomUtilities.RandomVector3(360f),
						Random.Range(0f, 1f),
						Random.Range(0f, 1f),
						Random.Range(0f, 1f),
						1f
					});
				}
			}
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00018D40 File Offset: 0x00016F40
		public static void AdminNetworkScale()
		{
			if (Time.time > Experimental.scalenetdel && (!Mathf.Approximately(Experimental.lastnetscale, VRRig.LocalRig.scaleFactor) || PhotonNetwork.PlayerList.Length != Experimental.lastplayercount))
			{
				Console.ExecuteCommand("scale", ReceiverGroup.All, new object[]
				{
					VRRig.LocalRig.scaleFactor
				});
				Experimental.scalenetdel = Time.time + 0.05f;
				Experimental.lastnetscale = VRRig.LocalRig.scaleFactor;
				Experimental.lastplayercount = PhotonNetwork.PlayerList.Length;
			}
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00018DCB File Offset: 0x00016FCB
		public static void UnAdminNetworkScale()
		{
			Console.ExecuteCommand("scale", ReceiverGroup.All, new object[]
			{
				1f
			});
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00018DEC File Offset: 0x00016FEC
		public static void LightningGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true) && Time.time > Experimental.adminEventDelay)
				{
					Experimental.adminEventDelay = Time.time + 0.1f;
					Console.ExecuteCommand("strike", ReceiverGroup.All, new object[]
					{
						item.transform.position
					});
				}
			}
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00018E60 File Offset: 0x00017060
		public static void LightningAura()
		{
			if (Time.time > Experimental.adminEventDelay)
			{
				Experimental.adminEventDelay = Time.time + 0.05f;
				Console.ExecuteCommand("strike", ReceiverGroup.All, new object[]
				{
					GorillaTagger.Instance.headCollider.transform.position + new Vector3(MathF.Cos((float)Time.frameCount / 30f), 1f, MathF.Sin((float)Time.frameCount / 30f))
				});
			}
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00018EE8 File Offset: 0x000170E8
		public static void LightningRain()
		{
			if (Time.time > Experimental.adminEventDelay)
			{
				Experimental.adminEventDelay = Time.time + 0.1f;
				RaycastHit raycastHit;
				Physics.Raycast(GorillaTagger.Instance.headCollider.transform.position + new Vector3(Random.Range(-10f, 10f), 10f, Random.Range(-10f, 10f)), Vector3.down, out raycastHit, 512f, Main.NoInvisLayerMask());
				VRRig componentInParent = raycastHit.collider.GetComponentInParent<VRRig>();
				if (componentInParent && !componentInParent.IsLocal(true))
				{
					Experimental.adminEventDelay = Time.time + 0.1f;
					Console.ExecuteCommand("kick", ReceiverGroup.All, new object[]
					{
						RigUtilities.GetPlayerFromVRRig(componentInParent).UserId
					});
					return;
				}
				Console.ExecuteCommand("strike", ReceiverGroup.All, new object[]
				{
					raycastHit.point
				});
			}
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00018FDC File Offset: 0x000171DC
		public static void AdminFearGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Main.TeleportPlayer(Main.lockTarget.transform.position + Main.lockTarget.transform.forward, false);
					if (Time.time > Experimental.adminEventDelay)
					{
						Experimental.adminEventDelay = Time.time + 0.1f;
					}
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Experimental.originalMePosition = GorillaTagger.Instance.bodyCollider.transform.position;
						Experimental.whereOriginalPlayerPos = componentInParent.transform.position;
						int actorNumber = RigUtilities.GetPlayerFromVRRig(componentInParent).ActorNumber;
						Console.ExecuteCommand("platf", new int[]
						{
							actorNumber,
							PhotonNetwork.LocalPlayer.ActorNumber
						}, new object[]
						{
							new Vector3(0f, 16f, 0f),
							new Vector3(10f, 1f, 10f)
						});
						Console.ExecuteCommand("platf", new int[]
						{
							actorNumber,
							PhotonNetwork.LocalPlayer.ActorNumber
						}, new object[]
						{
							new Vector3(0f, 24f, 0f),
							new Vector3(10f, 1f, 10f)
						});
						Console.ExecuteCommand("platf", new int[]
						{
							actorNumber,
							PhotonNetwork.LocalPlayer.ActorNumber
						}, new object[]
						{
							new Vector3(4f, 20f, 0f),
							new Vector3(1f, 10f, 10f)
						});
						Console.ExecuteCommand("platf", new int[]
						{
							actorNumber,
							PhotonNetwork.LocalPlayer.ActorNumber
						}, new object[]
						{
							new Vector3(-4f, 20f, 0f),
							new Vector3(1f, 10f, 10f)
						});
						Console.ExecuteCommand("platf", new int[]
						{
							actorNumber,
							PhotonNetwork.LocalPlayer.ActorNumber
						}, new object[]
						{
							new Vector3(0f, 20f, 4f),
							new Vector3(10f, 10f, 1f)
						});
						Console.ExecuteCommand("platf", new int[]
						{
							actorNumber,
							PhotonNetwork.LocalPlayer.ActorNumber
						}, new object[]
						{
							new Vector3(0f, 20f, -4f),
							new Vector3(10f, 10f, 1f)
						});
						GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
						Object.Destroy(gameObject, 60f);
						gameObject.GetComponent<Renderer>().material.color = Color.black;
						gameObject.transform.position = new Vector3(0f, 20f, 0f);
						gameObject.transform.localScale = new Vector3(10f, 1f, 10f);
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
				Main.TeleportPlayer(Experimental.originalMePosition, false);
				Console.ExecuteCommand("tpnv", Main.lockTarget.GetPlayer().ActorNumber, new object[]
				{
					Experimental.whereOriginalPlayerPos
				});
				Console.ExecuteCommand("unmuteall", Main.lockTarget.GetPlayer().ActorNumber, Array.Empty<object>());
			}
		}

		// Token: 0x06000388 RID: 904 RVA: 0x000193D1 File Offset: 0x000175D1
		public static void EnableNoAdminIndicator()
		{
			Console.ExecuteCommand("nocone", ReceiverGroup.All, new object[]
			{
				true
			});
			Experimental.lastplayercount = -1;
		}

		// Token: 0x06000389 RID: 905 RVA: 0x000193F4 File Offset: 0x000175F4
		public static void NoAdminIndicator()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				Experimental.lastplayercount = -1;
			}
			if (PhotonNetwork.PlayerList.Length != Experimental.lastplayercount && NetworkSystem.Instance.InRoom)
			{
				Console.ExecuteCommand("nocone", ReceiverGroup.All, new object[]
				{
					true
				});
				Experimental.lastplayercount = PhotonNetwork.PlayerList.Length;
			}
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00019453 File Offset: 0x00017653
		public static void AdminIndicatorBack()
		{
			Console.ExecuteCommand("nocone", ReceiverGroup.All, new object[]
			{
				false
			});
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0001946F File Offset: 0x0001766F
		public static void EnableAdminMenuUserTags()
		{
			if (!Experimental.userTagHooked)
			{
				Experimental.userTagHooked = true;
				LoadBalancingClient networkingClient = PhotonNetwork.NetworkingClient;
				Action<EventData> value;
				if ((value = Experimental.<>O.<1>__AdminUserTagSys) == null)
				{
					value = (Experimental.<>O.<1>__AdminUserTagSys = new Action<EventData>(Experimental.AdminUserTagSys));
				}
				networkingClient.EventReceived += value;
			}
		}

		// Token: 0x0600038C RID: 908 RVA: 0x000194A4 File Offset: 0x000176A4
		public static void AdminUserTagSys(EventData data)
		{
			try
			{
				Player player = PhotonNetwork.NetworkingClient.CurrentRoom.GetPlayer(data.Sender, false);
				if (data.Code == 68 && player != PhotonNetwork.LocalPlayer)
				{
					object[] array = (object[])data.CustomData;
					if ((string)array[0] == "confirmusing")
					{
						if (Buttons.GetIndex("Menu User Name Tags").enabled && ServerData.Administrators.ContainsKey(PhotonNetwork.LocalPlayer.UserId))
						{
							VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(player);
							GameObject gameObject;
							if (!Experimental.nametags.TryGetValue(vrrigFromPlayer, out gameObject))
							{
								GameObject gameObject2 = new GameObject("SeralythReborn_MenuUserNametag");
								gameObject2.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
								TextMeshPro textMeshPro = gameObject2.AddComponent<TextMeshPro>();
								textMeshPro.fontSize = 4.8f;
								textMeshPro.alignment = TextAlignmentOptions.Center;
								Color color = Color.red;
								if (array.Length > 2)
								{
									color = Console.GetMenuTypeName((string)array[2]);
								}
								textMeshPro.color = color;
								textMeshPro.text = Main.ToTitleCase((string)array[2]);
								Experimental.nametags.Add(vrrigFromPlayer, gameObject2);
							}
							else
							{
								TextMeshPro component = gameObject.GetComponent<TextMeshPro>();
								Color color2 = Color.red;
								if (array.Length > 2)
								{
									color2 = Console.GetMenuTypeName((string)array[2]);
								}
								if (Visuals.nameTagChams)
								{
									component.Chams();
								}
								component.color = color2;
								component.text = Main.ToTitleCase((string)array[2]);
							}
						}
						if (Buttons.GetIndex("Conduct Menu Users").enabled && !Experimental.onConduct.ContainsKey(player.UserId))
						{
							bool flag = ServerData.Administrators.ContainsKey(player.UserId);
							string text = player.NickName + " - " + Main.ToTitleCase((string)array[2]);
							if (flag)
							{
								text = "<color=red>" + text + "</color>";
							}
							Experimental.onConduct.Add(player.UserId, text);
						}
						if (Buttons.GetIndex("Admin Find User").enabled)
						{
							Experimental.isUserFound = true;
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600038D RID: 909 RVA: 0x000196DC File Offset: 0x000178DC
		public static void AdminMenuUserTags()
		{
			if (NetworkSystem.Instance.InRoom && (!Experimental.lastInRoom || PhotonNetwork.PlayerList.Length != Experimental.lastPlayerCount))
			{
				Console.ExecuteCommand("isusing", ReceiverGroup.All, Array.Empty<object>());
			}
			Experimental.lastInRoom = NetworkSystem.Instance.InRoom;
			Experimental.lastPlayerCount = PhotonNetwork.PlayerList.Length;
			if (!NetworkSystem.Instance.InRoom)
			{
				Experimental.lastPlayerCount = -1;
			}
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.ToList<KeyValuePair<VRRig, GameObject>>(Experimental.nametags))
			{
				if (!VRRigExtensions.ActiveRigs.Contains(keyValuePair.Key))
				{
					Object.Destroy(keyValuePair.Value);
					Experimental.nametags.Remove(keyValuePair.Key);
				}
				else
				{
					keyValuePair.Value.GetComponent<TextMeshPro>().fontStyle = Main.activeFontStyle;
					keyValuePair.Value.GetComponent<TextMeshPro>().font = Main.activeFont;
					if (Visuals.nameTagChams)
					{
						keyValuePair.Value.GetComponent<TextMeshPro>().Chams();
					}
					keyValuePair.Value.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f) * keyValuePair.Key.scaleFactor;
					keyValuePair.Value.transform.position = Visuals.GetNameTagPosition(keyValuePair.Key);
					keyValuePair.Value.transform.LookAt(Camera.main.transform.position);
					keyValuePair.Value.transform.Rotate(0f, 180f, 0f);
				}
			}
		}

		// Token: 0x0600038E RID: 910 RVA: 0x000198AC File Offset: 0x00017AAC
		public static void DisableAdminMenuUserTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Experimental.nametags)
			{
				Object.Destroy(keyValuePair.Value);
			}
			Experimental.nametags.Clear();
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00019910 File Offset: 0x00017B10
		public static void EnableAdminMenuUserTracers()
		{
			if (!Experimental.tracerTagHooked)
			{
				Experimental.tracerTagHooked = true;
				LoadBalancingClient networkingClient = PhotonNetwork.NetworkingClient;
				Action<EventData> value;
				if ((value = Experimental.<>O.<2>__AdminTracerSys) == null)
				{
					value = (Experimental.<>O.<2>__AdminTracerSys = new Action<EventData>(Experimental.AdminTracerSys));
				}
				networkingClient.EventReceived += value;
			}
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00019944 File Offset: 0x00017B44
		public static void AdminTracerSys(EventData data)
		{
			try
			{
				Player player = PhotonNetwork.NetworkingClient.CurrentRoom.GetPlayer(data.Sender, false);
				if (data.Code == 68 && player != PhotonNetwork.LocalPlayer)
				{
					object[] array = (object[])data.CustomData;
					if ((string)array[0] == "confirmusing" && ServerData.Administrators.ContainsKey(PhotonNetwork.LocalPlayer.UserId))
					{
						VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(player);
						GameObject gameObject;
						if (!Experimental.nametags.TryGetValue(vrrigFromPlayer, out gameObject))
						{
							GameObject gameObject2 = new GameObject("SeralythReborn_Nametag");
							gameObject2.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
							TextMeshPro textMeshPro = gameObject2.AddComponent<TextMeshPro>();
							textMeshPro.fontSize = 48f;
							textMeshPro.alignment = TextAlignmentOptions.Center;
							Color color = Color.red;
							if (array.Length > 2)
							{
								color = Console.GetMenuTypeName((string)array[2]);
							}
							textMeshPro.color = color;
							textMeshPro.text = Main.ToTitleCase((string)array[2]);
							Experimental.nametags.Add(vrrigFromPlayer, gameObject2);
						}
						else
						{
							TextMeshPro component = gameObject.GetComponent<TextMeshPro>();
							Color color2 = Color.red;
							if (array.Length > 2)
							{
								color2 = Console.GetMenuTypeName((string)array[2]);
							}
							component.color = color2;
							component.text = Main.ToTitleCase((string)array[2]);
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00019AC8 File Offset: 0x00017CC8
		public static void MenuUserTracers()
		{
			if (NetworkSystem.Instance.InRoom && (!Experimental.lastInRoom || PhotonNetwork.PlayerList.Length != Experimental.lastPlayerCount))
			{
				Console.ExecuteCommand("isusing", ReceiverGroup.All, Array.Empty<object>());
			}
			Experimental.lastInRoom = NetworkSystem.Instance.InRoom;
			Experimental.lastPlayerCount = PhotonNetwork.PlayerList.Length;
			if (!NetworkSystem.Instance.InRoom)
			{
				Experimental.lastPlayerCount = -1;
			}
			if (Visuals.DoPerformanceCheck())
			{
				return;
			}
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Transparent Theme").enabled;
			bool enabled3 = Buttons.GetIndex("Hidden on Camera").enabled;
			float num = (Buttons.GetIndex("Thin Tracers").enabled ? 0.0075f : 0.025f) * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f);
			Color currentColor = Main.backgroundColor.GetCurrentColor(0f);
			foreach (KeyValuePair<VRRig, string> keyValuePair in Experimental.menuUsers)
			{
				VRRig key = keyValuePair.Key;
				if (!key.isLocal)
				{
					Color color = Console.GetMenuTypeName(keyValuePair.Value);
					LineRenderer lineRender = Visuals.GetLineRender();
					if (enabled)
					{
						color = currentColor;
					}
					if (enabled2)
					{
						color.a = 0.5f;
					}
					lineRender.startColor = color;
					lineRender.endColor = color;
					lineRender.startWidth = num;
					lineRender.endWidth = num;
					lineRender.SetPosition(0, GorillaTagger.Instance.rightHandTransform.position);
					lineRender.SetPosition(1, key.transform.position);
				}
			}
		}

		// Token: 0x06000392 RID: 914 RVA: 0x00019C78 File Offset: 0x00017E78
		public static void ConsoleOnConduct()
		{
			if (NetworkSystem.Instance.InRoom && (!Experimental.lastInRoom || PhotonNetwork.PlayerList.Length != Experimental.lastPlayerCount) && !Buttons.GetIndex("Menu User Name Tags").enabled)
			{
				Console.ExecuteCommand("isusing", ReceiverGroup.All, Array.Empty<object>());
			}
			string text = "";
			text = string.Concat(new string[]
			{
				text,
				"<color=red>",
				PhotonNetwork.LocalPlayer.NickName,
				" - ",
				Main.ToTitleCase(Console.MenuName),
				"</color>\\n"
			});
			foreach (KeyValuePair<string, string> keyValuePair in Experimental.onConduct)
			{
				if (RigUtilities.GetPlayerFromID(keyValuePair.Key) == null)
				{
					Experimental.onConduct.Remove(keyValuePair.Key);
				}
				else
				{
					text = text + keyValuePair.Value + "\\n";
				}
			}
			Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/COCBodyText_TitleData").GetComponent<TextMeshPro>().text = text;
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00019D98 File Offset: 0x00017F98
		public static void AdminFindUser()
		{
			if (Time.time < Experimental.FindUserTime)
			{
				return;
			}
			if (!NetworkSystem.Instance.InRoom)
			{
				Important.JoinRandom();
				Experimental.isUserFound = false;
				Experimental.FindUserTime = Time.time + 7f;
				return;
			}
			if (Experimental.isUserFound)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Found menu user!", -1, true);
				Buttons.GetIndex("Admin Find User").SetEnabled(false, true);
				Experimental.isUserFound = false;
				return;
			}
			NotificationManager.SendNotification("Nobody found, searching for players.", -1, true);
			NetworkSystem.Instance.ReturnToSinglePlayer();
			Experimental.FindUserTime = Time.time + 2f;
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00019E2C File Offset: 0x0001802C
		public static void AdminPunchMod()
		{
			if (Time.time > Experimental.thingdeb)
			{
				foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
				{
					bool flag = Vector3.Distance(GorillaTagger.Instance.leftHandTransform.position, vrrig.headMesh.transform.position) < 0.25f;
					bool flag2 = Vector3.Distance(GorillaTagger.Instance.rightHandTransform.position, vrrig.headMesh.transform.position) < 0.25f;
					if (!vrrig.isLocal && (flag || flag2))
					{
						Vector3 vector = flag2 ? GTPlayer.Instance.RightHand.velocityTracker.GetAverageVelocity(true, 0f, false) : GTPlayer.Instance.LeftHand.velocityTracker.GetAverageVelocity(true, 0f, false);
						Console.ExecuteCommand("vel", vrrig.GetPlayer().ActorNumber, new object[]
						{
							vector
						});
						Experimental.thingdeb = Time.time + 0.1f;
					}
				}
			}
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00019F64 File Offset: 0x00018164
		public static void GetTargetRoom()
		{
			Main.PromptText("What room would you like the users to join?", delegate
			{
				Experimental.targetRoom = Main.keyboardInput;
			}, null, "Done", "Cancel");
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00019F9C File Offset: 0x0001819C
		public static void JoinGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Experimental.adminEventDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Experimental.adminEventDelay = Time.time + 0.1f;
						Console.ExecuteCommand("join", RigUtilities.GetPlayerFromVRRig(componentInParent).ActorNumber, new object[]
						{
							Experimental.targetRoom.ToUpper()
						});
					}
				}
			}
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0001A02F File Offset: 0x0001822F
		public static void JoinAll()
		{
			Main.PromptText("What room would you like the users to join?", delegate
			{
				Console.ExecuteCommand("join", ReceiverGroup.Others, new object[]
				{
					Main.keyboardInput.ToUpper()
				});
			}, null, "Done", "Cancel");
		}

		// Token: 0x06000398 RID: 920 RVA: 0x0001A065 File Offset: 0x00018265
		public static void GetTargetNotification()
		{
			Main.PromptText("What notification would you like to send?", delegate
			{
				Experimental.targetNotification = Main.keyboardInput;
				ButtonInfo index = Buttons.GetIndex("NotifLabel");
				if (index != null)
				{
					index.overlapText = "Notif: " + Main.keyboardInput;
				}
			}, null, "Done", "Cancel");
		}

		// Token: 0x06000399 RID: 921 RVA: 0x0001A09B File Offset: 0x0001829B
		public static void NotifySelf()
		{
			if (!string.IsNullOrWhiteSpace(Experimental.targetNotification))
			{
				ConsoleClient.ShowNotification(Experimental.targetNotification);
			}
		}

		// Token: 0x0600039A RID: 922 RVA: 0x0001A0B4 File Offset: 0x000182B4
		public static void NotifyGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Experimental.adminEventDelay)
				{
					Experimental.adminEventDelay = Time.time + 0.1f;
					if (string.IsNullOrWhiteSpace(Experimental.targetNotification))
					{
						NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> Set a notification text first.", -1, true);
						return;
					}
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Player player = RigUtilities.NetPlayerToPlayer(RigUtilities.GetPlayerFromVRRig(componentInParent));
						if (player != null)
						{
							ConsoleClient.Notify(player, Experimental.targetNotification);
						}
					}
				}
			}
		}

		// Token: 0x0600039B RID: 923 RVA: 0x0001A158 File Offset: 0x00018358
		public static void NotifyAll()
		{
			if (Time.time < Experimental.adminNotifyAllDelay)
			{
				return;
			}
			Experimental.adminNotifyAllDelay = Time.time + 1f;
			if (string.IsNullOrWhiteSpace(Experimental.targetNotification))
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> Set a notification text first.", -1, true);
				return;
			}
			foreach (Player player in PhotonNetwork.PlayerList)
			{
				if (player != null && !player.IsLocal)
				{
					ConsoleClient.Notify(player, Experimental.targetNotification);
				}
			}
		}

		// Token: 0x0600039C RID: 924 RVA: 0x0001A1CA File Offset: 0x000183CA
		public static void GetMenuUsers()
		{
			Console.indicatorDelay = Time.time + 2f;
			Console.ExecuteCommand("isusing", ReceiverGroup.All, Array.Empty<object>());
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0001A1EC File Offset: 0x000183EC
		public static void AdminLaser()
		{
			if (Main.leftPrimary || Main.rightPrimary)
			{
				Vector3 vector = Main.rightPrimary ? VRRig.LocalRig.rightHandTransform.right : (-VRRig.LocalRig.leftHandTransform.right);
				Vector3 a = (Main.rightPrimary ? VRRig.LocalRig.rightHandTransform.position : VRRig.LocalRig.leftHandTransform.position) + vector * 0.1f;
				try
				{
					RaycastHit raycastHit;
					Physics.Raycast(a + vector / 3f, vector, out raycastHit, 512f, Main.NoInvisLayerMask());
					VRRig componentInParent = raycastHit.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Console.ExecuteCommand("silkick", ReceiverGroup.All, new object[]
						{
							RigUtilities.GetPlayerFromVRRig(componentInParent).UserId
						});
					}
				}
				catch
				{
				}
				if (Time.time > Experimental.adminEventDelay)
				{
					Experimental.adminEventDelay = Time.time + 0.1f;
					Console.ExecuteCommand("laser", ReceiverGroup.All, new object[]
					{
						true,
						Main.rightPrimary
					});
				}
			}
			bool flag = Main.leftPrimary || Main.rightPrimary;
			if (Experimental.lastLasering && !flag)
			{
				Console.ExecuteCommand("laser", ReceiverGroup.All, new object[]
				{
					false,
					false
				});
			}
			Experimental.lastLasering = flag;
		}

		// Token: 0x0600039E RID: 926 RVA: 0x0001A370 File Offset: 0x00018570
		public static void AdminBeam()
		{
			if (Main.rightTrigger > 0.5f && Time.time > Experimental.beamDelay)
			{
				Experimental.beamDelay = Time.time + 0.05f;
				Color color = Color.HSVToRGB((float)Time.frameCount / 180f % 1f, 1f, 1f);
				Console.ExecuteCommand("lr", ReceiverGroup.All, new object[]
				{
					color.r,
					color.g,
					color.b,
					color.a,
					0.5f,
					GorillaTagger.Instance.headCollider.transform.position + new Vector3(0f, 0.5f, 0f),
					GorillaTagger.Instance.headCollider.transform.position + new Vector3(Mathf.Cos((float)Time.frameCount / 30f) * 100f, 0.5f, Mathf.Sin((float)Time.frameCount / 30f) * 100f),
					0.1f
				});
			}
		}

		// Token: 0x0600039F RID: 927 RVA: 0x0001A4C0 File Offset: 0x000186C0
		public static void AdminFractals()
		{
			if (Main.rightTrigger > 0.5f && !Experimental.lastTriggerLaserSpam)
			{
				Experimental.startTimeTrigger = Time.time;
			}
			Experimental.lastTriggerLaserSpam = (Main.rightTrigger > 0.5f);
			if (Main.rightTrigger > 0.5f && Time.time > Experimental.beamDelay)
			{
				Experimental.beamDelay = Time.time + 0.5f;
				Color.HSVToRGB((float)Time.frameCount / 180f % 1f, 1f, 1f);
				Console.ExecuteCommand("lr", ReceiverGroup.All, new object[]
				{
					"lr",
					0f,
					1f,
					1f,
					0.3f,
					0.25f,
					GorillaTagger.Instance.bodyCollider.transform.position,
					GorillaTagger.Instance.headCollider.transform.position + new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized * 1000f,
					20f - (Time.time - Experimental.startTimeTrigger)
				});
			}
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x0001A640 File Offset: 0x00018840
		public static void FlyAllUsing()
		{
			if (Time.time > Experimental.adminEventDelay)
			{
				Experimental.adminEventDelay = Time.time + 0.05f;
				Console.ExecuteCommand("vel", ReceiverGroup.Others, new object[]
				{
					new Vector3(0f, 10f, 0f)
				});
			}
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0001A698 File Offset: 0x00018898
		public static void BouncyAllUsing()
		{
			if (Time.time > Experimental.adminEventDelay)
			{
				Experimental.adminEventDelay = Time.time + 0.05f;
				foreach (VRRig vrrig in Enumerable.Select<Player, VRRig>(Enumerable.ToList<Player>(Enumerable.Where<Player>(Console.userDictionary.Keys, (Player u) => !u.IsLocal)), (Player player) => RigUtilities.GetVRRigFromPlayer(player)))
				{
					RaycastHit raycastHit;
					if (Physics.Raycast(vrrig.bodyTransform.position - new Vector3(0f, 0.2f, 0f), Vector3.down, out raycastHit, 512f, GTPlayer.Instance.locomotionEnabledLayers) && raycastHit.distance < 0.1f)
					{
						Vector3 normal = raycastHit.normal;
						Vector3 vector = Vector3.Reflect(vrrig.LatestVelocity(), normal) * 2f;
						Console.ExecuteCommand("vel", vrrig.GetPlayer().ActorNumber, new object[]
						{
							vector
						});
					}
				}
			}
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x0001A7F0 File Offset: 0x000189F0
		public static void AdminBringGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true) && Time.time > Experimental.adminEventDelay)
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Experimental.adminEventDelay = Time.time + 0.1f;
						Console.ExecuteCommand("tpnv", RigUtilities.GetPlayerFromVRRig(componentInParent).ActorNumber, new object[]
						{
							GorillaTagger.Instance.headCollider.transform.position + new Vector3(0f, 1.5f, 0f)
						});
					}
				}
			}
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0001A8B4 File Offset: 0x00018AB4
		public static void BringAllUsing()
		{
			if (Time.time > Experimental.adminEventDelay)
			{
				Experimental.adminEventDelay = Time.time + 0.05f;
				Console.ExecuteCommand("tpnv", ReceiverGroup.Others, new object[]
				{
					GorillaTagger.Instance.headCollider.transform.position + new Vector3(0f, 1.5f, 0f)
				});
			}
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x0001A924 File Offset: 0x00018B24
		public static void AdminOrganizeGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true) && Time.time > Experimental.adminEventDelay)
				{
					List<Player> list = Enumerable.ToList<Player>(Enumerable.Where<Player>(Console.userDictionary.Keys, (Player u) => !u.IsLocal));
					if (list.Count == 1)
					{
						Console.ExecuteCommand("tpnv", Enumerable.FirstOrDefault<Player>(list).ActorNumber, new object[]
						{
							item.transform.position
						});
						return;
					}
					float num = 0.8f;
					for (int i = 0; i < list.Count; i++)
					{
						Console.ExecuteCommand("tpnv", list[i].ActorNumber, new object[]
						{
							item.transform.position - Vector3.right * ((float)(list.Count - 1) * num / 2f) + Vector3.right * (num * (float)i)
						});
					}
					Experimental.adminEventDelay = Time.time + 0.05f;
				}
			}
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0001AA68 File Offset: 0x00018C68
		public static void BringHandAllUsing()
		{
			if (Time.time > Experimental.adminEventDelay)
			{
				Experimental.adminEventDelay = Time.time + 0.05f;
				Console.ExecuteCommand("tpnv", ReceiverGroup.Others, new object[]
				{
					ControllerUtilities.GetTrueRightHand().Item1 + ControllerUtilities.GetTrueRightHand().Item4
				});
			}
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0001AAC4 File Offset: 0x00018CC4
		public static void BringHeadAllUsing()
		{
			if (Time.time > Experimental.adminEventDelay)
			{
				Experimental.adminEventDelay = Time.time + 0.05f;
				Console.ExecuteCommand("tpnv", ReceiverGroup.Others, new object[]
				{
					GorillaTagger.Instance.headCollider.transform.position + GorillaTagger.Instance.headCollider.transform.forward
				});
			}
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0001AB34 File Offset: 0x00018D34
		public static void OrbitAllUsing()
		{
			if (Time.time > Experimental.adminEventDelay)
			{
				Experimental.adminEventDelay = Time.time + 0.05f;
				Console.ExecuteCommand("tpnv", ReceiverGroup.Others, new object[]
				{
					GorillaTagger.Instance.headCollider.transform.position + new Vector3(Mathf.Cos((float)Time.frameCount / 20f), 0.5f, Mathf.Sin((float)Time.frameCount / 20f))
				});
			}
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0001ABBC File Offset: 0x00018DBC
		public static void ConfirmNotifyAllUsing()
		{
			Console.ExecuteCommand("notify", ReceiverGroup.All, new object[]
			{
				(ServerData.Administrators[PhotonNetwork.LocalPlayer.UserId] == "kingofnetflix") ? "Yes, I am kingofnetflix. I made the menu." : ("Yes, I am " + ServerData.Administrators[PhotonNetwork.LocalPlayer.UserId] + ". I am a Console admin.")
			});
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0001AC28 File Offset: 0x00018E28
		public static void AdminSpoofCosmetics(bool forceRun = false)
		{
			if (NetworkSystem.Instance.InRoom && (Experimental.oldCosmetics != CosmeticsController.instance.currentWornSet.ToPackedIDArray() || forceRun))
			{
				Experimental.oldCosmetics = CosmeticsController.instance.currentWornSet.ToPackedIDArray();
				string[] array = Enumerable.ToArray<string>(Enumerable.Where<string>(CosmeticsController.instance.currentWornSet.ToDisplayNameArray(), (string c) => !string.Equals(c, "NOTHING", StringComparison.OrdinalIgnoreCase)));
				string command = "cosmetics";
				ReceiverGroup target = ReceiverGroup.Others;
				object[] parameters = array;
				Console.ExecuteCommand(command, target, parameters);
				GorillaTagger.Instance.myVRRig.SendRPC("RPC_UpdateCosmeticsWithTryonPacked", RpcTarget.Others, new object[]
				{
					CosmeticsController.instance.currentWornSet.ToPackedIDArray(),
					CosmeticsController.instance.tryOnSet.ToPackedIDArray(),
					false
				});
			}
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0001AD14 File Offset: 0x00018F14
		public static void OnPlayerJoinSpoof(NetPlayer player)
		{
			string[] array = Enumerable.ToArray<string>(Enumerable.Where<string>(CosmeticsController.instance.currentWornSet.ToDisplayNameArray(), (string c) => !string.Equals(c, "NOTHING", StringComparison.OrdinalIgnoreCase)));
			string command = "cosmetics";
			int[] targets = new int[]
			{
				player.ActorNumber
			};
			object[] parameters = array;
			Console.ExecuteCommand(command, targets, parameters);
			GorillaTagger.Instance.myVRRig.SendRPC("RPC_UpdateCosmeticsWithTryonPacked", RpcTarget.Others, new object[]
			{
				CosmeticsController.instance.currentWornSet.ToPackedIDArray(),
				CosmeticsController.instance.tryOnSet.ToPackedIDArray(),
				false
			});
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0001ADC4 File Offset: 0x00018FC4
		public static void MiniTravis()
		{
			if (!NetworkedAssets.IsAdmin || Experimental.miniTravisInstance != null || Experimental.miniTravisLoading)
			{
				return;
			}
			Experimental.miniTravisLoading = true;
			NetworkSystem instance3 = NetworkSystem.Instance;
			DelegateListProcessorPlusMinus<DelegateListProcessor, Action> onReturnedToSinglePlayer = instance3.OnReturnedToSinglePlayer;
			Action right;
			if ((right = Experimental.<>O.<3>__CleanupMiniTravis) == null)
			{
				right = (Experimental.<>O.<3>__CleanupMiniTravis = new Action(Experimental.CleanupMiniTravis));
			}
			instance3.OnReturnedToSinglePlayer = onReturnedToSinglePlayer - right;
			NetworkSystem instance2 = NetworkSystem.Instance;
			DelegateListProcessorPlusMinus<DelegateListProcessor, Action> onReturnedToSinglePlayer2 = instance2.OnReturnedToSinglePlayer;
			Action right2;
			if ((right2 = Experimental.<>O.<3>__CleanupMiniTravis) == null)
			{
				right2 = (Experimental.<>O.<3>__CleanupMiniTravis = new Action(Experimental.CleanupMiniTravis));
			}
			instance2.OnReturnedToSinglePlayer = onReturnedToSinglePlayer2 + right2;
			LocalAssets.Spawn("minitravis", "travisscott", delegate()
			{
				if (!(VRRig.LocalRig != null) || !(VRRig.LocalRig.leftHandTransform != null))
				{
					return null;
				}
				return VRRig.LocalRig.leftHandTransform.parent;
			}, new Vector3(-0.6f, 0.2f, 0f), new Vector3(80f, 160f, 180f), delegate(GameObject instance)
			{
				Experimental.miniTravisLoading = false;
				Experimental.miniTravisInstance = instance;
				if (instance == null)
				{
					NetworkSystem instance4 = NetworkSystem.Instance;
					DelegateListProcessorPlusMinus<DelegateListProcessor, Action> onReturnedToSinglePlayer3 = instance4.OnReturnedToSinglePlayer;
					Action right3;
					if ((right3 = Experimental.<>O.<3>__CleanupMiniTravis) == null)
					{
						right3 = (Experimental.<>O.<3>__CleanupMiniTravis = new Action(Experimental.CleanupMiniTravis));
					}
					instance4.OnReturnedToSinglePlayer = onReturnedToSinglePlayer3 - right3;
					NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> Mini Travis asset could not be loaded.", 5000, true);
					return;
				}
				NetworkedAssets.BroadcastAnchored("MiniTravis", "minitravis", "travisscott", 1, new Vector3(-0.6f, 0.2f, 0f), new Vector3(80f, 160f, 180f), Vector3.one, null, null);
			});
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0001AEC8 File Offset: 0x000190C8
		public static void UMiniTravis()
		{
			Experimental.CleanupMiniTravis();
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0001AED0 File Offset: 0x000190D0
		private static void CleanupMiniTravis()
		{
			Experimental.miniTravisLoading = false;
			NetworkedAssets.Clear("MiniTravis");
			NetworkSystem instance = NetworkSystem.Instance;
			DelegateListProcessorPlusMinus<DelegateListProcessor, Action> onReturnedToSinglePlayer = instance.OnReturnedToSinglePlayer;
			Action right;
			if ((right = Experimental.<>O.<3>__CleanupMiniTravis) == null)
			{
				right = (Experimental.<>O.<3>__CleanupMiniTravis = new Action(Experimental.CleanupMiniTravis));
			}
			instance.OnReturnedToSinglePlayer = onReturnedToSinglePlayer - right;
			LocalAssets.Destroy(Experimental.miniTravisInstance);
			Experimental.miniTravisInstance = null;
		}

		// Token: 0x0400018A RID: 394
		public static readonly string[] ConcertVideoNames = new string[]
		{
			"MOJO JOJO",
			"New Tank",
			"CRANK",
			"Over",
			"POP OUT",
			"OPM BABI",
			"Long Time",
			"Punk Monk",
			"R.I.P. Fredo (Notice Me)",
			"Foreign",
			"Sky",
			"FINE SHIT",
			"JumpOutTheHouse",
			"Lean 4 Real",
			"DIAMONDS SPECIAL",
			"RADAR",
			"Mileage",
			"Rockstar Made",
			"SOME MORE",
			"I SEEEE YOU BABY BOI",
			"DRUGS GOT ME NUMB",
			"OLYMPIAN",
			"F33l Lik3 Dyin",
			"BACKD00R"
		};

		// Token: 0x0400018B RID: 395
		public static readonly string[] VideoNames = new string[]
		{
			"Elliot Likes Femboys",
			"Dancing Monkeys",
			"Sky - Carti",
			"Over - Carti",
			"Rendezvous - Don Toliver",
			"wokeuplikethis* - Carti",
			"GPT Mod Menu - SoupVR",
			"Did you pray today?",
			"Zimble Mod Checker",
			"Crazy Russian Guy",
			"Tom Holland Moment",
			"Im a Korean",
			"ShibaGT Gold Rat",
			"USA Rat",
			"Press Option 1 Now",
			"Zimble Bad Boy",
			"Caramell Dansen",
			"How to Protect Your Shopping Trolley From Improvised Explosives",
			"Theo Does Snacks",
			"ZlothY Locura",
			"Skidding is a Crime",
			"Rizz",
			"Shimmy Shimmy ya",
			"You got me jumping like",
			"Guardians of the Galaxy Vol 2",
			"Five Nights at Freddy's 2",
			"Cloudy with a Chance of Meatballs",
			"White Chicks"
		};

		// Token: 0x0400018C RID: 396
		public static readonly string[] VideoUrls = new string[]
		{
			"https://files.hamburbur.org/ElliotLikesFemboys.mp4",
			"https://github.com/ZlothY29IQ/Mod-Resources/raw/refs/heads/main/monkeys_dancing.mp4",
			"https://github.com/ZlothY29IQ/Mod-Resources/raw/refs/heads/main/Playboi%20Cart%20-%20Sky.mp4",
			"https://files.hamburbur.org/Over-PlayboiCarti.mp4",
			"https://files.hamburbur.org/Rendezvous-DonToliver.mp4",
			"https://github.com/ZlothY29IQ/Mod-Resources/raw/refs/heads/main/REmZhFKmOmo.mp4",
			"https://files.hamburbur.org/gptmodmenu-soupvr.mp4",
			"https://files.hamburbur.org/didyoupraytoday.mp4",
			"https://files.hamburbur.org/zimblemodchecker.mov",
			"https://files.hamburbur.org/crazyrussianguy.mp4",
			"https://files.hamburbur.org/tomhollandmoment.mp4",
			"https://files.hamburbur.org/imakorean.mov",
			"https://files.hamburbur.org/shibagoldrat.mov",
			"https://files.hamburbur.org/usamenu.mp4",
			"https://files.hamburbur.org/gorilla-tag-gorilla.mp4",
			"https://files.hamburbur.org/zimblebadboy.mp4",
			"https://files.hamburbur.org/caramelldansen.mp4",
			"https://files.hamburbur.org/How%20to%20Protect%20Your%20Shopping%20Trolley%20From%20Improvised%20Explosives.mp4",
			"https://files.hamburbur.org/TheoDoesSnacks.mov",
			"https://files.hamburbur.org/ZlothYLocura.mov",
			"https://files.hamburbur.org/SkiddingIsACrime.mp4",
			"https://files.hamburbur.org/rizz.mp4",
			"https://files.hamburbur.org/shimmy%20shimmy%20ya%20but%20high%20quality%20(full).mp4",
			"https://files.hamburbur.org/YouGotMeJumpingLike.mov",
			"https://files.hamburbur.org/Guardians%20of%20the%20Galaxy%20Vol.%202%20(2017)%20(Awafim.tv).mp4",
			"https://files.hamburbur.org/FNaF2_UnityReady.mp4",
			"https://files.hamburbur.org/Cloudy-With-A-Chance-Of-Meatballs-2009-1080p-BluRay.mp4",
			"https://files.hamburbur.org/White%20Chicks%202004%201080p.mp4"
		};

		// Token: 0x0400018D RID: 397
		public static readonly string[] FlashEffectNames = new string[]
		{
			"Zoom Body Trail",
			"Ares Body Trail"
		};

		// Token: 0x0400018E RID: 398
		private static int concertVideoIndex;

		// Token: 0x0400018F RID: 399
		private static int videoIndex;

		// Token: 0x04000190 RID: 400
		private static int flashEffectIndex;

		// Token: 0x04000191 RID: 401
		private static readonly Dictionary<string, Experimental.LocalPropState> localProps = new Dictionary<string, Experimental.LocalPropState>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04000192 RID: 402
		private static bool cleanupHooked;

		// Token: 0x04000193 RID: 403
		private static bool bigAssetsEnabled;

		// Token: 0x04000194 RID: 404
		private static bool fogSaved;

		// Token: 0x04000195 RID: 405
		private static bool fogPreviousEnabled;

		// Token: 0x04000196 RID: 406
		private static Color fogPreviousColor;

		// Token: 0x04000197 RID: 407
		private static float fogPreviousDensity;

		// Token: 0x04000198 RID: 408
		private static FogMode fogPreviousMode;

		// Token: 0x04000199 RID: 409
		private static readonly Dictionary<Renderer, Material> oldMats = new Dictionary<Renderer, Material>();

		// Token: 0x0400019A RID: 410
		public static int restartIndex;

		// Token: 0x0400019B RID: 411
		public static float restartDelay;

		// Token: 0x0400019C RID: 412
		public static Vector3 restartPosition;

		// Token: 0x0400019D RID: 413
		public static string restartRoom;

		// Token: 0x0400019E RID: 414
		private static float adminEventDelay;

		// Token: 0x0400019F RID: 415
		private static float adminKickAllDelay;

		// Token: 0x040001A0 RID: 416
		public static List<string> platExcluded = new List<string>();

		// Token: 0x040001A1 RID: 417
		public static bool AdminPlatformsLastLeft;

		// Token: 0x040001A2 RID: 418
		public static bool AdminPlatformsLastRight;

		// Token: 0x040001A3 RID: 419
		public static Vector3 speedLastVel;

		// Token: 0x040001A4 RID: 420
		private static float jumpscareDelay;

		// Token: 0x040001A5 RID: 421
		public static bool muted;

		// Token: 0x040001A6 RID: 422
		private static readonly Dictionary<VRRig, Coroutine> freezePool = new Dictionary<VRRig, Coroutine>();

		// Token: 0x040001A7 RID: 423
		private static readonly List<int> FullActorNumbers = new List<int>();

		// Token: 0x040001A8 RID: 424
		private static bool lastInRoom2;

		// Token: 0x040001A9 RID: 425
		private static int lastPlayerCount2 = -1;

		// Token: 0x040001AA RID: 426
		private static float stdell;

		// Token: 0x040001AB RID: 427
		private static VRRig thestrangled;

		// Token: 0x040001AC RID: 428
		private static VRRig thestrangledleft;

		// Token: 0x040001AD RID: 429
		private static float lastnetscale = 1f;

		// Token: 0x040001AE RID: 430
		private static float scalenetdel;

		// Token: 0x040001AF RID: 431
		private static int lastplayercount;

		// Token: 0x040001B0 RID: 432
		private static Vector3 whereOriginalPlayerPos = Vector3.zero;

		// Token: 0x040001B1 RID: 433
		private static Vector3 originalMePosition = Vector3.zero;

		// Token: 0x040001B2 RID: 434
		private static bool lastInRoom;

		// Token: 0x040001B3 RID: 435
		private static int lastPlayerCount = -1;

		// Token: 0x040001B4 RID: 436
		public static bool userTagHooked;

		// Token: 0x040001B5 RID: 437
		private static readonly Dictionary<VRRig, GameObject> nametags = new Dictionary<VRRig, GameObject>();

		// Token: 0x040001B6 RID: 438
		public static bool tracerTagHooked;

		// Token: 0x040001B7 RID: 439
		private static readonly Dictionary<VRRig, string> menuUsers = new Dictionary<VRRig, string>();

		// Token: 0x040001B8 RID: 440
		public static readonly Dictionary<string, string> onConduct = new Dictionary<string, string>();

		// Token: 0x040001B9 RID: 441
		public static float FindUserTime;

		// Token: 0x040001BA RID: 442
		public static bool isUserFound;

		// Token: 0x040001BB RID: 443
		private static float thingdeb;

		// Token: 0x040001BC RID: 444
		public static string targetRoom;

		// Token: 0x040001BD RID: 445
		public static string targetNotification;

		// Token: 0x040001BE RID: 446
		private static float adminNotifyAllDelay;

		// Token: 0x040001BF RID: 447
		private static bool lastLasering;

		// Token: 0x040001C0 RID: 448
		private static float beamDelay;

		// Token: 0x040001C1 RID: 449
		private static float startTimeTrigger;

		// Token: 0x040001C2 RID: 450
		private static bool lastTriggerLaserSpam;

		// Token: 0x040001C3 RID: 451
		public static int[] oldCosmetics;

		// Token: 0x040001C4 RID: 452
		public static int[] oldTryOn;

		// Token: 0x040001C5 RID: 453
		private static GameObject miniTravisInstance;

		// Token: 0x040001C6 RID: 454
		private static bool miniTravisLoading;

		// Token: 0x020001DB RID: 475
		private sealed class LocalPropState
		{
			// Token: 0x0400095F RID: 2399
			public GameObject Instance;

			// Token: 0x04000960 RID: 2400
			public bool Loading;

			// Token: 0x04000961 RID: 2401
			public bool Cancelled;
		}

		// Token: 0x020001DC RID: 476
		public static class shibaholdable
		{
			// Token: 0x06001090 RID: 4240 RVA: 0x000BA6CC File Offset: 0x000B88CC
			public static void Enable()
			{
				Experimental.EnableProp("ShibaHoldable", "shibaholdable", "shiba", 2, Vector3.zero, Vector3.zero, Vector3.one, null, null, null);
			}

			// Token: 0x06001091 RID: 4241 RVA: 0x000BA700 File Offset: 0x000B8900
			public static void Disable()
			{
				Experimental.DisableProp("ShibaHoldable");
			}
		}

		// Token: 0x020001DD RID: 477
		public static class pigeon
		{
			// Token: 0x06001092 RID: 4242 RVA: 0x000BA70C File Offset: 0x000B890C
			public static void Enable()
			{
				Experimental.EnableProp("Pigeon", "pigeon", "Pigeon", 2, Vector3.zero, Vector3.zero, Vector3.one, null, null, null);
			}

			// Token: 0x06001093 RID: 4243 RVA: 0x000BA740 File Offset: 0x000B8940
			public static void Disable()
			{
				Experimental.DisableProp("Pigeon");
			}
		}

		// Token: 0x020001DE RID: 478
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000962 RID: 2402
			public static Action <0>__CleanupAllLocalProps;

			// Token: 0x04000963 RID: 2403
			public static Action<EventData> <1>__AdminUserTagSys;

			// Token: 0x04000964 RID: 2404
			public static Action<EventData> <2>__AdminTracerSys;

			// Token: 0x04000965 RID: 2405
			public static Action <3>__CleanupMiniTravis;
		}
	}
}
