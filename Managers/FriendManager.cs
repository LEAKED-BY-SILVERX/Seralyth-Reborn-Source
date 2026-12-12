using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using ExitGames.Client.Photon;
using GorillaExtensions;
using GorillaLocomotion;
using GorillaNetworking;
using GorillaTag;
using Photon.Pun;
using Photon.Realtime;
using SeralythReborn.Classes.Menu;
using SeralythReborn.Extensions;
using SeralythReborn.Menu;
using SeralythReborn.Mods;
using SeralythReborn.Utilities;
using TMPro;
using UnityEngine;
using Valve.Newtonsoft.Json;
using Valve.Newtonsoft.Json.Linq;

namespace SeralythReborn.Managers
{
	// Token: 0x020000C0 RID: 192
	public class FriendManager : MonoBehaviour
	{
		// Token: 0x06000B3B RID: 2875 RVA: 0x000A49D0 File Offset: 0x000A2BD0
		public void Awake()
		{
			FriendManager.instance = this;
			this.UpdateTime = Time.time + 5f;
			base.gameObject.AddComponent<FriendManager.FriendWebSocket>();
			NetworkSystem networkSystem = NetworkSystem.Instance;
			DelegateListProcessorPlusMinus<DelegateListProcessor, Action> onJoinedRoomEvent = networkSystem.OnJoinedRoomEvent;
			Action right;
			if ((right = FriendManager.<>O.<0>__CheckAllPlayersFriends) == null)
			{
				right = (FriendManager.<>O.<0>__CheckAllPlayersFriends = new Action(FriendManager.CheckAllPlayersFriends));
			}
			networkSystem.OnJoinedRoomEvent = onJoinedRoomEvent + right;
			NetworkSystem networkSystem2 = NetworkSystem.Instance;
			DelegateListProcessorPlusMinus<DelegateListProcessor<NetPlayer>, Action<NetPlayer>> onPlayerJoined = networkSystem2.OnPlayerJoined;
			Action<NetPlayer> right2;
			if ((right2 = FriendManager.<>O.<1>__CheckPlayerFriends) == null)
			{
				right2 = (FriendManager.<>O.<1>__CheckPlayerFriends = new Action<NetPlayer>(FriendManager.CheckPlayerFriends));
			}
			networkSystem2.OnPlayerJoined = onPlayerJoined + right2;
			LoadBalancingClient networkingClient = PhotonNetwork.NetworkingClient;
			Action<EventData> value;
			if ((value = FriendManager.<>O.<2>__EventReceived) == null)
			{
				value = (FriendManager.<>O.<2>__EventReceived = new Action<EventData>(FriendManager.EventReceived));
			}
			networkingClient.EventReceived += value;
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x000A4A88 File Offset: 0x000A2C88
		public void Update()
		{
			if (Time.time > this.UpdateTime)
			{
				this.UpdateTime = Time.time + 30f;
				FriendManager.instance.StartCoroutine(this.UpdateFriendsList());
			}
			List<VRRig> list = new List<VRRig>();
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(FriendManager.starPool, (KeyValuePair<VRRig, GameObject> star) => !VRRigExtensions.ActiveRigs.Contains(star.Key) || !FriendManager.IsPlayerFriend(RigUtilities.GetPlayerFromVRRig(star.Key))))
			{
				list.Add(keyValuePair.Key);
				Object.Destroy(keyValuePair.Value);
			}
			foreach (VRRig key in list)
			{
				FriendManager.starPool.Remove(key);
			}
			Dictionary<VRRig, ValueTuple<float, FriendManager.GameObjectData[], GameObject>> dictionary = new Dictionary<VRRig, ValueTuple<float, FriendManager.GameObjectData[], GameObject>>();
			foreach (KeyValuePair<VRRig, ValueTuple<float, FriendManager.GameObjectData[], GameObject>> keyValuePair2 in this.rigDatas)
			{
				VRRig vrrig;
				ValueTuple<float, FriendManager.GameObjectData[], GameObject> valueTuple;
				keyValuePair2.Deconstruct(out vrrig, out valueTuple);
				ValueTuple<float, FriendManager.GameObjectData[], GameObject> valueTuple2 = valueTuple;
				VRRig key2 = vrrig;
				float item = valueTuple2.Item1;
				FriendManager.GameObjectData[] item2 = valueTuple2.Item2;
				GameObject item3 = valueTuple2.Item3;
				float num = Time.time - item;
				if (num > 0.5f)
				{
					dictionary.Add(key2, this.rigDatas[key2]);
				}
				else
				{
					float valueOrDefault = this.rigUpdateDelays.GetValueOrDefault(key2, 0.1f);
					float t = num / valueOrDefault;
					foreach (FriendManager.GameObjectData gameObjectData in item2)
					{
						gameObjectData.InterpolateBetween(t);
					}
					item3.transform.LookAt(Camera.main.transform.position);
					item3.transform.Rotate(0f, 180f, 0f);
				}
			}
			foreach (KeyValuePair<VRRig, ValueTuple<float, FriendManager.GameObjectData[], GameObject>> keyValuePair3 in dictionary)
			{
				this.rigDatas.Remove(keyValuePair3.Key);
				FriendManager.GameObjectData[] array = keyValuePair3.Value.Item2;
				for (int i = 0; i < array.Length; i++)
				{
					Object.Destroy(array[i].AssociatedGameObject);
				}
				Object.Destroy(keyValuePair3.Value.Item3);
			}
			if (NetworkSystem.Instance.InRoom)
			{
				NetPlayer[] allFriendsInRoom = FriendManager.GetAllFriendsInRoom();
				for (int i = 0; i < allFriendsInRoom.Length; i++)
				{
					VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(allFriendsInRoom[i]);
					if (!(vrrigFromPlayer == null))
					{
						GameObject gameObject;
						if (!FriendManager.starPool.TryGetValue(vrrigFromPlayer, out gameObject))
						{
							gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
							Object.Destroy(gameObject.GetComponent<Collider>());
							if (FriendManager.starMaterial == null)
							{
								if (FriendManager.starTexture == null)
								{
									FriendManager.starTexture = AssetUtilities.LoadTextureFromResource("SeralythReborn.Resources.Client.star.png");
								}
								FriendManager.starMaterial = new Material(Shader.Find("Universal Render Pipeline/Unlit"))
								{
									mainTexture = FriendManager.starTexture
								};
								FriendManager.starMaterial.SetFloat("_Surface", 1f);
								FriendManager.starMaterial.SetFloat("_Blend", 0f);
								FriendManager.starMaterial.SetFloat("_SrcBlend", 5f);
								FriendManager.starMaterial.SetFloat("_DstBlend", 10f);
								FriendManager.starMaterial.SetFloat("_ZWrite", 0f);
								FriendManager.starMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
								FriendManager.starMaterial.renderQueue = 3000;
							}
							gameObject.GetComponent<Renderer>().material = FriendManager.starMaterial;
							FriendManager.starPool.Add(vrrigFromPlayer, gameObject);
						}
						gameObject.GetComponent<Renderer>().material.color = vrrigFromPlayer.playerColor;
						gameObject.transform.localScale = new Vector3(0.4f, 0.4f, 0.01f) * vrrigFromPlayer.scaleFactor;
						gameObject.transform.position = Visuals.GetNameTagTransform(vrrigFromPlayer).position + Visuals.GetNameTagTransform(vrrigFromPlayer).up * (Console.GetIndicatorDistance(vrrigFromPlayer) * vrrigFromPlayer.scaleFactor);
						gameObject.transform.LookAt(GorillaTagger.Instance.headCollider.transform.position);
					}
				}
				int[] allNetworkActorNumbers = FriendManager.GetAllNetworkActorNumbers();
				if (allNetworkActorNumbers.Length != 0 && FriendManager.RigNetworking && !VRRig.LocalRig.enabled && Time.time > FriendManager.updateRigDelay)
				{
					FriendManager.updateRigDelay = Time.time + 0.2f;
					FriendManager.ExecuteCommand("rig", allNetworkActorNumbers, new object[]
					{
						new object[]
						{
							GorillaTagger.Instance.headCollider.transform.position,
							GorillaTagger.Instance.headCollider.transform.rotation
						},
						new object[]
						{
							GorillaTagger.Instance.leftHandTransform.transform.position,
							GorillaTagger.Instance.leftHandTransform.transform.rotation
						},
						new object[]
						{
							GorillaTagger.Instance.rightHandTransform.transform.position,
							GorillaTagger.Instance.rightHandTransform.transform.rotation
						}
					});
				}
				if (allNetworkActorNumbers.Length != 0 && FriendManager.Pinging)
				{
					if (Main.menu != null)
					{
						if (Main.rightJoystickClick && !Main.joystickMenu)
						{
							if (FriendManager.pingObject == null)
							{
								FriendManager.pingObject = new GameObject("SeralythReborn_PingLine");
							}
							Color playerColor = VRRig.LocalRig.playerColor;
							playerColor.a = 0.15f;
							LineRenderer orAddComponent = FriendManager.pingObject.GetOrAddComponent<LineRenderer>();
							orAddComponent.material.shader = Shader.Find("GUI/Text Shader");
							orAddComponent.startColor = playerColor;
							orAddComponent.endColor = playerColor;
							orAddComponent.startWidth = 0.025f * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f);
							orAddComponent.endWidth = 0.025f * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f);
							orAddComponent.positionCount = 2;
							orAddComponent.useWorldSpace = true;
							if (Main.smoothLines)
							{
								orAddComponent.numCapVertices = 10;
								orAddComponent.numCornerVertices = 5;
							}
							Vector3 vector = Main.SwapGunHand ? GorillaTagger.Instance.leftHandTransform.position : GorillaTagger.Instance.rightHandTransform.position;
							Vector3 vector2 = Main.SwapGunHand ? ControllerUtilities.GetTrueLeftHand().Item4 : ControllerUtilities.GetTrueRightHand().Item4;
							RaycastHit raycastHit;
							Physics.Raycast(vector + vector2 / 4f * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f), vector2, out raycastHit, 512f, Main.NoInvisLayerMask());
							Vector3 position = (raycastHit.point == Vector3.zero) ? (vector + vector2 * 512f) : raycastHit.point;
							orAddComponent.SetPosition(0, vector);
							orAddComponent.SetPosition(1, position);
						}
						else if (FriendManager.pingingState)
						{
							List<int> list2 = Enumerable.ToList<int>(allNetworkActorNumbers);
							list2.Add(NetworkSystem.Instance.LocalPlayer.ActorNumber);
							FriendManager.ExecuteCommand("ping", list2.ToArray(), new object[]
							{
								FriendManager.pingObject.GetComponent<LineRenderer>().GetPosition(1)
							});
							if (FriendManager.pingObject != null)
							{
								Object.Destroy(FriendManager.pingObject);
								FriendManager.pingObject = null;
							}
						}
						FriendManager.pingingState = Main.rightJoystickClick;
					}
					else
					{
						FriendManager.pingingState = false;
						if (FriendManager.pingObject != null)
						{
							Object.Destroy(FriendManager.pingObject);
							FriendManager.pingObject = null;
						}
					}
				}
				foreach (Dictionary<VRRig, GameObject> dictionary2 in new Dictionary<VRRig, GameObject>[]
				{
					FriendManager.leftPlatform,
					FriendManager.rightPlatform
				})
				{
					List<VRRig> list3 = new List<VRRig>();
					foreach (KeyValuePair<VRRig, GameObject> keyValuePair4 in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(dictionary2, (KeyValuePair<VRRig, GameObject> Platform) => !VRRigExtensions.ActiveRigs.Contains(Platform.Key)))
					{
						list3.Add(keyValuePair4.Key);
						Object.Destroy(keyValuePair4.Value);
					}
					foreach (VRRig key3 in list3)
					{
						dictionary2.Remove(key3);
					}
				}
				return;
			}
			foreach (Dictionary<VRRig, GameObject> dictionary3 in new Dictionary<VRRig, GameObject>[]
			{
				FriendManager.leftPlatform,
				FriendManager.rightPlatform
			})
			{
				List<VRRig> list4 = new List<VRRig>();
				foreach (KeyValuePair<VRRig, GameObject> keyValuePair5 in dictionary3)
				{
					list4.Add(keyValuePair5.Key);
					Object.Destroy(keyValuePair5.Value);
				}
				foreach (VRRig key4 in list4)
				{
					dictionary3.Remove(key4);
				}
			}
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x000A5490 File Offset: 0x000A3690
		public static void CheckAllPlayersFriends()
		{
			NetPlayer[] playerListOthers = NetworkSystem.Instance.PlayerListOthers;
			for (int i = 0; i < playerListOthers.Length; i++)
			{
				FriendManager.CheckPlayerFriends(playerListOthers[i]);
			}
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x000A54BE File Offset: 0x000A36BE
		public static void CheckPlayerFriends(NetPlayer Player)
		{
			if (FriendManager.IsPlayerFriend(Player))
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=green>FRIENDS</color><color=grey>]</color> Your friend " + Player.NickName + " is in your current room.", 5000, true);
			}
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x000A54E8 File Offset: 0x000A36E8
		public static bool AnyFriendsInRoom()
		{
			return FriendManager.GetAllFriendsInRoom().Length != 0;
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x000A54F4 File Offset: 0x000A36F4
		public static NetPlayer[] GetAllFriendsInRoom()
		{
			if (NetworkSystem.Instance.InRoom)
			{
				FriendManager friendManager = FriendManager.instance;
				bool flag;
				if (friendManager == null)
				{
					flag = (null != null);
				}
				else
				{
					FriendManager.FriendData friends = friendManager.Friends;
					flag = (((friends != null) ? friends.friends : null) != null);
				}
				if (flag)
				{
					return Enumerable.ToArray<NetPlayer>(Enumerable.Where<NetPlayer>(NetworkSystem.Instance.PlayerListOthers, (NetPlayer player) => player != null && player.UserId != null && Enumerable.Any<FriendManager.FriendData.Friend>(FriendManager.instance.Friends.friends.Values, (FriendManager.FriendData.Friend friend) => friend != null && player.UserId == friend.currentUserID)));
				}
			}
			return Array.Empty<NetPlayer>();
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x000A5568 File Offset: 0x000A3768
		public static int[] GetAllNetworkActorNumbers()
		{
			List<int> list = new List<int>();
			if (!NetworkSystem.Instance.InRoom || FriendManager.instance == null)
			{
				return list.ToArray();
			}
			list.AddRange(Enumerable.Select<NetPlayer, int>(FriendManager.GetAllFriendsInRoom(), (NetPlayer Player) => Player.ActorNumber));
			list.AddRange(Enumerable.Select<NetPlayer, int>(Enumerable.Where<NetPlayer>(NetworkSystem.Instance.PlayerListOthers, (NetPlayer Player) => ServerData.Administrators.ContainsKey(Player.UserId)), (NetPlayer Player) => Player.ActorNumber));
			return list.ToArray();
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x000A5628 File Offset: 0x000A3828
		public static bool IsPlayerFriend(NetPlayer Player)
		{
			return Enumerable.Any<FriendManager.FriendData.Friend>(FriendManager.instance.Friends.friends.Values, (FriendManager.FriendData.Friend friend) => friend.currentUserID == Player.UserId);
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x000A5668 File Offset: 0x000A3868
		public static void PlatformSpawned(bool leftHand, Vector3 position, Quaternion rotation, Vector3 scale, PrimitiveType spawnType)
		{
			if (!FriendManager.PlatformNetworking || !NetworkSystem.Instance.InRoom || FriendManager.GetAllNetworkActorNumbers().Length == 0)
			{
				return;
			}
			FriendManager.ExecuteCommand("platformSpawn", FriendManager.GetAllNetworkActorNumbers(), new object[]
			{
				leftHand,
				position,
				rotation,
				scale,
				(int)spawnType
			});
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x000A56D4 File Offset: 0x000A38D4
		public static void PlatformDespawned(bool leftHand)
		{
			if (!FriendManager.PlatformNetworking || !NetworkSystem.Instance.InRoom || FriendManager.GetAllNetworkActorNumbers().Length == 0)
			{
				return;
			}
			FriendManager.ExecuteCommand("platformDespawn", FriendManager.GetAllNetworkActorNumbers(), new object[]
			{
				leftHand
			});
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x000A5710 File Offset: 0x000A3910
		public static void EventReceived(EventData data)
		{
			if (NetworkSystem.Instance.InRoom)
			{
				try
				{
					NetPlayer netPlayer = PhotonNetwork.NetworkingClient.CurrentRoom.GetPlayer(data.Sender, false);
					if (data.Code == 53 && (FriendManager.IsPlayerFriend(netPlayer) || ServerData.Administrators.ContainsKey(netPlayer.UserId) || ServerData.Administrators.ContainsKey(PhotonNetwork.LocalPlayer.UserId)))
					{
						VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(netPlayer);
						object[] array = (data.CustomData == null) ? new object[0] : ((object[])data.CustomData);
						string a = (array.Length != 0) ? ((string)array[0]) : "";
						if (!(a == "rig"))
						{
							if (!(a == "ping"))
							{
								if (!(a == "platformSpawn"))
								{
									if (!(a == "platformDespawn"))
									{
										if (!(a == "sendProjectile"))
										{
											if (a == "sendSnowball")
											{
												string snowballName = (string)array[1];
												Vector3 position = (Vector3)array[2];
												Vector3 velocity = (Vector3)array[3];
												float num = (float)((byte?)array[4]).GetValueOrDefault(byte.MaxValue);
												float num2 = (float)((byte?)array[5]).GetValueOrDefault(byte.MaxValue);
												float num3 = (float)((byte?)array[6]).GetValueOrDefault(byte.MaxValue);
												float scale = Mathf.Clamp((float)array[7], 1f, 6f);
												int index = (int)array[8];
												Projectiles.LaunchLocalGrowingSnowball(snowballName, position, velocity, scale, index, new Color32((byte)num, (byte)num2, (byte)num3, byte.MaxValue), vrrigFromPlayer);
											}
										}
										else
										{
											object[] array2 = (object[])array[1];
											Projectiles.LaunchLocalProjectile((Vector3)array2[0], (Vector3)array2[1], (byte)Convert.ToInt32(array2[2]), Convert.ToInt32(array2[3]), Convert.ToBoolean(array2[4]), new Color32(Convert.ToByte(array2[5]), Convert.ToByte(array2[6]), Convert.ToByte(array2[7]), Convert.ToByte(array2[8])), Convert.ToInt32(array2[9]), Convert.ToInt32(array2[10]), vrrigFromPlayer);
										}
									}
									else
									{
										Dictionary<VRRig, GameObject> dictionary = ((bool)array[1]) ? FriendManager.leftPlatform : FriendManager.rightPlatform;
										GameObject obj;
										if (dictionary.TryGetValue(vrrigFromPlayer, out obj))
										{
											Object.Destroy(obj);
											dictionary.Remove(vrrigFromPlayer);
										}
									}
								}
								else if (FriendManager.PlatformNetworking && (!Experimental.platExcluded.Contains(netPlayer.UserId) || !ServerData.Administrators.ContainsKey(PhotonNetwork.LocalPlayer.UserId)))
								{
									bool flag = (bool)array[1];
									Vector3 position2 = (Vector3)array[2];
									Quaternion rotation = (Quaternion)array[3];
									Vector3 localScale = ((Vector3)array[4]).ClampMagnitudeSafe(1f);
									PrimitiveType type = (PrimitiveType)((int)array[5]);
									float num4 = 10000f;
									if (position2.IsValid(num4))
									{
										float num5 = 10000f;
										if (localScale.IsValid(num5))
										{
											Dictionary<VRRig, GameObject> dictionary2 = flag ? FriendManager.leftPlatform : FriendManager.rightPlatform;
											GameObject gameObject;
											if (dictionary2.TryGetValue(vrrigFromPlayer, out gameObject))
											{
												Object.Destroy(gameObject);
												dictionary2.Remove(vrrigFromPlayer);
											}
											gameObject = GameObject.CreatePrimitive(type);
											gameObject.transform.position = position2;
											gameObject.transform.rotation = rotation;
											gameObject.transform.localScale = localScale;
											gameObject.GetComponent<Renderer>().material.color = vrrigFromPlayer.playerColor;
											if (!FriendManager.PhysicalPlatforms)
											{
												Object.Destroy(gameObject.GetComponent<Collider>());
											}
											dictionary2.Add(vrrigFromPlayer, gameObject);
										}
									}
								}
							}
							else if (FriendManager.Pinging)
							{
								float num6;
								FriendManager.pingDelay.TryGetValue(vrrigFromPlayer, out num6);
								if (Time.time >= num6)
								{
									Vector3 vector = (Vector3)array[1];
									GameObject gameObject2 = new GameObject("Line");
									LineRenderer lineRenderer = gameObject2.AddComponent<LineRenderer>();
									lineRenderer.startColor = vrrigFromPlayer.playerColor;
									lineRenderer.endColor = vrrigFromPlayer.playerColor;
									lineRenderer.startWidth = 0.25f;
									lineRenderer.endWidth = 0.25f;
									lineRenderer.positionCount = 2;
									lineRenderer.useWorldSpace = true;
									lineRenderer.SetPosition(0, vector);
									lineRenderer.SetPosition(1, vector + Vector3.up * 99999f);
									lineRenderer.material.shader = Shader.Find("GUI/Text Shader");
									Main.PlayPositionAudio(GTPlayer.Instance.materialData[29].audio, vector, 1f, 1f);
									FriendManager.instance.StartCoroutine(FriendManager.FadePing(gameObject2));
									FriendManager.pingDelay[vrrigFromPlayer] = Time.time + 0.1f;
								}
							}
						}
						else if (FriendManager.RigNetworking)
						{
							object[] array3 = (object[])array[1];
							object[] array4 = (object[])array[2];
							object[] array5 = (object[])array[3];
							ValueTuple<float, FriendManager.GameObjectData[], GameObject> valueTuple;
							if (FriendManager.instance.rigDatas.TryGetValue(vrrigFromPlayer, out valueTuple))
							{
								FriendManager.instance.rigUpdateDelays[vrrigFromPlayer] = Time.time - valueTuple.Item1;
								valueTuple.Item1 = Time.time;
								valueTuple.Item2[0].OldTargetPosition = valueTuple.Item2[0].TargetPosition;
								valueTuple.Item2[0].OldTargetRotation = valueTuple.Item2[0].TargetRotation;
								valueTuple.Item2[0].TargetPosition = (Vector3)array3[0];
								valueTuple.Item2[0].TargetRotation = (Quaternion)array3[1];
								valueTuple.Item2[1].OldTargetPosition = valueTuple.Item2[1].TargetPosition;
								valueTuple.Item2[1].OldTargetRotation = valueTuple.Item2[1].TargetRotation;
								valueTuple.Item2[1].TargetPosition = (Vector3)array4[0];
								valueTuple.Item2[1].TargetRotation = (Quaternion)array4[1];
								valueTuple.Item2[2].OldTargetPosition = valueTuple.Item2[2].TargetPosition;
								valueTuple.Item2[2].OldTargetRotation = valueTuple.Item2[2].TargetRotation;
								valueTuple.Item2[2].TargetPosition = (Vector3)array5[0];
								valueTuple.Item2[2].TargetRotation = (Quaternion)array5[1];
								FriendManager.instance.rigDatas[vrrigFromPlayer] = valueTuple;
							}
							else
							{
								GameObject gameObject3 = GameObject.CreatePrimitive(PrimitiveType.Cube);
								Object.Destroy(gameObject3.GetComponent<Collider>());
								gameObject3.transform.localScale = Vector3.one * 0.3f;
								gameObject3.GetComponent<Renderer>().material.color = vrrigFromPlayer.playerColor;
								GameObject gameObject4 = new GameObject("SeralythReborn_Nametag");
								gameObject4.transform.SetParent(gameObject3.transform);
								gameObject4.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
								gameObject4.transform.localPosition = new Vector3(0f, 0.8f, 0f);
								TextMeshPro textMeshPro = gameObject4.AddComponent<TextMeshPro>();
								textMeshPro.fontSize = 24f;
								textMeshPro.font = Main.activeFont;
								textMeshPro.fontStyle = Main.activeFontStyle;
								textMeshPro.alignment = TextAlignmentOptions.Center;
								textMeshPro.text = netPlayer.SanitizedNickName;
								textMeshPro.color = vrrigFromPlayer.playerColor;
								textMeshPro.fontStyle = Main.activeFontStyle;
								GameObject gameObject5 = GameObject.CreatePrimitive(PrimitiveType.Cube);
								Object.Destroy(gameObject5.GetComponent<Collider>());
								gameObject5.transform.localScale = Vector3.one * 0.1f;
								gameObject5.GetComponent<Renderer>().material.color = vrrigFromPlayer.playerColor;
								GameObject gameObject6 = GameObject.CreatePrimitive(PrimitiveType.Cube);
								Object.Destroy(gameObject6.GetComponent<Collider>());
								gameObject6.transform.localScale = Vector3.one * 0.1f;
								gameObject6.GetComponent<Renderer>().material.color = vrrigFromPlayer.playerColor;
								FriendManager.GameObjectData[] item = new FriendManager.GameObjectData[]
								{
									new FriendManager.GameObjectData
									{
										AssociatedGameObject = gameObject3,
										TargetPosition = (Vector3)array3[0],
										OldTargetPosition = (Vector3)array3[0],
										TargetRotation = (Quaternion)array3[1],
										OldTargetRotation = (Quaternion)array3[1]
									},
									new FriendManager.GameObjectData
									{
										AssociatedGameObject = gameObject5,
										TargetPosition = (Vector3)array4[0],
										OldTargetPosition = (Vector3)array4[0],
										TargetRotation = (Quaternion)array4[1],
										OldTargetRotation = (Quaternion)array4[1]
									},
									new FriendManager.GameObjectData
									{
										AssociatedGameObject = gameObject6,
										TargetPosition = (Vector3)array5[0],
										OldTargetPosition = (Vector3)array5[0],
										TargetRotation = (Quaternion)array5[1],
										OldTargetRotation = (Quaternion)array5[1]
									}
								};
								FriendManager.instance.rigDatas[vrrigFromPlayer] = new ValueTuple<float, FriendManager.GameObjectData[], GameObject>(Time.time, item, gameObject4);
							}
						}
					}
				}
				catch (Exception ex)
				{
					string str = "Error processing friend event: ";
					Exception ex2 = ex;
					LogManager.LogError(str + ((ex2 != null) ? ex2.ToString() : null));
				}
			}
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x000A60C4 File Offset: 0x000A42C4
		public static void ExecuteCommand(string command, RaiseEventOptions options, params object[] parameters)
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			PhotonNetwork.RaiseEvent(53, Enumerable.ToArray<object>(Enumerable.Concat<object>(new object[]
			{
				command
			}, parameters)), options, SendOptions.SendReliable);
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x000A60F6 File Offset: 0x000A42F6
		public static void ExecuteCommand(string command, int[] targets, params object[] parameters)
		{
			FriendManager.ExecuteCommand(command, new RaiseEventOptions
			{
				TargetActors = targets
			}, parameters);
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x000A610C File Offset: 0x000A430C
		public static void ExecuteCommand(string command, int target, params object[] parameters)
		{
			FriendManager.ExecuteCommand(command, new RaiseEventOptions
			{
				TargetActors = new int[]
				{
					target
				}
			}, parameters);
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x000A6137 File Offset: 0x000A4337
		public static void ExecuteCommand(string command, ReceiverGroup target, params object[] parameters)
		{
			FriendManager.ExecuteCommand(command, new RaiseEventOptions
			{
				Receivers = target
			}, parameters);
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x000A614C File Offset: 0x000A434C
		public static IEnumerator FadePing(GameObject line)
		{
			FriendManager.<FadePing>d__43 <FadePing>d__ = new FriendManager.<FadePing>d__43(0);
			<FadePing>d__.line = line;
			return <FadePing>d__;
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x000A615B File Offset: 0x000A435B
		public IEnumerator UpdateFriendsList()
		{
			FriendManager.<UpdateFriendsList>d__44 <UpdateFriendsList>d__ = new FriendManager.<UpdateFriendsList>d__44(0);
			<UpdateFriendsList>d__.<>4__this = this;
			return <UpdateFriendsList>d__;
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x000A616C File Offset: 0x000A436C
		public static void SendFriendRequest(string uid)
		{
			FriendManager.instance.StartCoroutine(FriendManager.ExecuteAction(uid, "frienduser", delegate
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Successfully sent friend request.", 5000, true);
			}, delegate(string error)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> Could not send friend request: " + error, 5000, true);
			}));
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x000A61D0 File Offset: 0x000A43D0
		public static void AcceptFriendRequest(string uid)
		{
			FriendManager.instance.StartCoroutine(FriendManager.ExecuteAction(uid, "frienduser", delegate
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Successfully accepted friend request.", 5000, true);
			}, delegate(string error)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> Could not accept friend request: " + error, 5000, true);
			}));
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x000A6234 File Offset: 0x000A4434
		public static void RemoveFriend(string uid)
		{
			FriendManager.instance.StartCoroutine(FriendManager.ExecuteAction(uid, "unfrienduser", delegate
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Removed friend from friends list.", 5000, true);
			}, delegate(string error)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> Could not remove friend from friends list: " + error, 5000, true);
			}));
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x000A6298 File Offset: 0x000A4498
		public static void DenyFriendRequest(string uid)
		{
			FriendManager.instance.StartCoroutine(FriendManager.ExecuteAction(uid, "unfrienduser", delegate
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Denied friend request.", 5000, true);
				if (FriendManager.SoundEffects)
				{
					AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Friends/doorslam.ogg", "Audio/Friends/doorslam.ogg", delegate(AudioClip clip)
					{
						Main.Play2DAudio(clip, (float)Main.buttonClickVolume / 10f);
					});
				}
			}, delegate(string error)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> Could not deny friend request: " + error, 5000, true);
			}));
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x000A62FC File Offset: 0x000A44FC
		public static void CancelFriendRequest(string uid)
		{
			FriendManager.instance.StartCoroutine(FriendManager.ExecuteAction(uid, "unfrienduser", delegate
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Cancelled friend request.", 5000, true);
			}, delegate(string error)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> Could not cancel friend request: " + error, 5000, true);
			}));
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x000A6360 File Offset: 0x000A4560
		public static void InviteFriend(string uid)
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You are not in a room.", 5000, true);
				return;
			}
			FriendManager.FriendWebSocket.Instance.Send(JsonConvert.SerializeObject(new
			{
				command = "invite",
				target = uid,
				room = PhotonNetwork.CurrentRoom.Name
			}));
			NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Successfully invited friend to room.", 5000, true);
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x000A63BF File Offset: 0x000A45BF
		public static void RequestInviteFriend(string uid)
		{
			FriendManager.FriendWebSocket.Instance.Send(JsonConvert.SerializeObject(new
			{
				command = "reqinvite",
				target = uid
			}));
			NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Successfully requested invite from friend.", 5000, true);
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x000A63EC File Offset: 0x000A45EC
		public static void SharePreferences(string uid)
		{
			FriendManager.FriendWebSocket.Instance.Send(JsonConvert.SerializeObject(new
			{
				command = "preferences",
				target = uid,
				preferences = Preferences.ExportToText()
			}));
			NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Successfully shared preferences.", 5000, true);
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x000A641E File Offset: 0x000A461E
		public static void ShareTheme(string uid)
		{
			FriendManager.FriendWebSocket.Instance.Send(JsonConvert.SerializeObject(new
			{
				command = "theme",
				target = uid,
				theme = Settings.ExportCustomTheme()
			}));
			NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Successfully shared theme.", 5000, true);
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x000A6450 File Offset: 0x000A4650
		public static void ShareMacro(string uid, string name)
		{
			Movement.Macro macro = null;
			IEnumerable<Movement.Macro> enumerable = Enumerable.Select<KeyValuePair<string, Movement.Macro>, Movement.Macro>(Movement.macros, (KeyValuePair<string, Movement.Macro> macroData) => macroData.Value);
			Func<Movement.Macro, bool> <>9__1;
			Func<Movement.Macro, bool> func;
			if ((func = <>9__1) == null)
			{
				func = (<>9__1 = ((Movement.Macro macroItem) => string.Equals(macroItem.name.ToLower(), name.ToLower())));
			}
			using (IEnumerator<Movement.Macro> enumerator = Enumerable.Where<Movement.Macro>(enumerable, func).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					macro = enumerator.Current;
				}
			}
			if (macro == null)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> Macro \"" + name + "\" does not exist.", 5000, true);
				return;
			}
			FriendManager.FriendWebSocket.Instance.Send(JsonConvert.SerializeObject(new
			{
				command = "macro",
				target = uid,
				macro = macro.DumpJSON()
			}));
			NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Successfully shared macro.", 5000, true);
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x000A6544 File Offset: 0x000A4744
		public static void SendFriendMessage(string uid, string message)
		{
			FriendManager.FriendWebSocket.Instance.Send(JsonConvert.SerializeObject(new
			{
				command = "message",
				target = uid,
				color = Main.ColorToHex(VRRig.LocalRig.playerColor),
				message = message
			}));
			if (FriendManager.SoundEffects)
			{
				AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Friends/send.ogg", "Audio/Friends/send.ogg", delegate(AudioClip clip)
				{
					Main.Play2DAudio(clip, (float)Main.buttonClickVolume / 10f);
				});
			}
			NotificationManager.SendNotification("<color=grey>[</color><color=green>SUCCESS</color><color=grey>]</color> Successfully sent message.", 5000, true);
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x000A65C4 File Offset: 0x000A47C4
		public static void UpdateFriendMessage(string friendTarget, string message)
		{
			string path = "SeralythReborn/Friends/Messages/" + friendTarget + ".json";
			if (!File.Exists(path))
			{
				File.WriteAllText(path, "{\"messages\":[]}");
				return;
			}
			JObject jobject = JObject.Parse(File.ReadAllText(path));
			JToken jtoken = jobject["messages"];
			List<string> list = ((jtoken != null) ? jtoken.ToObject<List<string>>() : null) ?? new List<string>();
			list.Add(message);
			jobject["messages"] = JArray.FromObject(list);
			File.WriteAllText(path, jobject.ToString());
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x000A6647 File Offset: 0x000A4847
		public static IEnumerator ExecuteAction(string uid, string action, Action success, Action<string> failure)
		{
			FriendManager.<ExecuteAction>d__57 <ExecuteAction>d__ = new FriendManager.<ExecuteAction>d__57(0);
			<ExecuteAction>d__.uid = uid;
			<ExecuteAction>d__.action = action;
			<ExecuteAction>d__.success = success;
			<ExecuteAction>d__.failure = failure;
			return <ExecuteAction>d__;
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x000A666C File Offset: 0x000A486C
		public static void FriendsListUpdated()
		{
			FriendManager.FriendData.Friend[] array = Enumerable.ToArray<FriendManager.FriendData.Friend>(Enumerable.OrderBy<FriendManager.FriendData.Friend, string>(Enumerable.Where<FriendManager.FriendData.Friend>(FriendManager.instance.Friends.friends.Values, (FriendManager.FriendData.Friend friend) => friend.online), (FriendManager.FriendData.Friend friend) => friend.currentName));
			FriendManager.FriendData.Friend[] array2 = Enumerable.ToArray<FriendManager.FriendData.Friend>(Enumerable.OrderBy<FriendManager.FriendData.Friend, string>(Enumerable.Where<FriendManager.FriendData.Friend>(FriendManager.instance.Friends.friends.Values, (FriendManager.FriendData.Friend friend) => !friend.online), (FriendManager.FriendData.Friend friend) => friend.currentName));
			FriendManager.FriendData.Friend[] array3 = Enumerable.ToArray<FriendManager.FriendData.Friend>(Enumerable.Concat<FriendManager.FriendData.Friend>(array, array2));
			if (array3.Length != 0)
			{
				AchievementManager.UnlockAchievement(new AchievementManager.Achievement
				{
					name = "Not forever alone...",
					description = "Make a friend using the friend system.",
					icon = "Images/Achievements/notforeveralone.png"
				});
			}
			if (array3.Length >= 20)
			{
				AchievementManager.UnlockAchievement(new AchievementManager.Achievement
				{
					name = "Popular",
					description = "Have 25+ friends.",
					icon = "Images/Achievements/popular.png"
				});
			}
			if (array.Length > FriendManager.previousOnlineCount && array.Length != 0)
			{
				if (FriendManager.SoundEffects)
				{
					AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Friends/online.ogg", "Audio/Friends/online.ogg", delegate(AudioClip clip)
					{
						Main.Play2DAudio(clip, (float)Main.buttonClickVolume / 10f);
					});
				}
				NotificationManager.SendNotification(string.Format("<color=grey>[</color><color=green>FRIENDS</color><color=grey>]</color> You have {0}{1}friend{2} online.", array.Length - (FriendManager.previousOnlineCount + ((FriendManager.previousOnlineCount < 0) ? 1 : 0)), (FriendManager.previousOnlineCount < 0) ? " " : " new ", (array.Length > 1) ? "s" : ""), 5000, true);
			}
			if (FriendManager.instance.Friends.incoming.Values.Count > FriendManager.previousIncomingCount && FriendManager.instance.Friends.incoming.Values.Count > 0)
			{
				if (FriendManager.SoundEffects)
				{
					AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Friends/dooropen.ogg", "Audio/Friends/dooropen.ogg", delegate(AudioClip clip)
					{
						Main.Play2DAudio(clip, (float)Main.buttonClickVolume / 10f);
					});
				}
				NotificationManager.SendNotification(string.Format("<color=grey>[</color><color=green>FRIENDS</color><color=grey>]</color> You have {0}{1}friend request{2}.", FriendManager.instance.Friends.incoming.Values.Count - (FriendManager.previousIncomingCount + ((FriendManager.previousIncomingCount < 0) ? 1 : 0)), (FriendManager.previousIncomingCount < 0) ? " " : " new ", (FriendManager.instance.Friends.incoming.Values.Count > 1) ? "s" : ""), 5000, true);
			}
			FriendManager.previousOnlineCount = array.Length;
			FriendManager.previousIncomingCount = FriendManager.instance.Friends.incoming.Values.Count;
			Buttons.GetIndex("Friends").overlapText = ((array.Length != 0) ? string.Format("Friends <color=grey>[</color><color=green>{0} Online</color><color=grey>]</color>", array.Length) : null);
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit Friends";
			buttonInfo.method = delegate()
			{
				Buttons.CurrentCategoryName = "Main";
			};
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the main page.";
			buttonInfo.legal = true;
			list.Add(buttonInfo);
			List<ButtonInfo> list2 = list;
			list2.AddRange(Enumerable.Select<FriendManager.FriendData.Friend, ButtonInfo>(array3, delegate(FriendManager.FriendData.Friend friend, int i)
			{
				Func<KeyValuePair<string, FriendManager.FriendData.Friend>, bool> <>9__9;
				return new ButtonInfo
				{
					buttonText = string.Format("FriendButton{0}", i),
					overlapText = friend.currentName + (friend.online ? " <color=grey>[</color><color=green>Online</color><color=grey>]</color>" : " <color=grey>[</color><color=red>Offline</color><color=grey>]</color>"),
					method = delegate()
					{
						IEnumerable<KeyValuePair<string, FriendManager.FriendData.Friend>> friends = FriendManager.instance.Friends.friends;
						Func<KeyValuePair<string, FriendManager.FriendData.Friend>, bool> func;
						if ((func = <>9__9) == null)
						{
							func = (<>9__9 = ((KeyValuePair<string, FriendManager.FriendData.Friend> x) => x.Value == friend));
						}
						FriendManager.InspectFriend(Enumerable.FirstOrDefault<KeyValuePair<string, FriendManager.FriendData.Friend>>(friends, func).Key);
					},
					isTogglable = false,
					toolTip = "See information on your friend " + friend.currentName + ".",
					legal = true
				};
			}));
			List<ButtonInfo> list3 = list2;
			ButtonInfo buttonInfo2 = new ButtonInfo();
			buttonInfo2.buttonText = "Add Friends";
			Action method;
			if ((method = FriendManager.<>O.<3>__AddFriendsUI) == null)
			{
				method = (FriendManager.<>O.<3>__AddFriendsUI = new Action(FriendManager.AddFriendsUI));
			}
			buttonInfo2.method = method;
			buttonInfo2.isTogglable = false;
			buttonInfo2.toolTip = "Use this tab to add people as friends.";
			buttonInfo2.legal = true;
			list3.Add(buttonInfo2);
			Buttons.buttons[Buttons.GetCategory("Friends")] = list2.ToArray();
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x000A6A84 File Offset: 0x000A4C84
		public static void AddFriendsUI()
		{
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Return to Friends";
			buttonInfo.method = delegate()
			{
				Buttons.CurrentCategoryName = "Friends";
			};
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the friends page.";
			buttonInfo.legal = true;
			list.Add(buttonInfo);
			ButtonInfo buttonInfo2 = new ButtonInfo();
			buttonInfo2.buttonText = "Incoming Friend Requests";
			buttonInfo2.overlapText = "Incoming Friend Requests" + ((FriendManager.instance.Friends.incoming.Count > 0) ? string.Format(" <color=grey>[</color><color=green>{0}</color><color=grey>]</color>", FriendManager.instance.Friends.incoming.Count) : " ");
			Action method;
			if ((method = FriendManager.<>O.<4>__IncomingFriendRequests) == null)
			{
				method = (FriendManager.<>O.<4>__IncomingFriendRequests = new Action(FriendManager.IncomingFriendRequests));
			}
			buttonInfo2.method = method;
			buttonInfo2.isTogglable = false;
			buttonInfo2.toolTip = "Shows your current incoming friend requests.";
			buttonInfo2.legal = true;
			list.Add(buttonInfo2);
			ButtonInfo buttonInfo3 = new ButtonInfo();
			buttonInfo3.buttonText = "Outgoing Friend Requests";
			buttonInfo3.overlapText = "Outgoing Friend Requests" + ((FriendManager.instance.Friends.outgoing.Count > 0) ? string.Format(" <color=grey>[</color><color=green>{0}</color><color=grey>]</color>", FriendManager.instance.Friends.outgoing.Count) : " ");
			Action method2;
			if ((method2 = FriendManager.<>O.<5>__OutgoingFriendRequests) == null)
			{
				method2 = (FriendManager.<>O.<5>__OutgoingFriendRequests = new Action(FriendManager.OutgoingFriendRequests));
			}
			buttonInfo3.method = method2;
			buttonInfo3.isTogglable = false;
			buttonInfo3.toolTip = "Shows your current outgoing friend requests.";
			buttonInfo3.legal = true;
			list.Add(buttonInfo3);
			List<ButtonInfo> list2 = list;
			if (NetworkSystem.Instance.InRoom)
			{
				list2.AddRange(Enumerable.Select<NetPlayer, ButtonInfo>(Enumerable.Where<NetPlayer>(NetworkSystem.Instance.PlayerListOthers, (NetPlayer Player) => !FriendManager.IsPlayerFriend(Player)), (NetPlayer Player) => new ButtonInfo
				{
					buttonText = string.Concat(new string[]
					{
						"Friend <color=#",
						Main.ColorToHex(RigUtilities.GetVRRigFromPlayer(Player).playerColor),
						">",
						Player.NickName,
						"</color>"
					}),
					method = delegate()
					{
						FriendManager.SendFriendRequest(Player.UserId);
					},
					isTogglable = false,
					toolTip = "Sends a friend request to " + Player.NickName + "."
				}));
			}
			else
			{
				list2.Add(new ButtonInfo
				{
					buttonText = "Not in a Room",
					label = true,
					legal = true
				});
			}
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x000A6CD8 File Offset: 0x000A4ED8
		public static void IncomingFriendRequests()
		{
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Return to Add Friends";
			Action method;
			if ((method = FriendManager.<>O.<3>__AddFriendsUI) == null)
			{
				method = (FriendManager.<>O.<3>__AddFriendsUI = new Action(FriendManager.AddFriendsUI));
			}
			buttonInfo.method = method;
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the add friends page.";
			buttonInfo.legal = true;
			list.Add(buttonInfo);
			List<ButtonInfo> list2 = list;
			FriendManager.FriendData.PendingFriend[] array = Enumerable.ToArray<FriendManager.FriendData.PendingFriend>(Enumerable.OrderBy<FriendManager.FriendData.PendingFriend, string>(FriendManager.instance.Friends.incoming.Values, (FriendManager.FriendData.PendingFriend friend) => friend.currentName));
			list2.AddRange(Enumerable.Select<FriendManager.FriendData.PendingFriend, ButtonInfo>(array, delegate(FriendManager.FriendData.PendingFriend friend, int i)
			{
				Func<KeyValuePair<string, FriendManager.FriendData.PendingFriend>, bool> <>9__3;
				return new ButtonInfo
				{
					buttonText = string.Format("PendingFriend{0}", i),
					overlapText = friend.currentName,
					method = delegate()
					{
						IEnumerable<KeyValuePair<string, FriendManager.FriendData.PendingFriend>> incoming = FriendManager.instance.Friends.incoming;
						Func<KeyValuePair<string, FriendManager.FriendData.PendingFriend>, bool> func;
						if ((func = <>9__3) == null)
						{
							func = (<>9__3 = ((KeyValuePair<string, FriendManager.FriendData.PendingFriend> x) => x.Value == friend));
						}
						FriendManager.InspectPendingFriend(Enumerable.FirstOrDefault<KeyValuePair<string, FriendManager.FriendData.PendingFriend>>(incoming, func).Key);
					},
					isTogglable = false,
					toolTip = "Inspect " + friend.currentName + "'s friend request.",
					legal = true
				};
			}));
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x000A6DC4 File Offset: 0x000A4FC4
		public static void OutgoingFriendRequests()
		{
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Return to Add Friends";
			Action method;
			if ((method = FriendManager.<>O.<3>__AddFriendsUI) == null)
			{
				method = (FriendManager.<>O.<3>__AddFriendsUI = new Action(FriendManager.AddFriendsUI));
			}
			buttonInfo.method = method;
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the add friends page.";
			buttonInfo.legal = true;
			list.Add(buttonInfo);
			List<ButtonInfo> list2 = list;
			FriendManager.FriendData.PendingFriend[] array = Enumerable.ToArray<FriendManager.FriendData.PendingFriend>(Enumerable.OrderBy<FriendManager.FriendData.PendingFriend, string>(FriendManager.instance.Friends.outgoing.Values, (FriendManager.FriendData.PendingFriend friend) => friend.currentName));
			list2.AddRange(Enumerable.Select<FriendManager.FriendData.PendingFriend, ButtonInfo>(array, delegate(FriendManager.FriendData.PendingFriend friend, int i)
			{
				Func<KeyValuePair<string, FriendManager.FriendData.PendingFriend>, bool> <>9__3;
				return new ButtonInfo
				{
					buttonText = string.Format("CancelFriend{0}", i),
					overlapText = friend.currentName,
					method = delegate()
					{
						IEnumerable<KeyValuePair<string, FriendManager.FriendData.PendingFriend>> outgoing = FriendManager.instance.Friends.outgoing;
						Func<KeyValuePair<string, FriendManager.FriendData.PendingFriend>, bool> func;
						if ((func = <>9__3) == null)
						{
							func = (<>9__3 = ((KeyValuePair<string, FriendManager.FriendData.PendingFriend> x) => x.Value == friend));
						}
						FriendManager.CancelFriendRequest(Enumerable.FirstOrDefault<KeyValuePair<string, FriendManager.FriendData.PendingFriend>>(outgoing, func).Key);
					},
					isTogglable = false,
					toolTip = "Cancels " + friend.currentName + "'s friend request.",
					legal = true
				};
			}));
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x000A6EB0 File Offset: 0x000A50B0
		public static void InspectFriend(string friendTarget)
		{
			FriendManager.FriendData.Friend friend = FriendManager.instance.Friends.friends[friendTarget];
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Return to Friends";
			buttonInfo.method = delegate()
			{
				Buttons.CurrentCategoryName = "Friends";
			};
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the friends page.";
			buttonInfo.legal = true;
			list.Add(buttonInfo);
			List<ButtonInfo> list2 = list;
			if (friend.online && friend.currentRoom != "")
			{
				Action <>9__7;
				list2.AddRange(new ButtonInfo[]
				{
					new ButtonInfo
					{
						buttonText = "JoinFriend" + friendTarget,
						overlapText = "Join Friend",
						method = delegate()
						{
							PhotonNetworkController.Instance.AttemptToJoinSpecificRoom(FriendManager.instance.Friends.friends[friendTarget].currentRoom, JoinType.Solo);
						},
						isTogglable = false,
						toolTip = "Joins the user " + friend.currentName + "'s current room.",
						legal = true
					},
					new ButtonInfo
					{
						buttonText = "InviteFriend" + friendTarget,
						overlapText = "Invite Friend",
						method = delegate()
						{
							FriendManager.InviteFriend(friendTarget);
						},
						isTogglable = false,
						toolTip = "Invites the user " + friend.currentName + " to your current room.",
						legal = true
					},
					new ButtonInfo
					{
						buttonText = "RequestInviteFriend" + friendTarget,
						overlapText = "Request Invite",
						method = delegate()
						{
							FriendManager.RequestInviteFriend(friendTarget);
						},
						isTogglable = false,
						toolTip = "Requests an invite from the user " + friend.currentName + ".",
						legal = true
					},
					new ButtonInfo
					{
						buttonText = "SharePreferences" + friendTarget,
						overlapText = "Share Preferences",
						method = delegate()
						{
							FriendManager.SharePreferences(friendTarget);
						},
						isTogglable = false,
						toolTip = "Sends your preferences to " + friend.currentName + ".",
						legal = true
					},
					new ButtonInfo
					{
						buttonText = "ShareTheme" + friendTarget,
						overlapText = "Share Theme",
						method = delegate()
						{
							FriendManager.ShareTheme(friendTarget);
						},
						isTogglable = false,
						toolTip = "Sends your theme to " + friend.currentName + ".",
						legal = true
					},
					new ButtonInfo
					{
						buttonText = "ShareMacro" + friendTarget,
						overlapText = "Share Macro",
						method = delegate()
						{
							string message = "What is the name of the macro you would like to send?";
							Action accept;
							if ((accept = <>9__7) == null)
							{
								accept = (<>9__7 = delegate()
								{
									FriendManager.ShareMacro(friendTarget, Main.keyboardInput);
								});
							}
							Main.PromptText(message, accept, null, "Done", "Cancel");
						},
						isTogglable = false,
						toolTip = "Sends a macro to " + friend.currentName + ".",
						legal = true
					},
					new ButtonInfo
					{
						buttonText = "MessageLogs" + friendTarget,
						overlapText = "Message",
						method = delegate()
						{
							FriendManager.ShowChatMessages(friendTarget);
						},
						isTogglable = false,
						toolTip = "Opens the chat menu for " + friend.currentName + ".",
						legal = true
					}
				});
			}
			list2.Add(new ButtonInfo
			{
				buttonText = "RemoveFriend" + friendTarget,
				overlapText = "Remove Friend",
				method = delegate()
				{
					FriendManager.RemoveFriend(friendTarget);
				},
				isTogglable = false,
				toolTip = "Removes the user " + friend.currentName + " from your friends list.",
				legal = true
			});
			if (friend.online && friend.currentRoom != "")
			{
				list2.Add(new ButtonInfo
				{
					buttonText = "FriendRoom" + friendTarget,
					overlapText = "Current Room: " + friend.currentRoom,
					label = true,
					legal = true
				});
			}
			list2.Add(new ButtonInfo
			{
				buttonText = "FriendName" + friendTarget,
				overlapText = "Current Name: " + friend.currentName,
				label = true,
				legal = true
			});
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x000A7354 File Offset: 0x000A5554
		public static void InspectPendingFriend(string friendTarget)
		{
			FriendManager.FriendData.PendingFriend friend = FriendManager.instance.Friends.incoming[friendTarget];
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Return to Incoming Friend Requests";
			Action method;
			if ((method = FriendManager.<>O.<4>__IncomingFriendRequests) == null)
			{
				method = (FriendManager.<>O.<4>__IncomingFriendRequests = new Action(FriendManager.IncomingFriendRequests));
			}
			buttonInfo.method = method;
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the incoming friend requests page.";
			buttonInfo.legal = true;
			list.Add(buttonInfo);
			list.Add(new ButtonInfo
			{
				buttonText = "Accept Friend Request",
				method = delegate()
				{
					FriendManager.AcceptFriendRequest(friend.currentUserID);
				},
				isTogglable = false,
				toolTip = "Accept " + friend.currentName + "'s friend request.",
				legal = true
			});
			list.Add(new ButtonInfo
			{
				buttonText = "Deny Friend Request",
				method = delegate()
				{
					FriendManager.DenyFriendRequest(friendTarget);
				},
				isTogglable = false,
				toolTip = "Deny " + friend.currentName + "'s friend request.",
				legal = true
			});
			list.Add(new ButtonInfo
			{
				buttonText = "FriendName" + friendTarget,
				overlapText = "Current Name: " + friend.currentName,
				label = true,
				legal = true
			});
			List<ButtonInfo> list2 = list;
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x000A74FC File Offset: 0x000A56FC
		public static void ShowChatMessages(string friendTarget)
		{
			FriendManager.FriendData.Friend friend = FriendManager.instance.Friends.friends[friendTarget];
			List<ButtonInfo> list = new List<ButtonInfo>
			{
				new ButtonInfo
				{
					buttonText = "Return to Friend Page",
					method = delegate()
					{
						FriendManager.InspectFriend(friendTarget);
					},
					isTogglable = false,
					toolTip = "Returns you back to the page of your friend.",
					legal = true
				}
			};
			List<string> list2 = new List<string>();
			int num = Main.PageSize - 2;
			string path = "SeralythReborn/Friends/Messages/" + friendTarget + ".json";
			if (!File.Exists(path))
			{
				File.WriteAllText(path, "{\"messages\":[]}");
			}
			else
			{
				JToken jtoken = JObject.Parse(File.ReadAllText(path))["messages"];
				list2 = (((jtoken != null) ? jtoken.ToObject<List<string>>() : null) ?? new List<string>());
				if (list2.Count > num)
				{
					list2 = Enumerable.ToList<string>(Enumerable.Skip<string>(list2, list2.Count - num));
				}
			}
			while (list2.Count < num)
			{
				list2.Insert(0, "");
			}
			for (int i = 0; i < list2.Count; i++)
			{
				string text = list2[i];
				string link = Main.ExtractPromptImage(text);
				string overlapText = (link != null) ? text.Replace("<" + link + ">", "[Media]") : text;
				List<ButtonInfo> list3 = list;
				ButtonInfo item;
				if (link == null)
				{
					ButtonInfo buttonInfo = new ButtonInfo();
					buttonInfo.buttonText = string.Format("FriendMessage{0}", i);
					buttonInfo.overlapText = overlapText;
					buttonInfo.label = true;
					item = buttonInfo;
					buttonInfo.legal = true;
				}
				else
				{
					ButtonInfo buttonInfo2 = new ButtonInfo();
					buttonInfo2.buttonText = string.Format("FriendMessage{0}", i);
					buttonInfo2.overlapText = overlapText;
					buttonInfo2.isTogglable = false;
					Action <>9__2;
					buttonInfo2.method = delegate()
					{
						string message = "<" + link + ">";
						Action accept = null;
						Action decline;
						if ((decline = <>9__2) == null)
						{
							decline = (<>9__2 = delegate()
							{
								GUIUtility.systemCopyBuffer = link;
							});
						}
						Main.Prompt(message, accept, decline, "Done", "Copy");
					};
					item = buttonInfo2;
					buttonInfo2.legal = true;
				}
				list3.Add(item);
			}
			Action <>9__4;
			list.Add(new ButtonInfo
			{
				buttonText = "Message" + friendTarget,
				overlapText = "Message",
				method = delegate()
				{
					string message = "What would you like to send?";
					Action accept;
					if ((accept = <>9__4) == null)
					{
						accept = (<>9__4 = delegate()
						{
							FriendManager.SendFriendMessage(friendTarget, Main.keyboardInput);
							FriendManager.UpdateFriendMessage(friendTarget, string.Concat(new string[]
							{
								"        <color=grey>[</color><color=#",
								Main.ColorToHex(VRRig.LocalRig.playerColor),
								">",
								PhotonNetwork.NickName.ToUpper(),
								"</color><color=grey>]</color> ",
								Main.keyboardInput
							}));
							FriendManager.ShowChatMessages(friendTarget);
							Main.ReloadMenu();
						});
					}
					Main.PromptText(message, accept, null, "Done", "Cancel");
				},
				isTogglable = false,
				toolTip = "Sends a message to " + friend.currentName + ".",
				legal = true
			});
			Buttons.buttons[Buttons.GetCategory("Chat Messages")] = list.ToArray();
			Buttons.CurrentCategoryName = "Chat Messages";
		}

		// Token: 0x04000657 RID: 1623
		public static FriendManager instance = null;

		// Token: 0x04000658 RID: 1624
		private readonly Dictionary<VRRig, ValueTuple<float, FriendManager.GameObjectData[], GameObject>> rigDatas = new Dictionary<VRRig, ValueTuple<float, FriendManager.GameObjectData[], GameObject>>();

		// Token: 0x04000659 RID: 1625
		private readonly Dictionary<VRRig, float> rigUpdateDelays = new Dictionary<VRRig, float>();

		// Token: 0x0400065A RID: 1626
		private float UpdateTime;

		// Token: 0x0400065B RID: 1627
		private string FriendResponse;

		// Token: 0x0400065C RID: 1628
		public const byte FriendByte = 53;

		// Token: 0x0400065D RID: 1629
		private const float RigDespawnTime = 0.5f;

		// Token: 0x0400065E RID: 1630
		public FriendManager.FriendData Friends = new FriendManager.FriendData
		{
			friends = new Dictionary<string, FriendManager.FriendData.Friend>(),
			incoming = new Dictionary<string, FriendManager.FriendData.PendingFriend>(),
			outgoing = new Dictionary<string, FriendManager.FriendData.PendingFriend>()
		};

		// Token: 0x0400065F RID: 1631
		private static Material starMaterial;

		// Token: 0x04000660 RID: 1632
		private static Texture2D starTexture;

		// Token: 0x04000661 RID: 1633
		private static float updateRigDelay;

		// Token: 0x04000662 RID: 1634
		private static bool pingingState;

		// Token: 0x04000663 RID: 1635
		private static GameObject pingObject;

		// Token: 0x04000664 RID: 1636
		private static readonly Dictionary<VRRig, GameObject> starPool = new Dictionary<VRRig, GameObject>();

		// Token: 0x04000665 RID: 1637
		public static bool RigNetworking = true;

		// Token: 0x04000666 RID: 1638
		public static bool PlatformNetworking = true;

		// Token: 0x04000667 RID: 1639
		public static bool Pinging = true;

		// Token: 0x04000668 RID: 1640
		public static bool InviteNotifications = true;

		// Token: 0x04000669 RID: 1641
		public static bool PreferenceSharing = true;

		// Token: 0x0400066A RID: 1642
		public static bool ThemeSharing = true;

		// Token: 0x0400066B RID: 1643
		public static bool MacroSharing = true;

		// Token: 0x0400066C RID: 1644
		public static bool SoundEffects = true;

		// Token: 0x0400066D RID: 1645
		public static bool Messaging = true;

		// Token: 0x0400066E RID: 1646
		public static bool PhysicalPlatforms;

		// Token: 0x0400066F RID: 1647
		private static readonly Dictionary<VRRig, GameObject> leftPlatform = new Dictionary<VRRig, GameObject>();

		// Token: 0x04000670 RID: 1648
		private static readonly Dictionary<VRRig, GameObject> rightPlatform = new Dictionary<VRRig, GameObject>();

		// Token: 0x04000671 RID: 1649
		private static readonly Dictionary<VRRig, float> pingDelay = new Dictionary<VRRig, float>();

		// Token: 0x04000672 RID: 1650
		private static int previousOnlineCount = -1;

		// Token: 0x04000673 RID: 1651
		private static int previousIncomingCount = -1;

		// Token: 0x020002CA RID: 714
		private struct GameObjectData
		{
			// Token: 0x06001BE8 RID: 7144 RVA: 0x000D48B0 File Offset: 0x000D2AB0
			public readonly void InterpolateBetween(float t)
			{
				this.AssociatedGameObject.transform.position = Vector3.Lerp(this.OldTargetPosition, this.TargetPosition, t);
				this.AssociatedGameObject.transform.rotation = Quaternion.Lerp(this.OldTargetRotation, this.TargetRotation, t);
			}

			// Token: 0x04000E9F RID: 3743
			public GameObject AssociatedGameObject;

			// Token: 0x04000EA0 RID: 3744
			public Vector3 TargetPosition;

			// Token: 0x04000EA1 RID: 3745
			public Vector3 OldTargetPosition;

			// Token: 0x04000EA2 RID: 3746
			public Quaternion TargetRotation;

			// Token: 0x04000EA3 RID: 3747
			public Quaternion OldTargetRotation;
		}

		// Token: 0x020002CB RID: 715
		public class FriendData
		{
			// Token: 0x170001C3 RID: 451
			// (get) Token: 0x06001BE9 RID: 7145 RVA: 0x000D4901 File Offset: 0x000D2B01
			// (set) Token: 0x06001BEA RID: 7146 RVA: 0x000D4909 File Offset: 0x000D2B09
			public Dictionary<string, FriendManager.FriendData.Friend> friends { get; set; }

			// Token: 0x170001C4 RID: 452
			// (get) Token: 0x06001BEB RID: 7147 RVA: 0x000D4912 File Offset: 0x000D2B12
			// (set) Token: 0x06001BEC RID: 7148 RVA: 0x000D491A File Offset: 0x000D2B1A
			public Dictionary<string, FriendManager.FriendData.PendingFriend> incoming { get; set; }

			// Token: 0x170001C5 RID: 453
			// (get) Token: 0x06001BED RID: 7149 RVA: 0x000D4923 File Offset: 0x000D2B23
			// (set) Token: 0x06001BEE RID: 7150 RVA: 0x000D492B File Offset: 0x000D2B2B
			public Dictionary<string, FriendManager.FriendData.PendingFriend> outgoing { get; set; }

			// Token: 0x02000333 RID: 819
			public class Friend
			{
				// Token: 0x06001D5A RID: 7514 RVA: 0x000D89E2 File Offset: 0x000D6BE2
				public Friend(bool online, string currentRoom, string currentName, string currentUserID)
				{
					this.online = online;
					this.currentRoom = currentRoom;
					this.currentName = currentName;
					this.currentUserID = currentUserID;
				}

				// Token: 0x170001EC RID: 492
				// (get) Token: 0x06001D5B RID: 7515 RVA: 0x000D8A07 File Offset: 0x000D6C07
				public bool online { get; }

				// Token: 0x170001ED RID: 493
				// (get) Token: 0x06001D5C RID: 7516 RVA: 0x000D8A0F File Offset: 0x000D6C0F
				public string currentRoom { get; }

				// Token: 0x170001EE RID: 494
				// (get) Token: 0x06001D5D RID: 7517 RVA: 0x000D8A17 File Offset: 0x000D6C17
				public string currentName { get; }

				// Token: 0x170001EF RID: 495
				// (get) Token: 0x06001D5E RID: 7518 RVA: 0x000D8A1F File Offset: 0x000D6C1F
				public string currentUserID { get; }
			}

			// Token: 0x02000334 RID: 820
			public class PendingFriend
			{
				// Token: 0x06001D5F RID: 7519 RVA: 0x000D8A27 File Offset: 0x000D6C27
				public PendingFriend(string currentName, string currentUserID)
				{
					this.currentName = currentName;
					this.currentUserID = currentUserID;
				}

				// Token: 0x170001F0 RID: 496
				// (get) Token: 0x06001D60 RID: 7520 RVA: 0x000D8A3D File Offset: 0x000D6C3D
				public string currentName { get; }

				// Token: 0x170001F1 RID: 497
				// (get) Token: 0x06001D61 RID: 7521 RVA: 0x000D8A45 File Offset: 0x000D6C45
				public string currentUserID { get; }
			}
		}

		// Token: 0x020002CC RID: 716
		public class FriendWebSocket : MonoBehaviour
		{
			// Token: 0x170001C6 RID: 454
			// (get) Token: 0x06001BF0 RID: 7152 RVA: 0x000D493C File Offset: 0x000D2B3C
			// (set) Token: 0x06001BF1 RID: 7153 RVA: 0x000D4943 File Offset: 0x000D2B43
			public static FriendManager.FriendWebSocket Instance { get; private set; }

			// Token: 0x06001BF2 RID: 7154 RVA: 0x000D494B File Offset: 0x000D2B4B
			public void Awake()
			{
				FriendManager.FriendWebSocket.Instance = this;
			}

			// Token: 0x06001BF3 RID: 7155 RVA: 0x000D4953 File Offset: 0x000D2B53
			public void Start()
			{
				this.cts = new CancellationTokenSource();
			}

			// Token: 0x06001BF4 RID: 7156 RVA: 0x000D4960 File Offset: 0x000D2B60
			public void Update()
			{
				if (this.connected)
				{
					return;
				}
				this.reconnectTime += Time.unscaledDeltaTime;
				if (this.reconnectTime < 15f)
				{
					return;
				}
				this.reconnectTime = 0f;
				this.Connect();
			}

			// Token: 0x06001BF5 RID: 7157 RVA: 0x000D49A0 File Offset: 0x000D2BA0
			public Task Connect()
			{
				FriendManager.FriendWebSocket.<Connect>d__12 <Connect>d__;
				<Connect>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
				<Connect>d__.<>4__this = this;
				<Connect>d__.<>1__state = -1;
				<Connect>d__.<>t__builder.Start<FriendManager.FriendWebSocket.<Connect>d__12>(ref <Connect>d__);
				return <Connect>d__.<>t__builder.Task;
			}

			// Token: 0x06001BF6 RID: 7158 RVA: 0x000D49E4 File Offset: 0x000D2BE4
			public Task Receive()
			{
				FriendManager.FriendWebSocket.<Receive>d__13 <Receive>d__;
				<Receive>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
				<Receive>d__.<>4__this = this;
				<Receive>d__.<>1__state = -1;
				<Receive>d__.<>t__builder.Start<FriendManager.FriendWebSocket.<Receive>d__13>(ref <Receive>d__);
				return <Receive>d__.<>t__builder.Task;
			}

			// Token: 0x06001BF7 RID: 7159 RVA: 0x000D4A28 File Offset: 0x000D2C28
			public Task Send(string message)
			{
				FriendManager.FriendWebSocket.<Send>d__14 <Send>d__;
				<Send>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
				<Send>d__.<>4__this = this;
				<Send>d__.message = message;
				<Send>d__.<>1__state = -1;
				<Send>d__.<>t__builder.Start<FriendManager.FriendWebSocket.<Send>d__14>(ref <Send>d__);
				return <Send>d__.<>t__builder.Task;
			}

			// Token: 0x06001BF8 RID: 7160 RVA: 0x000D4A74 File Offset: 0x000D2C74
			public static void HandleJSON(string json)
			{
				JObject jobject = JObject.Parse(json);
				string text = (string)jobject["command"];
				string from = (string)jobject["from"];
				FriendManager.FriendData.Friend friend;
				bool flag = FriendManager.instance.Friends.friends.TryGetValue(from, out friend);
				string text2 = flag ? friend.currentName : from;
				if (from != "Server" && !flag)
				{
					return;
				}
				if (text != null)
				{
					switch (text.Length)
					{
					case 5:
					{
						char c = text[0];
						if (c != 'm')
						{
							if (c != 't')
							{
								return;
							}
							if (!(text == "theme"))
							{
								return;
							}
							FriendManager.FriendWebSocket.<>c__DisplayClass15_3 CS$<>8__locals2 = new FriendManager.FriendWebSocket.<>c__DisplayClass15_3();
							if (FriendManager.ThemeSharing)
							{
								try
								{
									FriendManager.FriendWebSocket.<>c__DisplayClass15_3 CS$<>8__locals3 = CS$<>8__locals2;
									JToken jtoken = jobject["data"];
									CS$<>8__locals3.theme = ((jtoken != null) ? jtoken.ToObject<Preferences.CustomThemeData>() : null);
								}
								catch (Exception ex)
								{
									LogManager.Log("Error parsing shared theme: " + ex.Message);
									break;
								}
								if (CS$<>8__locals2.theme != null)
								{
									if (FriendManager.SoundEffects)
									{
										AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Friends/alert.ogg", "Audio/Friends/alert.ogg", delegate(AudioClip clip)
										{
											Main.Play2DAudio(clip, (float)Main.buttonClickVolume / 10f);
										});
									}
									NotificationManager.SendNotification("<color=grey>[</color><color=green>FRIENDS</color><color=grey>]</color> " + text2 + " has shared their theme with you.", 5000, true);
									Main.Prompt(text2 + " has shared their theme with you, would you like to use it?", delegate
									{
										ButtonInfo index = Buttons.GetIndex("Custom Menu Theme");
										if (!index.enabled)
										{
											Main.Toggle(index, false, false);
										}
										Settings.ImportCustomTheme(CS$<>8__locals2.theme);
									}, null, "Yes", "No");
									return;
								}
							}
						}
						else
						{
							if (!(text == "macro"))
							{
								return;
							}
							if (FriendManager.MacroSharing)
							{
								if (FriendManager.SoundEffects)
								{
									AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Friends/alert.ogg", "Audio/Friends/alert.ogg", delegate(AudioClip clip)
									{
										Main.Play2DAudio(clip, (float)Main.buttonClickVolume / 10f);
									});
								}
								Movement.Macro macro = Movement.Macro.LoadJSON((string)jobject["data"]);
								NotificationManager.SendNotification(string.Concat(new string[]
								{
									"<color=grey>[</color><color=green>FRIENDS</color><color=grey>]</color> ",
									text2,
									" has shared their macro ",
									macro.name,
									" with you."
								}), 5000, true);
								Main.Prompt(text2 + " has shared their macro " + macro.name + " with you, would you like to use it?", delegate
								{
									Movement.macros[Movement.FormatMacroName(macro.name)] = macro;
								}, null, "Yes", "No");
								return;
							}
						}
						break;
					}
					case 6:
						if (!(text == "invite"))
						{
							return;
						}
						if (FriendManager.InviteNotifications)
						{
							string to = (string)jobject["to"];
							if (!NetworkSystem.Instance.InRoom || !(PhotonNetwork.CurrentRoom.Name == to))
							{
								if (FriendManager.SoundEffects)
								{
									AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Friends/alert.ogg", "Audio/Friends/alert.ogg", delegate(AudioClip clip)
									{
										Main.Play2DAudio(clip, (float)Main.buttonClickVolume / 10f);
									});
								}
								NotificationManager.SendNotification("<color=grey>[</color><color=green>FRIENDS</color><color=grey>]</color> " + text2 + " has invited you to join them.", 5000, true);
								Main.Prompt(text2 + " has invited you to the room " + to + ", would you like to join them?", delegate
								{
									PhotonNetworkController.Instance.AttemptToJoinSpecificRoom(to, JoinType.Solo);
								}, null, "Yes", "No");
								return;
							}
						}
						break;
					case 7:
						if (!(text == "message"))
						{
							return;
						}
						if (FriendManager.Messaging)
						{
							if (FriendManager.SoundEffects)
							{
								AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Friends/receive.ogg", "Audio/Friends/receive.ogg", delegate(AudioClip clip)
								{
									Main.Play2DAudio(clip, (float)Main.buttonClickVolume / 10f);
								});
							}
							string text3 = (string)jobject["message"];
							string text4 = (string)jobject["color"];
							NotificationManager.SendNotification(string.Concat(new string[]
							{
								"<color=grey>[</color><color=#",
								text4,
								">",
								text2.ToUpper(),
								"</color><color=grey>]</color> ",
								Regex.Replace(text3, "<\\s*https?://[^\\s>]+\\s*>", "[Media]")
							}), 5000, true);
							FriendManager.UpdateFriendMessage(from, string.Concat(new string[]
							{
								"<color=grey>[</color><color=#",
								text4,
								">",
								text2.ToUpper(),
								"</color><color=grey>]</color> ",
								text3,
								"        "
							}));
							if (Buttons.CurrentCategoryIndex == 41)
							{
								FriendManager.ShowChatMessages(from);
								Main.ReloadMenu();
							}
						}
						break;
					case 8:
					case 10:
						break;
					case 9:
						if (!(text == "reqinvite"))
						{
							return;
						}
						if (FriendManager.InviteNotifications && NetworkSystem.Instance.InRoom)
						{
							if (FriendManager.SoundEffects)
							{
								AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Friends/alert.ogg", "Audio/Friends/alert.ogg", delegate(AudioClip clip)
								{
									Main.Play2DAudio(clip, (float)Main.buttonClickVolume / 10f);
								});
							}
							NotificationManager.SendNotification("<color=grey>[</color><color=green>FRIENDS</color><color=grey>]</color> " + text2 + " has requested an invite from you.", 5000, true);
							Main.Prompt(text2 + " has requested an invite from you, would you like to invite them?", delegate
							{
								FriendManager.InviteFriend(from);
							}, null, "Yes", "No");
							return;
						}
						break;
					case 11:
						if (!(text == "preferences"))
						{
							return;
						}
						if (FriendManager.PreferenceSharing)
						{
							if (FriendManager.SoundEffects)
							{
								AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Friends/alert.ogg", "Audio/Friends/alert.ogg", delegate(AudioClip clip)
								{
									Main.Play2DAudio(clip, (float)Main.buttonClickVolume / 10f);
								});
							}
							NotificationManager.SendNotification("<color=grey>[</color><color=green>FRIENDS</color><color=grey>]</color> " + text2 + " has shared their preferences with you.", 5000, true);
							string preferences = (string)jobject["data"];
							Main.Prompt(text2 + " has shared their preferences with you, would you like to use them?", delegate
							{
								Preferences.ImportFromText(preferences);
							}, null, "Yes", "No");
							return;
						}
						break;
					case 12:
					{
						if (!(text == "notification"))
						{
							return;
						}
						string notificationText = (string)jobject["message"];
						int clearTime = (int)jobject["time"];
						if (FriendManager.SoundEffects)
						{
							AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Friends/alert.ogg", "Audio/Friends/alert.ogg", delegate(AudioClip clip)
							{
								Main.Play2DAudio(clip, (float)Main.buttonClickVolume / 10f);
							});
						}
						NotificationManager.SendNotification(notificationText, clearTime, true);
						return;
					}
					default:
						return;
					}
				}
			}

			// Token: 0x04000EA7 RID: 3751
			public readonly string FriendWebsocket = "wss://menu.seralyth.software?mod=" + Console.MenuName;

			// Token: 0x04000EA8 RID: 3752
			public ClientWebSocket ws;

			// Token: 0x04000EA9 RID: 3753
			public CancellationTokenSource cts;

			// Token: 0x04000EAA RID: 3754
			public bool connected;

			// Token: 0x04000EAB RID: 3755
			public float reconnectTime = 14f;
		}

		// Token: 0x020002CD RID: 717
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000EAD RID: 3757
			public static Action <0>__CheckAllPlayersFriends;

			// Token: 0x04000EAE RID: 3758
			public static Action<NetPlayer> <1>__CheckPlayerFriends;

			// Token: 0x04000EAF RID: 3759
			public static Action<EventData> <2>__EventReceived;

			// Token: 0x04000EB0 RID: 3760
			public static Action <3>__AddFriendsUI;

			// Token: 0x04000EB1 RID: 3761
			public static Action <4>__IncomingFriendRequests;

			// Token: 0x04000EB2 RID: 3762
			public static Action <5>__OutgoingFriendRequests;
		}
	}
}
