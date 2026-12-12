using System;
using System.Collections.Generic;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using SeralythReborn.Menu;
using Sotion.ConsoleSdk;
using UnityEngine;

namespace SeralythReborn.Mods
{
	// Token: 0x020000A6 RID: 166
	internal static class NetworkedAssets
	{
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x0003E77B File Offset: 0x0003C97B
		internal static bool IsAdmin
		{
			get
			{
				if (!Main.isAdmin)
				{
					Player localPlayer = PhotonNetwork.LocalPlayer;
					return AdminDirectory.IsAdmin((localPlayer != null) ? localPlayer.UserId : null);
				}
				return true;
			}
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x0003E79C File Offset: 0x0003C99C
		internal static void EnsureListener()
		{
			if (NetworkedAssets.listener != null)
			{
				return;
			}
			GameObject gameObject = new GameObject("Seralyth Networked Assets");
			Object.DontDestroyOnLoad(gameObject);
			NetworkedAssets.listener = gameObject.AddComponent<NetworkedAssetListener>();
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x0003E7C8 File Offset: 0x0003C9C8
		internal static void BroadcastAnchored(string key, string bundle, string prefab, int anchor, Vector3 localPosition, Vector3 localEuler, Vector3 localScale, string videoPath = null, string videoUrl = null)
		{
			if (!NetworkedAssets.IsAdmin || !PhotonNetwork.InRoom)
			{
				return;
			}
			NetworkedAssets.EnsureListener();
			string text = NetworkedAssets.NextId();
			NetworkedAssets.localSpawnIds[key] = text;
			NetworkedAssets.Send(new object[]
			{
				"spawn",
				text,
				PhotonNetwork.LocalPlayer.ActorNumber,
				bundle,
				prefab,
				anchor,
				NetworkedAssets.Pack(localPosition),
				NetworkedAssets.Pack(localEuler),
				NetworkedAssets.Pack(localScale),
				NetworkedAssets.Pack(Vector3.zero),
				NetworkedAssets.Pack(Vector3.zero),
				NetworkedAssets.Pack(Vector3.one),
				NetworkedAssets.KindOf(key),
				videoPath ?? "",
				videoUrl ?? ""
			});
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x0003E8A8 File Offset: 0x0003CAA8
		internal static void BroadcastWorld(string key, string bundle, string prefab, GameObject instance, string videoPath = null, string videoUrl = null)
		{
			if (!NetworkedAssets.IsAdmin || !PhotonNetwork.InRoom || instance == null)
			{
				return;
			}
			NetworkedAssets.EnsureListener();
			string text = NetworkedAssets.NextId();
			NetworkedAssets.localSpawnIds[key] = text;
			Transform transform = instance.transform;
			NetworkedAssets.Send(new object[]
			{
				"spawn",
				text,
				PhotonNetwork.LocalPlayer.ActorNumber,
				bundle,
				prefab,
				-1,
				NetworkedAssets.Pack(Vector3.zero),
				NetworkedAssets.Pack(Vector3.zero),
				NetworkedAssets.Pack(Vector3.one),
				NetworkedAssets.Pack(transform.position),
				NetworkedAssets.Pack(transform.eulerAngles),
				NetworkedAssets.Pack(transform.localScale),
				NetworkedAssets.KindOf(key),
				videoPath ?? "",
				videoUrl ?? ""
			});
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x0003E9A4 File Offset: 0x0003CBA4
		internal static void Clear(string key)
		{
			string text;
			if (string.IsNullOrEmpty(key) || !NetworkedAssets.localSpawnIds.TryGetValue(key, out text))
			{
				return;
			}
			NetworkedAssets.localSpawnIds.Remove(key);
			if (!NetworkedAssets.IsAdmin || !PhotonNetwork.InRoom)
			{
				return;
			}
			NetworkedAssets.Send(new object[]
			{
				"clear",
				text
			});
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x0003E9FB File Offset: 0x0003CBFB
		internal static void ClearAllLocal()
		{
			if (NetworkedAssets.IsAdmin && PhotonNetwork.InRoom)
			{
				NetworkedAssets.Send(new object[]
				{
					"clearall",
					PhotonNetwork.LocalPlayer.ActorNumber
				});
			}
			NetworkedAssets.localSpawnIds.Clear();
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x0003EA3A File Offset: 0x0003CC3A
		private static void Send(object[] payload)
		{
			PhotonNetwork.RaiseEvent(179, payload, new RaiseEventOptions
			{
				Receivers = ReceiverGroup.Others,
				CachingOption = EventCaching.DoNotCache
			}, SendOptions.SendReliable);
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x0003EA60 File Offset: 0x0003CC60
		private static string NextId()
		{
			Player localPlayer = PhotonNetwork.LocalPlayer;
			string str = ((localPlayer != null) ? localPlayer.ActorNumber : 0).ToString();
			string str2 = "-";
			int num = ++NetworkedAssets.counter;
			return str + str2 + num.ToString();
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x0003EAA5 File Offset: 0x0003CCA5
		private static string KindOf(string key)
		{
			if (key == "Nuke")
			{
				return "nuke";
			}
			if (!(key == "CherryBomb"))
			{
				return "prop";
			}
			return "cherry";
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x0003EAD2 File Offset: 0x0003CCD2
		internal static float[] Pack(Vector3 value)
		{
			return new float[]
			{
				value.x,
				value.y,
				value.z
			};
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x0003EAF8 File Offset: 0x0003CCF8
		internal static Vector3 Unpack(object value)
		{
			float[] array = value as float[];
			if (array != null && array.Length >= 3)
			{
				return new Vector3(array[0], array[1], array[2]);
			}
			if (value is Vector3)
			{
				return (Vector3)value;
			}
			object[] array2 = value as object[];
			if (array2 != null && array2.Length >= 3)
			{
				return new Vector3(Convert.ToSingle(array2[0]), Convert.ToSingle(array2[1]), Convert.ToSingle(array2[2]));
			}
			return Vector3.zero;
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x0003EB68 File Offset: 0x0003CD68
		internal static int Int(object value)
		{
			if (value != null)
			{
				return Convert.ToInt32(value);
			}
			return 0;
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x0003EB75 File Offset: 0x0003CD75
		internal static string Text(object value)
		{
			return (value as string) ?? "";
		}

		// Token: 0x04000333 RID: 819
		internal const byte EventCode = 179;

		// Token: 0x04000334 RID: 820
		private static readonly Dictionary<string, string> localSpawnIds = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04000335 RID: 821
		private static NetworkedAssetListener listener;

		// Token: 0x04000336 RID: 822
		private static int counter;
	}
}
