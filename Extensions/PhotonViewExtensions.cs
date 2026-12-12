using System;
using System.Linq;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;

namespace SeralythReborn.Extensions
{
	// Token: 0x02000117 RID: 279
	public static class PhotonViewExtensions
	{
		// Token: 0x06000E38 RID: 3640 RVA: 0x000B2304 File Offset: 0x000B0504
		public static void RPC(this PhotonView view, string methodName, object target, params object[] parameters)
		{
			if (target is RpcTarget)
			{
				RpcTarget target2 = (RpcTarget)target;
				view.RPC(methodName, target2, parameters);
				return;
			}
			Player player = target as Player;
			if (player == null)
			{
				return;
			}
			view.RPC(methodName, player, parameters);
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x000B2340 File Offset: 0x000B0540
		public static bool RPC(this PhotonView photonView, string methodName, RaiseEventOptions options, params object[] parameters)
		{
			if (photonView != null && parameters != null && !string.IsNullOrEmpty(methodName))
			{
				Hashtable hashtable = new Hashtable
				{
					{
						0,
						photonView.ViewID
					},
					{
						2,
						PhotonNetwork.ServerTimestamp
					},
					{
						3,
						methodName
					},
					{
						4,
						parameters
					}
				};
				if (photonView.Prefix > 0)
				{
					hashtable[1] = (short)photonView.Prefix;
				}
				if (PhotonNetwork.PhotonServerSettings.RpcList.Contains(methodName))
				{
					hashtable[5] = (byte)PhotonNetwork.PhotonServerSettings.RpcList.IndexOf(methodName);
				}
				if (options.Receivers == ReceiverGroup.All || (options.TargetActors != null && options.TargetActors.Contains(NetworkSystem.Instance.LocalPlayer.ActorNumber)))
				{
					if (options.Receivers == ReceiverGroup.All)
					{
						options.Receivers = ReceiverGroup.Others;
					}
					if (options.TargetActors != null && options.TargetActors.Contains(NetworkSystem.Instance.LocalPlayer.ActorNumber))
					{
						options.TargetActors = Enumerable.ToArray<int>(Enumerable.Where<int>(options.TargetActors, (int id) => id != NetworkSystem.Instance.LocalPlayer.ActorNumber));
					}
					PhotonNetwork.ExecuteRpc(hashtable, PhotonNetwork.LocalPlayer);
				}
				else
				{
					PhotonNetwork.NetworkingClient.LoadBalancingPeer.OpRaiseEvent(200, hashtable, options, new SendOptions
					{
						Reliability = true,
						DeliveryMode = DeliveryMode.ReliableUnsequenced,
						Encrypt = false
					});
				}
			}
			return false;
		}
	}
}
