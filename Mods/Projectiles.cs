using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using ExitGames.Client.Photon;
using GorillaExtensions;
using GorillaLocomotion;
using GorillaNetworking;
using GorillaTag;
using GorillaTag.CosmeticSystem;
using Photon.Pun;
using Photon.Realtime;
using SeralythReborn.Classes.Menu;
using SeralythReborn.Extensions;
using SeralythReborn.Managers;
using SeralythReborn.Menu;
using SeralythReborn.Patches.Menu;
using SeralythReborn.Utilities;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SeralythReborn.Mods
{
	// Token: 0x020000AA RID: 170
	public static class Projectiles
	{
		// Token: 0x06000811 RID: 2065 RVA: 0x0004DCF4 File Offset: 0x0004BEF4
		public static void BuildProjectileCache(Action onComplete = null)
		{
			Projectiles.<>c__DisplayClass3_0 CS$<>8__locals1 = new Projectiles.<>c__DisplayClass3_0();
			CS$<>8__locals1.onComplete = onComplete;
			if (Projectiles._cachedProjectileEntries != null)
			{
				Action onComplete2 = CS$<>8__locals1.onComplete;
				if (onComplete2 == null)
				{
					return;
				}
				onComplete2();
				return;
			}
			else
			{
				if (Projectiles._isBuildingCache || !CosmeticsV2Spawner_Dirty.isPrepared)
				{
					return;
				}
				AllCosmeticsArraySO allCosmeticsArraySO = CosmeticsController.instance.v2_allCosmeticsInfoAssetRef.Asset as AllCosmeticsArraySO;
				if (allCosmeticsArraySO == null)
				{
					return;
				}
				Projectiles._isBuildingCache = true;
				try
				{
					CS$<>8__locals1.entries = new List<Projectiles.ProjectileEntry>();
					List<ValueTuple<CosmeticInfoV2, string, string>> list = new List<ValueTuple<CosmeticInfoV2, string, string>>();
					GTDirectAssetRef<CosmeticSO>[] sturdyAssetRefs = allCosmeticsArraySO.sturdyAssetRefs;
					for (int i = 0; i < sturdyAssetRefs.Length; i++)
					{
						GTDirectAssetRef<CosmeticSO> gtdirectAssetRef = sturdyAssetRefs[i];
						CosmeticInfoV2 info = gtdirectAssetRef.obj.info;
						if (info.isThrowable && !list.Exists(([TupleElementNames(new string[]
						{
							"info",
							"rightId",
							"leftId"
						})] ValueTuple<CosmeticInfoV2, string, string> p) => p.Item1.throwableIndex == info.throwableIndex))
						{
							string text;
							bool playfabIdFromThrowableIndex = CosmeticsV2Spawner_Dirty.GetPlayfabIdFromThrowableIndex(false, info.throwableIndex, out text);
							string text2;
							bool playfabIdFromThrowableIndex2 = CosmeticsV2Spawner_Dirty.GetPlayfabIdFromThrowableIndex(true, info.throwableIndex, out text2);
							if (playfabIdFromThrowableIndex || playfabIdFromThrowableIndex2)
							{
								list.Add(new ValueTuple<CosmeticInfoV2, string, string>(info, playfabIdFromThrowableIndex ? text : null, playfabIdFromThrowableIndex2 ? text2 : null));
							}
						}
					}
					CS$<>8__locals1.remaining = list.Count;
					if (CS$<>8__locals1.remaining == 0)
					{
						Projectiles._cachedProjectileEntries = CS$<>8__locals1.entries;
						Projectiles._isBuildingCache = false;
						Action onComplete3 = CS$<>8__locals1.onComplete;
						if (onComplete3 != null)
						{
							onComplete3();
						}
					}
					else
					{
						foreach (ValueTuple<CosmeticInfoV2, string, string> item in list)
						{
							CS$<>8__locals1.<BuildProjectileCache>g__ResolveThrowable|1(item);
						}
					}
				}
				catch (Exception arg)
				{
					LogManager.LogError(string.Format("BuildProjectileCache failed: {0}", arg));
					Projectiles._isBuildingCache = false;
				}
				return;
			}
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x0004DEE8 File Offset: 0x0004C0E8
		private static SnowballThrowable FindByThrowableIndex(SnowballMaker maker, int throwableIndex)
		{
			if (maker == null)
			{
				return null;
			}
			foreach (SnowballThrowable snowballThrowable in maker.snowballs)
			{
				if (snowballThrowable != null && snowballThrowable.throwableMakerIndex == throwableIndex)
				{
					return snowballThrowable;
				}
			}
			return null;
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x0004DF30 File Offset: 0x0004C130
		public static IReadOnlyList<Projectiles.ProjectileEntry> GetAll()
		{
			if (Projectiles._cachedProjectileEntries == null && !Projectiles._isBuildingCache)
			{
				Projectiles.BuildProjectileCache(null);
			}
			IReadOnlyList<Projectiles.ProjectileEntry> cachedProjectileEntries = Projectiles._cachedProjectileEntries;
			return cachedProjectileEntries ?? Array.Empty<Projectiles.ProjectileEntry>();
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x0004DF64 File Offset: 0x0004C164
		public static Projectiles.ProjectileEntry GetPreferredProjectileEntry()
		{
			IReadOnlyList<Projectiles.ProjectileEntry> all = Projectiles.GetAll();
			if (all == null || all.Count == 0)
			{
				return null;
			}
			int num = Projectiles.ProjectileMode;
			if (num < 0 || num >= all.Count)
			{
				num = 0;
			}
			return all[num];
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x0004DFA0 File Offset: 0x0004C1A0
		private static VRRig GetGunTarget(RaycastHit ray)
		{
			if (!(ray.collider != null))
			{
				return null;
			}
			return ray.collider.GetComponentInParent<VRRig>();
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x0004DFC0 File Offset: 0x0004C1C0
		public static Projectiles.ProjectileEntry GetGrowingSnowballProjectileEntry()
		{
			Projectiles.ProjectileEntry preferredProjectileEntry = Projectiles.GetPreferredProjectileEntry();
			if (preferredProjectileEntry.Throwable is GrowingSnowballThrowable)
			{
				return preferredProjectileEntry;
			}
			return Projectiles.FindProjectile("Growing Snowball");
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x0004DFEC File Offset: 0x0004C1EC
		public static Projectiles.ProjectileEntry FindProjectile(string name)
		{
			return Enumerable.FirstOrDefault<Projectiles.ProjectileEntry>(Projectiles.GetAll(), (Projectiles.ProjectileEntry e) => e.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x0004E01C File Offset: 0x0004C21C
		public static string CleanProjectileName(string name)
		{
			name = name.Trim().TrimEnd('.');
			name = Regex.Replace(name, "([a-z])([A-Z])", "$1 $2");
			name = Regex.Replace(name, "\\s+", " ").Trim();
			name = Regex.Replace(name, "^Throwable\\s+", "", 1);
			name = Regex.Replace(name, "(\\s+(Right Hand|Left Hand|Right|Left|Projectile|Throwable|R|L))+$", "", 1);
			name = name.Trim();
			name = Regex.Replace(name, "\\s+", " ");
			name = Main.ToTitleCase(name);
			if (name == "Layerdip")
			{
				return "Layer Dip";
			}
			if (name == "Icecreamscoop")
			{
				return "Ice Cream Scoop";
			}
			if (name == "Portable Bonfire Stick")
			{
				return "Bonfire Stick";
			}
			if (!(name == "Tricktreat Piece"))
			{
				return name;
			}
			return "Trick or Treat";
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x0004E0F8 File Offset: 0x0004C2F8
		public static void ApplyFriendProjectileScale(int index)
		{
			Projectiles.friendProjectileScale = index;
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x0004E100 File Offset: 0x0004C300
		private static RoomSystem.ProjectileSource ToProjectileSource(Projectiles.ThrowableHand hand)
		{
			if (hand == Projectiles.ThrowableHand.Left)
			{
				return RoomSystem.ProjectileSource.LeftHand;
			}
			if (hand != Projectiles.ThrowableHand.Right)
			{
				return RoomSystem.ProjectileSource.RightHand;
			}
			return RoomSystem.ProjectileSource.RightHand;
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x0004E110 File Offset: 0x0004C310
		public static void UpdateNetworkedProjectile(int index = -1, int modelIndex = -1, Projectiles.ThrowableHand hand = Projectiles.ThrowableHand.Dynamic)
		{
			if (hand == Projectiles.ThrowableHand.Left || hand == Projectiles.ThrowableHand.Both)
			{
				VRRig.LocalRig.LeftThrowableProjectileIndex = index;
			}
			if (hand == Projectiles.ThrowableHand.Right || hand == Projectiles.ThrowableHand.Both)
			{
				VRRig.LocalRig.RightThrowableProjectileIndex = index;
			}
			else if (hand == Projectiles.ThrowableHand.Dynamic)
			{
				if (VRRig.LocalRig.LeftThrowableProjectileIndex == -1)
				{
					VRRig.LocalRig.RightThrowableProjectileIndex = index;
				}
				else if (VRRig.LocalRig.RightThrowableProjectileIndex == -1)
				{
					VRRig.LocalRig.LeftThrowableProjectileIndex = index;
				}
			}
			VRRig.LocalRig.SetRandomThrowableModelIndex(modelIndex);
			VRRig.LocalRig.myBodyDockPositions.RefreshTransferrableItems();
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x0004E194 File Offset: 0x0004C394
		public static void ClearNetworkedProjectile(Projectiles.ThrowableHand hand = Projectiles.ThrowableHand.Dynamic)
		{
			if (hand == Projectiles.ThrowableHand.Dynamic)
			{
				for (int i = 0; i < 2; i++)
				{
					Projectiles.UpdateNetworkedProjectile(-1, -1, hand);
				}
				return;
			}
			if (hand == Projectiles.ThrowableHand.Left)
			{
				Projectiles.UpdateNetworkedProjectile(-1, -1, Projectiles.ThrowableHand.Left);
				return;
			}
			if (hand == Projectiles.ThrowableHand.Right)
			{
				Projectiles.UpdateNetworkedProjectile(-1, -1, Projectiles.ThrowableHand.Right);
			}
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x0004E1D4 File Offset: 0x0004C3D4
		public static SnowballThrowable GetThrowableByHand(Projectiles.ThrowableHand hand = Projectiles.ThrowableHand.Dynamic)
		{
			GameObject gameObject;
			switch (hand)
			{
			case Projectiles.ThrowableHand.Left:
				gameObject = VRRig.LocalRig.myBodyDockPositions.GetLeftHandThrowable();
				goto IL_71;
			case Projectiles.ThrowableHand.Right:
				gameObject = VRRig.LocalRig.myBodyDockPositions.GetRightHandThrowable();
				goto IL_71;
			case Projectiles.ThrowableHand.Dynamic:
				gameObject = (VRRig.LocalRig.myBodyDockPositions.GetRightHandThrowable() ?? VRRig.LocalRig.myBodyDockPositions.GetLeftHandThrowable());
				goto IL_71;
			}
			gameObject = VRRig.LocalRig.myBodyDockPositions.GetRightHandThrowable();
			IL_71:
			GameObject gameObject2 = gameObject;
			if (gameObject2 == null)
			{
				return null;
			}
			return gameObject2.GetComponent<SnowballThrowable>();
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x0004E25E File Offset: 0x0004C45E
		public static void SetSnowballSize(int size, Projectiles.ThrowableHand hand = Projectiles.ThrowableHand.Dynamic)
		{
			GrowingSnowballThrowable growingSnowballThrowable = Projectiles.GetThrowableByHand(hand) as GrowingSnowballThrowable;
			if (growingSnowballThrowable == null)
			{
				return;
			}
			growingSnowballThrowable.SetSizeLevelAuthority(size);
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x0004E278 File Offset: 0x0004C478
		public static void LaunchLocalProjectile(Vector3 position, Vector3 velocity, byte projectileType, int index, bool overrideColor, Color32 color, int scale, int projectileHash, VRRig rig)
		{
			try
			{
				if (projectileType == 0)
				{
					ProjectileWeapon projectileWeapon = rig.projectileWeapon;
					if (projectileWeapon.IsNotNull())
					{
						ObjectPools.instance.Instantiate(projectileWeapon.projectilePrefab, true).GetComponent<SlingshotProjectile>().Launch(position, velocity, null, false, false, index, (float)scale, overrideColor, color);
					}
				}
				else
				{
					ObjectPools.instance.Instantiate(projectileHash, true).GetComponent<SlingshotProjectile>().Launch(position, velocity, null, false, false, index, (float)scale, overrideColor, color);
				}
			}
			catch (Exception ex)
			{
				LogManager.LogError(string.Format("Launching a Local Projectile errored: {0}. Full exception:\n{1}", ex.Message, ex));
			}
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x0004E31C File Offset: 0x0004C51C
		public static void LaunchLocalGrowingSnowball(string snowballName, Vector3 position, Vector3 velocity, float scale, int index, Color color, VRRig sender)
		{
			Projectiles.ProjectileEntry projectileEntry = Projectiles.FindProjectile(snowballName);
			((((projectileEntry != null) ? projectileEntry.Throwable : null) as GrowingSnowballThrowable) ?? null).SpawnGrowingSnowball(ref velocity, scale).Launch(position, velocity, sender.Creator, false, false, index, scale, true, new Color(color.r, color.g, color.b, 1f));
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x0004E380 File Offset: 0x0004C580
		public static bool CanCallNow(FXType type)
		{
			if (Projectiles.projDebounceType == -1f)
			{
				return Projectiles.friendSided || Projectiles.clientSided || VRRig.LocalRig.fxSettings.CanCallNow((int)type, null);
			}
			if (Projectiles.projDebounceType > 0f)
			{
				Projectiles.projDebounce = Time.time + Projectiles.projDebounceType;
				return true;
			}
			return false;
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x0004E3E2 File Offset: 0x0004C5E2
		public static void ApplySpamRate(int index)
		{
			Projectiles.spamRateIndex = index;
			Projectiles.spamNextAllowed = 0f;
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x0004E3F4 File Offset: 0x0004C5F4
		public static string DisplaySpamRate(int index)
		{
			if (index >= 0 && index < Projectiles.SpamRateNames.Length)
			{
				return Projectiles.SpamRateNames[index];
			}
			return "Max";
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x0004E414 File Offset: 0x0004C614
		public static bool CanSpamNow()
		{
			if (Projectiles.spamRateIndex <= 0 || Projectiles.spamRateIndex >= Projectiles.SpamRateTypes.Length)
			{
				return true;
			}
			float time = Time.time;
			if (time < Projectiles.spamNextAllowed)
			{
				return false;
			}
			Projectiles.spamNextAllowed = time + Projectiles.SpamRateTypes[Projectiles.spamRateIndex];
			return true;
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000825 RID: 2085 RVA: 0x0004E45C File Offset: 0x0004C65C
		public static bool SpamTriggerHeld
		{
			get
			{
				return Main.rightTrigger > 0.5f || Main.leftTrigger > 0.5f;
			}
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x0004E478 File Offset: 0x0004C678
		private static void SpamProjectile(Vector3 position, Vector3 velocity, Projectiles.ProjectileEntry entry = null, Color? color = null)
		{
			if (!Projectiles.CanSpamNow())
			{
				return;
			}
			if (entry == null)
			{
				entry = Projectiles.GetPreferredProjectileEntry();
			}
			if (entry == null)
			{
				return;
			}
			Projectiles.SendProjectile(entry, position, velocity, new Color?(color ?? Projectiles.CalculateProjectileColor()), null, Projectiles.ThrowableHand.Dynamic, false);
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x0004E4C4 File Offset: 0x0004C6C4
		public static void SendProjectile(Projectiles.ProjectileEntry projectile, Vector3 position, Vector3 velocity, Color? color = null, RaiseEventOptions options = null, Projectiles.ThrowableHand hand = Projectiles.ThrowableHand.Dynamic, bool bypassTeleport = false)
		{
			if (projectile == null)
			{
				return;
			}
			try
			{
				Projectiles.projectileFrameSent = Time.frameCount;
				if (Projectiles.ProjectileWatcherCoroutine == null)
				{
					Projectiles.ProjectileWatcherCoroutine = CoroutineManager.instance.StartCoroutine(Projectiles.ProjectileWatcher());
				}
				if (options == null)
				{
					if (Projectiles.friendSided && !ServerData.Administrators.ContainsKey(NetworkSystem.Instance.LocalPlayer.UserId))
					{
						RaiseEventOptions raiseEventOptions = new RaiseEventOptions();
						raiseEventOptions.TargetActors = Enumerable.ToArray<int>(Enumerable.Concat<int>(Enumerable.Select<NetPlayer, int>(Enumerable.Where<NetPlayer>(NetworkSystem.Instance.PlayerListOthers, (NetPlayer p) => FriendManager.IsPlayerFriend(p)), (NetPlayer p) => p.ActorNumber), new int[]
						{
							NetworkSystem.Instance.LocalPlayer.ActorNumber
						}));
						options = raiseEventOptions;
					}
					else
					{
						options = new RaiseEventOptions
						{
							Receivers = ReceiverGroup.All
						};
					}
				}
				if (projectile != null)
				{
					if (color == null)
					{
						color = new Color?(Projectiles.CalculateProjectileColor());
					}
					SnowballThrowable throwable = projectile.Throwable;
					if (throwable == null)
					{
						throw new Exception("Throwable is null");
					}
					SnowballThrowable snowballThrowable = throwable;
					Projectiles.UpdateNetworkedProjectile(projectile.ThrowableIndex, Projectiles.targetProjectileIndex, hand);
					VRRig.LocalRig.SetThrowableProjectileColor(true, color.Value);
					if (Vector3.Distance(GorillaTagger.Instance.bodyCollider.transform.position, position) > 3.9f && !bypassTeleport && !Projectiles.clientSided && !Projectiles.friendSided && NetworkSystem.Instance.InRoom)
					{
						VRRig.LocalRig.transform.position = position + new Vector3(0f, (velocity.y > 0f) ? -3f : 3f, 0f);
					}
					int projectileIncrement = Projectiles.GetProjectileIncrement(position, velocity, snowballThrowable.transform.lossyScale.x);
					if (snowballThrowable is GrowingSnowballThrowable)
					{
						int num = Projectiles.friendSided ? Math.Max(Projectiles.SnowballSize, Projectiles.friendProjectileScale) : Projectiles.SnowballSize;
						GrowingSnowballThrowable growingSnowballThrowable = Projectiles.GetThrowableByHand(hand) as GrowingSnowballThrowable;
						if (growingSnowballThrowable == null)
						{
							throw new Exception("GrowingSnowball Throwable is null");
						}
						GrowingSnowballThrowable growingSnowballThrowable2 = growingSnowballThrowable;
						if (NetworkSystem.Instance.InRoom || Projectiles.friendSided)
						{
							if (Projectiles.friendSided)
							{
								Color32 color2 = color.Value;
								object[] array = new object[8];
								array[0] = "sendSnowball";
								array[1] = projectile.Name;
								array[1] = position;
								array[2] = velocity;
								array[3] = color2.r;
								array[4] = color2.g;
								array[5] = color2.b;
								array[6] = growingSnowballThrowable2.snowballSizeLevels[num].snowballScale;
								array[7] = projectileIncrement;
								PhotonNetwork.RaiseEvent(53, array, options, SendOptions.SendReliable);
								Projectiles.LaunchLocalGrowingSnowball(projectile.Name, position, velocity, growingSnowballThrowable2.snowballSizeLevels[num].snowballScale, projectileIncrement, color.Value, VRRig.LocalRig);
							}
							else if (NetworkSystem.Instance.InRoom)
							{
								if (growingSnowballThrowable2.changeSizeEvent == null)
								{
									throw new Exception("GrowingSnowball changeSizeEvent is null");
								}
								if (growingSnowballThrowable2.snowballThrowEvent == null)
								{
									throw new Exception("GrowingSnowball snowballThrowEvent is null");
								}
								PhotonNetwork.RaiseEvent(176, new object[]
								{
									growingSnowballThrowable2.changeSizeEvent._eventId,
									num
								}, options, SendOptions.SendReliable);
								PhotonNetwork.RaiseEvent(176, new object[]
								{
									growingSnowballThrowable2.snowballThrowEvent._eventId,
									position,
									velocity,
									projectileIncrement
								}, options, SendOptions.SendReliable);
								Main.RPCProtection();
								Projectiles.LaunchLocalGrowingSnowball(projectile.Name, position, velocity, growingSnowballThrowable2.snowballSizeLevels[num].snowballScale, projectileIncrement, color.Value, VRRig.LocalRig);
							}
						}
						else if (!NetworkSystem.Instance.InRoom || Projectiles.clientSided)
						{
							Projectiles.LaunchLocalGrowingSnowball(projectile.Name, position, velocity, growingSnowballThrowable2.snowballSizeLevels[num].snowballScale, projectileIncrement, color.Value, VRRig.LocalRig);
						}
					}
					else
					{
						Color32 color3 = color.Value;
						List<object> list = new List<object>
						{
							position,
							velocity,
							(byte)Projectiles.ToProjectileSource(hand),
							projectileIncrement,
							true,
							color3.r,
							color3.g,
							color3.b,
							color3.a
						};
						List<object> list2 = new List<object>();
						if (Projectiles.friendSided)
						{
							list.Add(Projectiles.friendProjectileScale);
							list.Add(snowballThrowable.ProjectileHash);
							list2.Add("sendProjectile");
							list2.Add(list.ToArray());
						}
						else
						{
							list2.Add(NetworkSystem.Instance.ServerTimestamp);
							list2.Add(0);
							list2.Add(list.ToArray());
							velocity = Vector3.ClampMagnitude(velocity, 10000f);
						}
						if (NetworkSystem.Instance.InRoom)
						{
							PhotonNetwork.RaiseEvent(Projectiles.friendSided ? 53 : 3, list2.ToArray(), options, SendOptions.SendReliable);
							Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), null, 0, 0f);
							Main.RPCProtection();
						}
						Projectiles.LaunchLocalProjectile(position, velocity, (byte)Projectiles.ToProjectileSource(hand), projectileIncrement, true, color3, Projectiles.friendSided ? Projectiles.friendProjectileScale : 1, snowballThrowable.ProjectileHash, VRRig.LocalRig);
					}
				}
			}
			catch (Exception ex)
			{
				LogManager.LogError(string.Format("Projectile error: {0}. Full exception:\n{1}", ex.Message, ex));
			}
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x0004EAFC File Offset: 0x0004CCFC
		private static IEnumerator ProjectileWatcher()
		{
			return new Projectiles.<ProjectileWatcher>d__37(0);
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x0004EB04 File Offset: 0x0004CD04
		public static void BetaFireImpact(Vector3 position, Color color = default(Color))
		{
			if (Projectiles.CanCallNow(FXType.Impact))
			{
				if (color == default(Color))
				{
					color = Projectiles.CalculateProjectileColor();
				}
				object[] array = new object[]
				{
					position,
					color.r,
					color.g,
					color.b,
					1f,
					1
				};
				object[] eventContent = new object[]
				{
					PhotonNetwork.ServerTimestamp,
					1,
					array
				};
				PhotonNetwork.RaiseEvent(3, eventContent, new RaiseEventOptions
				{
					Receivers = ReceiverGroup.All
				}, SendOptions.SendUnreliable);
				Main.RPCProtection();
			}
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x0004EBC4 File Offset: 0x0004CDC4
		public static void BetaSnowballImpact(NetPlayer Target)
		{
			if (RoomSystem.callbackInstance.roomSettings.PlayerEffectLimiter.CanCallNow(null, false))
			{
				object[] array = new object[6];
				array[0] = Target.ActorNumber;
				array[1] = 0;
				object[] eventContent = new object[]
				{
					NetworkSystem.Instance.ServerTimestamp,
					6,
					array
				};
				PhotonNetwork.RaiseEvent(3, eventContent, new RaiseEventOptions
				{
					Receivers = ReceiverGroup.All
				}, SendOptions.SendUnreliable);
				Main.RPCProtection();
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600082B RID: 2091 RVA: 0x0004EC54 File Offset: 0x0004CE54
		// (set) Token: 0x0600082C RID: 2092 RVA: 0x0004EC94 File Offset: 0x0004CE94
		public static int ProjectileMode
		{
			get
			{
				ButtonInfo index = Buttons.GetIndex("Random Projectile");
				if (index != null && index.enabled)
				{
					int minInclusive = 0;
					IReadOnlyList<Projectiles.ProjectileEntry> all = Projectiles.GetAll();
					return Random.Range(minInclusive, (all != null) ? all.Count : 1);
				}
				return Projectiles._projMode;
			}
			set
			{
				Projectiles._projMode = value;
			}
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x0004EC9C File Offset: 0x0004CE9C
		public static void ChangeProjectile(bool positive = true)
		{
			IReadOnlyList<Projectiles.ProjectileEntry> all = Projectiles.GetAll();
			string[] array;
			if (all == null)
			{
				array = null;
			}
			else
			{
				array = Enumerable.ToArray<string>(Enumerable.Select<Projectiles.ProjectileEntry, string>(all, (Projectiles.ProjectileEntry e) => e.Name));
			}
			string[] array2 = array ?? Array.Empty<string>();
			if (array2.Length == 0)
			{
				return;
			}
			if (positive)
			{
				Projectiles.ProjectileMode++;
			}
			else
			{
				Projectiles.ProjectileMode--;
			}
			Projectiles.ProjectileMode %= array2.Length;
			if (Projectiles.ProjectileMode < 0)
			{
				Projectiles.ProjectileMode = array2.Length - 1;
			}
			Buttons.GetIndex("Change Projectile").overlapText = "Change Projectile <color=grey>[</color><color=green>" + array2[Projectiles.ProjectileMode] + "</color><color=grey>]</color>";
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x0004ED4F File Offset: 0x0004CF4F
		public static void ApplyProjectileIndex(int index)
		{
			Projectiles.targetProjectileIndex = index;
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x0004ED57 File Offset: 0x0004CF57
		public static void ApplyShootSpeed(int index)
		{
			Main.ShootStrength = Projectiles.ShootStrengthTypes[index];
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x0004ED65 File Offset: 0x0004CF65
		public static void ApplyRed(int index)
		{
			Projectiles.red = index;
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x0004ED6D File Offset: 0x0004CF6D
		public static void ApplyGreen(int index)
		{
			Projectiles.green = index;
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x0004ED75 File Offset: 0x0004CF75
		public static void ApplyBlue(int index)
		{
			Projectiles.blue = index;
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x0004ED7D File Offset: 0x0004CF7D
		public static void ApplyProjectileDelay(int index)
		{
			Projectiles.projDebounceIndex = index;
			Projectiles.projDebounceType = ((index == -1) ? -1f : ((float)index / 20f));
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x0004EDA0 File Offset: 0x0004CFA0
		public static string DisplayProjectileDelay(int index)
		{
			if (index != -1)
			{
				return ((float)index / 20f).ToString();
			}
			return "Default";
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x0004EDC7 File Offset: 0x0004CFC7
		public static void ProjectileDelayWarning(bool positive)
		{
			if (Projectiles.projDebounceType != -1f && (!Buttons.GetIndex("Friend Sided Projectiles").enabled || !Buttons.GetIndex("Client Sided Projectiles").enabled))
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>WARNING</color><color=grey>]</color> Using a projectile delay thats not the default may not work and have the possibility of getting you banned. Use at your own caution.", 5000, true);
			}
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x0004EE08 File Offset: 0x0004D008
		public static Color CalculateProjectileColor()
		{
			byte r = byte.MaxValue;
			byte g = byte.MaxValue;
			byte b = byte.MaxValue;
			if (Buttons.GetIndex("Random Color").enabled)
			{
				r = (byte)Random.Range(0, 255);
				g = (byte)Random.Range(0, 255);
				b = (byte)Random.Range(0, 255);
			}
			if (Buttons.GetIndex("Rainbow Projectiles").enabled)
			{
				Color color = Color.HSVToRGB((float)Time.frameCount / 180f % 1f, 1f, 1f);
				r = (byte)(color.r * 255f);
				g = (byte)(color.g * 255f);
				b = (byte)(color.b * 255f);
			}
			if (Buttons.GetIndex("Hard Rainbow Projectiles").enabled)
			{
				Color color2 = Color.HSVToRGB((float)Time.frameCount / 180f % 1f, 1f, 1f);
				r = (byte)(Mathf.Floor(color2.r * 2f) / 2f * 255f);
				g = (byte)(Mathf.Floor(color2.g * 2f) / 2f * 255f);
				b = (byte)(Mathf.Floor(color2.b * 2f) / 2f * 255f);
			}
			if (Buttons.GetIndex("Custom Colored Projectiles").enabled)
			{
				r = (byte)((float)Projectiles.red / 10f * 255f);
				g = (byte)((float)Projectiles.green / 10f * 255f);
				b = (byte)((float)Projectiles.blue / 10f * 255f);
			}
			return new Color32(r, g, b, byte.MaxValue);
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x0004EFA8 File Offset: 0x0004D1A8
		public static int GetProjectileIncrement(Vector3 Position, Vector3 Velocity, float Scale)
		{
			int result;
			try
			{
				GameObject gameObject = new GameObject("SlingshotProjectileHolder");
				int num = Projectiles.archiveIncrement = ProjectileTracker.AddAndIncrementLocalProjectile(gameObject.AddComponent<SlingshotProjectile>(), Velocity, Position, Scale);
				Object.Destroy(gameObject);
				result = num;
			}
			catch
			{
				LogManager.Log("Falling back to archiveIncrement");
				Projectiles.archiveIncrement++;
				result = Projectiles.archiveIncrement;
			}
			return result;
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x0004F010 File Offset: 0x0004D210
		public static void DisableSnowballImpactEffect()
		{
			if (NetworkSystem.Instance.InRoom && RoomSystem.callbackInstance.roomSettings.PlayerEffectLimiter.CanCallNow(null, false))
			{
				object[] array = new object[6];
				array[0] = -1;
				array[1] = -1;
				object[] eventContent = new object[]
				{
					NetworkSystem.Instance.ServerTimestamp,
					6,
					array
				};
				PhotonNetwork.RaiseEvent(3, eventContent, new RaiseEventOptions
				{
					Receivers = ReceiverGroup.All
				}, SendOptions.SendUnreliable);
				Main.RPCProtection();
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000839 RID: 2105 RVA: 0x0004F0A6 File Offset: 0x0004D2A6
		// (set) Token: 0x0600083A RID: 2106 RVA: 0x0004F0C6 File Offset: 0x0004D2C6
		public static int SnowballSize
		{
			get
			{
				if (Buttons.GetIndex("Random Growing Snowball Size").enabled)
				{
					return Random.Range(0, 5);
				}
				return Projectiles._snowballSize;
			}
			set
			{
				Projectiles._snowballSize = value;
			}
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x0004F0CE File Offset: 0x0004D2CE
		public static void ApplySnowballSize(int index)
		{
			Projectiles.SnowballSize = index;
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x0004F0D6 File Offset: 0x0004D2D6
		public static void ApplySnowballMultiplicationFactor(int index)
		{
			Projectiles.snowballMultiplicationFactor = index;
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x0004F0E0 File Offset: 0x0004D2E0
		public static void ProjectileSpam()
		{
			bool enabled = Buttons.GetIndex("Both Handed Projectiles").enabled;
			bool enabled2 = Buttons.GetIndex("Left Handed Projectiles").enabled;
			bool flag = enabled ? Main.leftGrab : (enabled2 && Main.leftGrab);
			bool flag2 = enabled ? Main.rightGrab : (Main.rightGrab || Mouse.current.leftButton.isPressed);
			if (!flag && !flag2)
			{
				return;
			}
			bool enabled3 = Buttons.GetIndex("Shoot Projectiles").enabled;
			bool enabled4 = Buttons.GetIndex("Random Direction").enabled;
			bool enabled5 = Buttons.GetIndex("Include Hand Velocity").enabled;
			bool enabled6 = Buttons.GetIndex("Alternate Projectile Hand").enabled;
			Projectiles.ProjectileEntry preferredProjectileEntry = Projectiles.GetPreferredProjectileEntry();
			Color color = Projectiles.CalculateProjectileColor();
			if (flag)
			{
				Projectiles.FireProjectileFromHand(true, preferredProjectileEntry, color, enabled3, enabled4, enabled5, enabled6);
			}
			if (flag2)
			{
				Projectiles.FireProjectileFromHand(false, preferredProjectileEntry, color, enabled3, enabled4, enabled5, enabled6);
			}
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x0004F1C8 File Offset: 0x0004D3C8
		private static void FireProjectileFromHand(bool leftHand, Projectiles.ProjectileEntry entry, Color color, bool shoot, bool randomDirection, bool includeVelocity, bool alternateHand)
		{
			Transform transform = leftHand ? VRRig.LocalRig.leftHandTransform : VRRig.LocalRig.rightHandTransform;
			Vector3 position = transform.position;
			Vector3 vector = GTPlayer.Instance.RigidbodyVelocity;
			if (shoot)
			{
				vector += Main.GetGunDirection(transform) * Main.ShootStrength;
				RaycastHit raycastHit;
				if (Mouse.current.leftButton.isPressed && Physics.Raycast(Main.TPC.ScreenPointToRay(Mouse.current.position.ReadValue()), out raycastHit, 512f, Main.NoInvisLayerMask()))
				{
					vector = (raycastHit.point - position).normalized * Main.ShootStrength * 2f;
				}
			}
			if (randomDirection)
			{
				vector = RandomUtilities.RandomVector3(100f);
			}
			if (includeVelocity)
			{
				vector = (leftHand ? GTPlayer.Instance.LeftHand.velocityTracker.GetAverageVelocity(true, 0f, false) : GTPlayer.Instance.RightHand.velocityTracker.GetAverageVelocity(true, 0f, false));
			}
			Projectiles.ThrowableHand hand = alternateHand ? ((Time.frameCount % 2 == 0) ? Projectiles.ThrowableHand.Left : Projectiles.ThrowableHand.Right) : Projectiles.ThrowableHand.Dynamic;
			Projectiles.SendProjectile(entry, position, vector, new Color?(color), null, hand, false);
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x0004F300 File Offset: 0x0004D500
		public static void ProjectileGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true))
				{
					Vector3 position = item.transform.position + Vector3.up;
					Vector3 vector = Vector3.zero;
					if (Buttons.GetIndex("Shoot Projectiles").enabled)
					{
						vector = GTPlayer.Instance.RigidbodyVelocity + Main.GetGunDirection(GorillaTagger.Instance.rightHandTransform) * Main.ShootStrength;
						RaycastHit raycastHit;
						if (Mouse.current.leftButton.isPressed && Physics.Raycast(Main.TPC.ScreenPointToRay(Mouse.current.position.ReadValue()), out raycastHit, 512f, Main.NoInvisLayerMask()))
						{
							vector = raycastHit.point - GorillaTagger.Instance.rightHandTransform.transform.position;
							vector.Normalize();
							vector *= Main.ShootStrength * 2f;
						}
					}
					if (Buttons.GetIndex("Include Hand Velocity").enabled)
					{
						vector = GTPlayer.Instance.RightHand.velocityTracker.GetAverageVelocity(true, 0f, false);
					}
					Projectiles.SendProjectile(Projectiles.GetPreferredProjectileEntry(), position, vector, new Color?(Projectiles.CalculateProjectileColor()), null, Projectiles.ThrowableHand.Dynamic, false);
				}
			}
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x0004F454 File Offset: 0x0004D654
		public static void LazerSpam()
		{
			if (!Projectiles.CanSpamNow())
			{
				return;
			}
			if (Main.rightGrab || Mouse.current.leftButton.isPressed)
			{
				Vector3 position = GorillaTagger.Instance.headCollider.transform.position;
				Vector3 vector = GorillaTagger.Instance.headCollider.transform.forward * 30f;
				if (Buttons.GetIndex("Shoot Projectiles").enabled)
				{
					vector = GTPlayer.Instance.RigidbodyVelocity + Main.GetGunDirection(GorillaTagger.Instance.rightHandTransform) * Main.ShootStrength;
					RaycastHit raycastHit;
					if (Mouse.current.leftButton.isPressed && Physics.Raycast(Main.TPC.ScreenPointToRay(Mouse.current.position.ReadValue()), out raycastHit, 512f, Main.NoInvisLayerMask()))
					{
						vector = raycastHit.point - GorillaTagger.Instance.rightHandTransform.transform.position;
						vector.Normalize();
						vector *= Main.ShootStrength * 2f;
					}
				}
				if (Buttons.GetIndex("Include Hand Velocity").enabled)
				{
					vector = GTPlayer.Instance.RightHand.velocityTracker.GetAverageVelocity(true, 0f, false);
				}
				Projectiles.SendProjectile(Projectiles.GetPreferredProjectileEntry(), position, vector, new Color?(Projectiles.CalculateProjectileColor()), null, Projectiles.ThrowableHand.Dynamic, false);
			}
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x0004F5B8 File Offset: 0x0004D7B8
		public static void GiveProjectileSpamGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Vector3 position = Main.lockTarget.rightHandTransform.position;
					Vector3 velocity = Vector3.zero;
					if (Buttons.GetIndex("Shoot Projectiles").enabled)
					{
						velocity = Main.lockTarget.rightHandTransform.transform.forward * Main.ShootStrength;
					}
					if (Projectiles.CanSpamNow())
					{
						Projectiles.SendProjectile(Projectiles.GetPreferredProjectileEntry(), position, velocity, new Color?(Projectiles.CalculateProjectileColor()), null, Projectiles.ThrowableHand.Dynamic, false);
					}
				}
				if (Main.GetGunInput(true))
				{
					VRRig gunTarget = Projectiles.GetGunTarget(item);
					if (gunTarget && !gunTarget.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = gunTarget;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
			}
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x0004F69C File Offset: 0x0004D89C
		public static void ImpactSpam()
		{
			if (Main.rightGrab || Mouse.current.leftButton.isPressed)
			{
				Projectiles.BetaFireImpact(GorillaTagger.Instance.rightHandTransform.position, default(Color));
			}
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x0004F6E0 File Offset: 0x0004D8E0
		public static void ImpactOrbit()
		{
			if (Main.rightGrab || Mouse.current.leftButton.isPressed)
			{
				Projectiles.BetaFireImpact(GorillaTagger.Instance.headCollider.transform.position + new Vector3(MathF.Cos((float)Time.frameCount / 30f), 2f, MathF.Sin((float)Time.frameCount / 30f)), default(Color));
			}
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x0004F758 File Offset: 0x0004D958
		public static void GrabProjectile()
		{
			bool[] array = new bool[2];
			array[0] = true;
			foreach (bool flag in array)
			{
				bool flag2 = flag ? Main.leftGrab : Main.rightGrab;
				bool flag4;
				bool flag3 = Projectiles.previousGripHeld.TryGetValue(flag, out flag4) && flag4;
				bool flag5 = flag2 && !flag3;
				Projectiles.previousGripHeld[flag] = flag2;
				if (flag5)
				{
					Projectiles.ProjectileEntry preferredProjectileEntry = Projectiles.GetPreferredProjectileEntry();
					SnowballThrowable snowballThrowable = flag ? ((preferredProjectileEntry != null) ? preferredProjectileEntry.ThrowableLeft : null) : ((preferredProjectileEntry != null) ? preferredProjectileEntry.ThrowableRight : null);
					if (snowballThrowable == null)
					{
						LogManager.LogError("Throwable is null on " + (flag ? "left" : "right") + " hand for projectile: " + ((preferredProjectileEntry != null) ? preferredProjectileEntry.Name : null));
					}
					else if (!snowballThrowable.gameObject.activeSelf)
					{
						snowballThrowable.SetSnowballActiveLocal(true);
					}
				}
			}
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x0004F840 File Offset: 0x0004DA40
		public static void Urine()
		{
			if (!Main.rightGrab && !Mouse.current.leftButton.isPressed)
			{
				return;
			}
			Projectiles.SpamProjectile(GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, -0.15f, 0f), GorillaTagger.Instance.bodyCollider.transform.forward * 8.33f, Projectiles.FindProjectile("Science Candy"), new Color?(Color.yellow));
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x0004F8CC File Offset: 0x0004DACC
		public static void Feces()
		{
			if (!Main.rightGrab && !Mouse.current.leftButton.isPressed)
			{
				return;
			}
			Projectiles.SpamProjectile(GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, -0.3f, 0f), Vector3.zero, Projectiles.FindProjectile("Fish Food"), new Color?(Color.brown));
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x0004F940 File Offset: 0x0004DB40
		public static void Period()
		{
			if (!Main.rightGrab && !Mouse.current.leftButton.isPressed)
			{
				return;
			}
			Projectiles.SpamProjectile(GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, -0.3f, 0f), Vector3.zero, Projectiles.FindProjectile("Ice Cream Scoop"), new Color?(Color.red));
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x0004F9B4 File Offset: 0x0004DBB4
		public static void Semen()
		{
			if (!Main.rightGrab && !Mouse.current.leftButton.isPressed)
			{
				return;
			}
			Projectiles.SpamProjectile(GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, -0.15f, 0f), GorillaTagger.Instance.bodyCollider.transform.forward * 8.33f, Projectiles.FindProjectile("Science Candy"), new Color?(Color.ghostWhite));
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x0004FA40 File Offset: 0x0004DC40
		public static void Vomit()
		{
			if (!Main.rightGrab && !Mouse.current.leftButton.isPressed)
			{
				return;
			}
			Transform transform = GorillaTagger.Instance.headCollider.transform;
			Projectiles.SpamProjectile(transform.position + transform.forward * 0.1f + transform.up * -0.15f, transform.forward * 8.33f, Projectiles.FindProjectile("Fish Food"), new Color?(Color.green));
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x0004FAD0 File Offset: 0x0004DCD0
		public static void Spit()
		{
			if (!Main.rightGrab && !Mouse.current.leftButton.isPressed)
			{
				return;
			}
			Transform transform = GorillaTagger.Instance.headCollider.transform;
			Projectiles.SpamProjectile(transform.position + transform.forward * 0.1f + transform.up * -0.15f, transform.forward * 8.33f, Projectiles.FindProjectile("Water Balloon"), new Color?(Color.cyan));
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x0004FB60 File Offset: 0x0004DD60
		public static void LazerEyes()
		{
			if (!Main.rightGrab && !Mouse.current.leftButton.isPressed)
			{
				return;
			}
			Transform transform = GorillaTagger.Instance.headCollider.transform;
			Projectiles.SpamProjectile(transform.position, transform.forward * 30f, Projectiles.FindProjectile("Walnut"), new Color?(Color.red));
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x0004FBC8 File Offset: 0x0004DDC8
		public static void UrineGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Vector3 position = Main.lockTarget.transform.position + new Vector3(0f, -0.4f, 0f) + Main.lockTarget.transform.forward * 0.2f;
					Vector3 velocity = Main.lockTarget.transform.forward * 8.33f;
					Projectiles.SendProjectile(Projectiles.FindProjectile("Science Candy"), position, velocity, new Color?(Color.yellow), null, Projectiles.ThrowableHand.Dynamic, false);
				}
				if (Main.GetGunInput(true))
				{
					VRRig gunTarget = Projectiles.GetGunTarget(item);
					if (gunTarget && !gunTarget.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = gunTarget;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
				VRRig.LocalRig.enabled = true;
			}
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x0004FCD4 File Offset: 0x0004DED4
		public static void FecesGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Vector3 position = Main.lockTarget.transform.position + new Vector3(0f, -0.65f, 0f);
					Vector3 zero = Vector3.zero;
					Projectiles.SendProjectile(Projectiles.FindProjectile("Fish Food"), position, zero, new Color?(Color.brown), null, Projectiles.ThrowableHand.Dynamic, false);
				}
				if (Main.GetGunInput(true))
				{
					VRRig gunTarget = Projectiles.GetGunTarget(item);
					if (gunTarget && !gunTarget.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = gunTarget;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
				VRRig.LocalRig.enabled = true;
			}
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x0004FDAC File Offset: 0x0004DFAC
		public static void PeriodGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Vector3 position = Main.lockTarget.transform.position + new Vector3(0f, -0.65f, 0f);
					Vector3 zero = Vector3.zero;
					Projectiles.SendProjectile(Projectiles.FindProjectile("Ice Cream"), position, zero, new Color?(Color.red), null, Projectiles.ThrowableHand.Dynamic, false);
				}
				if (Main.GetGunInput(true))
				{
					VRRig gunTarget = Projectiles.GetGunTarget(item);
					if (gunTarget && !gunTarget.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = gunTarget;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
				VRRig.LocalRig.enabled = true;
			}
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x0004FE84 File Offset: 0x0004E084
		public static void SemenGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Vector3 position = Main.lockTarget.transform.position + new Vector3(0f, -0.4f, 0f) + Main.lockTarget.transform.forward * 0.2f;
					Vector3 velocity = Main.lockTarget.transform.forward * 8.33f;
					Projectiles.SendProjectile(Projectiles.FindProjectile("Science Candy"), position, velocity, new Color?(Color.ghostWhite), null, Projectiles.ThrowableHand.Dynamic, false);
				}
				if (Main.GetGunInput(true))
				{
					VRRig gunTarget = Projectiles.GetGunTarget(item);
					if (gunTarget && !gunTarget.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = gunTarget;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
				VRRig.LocalRig.enabled = true;
			}
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x0004FF90 File Offset: 0x0004E190
		public static void VomitGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Vector3 position = Main.lockTarget.headMesh.transform.position + Main.lockTarget.headMesh.transform.forward * 0.4f + Main.lockTarget.headMesh.transform.up * -0.05f;
					Vector3 velocity = Main.lockTarget.headMesh.transform.forward * 8.33f;
					Projectiles.SendProjectile(Projectiles.FindProjectile("Fish Food"), position, velocity, new Color?(Color.green), null, Projectiles.ThrowableHand.Dynamic, false);
				}
				if (Main.GetGunInput(true))
				{
					VRRig gunTarget = Projectiles.GetGunTarget(item);
					if (gunTarget && !gunTarget.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = gunTarget;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
				VRRig.LocalRig.enabled = true;
			}
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x000500B8 File Offset: 0x0004E2B8
		public static void SpitGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Vector3 position = Main.lockTarget.headMesh.transform.position + Main.lockTarget.headMesh.transform.forward * 0.4f + Main.lockTarget.headMesh.transform.up * -0.05f;
					Vector3 velocity = Main.lockTarget.headMesh.transform.forward * 8.33f;
					Projectiles.SendProjectile(Projectiles.FindProjectile("Water Balloon"), position, velocity, new Color?(Color.cyan), null, Projectiles.ThrowableHand.Dynamic, false);
				}
				if (Main.GetGunInput(true))
				{
					VRRig gunTarget = Projectiles.GetGunTarget(item);
					if (gunTarget && !gunTarget.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = gunTarget;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
				VRRig.LocalRig.enabled = true;
			}
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x000501E0 File Offset: 0x0004E3E0
		public static void LazerEyesGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Vector3 position = Main.lockTarget.headMesh.transform.position + Main.lockTarget.headMesh.transform.forward * 0.4f + Main.lockTarget.headMesh.transform.up * -0.05f;
					Vector3 velocity = Main.lockTarget.headMesh.transform.forward * 30f;
					Projectiles.SendProjectile(Projectiles.FindProjectile("Walnut"), position, velocity, new Color?(Color.red), null, Projectiles.ThrowableHand.Dynamic, false);
				}
				if (Main.GetGunInput(true))
				{
					VRRig gunTarget = Projectiles.GetGunTarget(item);
					if (gunTarget && !gunTarget.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = gunTarget;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
				VRRig.LocalRig.enabled = true;
			}
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x00050308 File Offset: 0x0004E508
		public static void ProjectileBlindGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Projectiles.ProjectileBlindPlayer(Main.lockTarget);
				}
				if (Main.GetGunInput(true))
				{
					VRRig gunTarget = Projectiles.GetGunTarget(item);
					if (gunTarget && !gunTarget.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = gunTarget;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
			}
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x00050389 File Offset: 0x0004E589
		public static void ProjectileBlindAll()
		{
			SerializePatch.OverrideSerialization = delegate()
			{
				if (NetworkSystem.Instance.InRoom)
				{
					Main.MassSerialize(true, new PhotonView[]
					{
						VRRig.LocalRig.GetPhotonView()
					}, 0, 0f);
					Vector3 position = VRRig.LocalRig.transform.position;
					foreach (NetPlayer netPlayer in NetworkSystem.Instance.PlayerListOthers)
					{
						VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(netPlayer);
						VRRig.LocalRig.transform.position = vrrigFromPlayer.transform.position - Vector3.one * 3f;
						Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
						{
							TargetActors = new int[]
							{
								netPlayer.ActorNumber
							}
						}, 0, 0f);
						Projectiles.SendProjectile(Projectiles.FindProjectile("Egg"), vrrigFromPlayer.headMesh.transform.position + new Vector3(0f, 0.1f, 0f), new Vector3(0f, -15f, 0f), new Color?(Color.black), new RaiseEventOptions
						{
							TargetActors = new int[]
							{
								RigUtilities.NetPlayerToPlayer(vrrigFromPlayer.GetPlayer()).ActorNumber
							}
						}, Projectiles.ThrowableHand.Dynamic, false);
					}
					Main.RPCProtection();
					VRRig.LocalRig.enabled = true;
					VRRig.LocalRig.transform.position = position;
					return false;
				}
				return true;
			};
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x000503B0 File Offset: 0x0004E5B0
		public static void ProjectileBlindPlayer(NetPlayer player)
		{
			VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(player);
			Projectiles.SendProjectile(Projectiles.FindProjectile("Egg"), vrrigFromPlayer.headMesh.transform.position + new Vector3(0f, 0.1f, 0f), new Vector3(0f, -15f, 0f), new Color?(Color.black), new RaiseEventOptions
			{
				TargetActors = new int[]
				{
					RigUtilities.NetPlayerToPlayer(vrrigFromPlayer.GetPlayer()).ActorNumber
				}
			}, Projectiles.ThrowableHand.Dynamic, false);
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x00050442 File Offset: 0x0004E642
		public static void ProjectileBlindPlayer(VRRig player)
		{
			Projectiles.ProjectileBlindPlayer(RigUtilities.GetPlayerFromVRRig(player));
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x00050450 File Offset: 0x0004E650
		public static void ProjectileNukeGun()
		{
			if (!Main.GetGunInput(false))
			{
				return;
			}
			ValueTuple<RaycastHit, GameObject> valueTuple = Main.RenderGun(null);
			if (!Main.GetGunInput(true))
			{
				return;
			}
			Vector3 position = valueTuple.Item2.transform.position;
			Vector3 vector = position + Vector3.up * 50f;
			Vector3 velocity = (position - vector) / 2.5f - 0.5f * Physics.gravity * 2.5f;
			Projectiles.SendProjectile(Projectiles.GetPreferredProjectileEntry(), vector + RandomUtilities.RandomVector3(2f).X_Z(), velocity, null, null, Projectiles.ThrowableHand.Dynamic, false);
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x00050500 File Offset: 0x0004E700
		public static void ProjectileRain()
		{
			if (!Projectiles.SpamTriggerHeld)
			{
				return;
			}
			Projectiles.SpamProjectile(VRRig.LocalRig.transform.position + new Vector3(Random.Range(-5f, 5f), 5f, Random.Range(-5f, 5f)), Vector3.zero, null, null);
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x00050568 File Offset: 0x0004E768
		public static void ProjectileHail()
		{
			if (!Projectiles.SpamTriggerHeld)
			{
				return;
			}
			Projectiles.SpamProjectile(VRRig.LocalRig.transform.position + new Vector3(Random.Range(-5f, 5f), 5f, Random.Range(-5f, 5f)), new Vector3(0f, -50f, 0f), null, null);
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x000505DC File Offset: 0x0004E7DC
		public static void ProjectileFountain()
		{
			if (!Projectiles.SpamTriggerHeld)
			{
				return;
			}
			Projectiles.SpamProjectile(VRRig.LocalRig.transform.position + Vector3.up, new Vector3(Random.Range(-15f, 15f), Random.Range(20f, 25f), Random.Range(-15f, 15f)), null, null);
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x0005064C File Offset: 0x0004E84C
		public static void ProjectilePositionalFountain()
		{
			if (Main.rightGrab)
			{
				if (Projectiles.FountainObject == null)
				{
					Projectiles.FountainObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
					Object.Destroy(Projectiles.FountainObject.GetComponent<SphereCollider>());
					Projectiles.FountainObject.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
				}
				Projectiles.FountainObject.transform.position = GorillaTagger.Instance.rightHandTransform.position;
			}
			if (Projectiles.FountainObject == null)
			{
				return;
			}
			if (Projectiles.SpamTriggerHeld)
			{
				Projectiles.SpamProjectile(Projectiles.FountainObject.transform.position, new Vector3(Random.Range(-15f, 15f), Random.Range(20f, 25f), Random.Range(-15f, 15f)), null, null);
				return;
			}
			Renderer component = Projectiles.FountainObject.GetComponent<Renderer>();
			if (component != null)
			{
				component.material.color = Main.buttonColors[0].GetColor(0);
			}
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x0005075A File Offset: 0x0004E95A
		public static void DisableProjectilePositionalFountain()
		{
			if (Projectiles.FountainObject != null)
			{
				Object.Destroy(Projectiles.FountainObject);
				Projectiles.FountainObject = null;
			}
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x0005077C File Offset: 0x0004E97C
		public static void ProjectileOrbit()
		{
			if (!Projectiles.SpamTriggerHeld)
			{
				return;
			}
			float x = (float)Time.frameCount / 30f;
			Projectiles.SpamProjectile(GorillaTagger.Instance.headCollider.transform.position + new Vector3(MathF.Cos(x), 2f, MathF.Sin(x)), new Vector3(0f, 50f, 0f), null, null);
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x000507F0 File Offset: 0x0004E9F0
		public static void ProjectileAura()
		{
			if (!Projectiles.SpamTriggerHeld)
			{
				return;
			}
			Projectiles.SpamProjectile(GorillaTagger.Instance.headCollider.transform.position + RandomUtilities.RandomVector3(1f), RandomUtilities.RandomVector3(1f) * 20f, null, null);
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x0005084C File Offset: 0x0004EA4C
		public static void SnowballParticleGun()
		{
			if (Main.GetGunInput(false))
			{
				ValueTuple<RaycastHit, GameObject> valueTuple = Main.RenderGun(null);
				if (Main.GetGunInput(true))
				{
					Projectiles.SendProjectile(Projectiles.GetGrowingSnowballProjectileEntry(), valueTuple.Item2.transform.position + new Vector3(0f, 0.1f, 0f), new Vector3(0f, 0f, 0f), null, null, Projectiles.ThrowableHand.Dynamic, false);
				}
			}
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x000508CC File Offset: 0x0004EACC
		public static void SnowballImpactEffectGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Projectiles.BetaSnowballImpact(Main.lockTarget.GetPlayer());
				}
				if (Main.GetGunInput(true))
				{
					VRRig gunTarget = Projectiles.GetGunTarget(item);
					if (gunTarget && !gunTarget.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = gunTarget;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
			}
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x00050954 File Offset: 0x0004EB54
		public static void SnowballPunchMod()
		{
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (!vrrig.isLocal && (Vector3.Distance(GorillaTagger.Instance.leftHandTransform.position, vrrig.headMesh.transform.position) < 0.25f || Vector3.Distance(GorillaTagger.Instance.rightHandTransform.position, vrrig.headMesh.transform.position) < 0.25f))
				{
					Vector3 vector = GorillaTagger.Instance.headCollider.transform.position - vrrig.headMesh.transform.position;
					Projectiles.SendProjectile(Projectiles.GetGrowingSnowballProjectileEntry(), GorillaTagger.Instance.headCollider.transform.position + new Vector3(0f, 0.5f, 0f) + new Vector3(vector.x, 0f, vector.z).normalized / 1.7f, new Vector3(0f, -500f, 0f), null, null, Projectiles.ThrowableHand.Dynamic, false);
					if (Buttons.GetIndex("Graphic Punch Mod").enabled)
					{
						Projectiles.SendProjectile(Projectiles.FindProjectile("Apple"), vrrig.head.rigTarget.position, Vector3.down * 600f, new Color?(new Color32(100, 0, 0, byte.MaxValue)), null, Projectiles.ThrowableHand.Dynamic, false);
					}
				}
			}
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x00050B20 File Offset: 0x0004ED20
		public static float GetBoxingDelay(VRRig rig)
		{
			return Projectiles.boxingDelay.GetValueOrDefault(rig, -1f);
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x00050B32 File Offset: 0x0004ED32
		internal static void SetBoxingDelay(VRRig rig)
		{
			Projectiles.boxingDelay.Remove(rig);
			Projectiles.boxingDelay.Add(rig, Projectiles.projDebounceType);
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x00050B50 File Offset: 0x0004ED50
		public static void SnowballBoxing()
		{
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (Time.time >= Projectiles.GetBoxingDelay(vrrig))
				{
					foreach (VRRig vrrig2 in VRRigExtensions.ActiveRigs)
					{
						if (!(vrrig2 == vrrig) && (Vector3.Distance(vrrig2.leftHandTransform.position, vrrig.head.rigTarget.position) < 0.25f || Vector3.Distance(vrrig2.rightHandTransform.position, vrrig.head.rigTarget.position) < 0.25f))
						{
							Vector3 vector = vrrig2.head.rigTarget.position - vrrig.head.rigTarget.position;
							Projectiles.SendProjectile(Projectiles.GetGrowingSnowballProjectileEntry(), vrrig.head.rigTarget.position + new Vector3(0f, 0.5f, 0f) + new Vector3(vector.x, 0f, vector.z).normalized / 1.7f, new Vector3(0f, -500f, 0f), null, null, Projectiles.ThrowableHand.Dynamic, false);
							Projectiles.SetBoxingDelay(vrrig);
						}
					}
				}
			}
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x00050D18 File Offset: 0x0004EF18
		public static void SnowballDash()
		{
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (Time.time < Projectiles.GetBoxingDelay(vrrig))
				{
					break;
				}
				if (!vrrig.isOfflineVRRig && vrrig.rightThumb.calcT > 0.5f)
				{
					Projectiles.SendProjectile(Projectiles.GetGrowingSnowballProjectileEntry(), vrrig.head.rigTarget.position + new Vector3(0f, 0.5f, 0f) + new Vector3(-vrrig.head.rigTarget.forward.x, 0f, -vrrig.head.rigTarget.forward.z) * 1.5f, new Vector3(0f, -300f, 0f), null, null, Projectiles.ThrowableHand.Dynamic, false);
					Projectiles.SetBoxingDelay(vrrig);
				}
			}
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x00050E3C File Offset: 0x0004F03C
		public static void SnowballHighJump()
		{
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (Time.time < Projectiles.GetBoxingDelay(vrrig))
				{
					break;
				}
				RaycastHit raycastHit;
				Physics.Raycast(vrrig.bodyTransform.position - new Vector3(0f, 0.2f, 0f), Vector3.down, out raycastHit, 512f, GTPlayer.Instance.locomotionEnabledLayers);
				if (!vrrig.isOfflineVRRig && raycastHit.distance > 0.12f && raycastHit.distance < 0.2f)
				{
					Projectiles.SendProjectile(Projectiles.GetGrowingSnowballProjectileEntry(), vrrig.head.rigTarget.position + new Vector3(0f, -0.7f, 0f), new Vector3(0f, -500f, 0f), null, null, Projectiles.ThrowableHand.Dynamic, false);
					Projectiles.SetBoxingDelay(vrrig);
				}
			}
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x00050F64 File Offset: 0x0004F164
		public static void SnowballSafetyBubble()
		{
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (!vrrig.isLocal && vrrig.IsNear(null, 3f))
				{
					Vector3 vector = vrrig.head.rigTarget.position - GorillaTagger.Instance.headCollider.transform.position;
					Projectiles.SendProjectile(Projectiles.GetGrowingSnowballProjectileEntry(), GorillaTagger.Instance.headCollider.transform.position + new Vector3(0f, 0.5f, 0f) + new Vector3(vector.x, 0f, vector.z).normalized / 1.7f, new Vector3(0f, -500f, 0f), null, null, Projectiles.ThrowableHand.Dynamic, false);
					if (NetworkSystem.Instance.InRoom && VRRig.LocalRig.fxSettings.CanCallNow(1, null))
					{
						VRRig.LocalRig.GetNetView().SendRPC("RPC_PlayHandTap", RpcTarget.All, new object[]
						{
							248,
							false,
							999999f
						});
					}
				}
			}
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x000510F4 File Offset: 0x0004F2F4
		public static void SnowballProtectAll()
		{
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				foreach (VRRig vrrig2 in VRRigExtensions.ActiveRigs)
				{
					if (vrrig != vrrig2 && vrrig.IsNear(vrrig2, 3f))
					{
						Vector3 vector = vrrig2.head.rigTarget.position - vrrig.head.rigTarget.position;
						Projectiles.SendProjectile(Projectiles.GetGrowingSnowballProjectileEntry(), vrrig.head.rigTarget.position + new Vector3(0f, 0.5f, 0f) + new Vector3(vector.x, 0f, vector.z).normalized / 1.7f, new Vector3(0f, -500f, 0f), null, null, Projectiles.ThrowableHand.Dynamic, false);
					}
				}
			}
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x00051268 File Offset: 0x0004F468
		public static void SnowballProtectGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
					{
						if (Main.lockTarget != vrrig && Main.lockTarget.IsNear(vrrig, 3f))
						{
							Vector3 vector = vrrig.head.rigTarget.position - Main.lockTarget.head.rigTarget.position;
							Projectiles.SendProjectile(Projectiles.GetGrowingSnowballProjectileEntry(), Main.lockTarget.head.rigTarget.position + new Vector3(0f, 0.5f, 0f) + new Vector3(vector.x, 0f, vector.z).normalized / 1.7f, new Vector3(0f, -500f, 0f), null, null, Projectiles.ThrowableHand.Dynamic, false);
						}
					}
				}
				if (Main.GetGunInput(true))
				{
					VRRig gunTarget = Projectiles.GetGunTarget(item);
					if (gunTarget && !gunTarget.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = gunTarget;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
			}
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x00051408 File Offset: 0x0004F608
		public static void FlingPlayer(VRRig rig)
		{
			Projectiles.SendProjectile(Projectiles.GetGrowingSnowballProjectileEntry(), rig.transform.position + Vector3.down, Vector3.down, null, null, Projectiles.ThrowableHand.Dynamic, false);
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x00051448 File Offset: 0x0004F648
		public static void SnowballFlingGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Projectiles.FlingPlayer(Main.lockTarget);
				}
				if (Main.GetGunInput(true))
				{
					VRRig gunTarget = Projectiles.GetGunTarget(item);
					if (gunTarget && !gunTarget.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = gunTarget;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
			}
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x000514CC File Offset: 0x0004F6CC
		public static void SnowballFlingZone()
		{
			if (Main.rightGrab)
			{
				bool flag = false;
				using (IEnumerator<GameObject> enumerator = Enumerable.Where<GameObject>(Projectiles.flingZones, (GameObject checkpoint) => Vector3.Distance(GorillaTagger.Instance.rightHandTransform.position, checkpoint.transform.position) < 0.5f).GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						GameObject gameObject = enumerator.Current;
						flag = true;
						gameObject.transform.position = GorillaTagger.Instance.rightHandTransform.transform.position;
					}
				}
				if (!flag)
				{
					GameObject gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
					Object.Destroy(gameObject2.GetComponent<SphereCollider>());
					gameObject2.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
					gameObject2.transform.position = GorillaTagger.Instance.rightHandTransform.position;
					gameObject2.GetComponent<Renderer>().material.shader = Shader.Find("GUI/Text Shader");
					gameObject2.GetComponent<Renderer>().material.color = new Color(1f, 0f, 0f, 0.3f);
					Projectiles.flingZones.Add(gameObject2);
				}
			}
			if (Main.rightTrigger > 0.5f)
			{
				foreach (GameObject gameObject3 in Enumerable.Where<GameObject>(Enumerable.ToList<GameObject>(Projectiles.flingZones), (GameObject checkpoint) => Vector3.Distance(GorillaTagger.Instance.rightHandTransform.position, checkpoint.transform.position) < 0.5f))
				{
					Projectiles.flingZones.Remove(gameObject3);
					Object.Destroy(gameObject3);
				}
			}
			foreach (VRRig vrrig in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.IsLocal(true)))
			{
				foreach (GameObject gameObject4 in Projectiles.flingZones)
				{
					if (Vector3.Distance(vrrig.transform.position, gameObject4.transform.position) < 0.5f || Vector3.Distance(vrrig.leftHandTransform.position, gameObject4.transform.position) < 0.5f || Vector3.Distance(vrrig.rightHandTransform.position, gameObject4.transform.position) < 0.5f)
					{
						Projectiles.SendProjectile(Projectiles.GetGrowingSnowballProjectileEntry(), gameObject4.transform.position, new Vector3(0f, -500f, 0f), null, null, Projectiles.ThrowableHand.Dynamic, false);
					}
				}
			}
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x000517C8 File Offset: 0x0004F9C8
		public static void DisableSnowballFlingZone()
		{
			foreach (GameObject obj in Projectiles.flingZones)
			{
				Object.Destroy(obj);
			}
			Projectiles.flingZones.Clear();
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x00051824 File Offset: 0x0004FA24
		public static void SnowballFlingAll()
		{
			foreach (VRRig rig in VRRigExtensions.ActiveRigs)
			{
				if (Main.rightTriggerPressed)
				{
					Projectiles.FlingPlayer(rig);
				}
			}
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x0005187C File Offset: 0x0004FA7C
		public static void SnowballFlingVerticalGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Projectiles.SendProjectile(Projectiles.GetGrowingSnowballProjectileEntry(), Main.lockTarget.headMesh.transform.position + new Vector3(0f, -0.7f, 0f), new Vector3(0f, -500f, 0f), null, null, Projectiles.ThrowableHand.Dynamic, false);
				}
				if (Main.GetGunInput(true))
				{
					VRRig gunTarget = Projectiles.GetGunTarget(item);
					if (gunTarget && !gunTarget.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = gunTarget;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
			}
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x00051950 File Offset: 0x0004FB50
		public static void SnowballFlingVerticalAll()
		{
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (Main.rightTriggerPressed)
				{
					Projectiles.SendProjectile(Projectiles.GetGrowingSnowballProjectileEntry(), vrrig.transform.position + new Vector3(0f, -0.7f, 0f), new Vector3(0f, -500f, 0f), null, null, Projectiles.ThrowableHand.Dynamic, false);
				}
			}
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x000519F0 File Offset: 0x0004FBF0
		public static void SnowballBringGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true))
				{
					Player player = RigUtilities.NetPlayerToPlayer(RigUtilities.GetPlayerFromVRRig(RigUtilities.GetTargetPlayer(0.5f)));
					Vector3 normalized = (item.transform.position - RigUtilities.GetVRRigFromPlayer(player).headMesh.transform.position).normalized;
					Projectiles.SendProjectile(Projectiles.GetGrowingSnowballProjectileEntry(), RigUtilities.GetVRRigFromPlayer(player).transform.position + new Vector3(0f, 0.5f, 0f) + new Vector3(-normalized.x, 0f, -normalized.z) / 1.7f, new Vector3(0f, -500f, 0f), null, null, Projectiles.ThrowableHand.Dynamic, false);
				}
			}
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x00051AF0 File Offset: 0x0004FCF0
		public static void SnowballPushGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true))
				{
					Projectiles.SendProjectile(Projectiles.GetGrowingSnowballProjectileEntry(), item.transform.position + new Vector3(0f, 0.1f, 0f), new Vector3(0f, -500f, 0f), null, null, Projectiles.ThrowableHand.Dynamic, false);
				}
			}
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x00051B70 File Offset: 0x0004FD70
		public static void SnowballBringPlayerGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Vector3 normalized = (Main.lockTarget.headMesh.transform.position - GorillaTagger.Instance.headCollider.transform.position).normalized;
					Projectiles.SendProjectile(Projectiles.GetGrowingSnowballProjectileEntry(), Main.lockTarget.headMesh.transform.position + new Vector3(0f, 0.5f, 0f) + new Vector3(normalized.x, 0f, normalized.z) * 1.5f, new Vector3(0f, -100f, 0f), null, null, Projectiles.ThrowableHand.Dynamic, false);
				}
				if (Main.GetGunInput(true))
				{
					VRRig gunTarget = Projectiles.GetGunTarget(item);
					if (gunTarget && !gunTarget.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = gunTarget;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
			}
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x00051CA8 File Offset: 0x0004FEA8
		public static void SnowballBringAllPlayers()
		{
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				Vector3 normalized = (vrrig.headMesh.transform.position - GorillaTagger.Instance.headCollider.transform.position).normalized;
				Projectiles.SendProjectile(Projectiles.GetGrowingSnowballProjectileEntry(), vrrig.headMesh.transform.position + new Vector3(0f, 0.5f, 0f) + new Vector3(normalized.x, 0f, normalized.z) * 1.5f, new Vector3(0f, -100f, 0f), null, null, Projectiles.ThrowableHand.Dynamic, false);
			}
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x00051DA4 File Offset: 0x0004FFA4
		public static void SnowballPushPlayerGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Vector3 normalized = (GorillaTagger.Instance.headCollider.transform.position - Main.lockTarget.headMesh.transform.position).normalized;
					Projectiles.SendProjectile(Projectiles.GetGrowingSnowballProjectileEntry(), Main.lockTarget.headMesh.transform.position + new Vector3(0f, 0.5f, 0f) + new Vector3(normalized.x, 0f, normalized.z) * 1.5f, new Vector3(0f, -100f, 0f), null, null, Projectiles.ThrowableHand.Dynamic, false);
				}
				if (Main.GetGunInput(true))
				{
					VRRig gunTarget = Projectiles.GetGunTarget(item);
					if (gunTarget && !gunTarget.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = gunTarget;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
			}
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x00051EDC File Offset: 0x000500DC
		public static void SnowballPushAllPlayers()
		{
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				Vector3 normalized = (GorillaTagger.Instance.headCollider.transform.position - vrrig.headMesh.transform.position).normalized;
				Projectiles.SendProjectile(Projectiles.GetGrowingSnowballProjectileEntry(), vrrig.headMesh.transform.position + new Vector3(0f, 0.5f, 0f) + new Vector3(normalized.x, 0f, normalized.z) * 1.5f, new Vector3(0f, -100f, 0f), null, null, Projectiles.ThrowableHand.Dynamic, false);
			}
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x00051FD8 File Offset: 0x000501D8
		public static void AntiReportSnowballFling()
		{
			Safety.AntiReport(delegate(VRRig vrrig, Vector3 position)
			{
				Projectiles.SendProjectile(Projectiles.GetGrowingSnowballProjectileEntry(), position, new Vector3(0f, -500f, 0f), null, null, Projectiles.ThrowableHand.Dynamic, false);
				NotificationManager.SendNotification("<color=grey>[</color><color=purple>ANTI-REPORT</color><color=grey>]</color> " + vrrig.Creator.NickName + " attempted to report you, they have been flung.", -1, true);
			});
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x00052000 File Offset: 0x00050200
		public static void SnowballButtocks()
		{
			VRRig.LocalRig.enabled = false;
			VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
			VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
			VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;
			VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.TransformDirection(new Vector3(-0.0436f, -0.3f, -0.1563f));
			VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.TransformDirection(new Vector3(-0.0072f, -0.2964f, -0.1563f));
			VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation * Quaternion.Euler(330f, 344.5f, 0f);
			VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation * Quaternion.Euler(340f, 165.5f, 160f);
			VRRig.LocalRig.leftIndex.calcT = 1f;
			VRRig.LocalRig.leftMiddle.calcT = 1f;
			VRRig.LocalRig.leftThumb.calcT = 1f;
			VRRig.LocalRig.leftIndex.LerpFinger(1f, false);
			VRRig.LocalRig.leftMiddle.LerpFinger(1f, false);
			VRRig.LocalRig.leftThumb.LerpFinger(1f, false);
			VRRig.LocalRig.rightIndex.calcT = 1f;
			VRRig.LocalRig.rightMiddle.calcT = 1f;
			VRRig.LocalRig.rightThumb.calcT = 1f;
			VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
			VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
			VRRig.LocalRig.rightThumb.LerpFinger(1f, false);
			Projectiles.ProjectileEntry projectileEntry = Projectiles.FindProjectile("Growing Snowball");
			for (int i = 0; i < 2; i++)
			{
				Projectiles.UpdateNetworkedProjectile(projectileEntry.ThrowableIndex, Projectiles.targetProjectileIndex, (i == 0) ? Projectiles.ThrowableHand.Left : Projectiles.ThrowableHand.Right);
				GrowingSnowballThrowable growingSnowballThrowable = projectileEntry.Throwable as GrowingSnowballThrowable;
				Projectiles.SetSnowballSize((growingSnowballThrowable != null) ? growingSnowballThrowable.MaxSizeLevel : 0, (i == 0) ? Projectiles.ThrowableHand.Left : Projectiles.ThrowableHand.Right);
			}
			VRRig.LocalRig.SetThrowableProjectileColor(true, VRRig.LocalRig.playerColor);
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x00052328 File Offset: 0x00050528
		public static void SnowballBreasts()
		{
			VRRig.LocalRig.enabled = false;
			VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
			VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
			VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;
			VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.TransformDirection(new Vector3(-0.08f, -0.0691f, 0f));
			VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.TransformDirection(new Vector3(-0.0073f, -0.2182f, 0.0164f));
			VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation * Quaternion.Euler(350f, 140f, 62f);
			VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation * Quaternion.Euler(8f, 30f, 8f);
			VRRig.LocalRig.leftIndex.calcT = 1f;
			VRRig.LocalRig.leftMiddle.calcT = 1f;
			VRRig.LocalRig.leftThumb.calcT = 1f;
			VRRig.LocalRig.leftIndex.LerpFinger(1f, false);
			VRRig.LocalRig.leftMiddle.LerpFinger(1f, false);
			VRRig.LocalRig.leftThumb.LerpFinger(1f, false);
			VRRig.LocalRig.rightIndex.calcT = 1f;
			VRRig.LocalRig.rightMiddle.calcT = 1f;
			VRRig.LocalRig.rightThumb.calcT = 1f;
			VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
			VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
			VRRig.LocalRig.rightThumb.LerpFinger(1f, false);
			Projectiles.ProjectileEntry projectileEntry = Projectiles.FindProjectile("Growing Snowball");
			for (int i = 0; i < 2; i++)
			{
				Projectiles.UpdateNetworkedProjectile(projectileEntry.ThrowableIndex, Projectiles.targetProjectileIndex, (i == 0) ? Projectiles.ThrowableHand.Left : Projectiles.ThrowableHand.Right);
				GrowingSnowballThrowable growingSnowballThrowable = projectileEntry.Throwable as GrowingSnowballThrowable;
				Projectiles.SetSnowballSize((growingSnowballThrowable != null) ? growingSnowballThrowable.MaxSizeLevel : 0, (i == 0) ? Projectiles.ThrowableHand.Left : Projectiles.ThrowableHand.Right);
			}
			VRRig.LocalRig.SetThrowableProjectileColor(false, VRRig.LocalRig.playerColor);
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x0005264F File Offset: 0x0005084F
		public static void DisableSnowballGenitals()
		{
			VRRig.LocalRig.enabled = true;
			Projectiles.ClearNetworkedProjectile(Projectiles.ThrowableHand.Dynamic);
			VRRig.LocalRig.SetThrowableProjectileColor(false, Color.white);
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x00052778 File Offset: 0x00050978
		[CompilerGenerated]
		internal static bool <BuildProjectileCache>g__Satisfied|3_3(ref Projectiles.<>c__DisplayClass3_2 A_0, ref Projectiles.<>c__DisplayClass3_3 A_1)
		{
			return (A_0.item.Item3 == null || A_1.left != null) && (A_0.item.Item2 == null || A_1.right != null);
		}

		// Token: 0x040003AB RID: 939
		internal static List<Projectiles.ProjectileEntry> _cachedProjectileEntries;

		// Token: 0x040003AC RID: 940
		private static bool _isBuildingCache = false;

		// Token: 0x040003AD RID: 941
		public static bool friendSided;

		// Token: 0x040003AE RID: 942
		public static int friendProjectileScale = 1;

		// Token: 0x040003AF RID: 943
		public static bool clientSided;

		// Token: 0x040003B0 RID: 944
		public static readonly float[] SpamRateTypes = new float[]
		{
			0.016666668f,
			0.022222223f,
			0.033333335f,
			0.05f,
			0.1f,
			0.2f
		};

		// Token: 0x040003B1 RID: 945
		public static readonly string[] SpamRateNames = new string[]
		{
			"Max",
			"45/s",
			"30/s",
			"20/s",
			"10/s",
			"5/s"
		};

		// Token: 0x040003B2 RID: 946
		public static int spamRateIndex;

		// Token: 0x040003B3 RID: 947
		private static float spamNextAllowed;

		// Token: 0x040003B4 RID: 948
		public static Coroutine ProjectileWatcherCoroutine;

		// Token: 0x040003B5 RID: 949
		private static int projectileFrameSent;

		// Token: 0x040003B6 RID: 950
		private static int _projMode;

		// Token: 0x040003B7 RID: 951
		public static int targetProjectileIndex;

		// Token: 0x040003B8 RID: 952
		public static int shootCycle = 1;

		// Token: 0x040003B9 RID: 953
		public static readonly float[] ShootStrengthTypes = new float[]
		{
			9.72f,
			19.44f,
			38.88f,
			200f,
			1000000f
		};

		// Token: 0x040003BA RID: 954
		public static readonly string[] ShootStrengthNames = new string[]
		{
			"Slow",
			"Medium",
			"Fast",
			"Ultra Fast",
			"Instant"
		};

		// Token: 0x040003BB RID: 955
		public static int red = 10;

		// Token: 0x040003BC RID: 956
		public static int green = 5;

		// Token: 0x040003BD RID: 957
		public static int blue;

		// Token: 0x040003BE RID: 958
		public static float projDebounce;

		// Token: 0x040003BF RID: 959
		public static float projDebounceType = -1f;

		// Token: 0x040003C0 RID: 960
		public static int projDebounceIndex = -1;

		// Token: 0x040003C1 RID: 961
		private static int archiveIncrement;

		// Token: 0x040003C2 RID: 962
		public static int _snowballSize = 5;

		// Token: 0x040003C3 RID: 963
		public static int snowballMultiplicationFactor = 1;

		// Token: 0x040003C4 RID: 964
		public static readonly Dictionary<bool, bool> previousGripHeld = new Dictionary<bool, bool>();

		// Token: 0x040003C5 RID: 965
		public static GameObject FountainObject;

		// Token: 0x040003C6 RID: 966
		private static readonly Dictionary<VRRig, float> boxingDelay = new Dictionary<VRRig, float>();

		// Token: 0x040003C7 RID: 967
		public static readonly List<GameObject> flingZones = new List<GameObject>();

		// Token: 0x0200025B RID: 603
		public class ProjectileEntry
		{
			// Token: 0x170001A0 RID: 416
			// (get) Token: 0x060013B9 RID: 5049 RVA: 0x000C6CDE File Offset: 0x000C4EDE
			public SnowballThrowable Throwable
			{
				get
				{
					return this.ThrowableRight;
				}
			}

			// Token: 0x170001A1 RID: 417
			// (get) Token: 0x060013BA RID: 5050 RVA: 0x000C6CE6 File Offset: 0x000C4EE6
			public int ThrowableIndex
			{
				get
				{
					return this.Throwable.throwableMakerIndex;
				}
			}

			// Token: 0x04000C3F RID: 3135
			public string Name;

			// Token: 0x04000C40 RID: 3136
			public SnowballThrowable ThrowableLeft;

			// Token: 0x04000C41 RID: 3137
			public SnowballThrowable ThrowableRight;
		}

		// Token: 0x0200025C RID: 604
		public enum ThrowableHand
		{
			// Token: 0x04000C43 RID: 3139
			Left,
			// Token: 0x04000C44 RID: 3140
			Right,
			// Token: 0x04000C45 RID: 3141
			Both,
			// Token: 0x04000C46 RID: 3142
			Dynamic
		}
	}
}
