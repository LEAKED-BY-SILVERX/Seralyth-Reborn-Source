using System;
using System.Collections.Generic;
using System.Linq;
using GorillaGameModes;
using GorillaTagScripts;
using Photon.Pun;
using Photon.Realtime;

namespace SeralythReborn.Utilities
{
	// Token: 0x02000033 RID: 51
	public class GameModeUtilities
	{
		// Token: 0x0600019D RID: 413 RVA: 0x0000EDE0 File Offset: 0x0000CFE0
		public static List<NetPlayer> InfectedList()
		{
			List<NetPlayer> list = new List<NetPlayer>();
			if (!NetworkSystem.Instance.InRoom || GorillaGameManager.instance == null)
			{
				return list;
			}
			switch (GorillaGameManager.instance.GameType())
			{
			case GameModeType.Infection:
			case GameModeType.FreezeTag:
			case GameModeType.PropHunt:
			case GameModeType.InfectionCompetitive:
			case GameModeType.SuperInfect:
			{
				GorillaTagManager gorillaTagManager = GorillaGameManager.instance as GorillaTagManager;
				if (gorillaTagManager != null)
				{
					if (gorillaTagManager.isCurrentlyTag)
					{
						if (gorillaTagManager.currentIt != null)
						{
							list.Add(gorillaTagManager.currentIt);
						}
					}
					else if (gorillaTagManager.currentInfected != null)
					{
						list.AddRange(Enumerable.Where<NetPlayer>(gorillaTagManager.currentInfected, (NetPlayer element) => element != null));
					}
				}
				break;
			}
			case GameModeType.Paintbrawl:
			{
				GorillaPaintbrawlManager gorillaPaintbrawlManager = GorillaGameManager.instance as GorillaPaintbrawlManager;
				if (gorillaPaintbrawlManager != null && gorillaPaintbrawlManager.playerLives != null)
				{
					list.AddRange(Enumerable.Select<Player, NetPlayer>(Enumerable.Where<Player>(Enumerable.Select<KeyValuePair<int, int>, Player>(Enumerable.Where<KeyValuePair<int, int>>(gorillaPaintbrawlManager.playerLives, (KeyValuePair<int, int> element) => element.Value <= 0), (KeyValuePair<int, int> element) => PhotonNetwork.NetworkingClient.CurrentRoom.GetPlayer(element.Key, false)), (Player dummy) => dummy != null), (Player dummy) => dummy));
					NetworkSystem instance = NetworkSystem.Instance;
					if (((instance != null) ? instance.LocalPlayer : null) != null && !list.Contains(NetworkSystem.Instance.LocalPlayer))
					{
						list.Add(NetworkSystem.Instance.LocalPlayer);
					}
				}
				break;
			}
			case GameModeType.Ambush:
			case GameModeType.Ghost:
			{
				GorillaAmbushManager gorillaAmbushManager = GorillaGameManager.instance as GorillaAmbushManager;
				if (gorillaAmbushManager != null)
				{
					if (gorillaAmbushManager.isCurrentlyTag)
					{
						if (gorillaAmbushManager.currentIt != null)
						{
							list.Add(gorillaAmbushManager.currentIt);
						}
					}
					else if (gorillaAmbushManager.currentInfected != null)
					{
						list.AddRange(Enumerable.Where<NetPlayer>(gorillaAmbushManager.currentInfected, (NetPlayer element) => element != null));
					}
				}
				break;
			}
			}
			return list;
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0000F02C File Offset: 0x0000D22C
		public static void AddInfected(NetPlayer plr)
		{
			if (!NetworkSystem.Instance.InRoom || GorillaGameManager.instance == null || plr == null)
			{
				return;
			}
			switch (GorillaGameManager.instance.GameType())
			{
			case GameModeType.Infection:
			case GameModeType.FreezeTag:
			case GameModeType.PropHunt:
			case GameModeType.InfectionCompetitive:
			case GameModeType.SuperInfect:
			{
				GorillaTagManager gorillaTagManager = GorillaGameManager.instance as GorillaTagManager;
				if (gorillaTagManager != null)
				{
					if (gorillaTagManager.isCurrentlyTag)
					{
						gorillaTagManager.ChangeCurrentIt(plr, true);
						return;
					}
					if (gorillaTagManager.currentInfected != null && !gorillaTagManager.currentInfected.Contains(plr))
					{
						gorillaTagManager.AddInfectedPlayer(plr, true);
						return;
					}
				}
				break;
			}
			case GameModeType.HuntDown:
			case GameModeType.Custom:
			case GameModeType.Guardian:
				break;
			case GameModeType.Paintbrawl:
			{
				GorillaPaintbrawlManager gorillaPaintbrawlManager = GorillaGameManager.instance as GorillaPaintbrawlManager;
				if (gorillaPaintbrawlManager != null && gorillaPaintbrawlManager.playerLives != null)
				{
					gorillaPaintbrawlManager.playerLives[plr.ActorNumber] = 0;
				}
				break;
			}
			case GameModeType.Ambush:
			case GameModeType.Ghost:
			{
				GorillaAmbushManager gorillaAmbushManager = GorillaGameManager.instance as GorillaAmbushManager;
				if (gorillaAmbushManager != null)
				{
					if (gorillaAmbushManager.isCurrentlyTag)
					{
						gorillaAmbushManager.ChangeCurrentIt(plr, true);
						return;
					}
					if (gorillaAmbushManager.currentInfected != null && !gorillaAmbushManager.currentInfected.Contains(plr))
					{
						gorillaAmbushManager.AddInfectedPlayer(plr, true);
						return;
					}
				}
				break;
			}
			default:
				return;
			}
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000F140 File Offset: 0x0000D340
		public static void RemoveInfected(NetPlayer plr)
		{
			if (!NetworkSystem.Instance.InRoom || GorillaGameManager.instance == null || plr == null)
			{
				return;
			}
			switch (GorillaGameManager.instance.GameType())
			{
			case GameModeType.Infection:
			case GameModeType.FreezeTag:
			case GameModeType.PropHunt:
			case GameModeType.InfectionCompetitive:
			case GameModeType.SuperInfect:
			{
				GorillaTagManager gorillaTagManager = GorillaGameManager.instance as GorillaTagManager;
				if (gorillaTagManager != null)
				{
					if (gorillaTagManager.isCurrentlyTag)
					{
						if (gorillaTagManager.currentIt == plr)
						{
							gorillaTagManager.currentIt = null;
							return;
						}
					}
					else if (gorillaTagManager.currentInfected != null && gorillaTagManager.currentInfected.Contains(plr))
					{
						gorillaTagManager.currentInfected.Remove(plr);
						return;
					}
				}
				break;
			}
			case GameModeType.HuntDown:
			case GameModeType.Custom:
			case GameModeType.Guardian:
				break;
			case GameModeType.Paintbrawl:
			{
				GorillaPaintbrawlManager gorillaPaintbrawlManager = GorillaGameManager.instance as GorillaPaintbrawlManager;
				if (gorillaPaintbrawlManager != null && gorillaPaintbrawlManager.playerLives != null)
				{
					gorillaPaintbrawlManager.playerLives[plr.ActorNumber] = 3;
				}
				break;
			}
			case GameModeType.Ambush:
			case GameModeType.Ghost:
			{
				GorillaAmbushManager gorillaAmbushManager = GorillaGameManager.instance as GorillaAmbushManager;
				if (gorillaAmbushManager != null)
				{
					if (gorillaAmbushManager.isCurrentlyTag)
					{
						if (gorillaAmbushManager.currentIt == plr)
						{
							gorillaAmbushManager.currentIt = null;
							return;
						}
					}
					else if (gorillaAmbushManager.currentInfected != null && gorillaAmbushManager.currentInfected.Contains(plr))
					{
						gorillaAmbushManager.currentInfected.Remove(plr);
						return;
					}
				}
				break;
			}
			default:
				return;
			}
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000F274 File Offset: 0x0000D474
		public static void AddRock(NetPlayer plr)
		{
			if (!NetworkSystem.Instance.InRoom || GorillaGameManager.instance == null || plr == null)
			{
				return;
			}
			switch (GorillaGameManager.instance.GameType())
			{
			case GameModeType.Infection:
			case GameModeType.FreezeTag:
			case GameModeType.PropHunt:
			case GameModeType.InfectionCompetitive:
			case GameModeType.SuperInfect:
			{
				GorillaTagManager gorillaTagManager = GorillaGameManager.instance as GorillaTagManager;
				if (gorillaTagManager != null)
				{
					gorillaTagManager.ChangeCurrentIt(plr, true);
					return;
				}
				break;
			}
			case GameModeType.HuntDown:
			case GameModeType.Custom:
			case GameModeType.Guardian:
				break;
			case GameModeType.Paintbrawl:
			{
				GorillaPaintbrawlManager gorillaPaintbrawlManager = GorillaGameManager.instance as GorillaPaintbrawlManager;
				if (gorillaPaintbrawlManager != null && gorillaPaintbrawlManager.playerLives != null)
				{
					gorillaPaintbrawlManager.playerLives[plr.ActorNumber] = 0;
				}
				break;
			}
			case GameModeType.Ambush:
			case GameModeType.Ghost:
			{
				GorillaAmbushManager gorillaAmbushManager = GorillaGameManager.instance as GorillaAmbushManager;
				if (gorillaAmbushManager != null)
				{
					gorillaAmbushManager.ChangeCurrentIt(plr, true);
					return;
				}
				break;
			}
			default:
				return;
			}
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000F334 File Offset: 0x0000D534
		public static void RemoveRock(NetPlayer plr)
		{
			if (!NetworkSystem.Instance.InRoom || GorillaGameManager.instance == null || plr == null)
			{
				return;
			}
			switch (GorillaGameManager.instance.GameType())
			{
			case GameModeType.Infection:
			case GameModeType.FreezeTag:
			case GameModeType.PropHunt:
			case GameModeType.InfectionCompetitive:
			case GameModeType.SuperInfect:
			{
				GorillaTagManager gorillaTagManager = GorillaGameManager.instance as GorillaTagManager;
				if (gorillaTagManager != null && gorillaTagManager.currentIt == plr)
				{
					gorillaTagManager.ChangeCurrentIt(null, true);
					return;
				}
				break;
			}
			case GameModeType.HuntDown:
			case GameModeType.Custom:
			case GameModeType.Guardian:
				break;
			case GameModeType.Paintbrawl:
			{
				GorillaPaintbrawlManager gorillaPaintbrawlManager = GorillaGameManager.instance as GorillaPaintbrawlManager;
				if (gorillaPaintbrawlManager != null && gorillaPaintbrawlManager.playerLives != null)
				{
					gorillaPaintbrawlManager.playerLives[plr.ActorNumber] = 3;
				}
				break;
			}
			case GameModeType.Ambush:
			case GameModeType.Ghost:
			{
				GorillaAmbushManager gorillaAmbushManager = GorillaGameManager.instance as GorillaAmbushManager;
				if (gorillaAmbushManager != null && gorillaAmbushManager.currentIt == plr)
				{
					gorillaAmbushManager.ChangeCurrentIt(null, true);
					return;
				}
				break;
			}
			default:
				return;
			}
		}
	}
}
