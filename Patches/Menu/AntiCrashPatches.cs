using System;
using System.Collections.Generic;
using ExitGames.Client.Photon;
using GorillaExtensions;
using HarmonyLib;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200003F RID: 63
	public class AntiCrashPatches
	{
		// Token: 0x04000103 RID: 259
		public static bool enabled;

		// Token: 0x02000198 RID: 408
		[HarmonyPatch(typeof(VRRig), "DroppedByPlayer")]
		public class DroppedByPlayer
		{
			// Token: 0x06000FE6 RID: 4070 RVA: 0x000B9208 File Offset: 0x000B7408
			public static bool Prefix(VRRig __instance, VRRig grabbedByRig, Vector3 throwVelocity)
			{
				if (AntiCrashPatches.DroppedByPlayer.enabled && __instance.isLocal)
				{
					float num = 10000f;
					return throwVelocity.IsValid(num);
				}
				return true;
			}

			// Token: 0x04000924 RID: 2340
			public static bool enabled;
		}

		// Token: 0x02000199 RID: 409
		[HarmonyPatch(typeof(VRRig), "RequestCosmetics")]
		public class RequestCosmetics
		{
			// Token: 0x06000FE8 RID: 4072 RVA: 0x000B9240 File Offset: 0x000B7440
			public static bool Prefix(VRRig __instance)
			{
				if (AntiCrashPatches.enabled && __instance.isLocal)
				{
					AntiCrashPatches.RequestCosmetics.callTimestamps.Add(Time.time);
					AntiCrashPatches.RequestCosmetics.callTimestamps.RemoveAll((float t) => Time.time - t > 1f);
					return AntiCrashPatches.RequestCosmetics.callTimestamps.Count < 15;
				}
				return true;
			}

			// Token: 0x04000925 RID: 2341
			private static readonly List<float> callTimestamps = new List<float>();
		}

		// Token: 0x0200019A RID: 410
		[HarmonyPatch(typeof(VRRig), "RequestMaterialColor")]
		public class RequestMaterialColor
		{
			// Token: 0x06000FEB RID: 4075 RVA: 0x000B92BC File Offset: 0x000B74BC
			public static bool Prefix(VRRig __instance)
			{
				if (AntiCrashPatches.enabled && __instance.isLocal)
				{
					AntiCrashPatches.RequestMaterialColor.callTimestamps.Add(Time.time);
					AntiCrashPatches.RequestMaterialColor.callTimestamps.RemoveAll((float t) => Time.time - t > 1f);
					return AntiCrashPatches.RequestMaterialColor.callTimestamps.Count < 15;
				}
				return true;
			}

			// Token: 0x04000926 RID: 2342
			private static readonly List<float> callTimestamps = new List<float>();
		}

		// Token: 0x0200019B RID: 411
		[HarmonyPatch(typeof(DeployedChild), "Deploy")]
		public class Deploy
		{
			// Token: 0x06000FEE RID: 4078 RVA: 0x000B9335 File Offset: 0x000B7535
			public static void Prefix(DeployedChild __instance, DeployableObject parent, Vector3 launchPos, Quaternion launchRot, Vector3 releaseVel, bool isRemote = false)
			{
				if (AntiCrashPatches.enabled && parent.m_VRRig != VRRig.LocalRig)
				{
					float magnitude = releaseVel.magnitude;
					return;
				}
			}
		}

		// Token: 0x0200019C RID: 412
		[HarmonyPatch(typeof(LuauVm), "OnEvent")]
		public class LuauVmOnEvent
		{
			// Token: 0x06000FF0 RID: 4080 RVA: 0x000B9368 File Offset: 0x000B7568
			public static bool Prefix(EventData eventData)
			{
				if (AntiCrashPatches.enabled)
				{
					if (eventData.Code != 180)
					{
						return false;
					}
					Player player = PhotonNetwork.NetworkingClient.CurrentRoom.GetPlayer(eventData.Sender, false);
					object[] array = (eventData.CustomData == null) ? new object[0] : ((object[])eventData.CustomData);
					string a = (array.Length != 0) ? ((string)array[0]) : "";
					if (player != PhotonNetwork.LocalPlayer)
					{
						object obj = array[1];
						if (obj is double)
						{
							double num = (double)obj;
							if (num == (double)PhotonNetwork.LocalPlayer.ActorNumber && a == "leaveGame")
							{
								return false;
							}
						}
					}
				}
				return true;
			}
		}

		// Token: 0x0200019D RID: 413
		[HarmonyPatch(typeof(RoomInfo), "InternalCacheProperties")]
		public class InternalCacheProperties
		{
			// Token: 0x06000FF2 RID: 4082 RVA: 0x000B9419 File Offset: 0x000B7619
			public static bool Prefix(RoomInfo __instance, Hashtable propertiesToCache)
			{
				return __instance.masterClientId != PhotonNetwork.LocalPlayer.ActorNumber || propertiesToCache.Count != 1 || !propertiesToCache.ContainsKey(248) || !AntiCrashPatches.enabled;
			}
		}

		// Token: 0x0200019E RID: 414
		[HarmonyPatch(typeof(GameEntityManager), "JoinWithItemsRPC")]
		public class JoinWithItemsRPC
		{
			// Token: 0x06000FF4 RID: 4084 RVA: 0x000B9455 File Offset: 0x000B7655
			public static bool Prefix(GameEntityManager __instance, byte[] stateData, int[] netIds, int joiningActorNum, PhotonMessageInfo info)
			{
				return stateData.Length <= 255;
			}
		}

		// Token: 0x0200019F RID: 415
		[HarmonyPatch(typeof(GorillaWrappedSerializer), "FailedToSpawn")]
		public class FailedToSpawn
		{
			// Token: 0x06000FF6 RID: 4086 RVA: 0x000B946C File Offset: 0x000B766C
			public static bool Prefix(GorillaWrappedSerializer __instance)
			{
				if (AntiCrashPatches.enabled)
				{
					__instance.gameObject.SetActive(false);
					return false;
				}
				return true;
			}
		}

		// Token: 0x020001A0 RID: 416
		[HarmonyPatch(typeof(GTSignalRelay), "Photon.Realtime.IOnEventCallback.OnEvent", new Type[]
		{
			typeof(EventData)
		})]
		public class GTSignalRelayOnEvent
		{
			// Token: 0x06000FF8 RID: 4088 RVA: 0x000B948C File Offset: 0x000B768C
			public static bool Prefix(EventData eventData)
			{
				if (AntiCrashPatches.enabled && eventData.Code == 186)
				{
					object[] array = eventData.CustomData as object[];
					if (array != null)
					{
						if (array.Length == 0)
						{
							return false;
						}
						if (!(array[0] is int))
						{
							return false;
						}
					}
				}
				return true;
			}
		}
	}
}
