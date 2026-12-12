using System;
using System.Collections;
using System.Collections.Generic;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using Sotion.ConsoleSdk;
using UnityEngine;

namespace SeralythReborn.Mods
{
	// Token: 0x020000A7 RID: 167
	internal sealed class NetworkedAssetListener : MonoBehaviour
	{
		// Token: 0x060006D4 RID: 1748 RVA: 0x0003EB97 File Offset: 0x0003CD97
		private void Awake()
		{
			this.Hook();
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x0003EB9F File Offset: 0x0003CD9F
		private void Update()
		{
			if (!this.hooked)
			{
				this.Hook();
			}
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x0003EBB0 File Offset: 0x0003CDB0
		private void Hook()
		{
			if (this.hooked || PhotonNetwork.NetworkingClient == null || NetworkSystem.Instance == null)
			{
				return;
			}
			PhotonNetwork.NetworkingClient.EventReceived += this.OnEvent;
			NetworkSystem.Instance.OnPlayerLeft += this.OnPlayerLeft;
			NetworkSystem.Instance.OnReturnedToSinglePlayer += this.ClearAll;
			this.hooked = true;
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x0003EC3C File Offset: 0x0003CE3C
		private void OnDestroy()
		{
			if (this.hooked)
			{
				if (PhotonNetwork.NetworkingClient != null)
				{
					PhotonNetwork.NetworkingClient.EventReceived -= this.OnEvent;
				}
				if (NetworkSystem.Instance != null)
				{
					NetworkSystem.Instance.OnPlayerLeft -= this.OnPlayerLeft;
					NetworkSystem.Instance.OnReturnedToSinglePlayer -= this.ClearAll;
				}
			}
			this.ClearAll();
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x0003ECC3 File Offset: 0x0003CEC3
		private void OnPlayerLeft(NetPlayer player)
		{
			if (player != null)
			{
				this.ClearOwner(player.ActorNumber);
			}
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x0003ECD4 File Offset: 0x0003CED4
		private void OnEvent(EventData data)
		{
			if (data.Code == 179 && PhotonNetwork.InRoom)
			{
				object[] array = data.CustomData as object[];
				if (array != null && array.Length >= 2)
				{
					Room currentRoom = PhotonNetwork.CurrentRoom;
					Player player = (currentRoom != null) ? currentRoom.GetPlayer(data.Sender, false) : null;
					if (player == null || !AdminDirectory.IsAdmin(player.UserId))
					{
						return;
					}
					string a = NetworkedAssets.Text(array[0]);
					if (!(a == "spawn") || array.Length < 13)
					{
						if (a == "clear")
						{
							string text = NetworkedAssets.Text(array[1]);
							if (!string.IsNullOrEmpty(text))
							{
								this.Clear(text);
								return;
							}
						}
						else if (a == "clearall")
						{
							this.ClearOwner(NetworkedAssets.Int(array[1]));
						}
						return;
					}
					string id = NetworkedAssets.Text(array[1]);
					int owner = NetworkedAssets.Int(array[2]);
					if (string.IsNullOrEmpty(id) || this.remote.ContainsKey(id) || this.cancelled.Contains(id))
					{
						return;
					}
					this.pendingOwners[id] = owner;
					string text2 = NetworkedAssets.Text(array[3]);
					string text3 = NetworkedAssets.Text(array[4]);
					if (string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text3))
					{
						return;
					}
					int num = NetworkedAssets.Int(array[5]);
					Vector3 localPosition = NetworkedAssets.Unpack(array[6]);
					Vector3 localEuler = NetworkedAssets.Unpack(array[7]);
					Vector3 localScale = NetworkedAssets.Unpack(array[8]);
					Vector3 position = NetworkedAssets.Unpack(array[9]);
					Vector3 euler = NetworkedAssets.Unpack(array[10]);
					Vector3 scale = NetworkedAssets.Unpack(array[11]);
					string kind = NetworkedAssets.Text(array[12]);
					string videoPath = (array.Length > 13) ? NetworkedAssets.Text(array[13]) : "";
					string videoUrl = (array.Length > 14) ? NetworkedAssets.Text(array[14]) : "";
					if (num < 0)
					{
						LocalAssets.SpawnWorld(text2, text3, position, euler, scale, delegate(GameObject instance)
						{
							if (instance != null)
							{
								this.Register(id, owner, instance, kind, videoPath, videoUrl);
							}
						});
						return;
					}
					base.StartCoroutine(this.SpawnAnchored(id, owner, text2, text3, num, localPosition, localEuler, localScale, kind, videoPath, videoUrl));
					return;
				}
			}
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x0003EF24 File Offset: 0x0003D124
		private IEnumerator SpawnAnchored(string id, int owner, string bundle, string prefab, int anchor, Vector3 localPosition, Vector3 localEuler, Vector3 localScale, string kind, string videoPath, string videoUrl)
		{
			NetworkedAssetListener.<SpawnAnchored>d__11 <SpawnAnchored>d__ = new NetworkedAssetListener.<SpawnAnchored>d__11(0);
			<SpawnAnchored>d__.<>4__this = this;
			<SpawnAnchored>d__.id = id;
			<SpawnAnchored>d__.owner = owner;
			<SpawnAnchored>d__.bundle = bundle;
			<SpawnAnchored>d__.prefab = prefab;
			<SpawnAnchored>d__.anchor = anchor;
			<SpawnAnchored>d__.localPosition = localPosition;
			<SpawnAnchored>d__.localEuler = localEuler;
			<SpawnAnchored>d__.localScale = localScale;
			<SpawnAnchored>d__.kind = kind;
			<SpawnAnchored>d__.videoPath = videoPath;
			<SpawnAnchored>d__.videoUrl = videoUrl;
			return <SpawnAnchored>d__;
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x0003EF94 File Offset: 0x0003D194
		private static Transform AnchorOf(VRRig rig, int anchor)
		{
			if (rig == null)
			{
				return null;
			}
			switch (anchor)
			{
			case 0:
				if (!(rig.headMesh != null))
				{
					return null;
				}
				return rig.headMesh.transform;
			case 1:
				if (!(rig.leftHandTransform != null))
				{
					return null;
				}
				return rig.leftHandTransform.parent;
			case 2:
				if (!(rig.rightHandTransform != null))
				{
					return null;
				}
				return rig.rightHandTransform.parent;
			case 3:
				return rig.transform;
			default:
				return null;
			}
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x0003F020 File Offset: 0x0003D220
		private void Register(string id, int owner, GameObject instance, string kind, string videoPath, string videoUrl)
		{
			this.pendingOwners.Remove(id);
			if (instance == null || this.cancelled.Contains(id))
			{
				LocalAssets.Destroy(instance);
				return;
			}
			this.remote[id] = instance;
			this.owners[id] = owner;
			if (!string.IsNullOrEmpty(videoPath) && !string.IsNullOrEmpty(videoUrl))
			{
				LocalAssets.SetVideo(instance, videoPath, videoUrl);
			}
			if (kind == "nuke")
			{
				base.StartCoroutine(NetworkedAssetListener.NukeFall(instance));
				return;
			}
			if (kind == "cherry")
			{
				base.StartCoroutine(NetworkedAssetListener.CherryShow(instance));
			}
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x0003F0C8 File Offset: 0x0003D2C8
		private void Clear(string id)
		{
			this.cancelled.Add(id);
			this.pendingOwners.Remove(id);
			GameObject instance;
			if (this.remote.TryGetValue(id, out instance))
			{
				LocalAssets.Destroy(instance);
			}
			this.remote.Remove(id);
			this.owners.Remove(id);
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x0003F120 File Offset: 0x0003D320
		private void ClearOwner(int owner)
		{
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, int> keyValuePair in this.owners)
			{
				if (keyValuePair.Value == owner)
				{
					list.Add(keyValuePair.Key);
				}
			}
			foreach (KeyValuePair<string, int> keyValuePair2 in this.pendingOwners)
			{
				if (keyValuePair2.Value == owner)
				{
					this.cancelled.Add(keyValuePair2.Key);
				}
			}
			foreach (string id in list)
			{
				this.Clear(id);
			}
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x0003F224 File Offset: 0x0003D424
		private void ClearAll()
		{
			foreach (string text in this.pendingOwners.Keys)
			{
				this.cancelled.Add(text);
			}
			foreach (GameObject instance in this.remote.Values)
			{
				LocalAssets.Destroy(instance);
			}
			this.remote.Clear();
			this.owners.Clear();
			this.pendingOwners.Clear();
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x0003F2E8 File Offset: 0x0003D4E8
		private static IEnumerator NukeFall(GameObject nuke)
		{
			NetworkedAssetListener.<NukeFall>d__17 <NukeFall>d__ = new NetworkedAssetListener.<NukeFall>d__17(0);
			<NukeFall>d__.nuke = nuke;
			return <NukeFall>d__;
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x0003F2F7 File Offset: 0x0003D4F7
		private static IEnumerator CherryShow(GameObject beam)
		{
			NetworkedAssetListener.<CherryShow>d__18 <CherryShow>d__ = new NetworkedAssetListener.<CherryShow>d__18(0);
			<CherryShow>d__.beam = beam;
			return <CherryShow>d__;
		}

		// Token: 0x04000337 RID: 823
		private readonly Dictionary<string, GameObject> remote = new Dictionary<string, GameObject>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04000338 RID: 824
		private readonly Dictionary<string, int> owners = new Dictionary<string, int>();

		// Token: 0x04000339 RID: 825
		private readonly Dictionary<string, int> pendingOwners = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x0400033A RID: 826
		private readonly HashSet<string> cancelled = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x0400033B RID: 827
		private bool hooked;
	}
}
