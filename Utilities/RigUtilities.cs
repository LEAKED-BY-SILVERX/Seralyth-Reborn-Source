using System;
using System.Collections.Generic;
using System.Linq;
using Photon.Pun;
using Photon.Realtime;
using PlayFab;
using PlayFab.ClientModels;
using SeralythReborn.Extensions;
using UnityEngine;

namespace SeralythReborn.Utilities
{
	// Token: 0x02000036 RID: 54
	public class RigUtilities
	{
		// Token: 0x060001AD RID: 429 RVA: 0x0000F538 File Offset: 0x0000D738
		public static VRRig GetVRRigFromPlayer(NetPlayer p)
		{
			return GorillaGameManager.StaticFindRigForPlayer(p);
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000F540 File Offset: 0x0000D740
		public static NetPlayer GetPlayerFromVRRig(VRRig p)
		{
			return p.Creator ?? NetworkSystem.Instance.GetPlayer(NetworkSystem.Instance.GetOwningPlayerID(p.rigSerializer.gameObject));
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000F56C File Offset: 0x0000D76C
		public static NetPlayer GetPlayerFromID(string id)
		{
			return Enumerable.FirstOrDefault<Player>(PhotonNetwork.PlayerList, (Player player) => player.UserId == id);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000F5A1 File Offset: 0x0000D7A1
		public static Player NetPlayerToPlayer(NetPlayer p)
		{
			return p.GetPlayerRef();
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000F5A9 File Offset: 0x0000D7A9
		public static Player GetRandomPlayer(bool includeSelf = false)
		{
			if (!includeSelf)
			{
				return PhotonNetwork.PlayerListOthers[Random.Range(0, PhotonNetwork.PlayerListOthers.Length)];
			}
			return PhotonNetwork.PlayerList[Random.Range(0, PhotonNetwork.PlayerList.Length)];
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000F5D5 File Offset: 0x0000D7D5
		public static VRRig GetTargetPlayer(float targetChangeDelay = 1f)
		{
			if (Time.time <= RigUtilities.rigTargetChange && RigUtilities.rigTarget.Active())
			{
				return RigUtilities.rigTarget;
			}
			RigUtilities.rigTargetChange = Time.time + targetChangeDelay;
			RigUtilities.rigTarget = RigUtilities.GetRandomVRRig(false);
			return RigUtilities.rigTarget;
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000F611 File Offset: 0x0000D811
		public static VRRig GetRandomVRRig(bool includeSelf = false)
		{
			return RigUtilities.GetVRRigFromPlayer(RigUtilities.GetRandomPlayer(includeSelf));
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000F623 File Offset: 0x0000D823
		public static NetworkView GetNetworkViewFromVRRig(VRRig p)
		{
			return p.netView;
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000F62B File Offset: 0x0000D82B
		public static PhotonView GetPhotonViewFromVRRig(VRRig p)
		{
			return RigUtilities.GetNetworkViewFromVRRig(p).GetView;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000F638 File Offset: 0x0000D838
		public static VRRig GetClosestVRRig()
		{
			return VRRig.LocalRig.GetClosest();
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000F644 File Offset: 0x0000D844
		public static string GetCreationDate(string input, Action<string> onTranslated = null, string format = "MMMM dd, yyyy h:mm tt")
		{
			string result;
			if (RigUtilities.creationDateCache.TryGetValue(input, out result))
			{
				return result;
			}
			if (!RigUtilities.waitingForCreationDate.ContainsKey(input))
			{
				RigUtilities.waitingForCreationDate[input] = Time.time + 10f;
				RigUtilities.GetCreationCoroutine(input, onTranslated, format);
			}
			else
			{
				if (Time.time <= RigUtilities.waitingForCreationDate[input])
				{
					return "Loading...";
				}
				RigUtilities.waitingForCreationDate[input] = Time.time + 10f;
				RigUtilities.GetCreationCoroutine(input, onTranslated, format);
			}
			return "Loading...";
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000F6CC File Offset: 0x0000D8CC
		public static void GetCreationCoroutine(string userId, Action<string> onTranslated = null, string format = "MMMM dd, yyyy h:mm tt")
		{
			string obj;
			if (!RigUtilities.creationDateCache.TryGetValue(userId, out obj))
			{
				PlayFabClientAPI.GetAccountInfo(new GetAccountInfoRequest
				{
					PlayFabId = userId
				}, delegate(GetAccountInfoResult result)
				{
					string text = result.AccountInfo.Created.ToString(format);
					RigUtilities.creationDateCache[userId] = text;
					Action<string> onTranslated3 = onTranslated;
					if (onTranslated3 == null)
					{
						return;
					}
					onTranslated3(text);
				}, delegate
				{
					RigUtilities.creationDateCache[userId] = "Error";
					Action<string> onTranslated3 = onTranslated;
					if (onTranslated3 == null)
					{
						return;
					}
					onTranslated3("Error");
				}, null, null);
				return;
			}
			Action<string> onTranslated2 = onTranslated;
			if (onTranslated2 == null)
			{
				return;
			}
			onTranslated2(obj);
		}

		// Token: 0x040000F2 RID: 242
		private static VRRig rigTarget;

		// Token: 0x040000F3 RID: 243
		private static float rigTargetChange;

		// Token: 0x040000F4 RID: 244
		public static readonly Dictionary<string, float> waitingForCreationDate = new Dictionary<string, float>();

		// Token: 0x040000F5 RID: 245
		public static readonly Dictionary<string, string> creationDateCache = new Dictionary<string, string>();
	}
}
