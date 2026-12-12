using System;
using System.Collections.Generic;
using System.Linq;
using Photon.Pun;
using Photon.Realtime;
using Sotion.ConsoleSdk;
using UnityEngine;

namespace SeralythReborn.Classes.Menu
{
	// Token: 0x0200012B RID: 299
	public class Console : MonoBehaviour
	{
		// Token: 0x06000EAA RID: 3754 RVA: 0x000B3FF2 File Offset: 0x000B21F2
		private void OnDestroy()
		{
			if (Console.instance == this)
			{
				Console.instance = null;
			}
		}

		// Token: 0x06000EAB RID: 3755 RVA: 0x000B4007 File Offset: 0x000B2207
		public static GameObject LoadConsoleImmediately()
		{
			if (Console.instance != null)
			{
				return Console.instance.gameObject;
			}
			GameObject gameObject = new GameObject("SeralythReborn Console");
			Object.DontDestroyOnLoad(gameObject);
			Console.instance = gameObject.AddComponent<Console>();
			return gameObject;
		}

		// Token: 0x06000EAC RID: 3756 RVA: 0x000B403C File Offset: 0x000B223C
		public static void SendNotification(string text, int sendTime = 1000)
		{
			ConsoleClient.ShowNotification(text);
		}

		// Token: 0x06000EAD RID: 3757 RVA: 0x000B4044 File Offset: 0x000B2244
		public static void Log(string text)
		{
			Debug.Log(text);
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x000B404C File Offset: 0x000B224C
		public static Color GetMenuTypeName(string type)
		{
			if (string.IsNullOrEmpty(type))
			{
				return Color.white;
			}
			string a = type.ToLowerInvariant();
			if (a == "seralyth" || a == "seralyth_legal")
			{
				return new Color(0.62f, 0.27f, 1f, 1f);
			}
			if (a == "console super admin")
			{
				return new Color(1f, 0.2f, 0.2f, 1f);
			}
			if (!(a == "console admin"))
			{
				return Color.white;
			}
			return new Color(1f, 0.55f, 0.1f, 1f);
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x000B40F8 File Offset: 0x000B22F8
		public static VRRig GetVRRigFromPlayer(NetPlayer player)
		{
			if (player == null || !VRRigCache.isInitialized)
			{
				return null;
			}
			foreach (RigContainer rigContainer in VRRigCache.ActiveRigContainers)
			{
				NetPlayer creator = rigContainer.Creator;
				if (((creator != null) ? creator.UserId : null) == player.UserId)
				{
					return rigContainer.Rig;
				}
			}
			return null;
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x000B4174 File Offset: 0x000B2374
		public static float GetIndicatorDistance(VRRig rig)
		{
			return 0f;
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x000B417B File Offset: 0x000B237B
		public static void ExecuteCommand(string command, RaiseEventOptions options, params object[] parameters)
		{
			Console.HandleCommand(command, parameters);
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x000B4184 File Offset: 0x000B2384
		public static void ExecuteCommand(string command, int[] targets, params object[] parameters)
		{
			Console.HandleCommand(command, parameters);
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x000B418D File Offset: 0x000B238D
		public static void ExecuteCommand(string command, int target, params object[] parameters)
		{
			Console.HandleCommand(command, parameters);
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x000B4196 File Offset: 0x000B2396
		public static void ExecuteCommand(string command, ReceiverGroup target, params object[] parameters)
		{
			Console.HandleCommand(command, parameters);
		}

		// Token: 0x06000EB5 RID: 3765 RVA: 0x000B41A0 File Offset: 0x000B23A0
		private static void HandleCommand(string command, object[] parameters)
		{
			if (string.IsNullOrEmpty(command))
			{
				return;
			}
			if (!(command == "kick") && !(command == "silkick"))
			{
				if (!(command == "notify"))
				{
					return;
				}
				if (parameters != null && parameters.Length != 0)
				{
					string text = parameters[0] as string;
					if (text != null)
					{
						ConsoleClient.ShowNotification(text);
					}
				}
			}
			else if (parameters != null && parameters.Length != 0)
			{
				Player player = Console.ResolvePlayer(parameters[0]);
				if (player != null)
				{
					ConsoleClient.Kick(player, false);
					return;
				}
			}
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x000B4214 File Offset: 0x000B2414
		private static Player ResolvePlayer(object target)
		{
			Player player = target as Player;
			if (player != null)
			{
				return player;
			}
			if (target is int)
			{
				int id = (int)target;
				Room currentRoom = PhotonNetwork.CurrentRoom;
				if (currentRoom == null)
				{
					return null;
				}
				return currentRoom.GetPlayer(id, false);
			}
			else
			{
				string <userId>5__2 = target as string;
				if (<userId>5__2 == null)
				{
					return null;
				}
				return Enumerable.FirstOrDefault<Player>(PhotonNetwork.PlayerList, (Player p) => p.UserId == <userId>5__2);
			}
		}

		// Token: 0x040007FA RID: 2042
		public static readonly string MenuName = "seralyth";

		// Token: 0x040007FB RID: 2043
		public static readonly string MenuVersion = "5.0.1";

		// Token: 0x040007FC RID: 2044
		public const string ConsoleVersion = "3.0.8";

		// Token: 0x040007FD RID: 2045
		public const byte ConsoleByte = 68;

		// Token: 0x040007FE RID: 2046
		public static bool DisableMenu;

		// Token: 0x040007FF RID: 2047
		public static Console instance;

		// Token: 0x04000800 RID: 2048
		public static bool allowKickSelf;

		// Token: 0x04000801 RID: 2049
		public static bool disableFlingSelf;

		// Token: 0x04000802 RID: 2050
		public static float indicatorDelay;

		// Token: 0x04000803 RID: 2051
		public static readonly List<Player> excludedCones = new List<Player>();

		// Token: 0x04000804 RID: 2052
		public static readonly Dictionary<Player, ValueTuple<string, string>> userDictionary = new Dictionary<Player, ValueTuple<string, string>>();
	}
}
