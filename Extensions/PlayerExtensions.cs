using System;
using System.Linq;
using ExitGames.Client.Photon;
using GorillaLocomotion;
using Photon.Pun;
using Photon.Realtime;
using SeralythReborn.Utilities;
using UnityEngine;

namespace SeralythReborn.Extensions
{
	// Token: 0x02000118 RID: 280
	public static class PlayerExtensions
	{
		// Token: 0x06000E3A RID: 3642 RVA: 0x000B24CD File Offset: 0x000B06CD
		public static Player GetPlayer(this NetPlayer self)
		{
			return RigUtilities.NetPlayerToPlayer(self);
		}

		// Token: 0x06000E3B RID: 3643 RVA: 0x000B24D5 File Offset: 0x000B06D5
		public static VRRig VRRig(this NetPlayer self)
		{
			return RigUtilities.GetVRRigFromPlayer(self);
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x000B24DD File Offset: 0x000B06DD
		public static bool InRoom(this NetPlayer self)
		{
			return Enumerable.Contains<NetPlayer>(NetworkSystem.Instance.AllNetPlayers, self);
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x000B24EF File Offset: 0x000B06EF
		public static Hashtable GetCustomProperties(this NetPlayer self)
		{
			return self.GetPlayer().CustomProperties;
		}

		// Token: 0x06000E3E RID: 3646 RVA: 0x000B24FC File Offset: 0x000B06FC
		public static VRRig VRRig(this Player self)
		{
			return RigUtilities.GetVRRigFromPlayer(self);
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x000B2509 File Offset: 0x000B0709
		public static bool InRoom(this Player self)
		{
			return Enumerable.Contains<Player>(PhotonNetwork.PlayerList, self);
		}

		// Token: 0x06000E40 RID: 3648 RVA: 0x000B2518 File Offset: 0x000B0718
		public static bool IsGrounded(this GorillaTagger tagger, float maxDistance = 0.15f)
		{
			return Physics.Raycast(tagger.bodyCollider.transform.position - new Vector3(0f, 0.2f, 0f), Vector3.down, maxDistance, GTPlayer.Instance.locomotionEnabledLayers);
		}
	}
}
