using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using ExitGames.Client.Photon;
using GorillaExtensions;
using GorillaLocomotion;
using GorillaLocomotion.Climbing;
using GorillaLocomotion.Swimming;
using GorillaNetworking;
using Photon.Pun;
using Photon.Realtime;
using SeralythReborn.Classes.Menu;
using SeralythReborn.Classes.Mods;
using SeralythReborn.Extensions;
using SeralythReborn.Managers;
using SeralythReborn.Menu;
using SeralythReborn.Patches.Menu;
using SeralythReborn.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;
using Valve.Newtonsoft.Json.Linq;

namespace SeralythReborn.Mods
{
	// Token: 0x020000A5 RID: 165
	public static class Movement
	{
		// Token: 0x060005B7 RID: 1463 RVA: 0x0002F150 File Offset: 0x0002D350
		public static void ApplyPlatformType(int index)
		{
			Movement.platformMode = index;
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x0002F158 File Offset: 0x0002D358
		public static void ApplyPlatformShape(int index)
		{
			Movement.platformShape = index;
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x0002F160 File Offset: 0x0002D360
		public static PrimitiveType GetPlatformPrimitiveType()
		{
			PrimitiveType result;
			switch (Movement.platformShape)
			{
			case 0:
				result = PrimitiveType.Sphere;
				break;
			case 1:
				result = PrimitiveType.Cube;
				break;
			case 2:
				result = PrimitiveType.Cylinder;
				break;
			default:
				result = PrimitiveType.Cube;
				break;
			}
			return result;
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0002F198 File Offset: 0x0002D398
		public static Vector3 GetPlatformScale()
		{
			return (new Vector3[]
			{
				new Vector3(0.333f, 0.333f, 0.333f),
				new Vector3(0.333f, 0.333f, 0.333f),
				new Vector3(0.333f, 0.333f, 0.333f),
				new Vector3(0.025f, 0.3f, 0.4f),
				new Vector3(0.025f, 0.15f, 0.2f),
				new Vector3(0.025f, 0.3f, 0.8f),
				new Vector3(0.1f, 0.1f, 0.1f),
				new Vector3(0.025f, 1f, 1f)
			})[Movement.platformShape] * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f);
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x0002F2AC File Offset: 0x0002D4AC
		public static GameObject CreatePlatform()
		{
			GameObject gameObject = GameObject.CreatePrimitive(Movement.GetPlatformPrimitiveType());
			gameObject.transform.localScale = Movement.GetPlatformScale();
			Renderer component = gameObject.GetComponent<Renderer>();
			switch (Movement.platformMode)
			{
			case 1:
			case 6:
				component.enabled = false;
				break;
			case 4:
				Movement.UpdateClipColliders(false);
				break;
			case 5:
				gameObject.AddComponent<GorillaSurfaceOverride>().overrideIndex = 29;
				if (Main.glass == null)
				{
					Main.glass = new Material(Shader.Find("GUI/Text Shader"));
				}
				component.material = Main.glass;
				break;
			}
			if (!Buttons.GetIndex("Non-Sticky Platforms").enabled)
			{
				Main.FixStickyColliders(gameObject);
			}
			if (component.enabled && gameObject)
			{
				ColorChanger colorChanger = gameObject.AddComponent<ColorChanger>();
				colorChanger.colors = Main.backgroundColor;
				if (Movement.platformMode == 2 || Movement.platformMode == 3)
				{
					colorChanger.colors = colorChanger.colors.Clone();
					colorChanger.colors.rainbow |= (Movement.platformMode == 2);
					colorChanger.colors.epileptic |= (Movement.platformMode == 3);
				}
			}
			if (Buttons.GetIndex("Platform Outlines").enabled)
			{
				GameObject gameObject2 = GameObject.CreatePrimitive(Movement.GetPlatformPrimitiveType());
				Object.Destroy(gameObject2.GetComponent<Collider>());
				gameObject2.transform.parent = gameObject.transform;
				gameObject2.transform.localPosition = Vector3.zero;
				gameObject2.transform.localRotation = Quaternion.identity;
				gameObject2.transform.localScale = new Vector3(0.95f, 1.05f, 1.05f);
				gameObject2.AddComponent<ColorChanger>().colors = Main.buttonColors[0];
			}
			return gameObject;
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x0002F464 File Offset: 0x0002D664
		public static void SetPlatformPosition(GameObject platform, bool left)
		{
			Vector3 item;
			Quaternion item2;
			Vector3 item3;
			if (!left)
			{
				ValueTuple<Vector3, Quaternion, Vector3, Vector3, Vector3> valueTuple = ControllerUtilities.GetTrueRightHand();
				item = valueTuple.Item1;
				item2 = valueTuple.Item2;
				item3 = valueTuple.Item5;
			}
			else
			{
				ValueTuple<Vector3, Quaternion, Vector3, Vector3, Vector3> valueTuple = ControllerUtilities.GetTrueLeftHand();
				item = valueTuple.Item1;
				item2 = valueTuple.Item2;
				item3 = valueTuple.Item5;
			}
			platform.transform.position = item;
			platform.transform.rotation = item2;
			if (Buttons.GetIndex("Non-Sticky Platforms").enabled)
			{
				platform.transform.position += item3 * ((left ? 1f : -1f) * ((0.025f + platform.transform.localScale.x / 2f) * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f)));
			}
			FriendManager.PlatformSpawned(true, platform.transform.position, platform.transform.rotation, platform.transform.localScale, Movement.GetPlatformPrimitiveType());
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x0002F562 File Offset: 0x0002D762
		// (set) Token: 0x060005BE RID: 1470 RVA: 0x0002F582 File Offset: 0x0002D782
		public static float FlySpeed
		{
			get
			{
				return Movement._flySpeed * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f);
			}
			set
			{
				Movement._flySpeed = value;
			}
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x0002F58C File Offset: 0x0002D78C
		public static void ProcessPlatform(bool left, bool value)
		{
			GameObject gameObject = left ? Movement.leftplat : Movement.rightplat;
			if (value)
			{
				if (gameObject == null)
				{
					GameObject platform = Movement.CreatePlatform();
					Movement.SetPlatformPosition(platform, left);
					if (left)
					{
						Movement.leftplat = platform;
						return;
					}
					Movement.rightplat = platform;
					return;
				}
			}
			else if (gameObject != null)
			{
				if (Buttons.GetIndex("Platform Gravity").enabled)
				{
					gameObject.AddComponent(typeof(Rigidbody));
					Object.Destroy(gameObject.GetComponent<Collider>());
					Object.Destroy(gameObject, 2f);
				}
				else
				{
					Object.Destroy(gameObject);
				}
				if (left)
				{
					Movement.leftplat = null;
				}
				else
				{
					Movement.rightplat = null;
				}
				if (Movement.platformMode == 4 && Movement.rightplat == null)
				{
					Movement.UpdateClipColliders(true);
				}
				FriendManager.PlatformDespawned(true);
			}
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x0002F654 File Offset: 0x0002D854
		public static void Platforms(bool? left = null, bool? right = null)
		{
			if (Movement.platformMode == 6)
			{
				Projectiles.GrabProjectile();
			}
			Movement.ProcessPlatform(true, left ?? Main.leftGrab);
			Movement.ProcessPlatform(false, right ?? Main.rightGrab);
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x0002F6AC File Offset: 0x0002D8AC
		public static void HandleFrozone(bool left)
		{
			object obj = left ? Main.leftGrab : Main.rightGrab;
			List<GameObject> list;
			Movement.frozonicPlatforms.TryGetValue(left, out list);
			if (list == null)
			{
				list = new List<GameObject>();
				Movement.frozonicPlatforms.Add(left, list);
			}
			int num;
			Movement.platformIndex.TryGetValue(left, out num);
			object obj2 = obj;
			if (obj2 != null)
			{
				GameObject gameObject;
				if (list.Count >= 72)
				{
					gameObject = list[num];
				}
				else
				{
					gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
					gameObject.GetComponent<Renderer>().material.color = Main.backgroundColor.GetCurrentColor(0f);
					gameObject.transform.localScale = new Vector3(0.025f, 0.3f, 0.4f) * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f);
					gameObject.AddComponent<GorillaSurfaceOverride>().overrideIndex = 61;
					list.Add(gameObject);
				}
				Vector3 item;
				Quaternion item2;
				Vector3 item3;
				if (!left)
				{
					ValueTuple<Vector3, Quaternion, Vector3, Vector3, Vector3> valueTuple = ControllerUtilities.GetTrueRightHand();
					item = valueTuple.Item1;
					item2 = valueTuple.Item2;
					item3 = valueTuple.Item5;
				}
				else
				{
					ValueTuple<Vector3, Quaternion, Vector3, Vector3, Vector3> valueTuple = ControllerUtilities.GetTrueLeftHand();
					item = valueTuple.Item1;
					item2 = valueTuple.Item2;
					item3 = valueTuple.Item5;
				}
				gameObject.transform.position = item + item3 * ((left ? 1f : -1f) * ((0.025f + gameObject.transform.localScale.x / 2f) * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f)));
				gameObject.transform.rotation = item2;
				num = (num + 1) % 72;
			}
			Movement.platformIndex[left] = num;
			if (obj2 == null && list.Count > 0)
			{
				int index = list.Count - 1;
				Object.Destroy(list[index]);
				list.RemoveAt(index);
			}
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0002F877 File Offset: 0x0002DA77
		public static void Frozone()
		{
			Movement.HandleFrozone(true);
			Movement.HandleFrozone(false);
			GorillaTagger.Instance.bodyCollider.enabled = (!Main.leftGrab && !Main.rightGrab);
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0002F8A6 File Offset: 0x0002DAA6
		public static void ApplySpeedBoostAmount(int index)
		{
			Movement.jspeed = Movement.SpeedBoostAmounts[index];
			Movement.jmulti = Movement.SpeedBoostMultipliers[index];
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x0002F8C0 File Offset: 0x0002DAC0
		public static void PlatformSpam()
		{
			if (Main.rightGrab)
			{
				GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
				Object.Destroy(gameObject.GetComponent<BoxCollider>());
				gameObject.GetComponent<Renderer>().material.color = Main.backgroundColor.GetCurrentColor(0f);
				gameObject.GetComponent<Renderer>().material.shader = Shader.Find("GorillaTag/UberShader");
				gameObject.transform.localScale = new Vector3(0.025f, 0.3f, 0.4f);
				gameObject.transform.position = GorillaTagger.Instance.rightHandTransform.position;
				gameObject.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
				Object.Destroy(gameObject, 1f);
				PhotonNetwork.RaiseEvent(69, new object[]
				{
					gameObject.transform.position,
					gameObject.transform.rotation
				}, new RaiseEventOptions
				{
					Receivers = ReceiverGroup.Others
				}, SendOptions.SendReliable);
			}
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x0002F9C8 File Offset: 0x0002DBC8
		public static void PlatformGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true))
				{
					GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
					Object.Destroy(gameObject.GetComponent<BoxCollider>());
					gameObject.GetComponent<Renderer>().material.color = Main.backgroundColor.GetCurrentColor(0f);
					gameObject.GetComponent<Renderer>().material.shader = Shader.Find("GorillaTag/UberShader");
					gameObject.transform.localScale = new Vector3(0.025f, 0.3f, 0.4f);
					gameObject.transform.position = item.transform.position;
					gameObject.transform.rotation = Quaternion.Euler((float)Random.Range(0, 360), (float)Random.Range(0, 360), (float)Random.Range(0, 360));
					Object.Destroy(gameObject, 1f);
					PhotonNetwork.RaiseEvent(69, new object[]
					{
						gameObject.transform.position,
						gameObject.transform.rotation
					}, new RaiseEventOptions
					{
						Receivers = ReceiverGroup.Others
					}, SendOptions.SendReliable);
				}
			}
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x0002FB03 File Offset: 0x0002DD03
		public static void ApplyFlySpeed(int index)
		{
			Movement.FlySpeed = Movement.FlySpeedAmounts[index];
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x0002FB11 File Offset: 0x0002DD11
		public static void ApplyPlayspaceAbuseSpeed(int index)
		{
			Movement.playspaceAbusePower = Movement.PlayspaceAbuseAmounts[index];
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x0002FB1F File Offset: 0x0002DD1F
		public static void ApplyArmLength(int index)
		{
			Movement.armlength = Movement.ArmLengthAmounts[index];
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x0002FB30 File Offset: 0x0002DD30
		public static void Fly()
		{
			if (Main.rightPrimary)
			{
				GTPlayer.Instance.transform.position += GorillaTagger.Instance.headCollider.transform.forward * (Time.deltaTime * Movement.FlySpeed);
				GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
			}
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x0002FB98 File Offset: 0x0002DD98
		public static void TriggerFly()
		{
			if (Main.rightTrigger > 0.5f)
			{
				GTPlayer.Instance.transform.position += GorillaTagger.Instance.headCollider.transform.forward * (Time.deltaTime * Movement.FlySpeed);
				GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
			}
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x0002FC04 File Offset: 0x0002DE04
		public static void NoclipFly()
		{
			if (Main.rightPrimary)
			{
				GTPlayer.Instance.transform.position += GorillaTagger.Instance.headCollider.transform.forward * (Time.deltaTime * Movement.FlySpeed);
				GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
				if (!Movement.noclip)
				{
					Movement.noclip = true;
					Movement.UpdateClipColliders(false);
					return;
				}
			}
			else if (Movement.noclip)
			{
				Movement.noclip = false;
				Movement.UpdateClipColliders(true);
			}
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x0002FC94 File Offset: 0x0002DE94
		public static void JoystickFly()
		{
			Vector2 leftJoystick = Main.leftJoystick;
			if ((double)Mathf.Abs(leftJoystick.x) > 0.3 || (double)Mathf.Abs(leftJoystick.y) > 0.3)
			{
				GTPlayer.Instance.transform.position += GorillaTagger.Instance.headCollider.transform.forward * (Time.deltaTime * (leftJoystick.y * Movement.FlySpeed)) + GorillaTagger.Instance.headCollider.transform.right * (Time.deltaTime * (leftJoystick.x * Movement.FlySpeed));
				GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
			}
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x0002FD64 File Offset: 0x0002DF64
		public static void BarkFly()
		{
			Vector3 vector = new Vector3(Main.leftJoystick.x, Main.rightJoystick.y, Main.leftJoystick.y);
			Vector3 a = GTPlayer.Instance.bodyCollider.transform.forward.X_Z();
			Vector3 a2 = GTPlayer.Instance.bodyCollider.transform.right.X_Z();
			Vector3 vector2 = vector.x * a2 + vector.y * Vector3.up + vector.z * a;
			vector2 *= Movement.FlySpeed;
			GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.Lerp(GorillaTagger.Instance.rigidbody.linearVelocity, vector2, 0.12875f);
			Movement.ZeroGravity();
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x0002FE38 File Offset: 0x0002E038
		public static void VelocityBarkFly()
		{
			if ((double)Mathf.Abs(Main.leftJoystick.x) > 0.3 || (double)Mathf.Abs(Main.leftJoystick.y) > 0.3 || (double)Mathf.Abs(Main.rightJoystick.x) > 0.3 || (double)Mathf.Abs(Main.rightJoystick.y) > 0.3)
			{
				Movement.BarkFly();
			}
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x0002FEB8 File Offset: 0x0002E0B8
		public static void HandFly()
		{
			if (Main.rightPrimary)
			{
				GTPlayer.Instance.transform.position += ControllerUtilities.GetTrueRightHand().Item4 * (Time.deltaTime * Movement.FlySpeed);
				GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
			}
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x0002FF14 File Offset: 0x0002E114
		public static void FlyTowardsGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					GTPlayer.Instance.transform.position += (Main.lockTarget.transform.position - GorillaTagger.Instance.bodyCollider.transform.position) * (Time.deltaTime * Movement.FlySpeed);
					GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
			}
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x0002FFFC File Offset: 0x0002E1FC
		public static void SlingshotFly()
		{
			if (Main.rightPrimary)
			{
				GorillaTagger.Instance.rigidbody.linearVelocity += GTPlayer.Instance.headCollider.transform.forward * (Time.deltaTime * (Movement.FlySpeed * 2f));
			}
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x00030054 File Offset: 0x0002E254
		public static void ZeroGravitySlingshotFly()
		{
			if (Main.rightPrimary)
			{
				Movement.ZeroGravity();
				GorillaTagger.Instance.rigidbody.linearVelocity += GTPlayer.Instance.headCollider.transform.forward * (Time.deltaTime * Movement.FlySpeed);
			}
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x000300AB File Offset: 0x0002E2AB
		public static void EnableWASDFly()
		{
			Movement.lastPosition = GorillaTagger.Instance.rigidbody.transform.position;
			if (XRSettings.isDeviceActive && Time.time < Main.timeMenuStarted + 1f)
			{
				Main.Toggle("WASD Fly", false, false);
			}
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x000300EC File Offset: 0x0002E2EC
		public static void WASDFly()
		{
			bool flag = !Buttons.GetIndex("Disable Stationary WASD Fly").enabled;
			bool key = UnityInput.GetKey(Key.W);
			bool key2 = UnityInput.GetKey(Key.A);
			bool key3 = UnityInput.GetKey(Key.S);
			bool key4 = UnityInput.GetKey(Key.D);
			bool key5 = UnityInput.GetKey(Key.Space);
			bool key6 = UnityInput.GetKey(Key.LeftCtrl);
			bool key7 = UnityInput.GetKey(Key.LeftShift);
			bool key8 = UnityInput.GetKey(Key.LeftAlt);
			bool key9 = UnityInput.GetKey(Key.LeftArrow);
			bool key10 = UnityInput.GetKey(Key.RightArrow);
			bool key11 = UnityInput.GetKey(Key.UpArrow);
			bool key12 = UnityInput.GetKey(Key.DownArrow);
			if (flag || key || key2 || key3 || key4 || key5 || key6)
			{
				GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
			}
			if (!Main.menu)
			{
				Transform parent = GTPlayer.Instance.GetControllerTransform(false).parent;
				float num = 250f;
				if (key9)
				{
					parent.eulerAngles += new Vector3(0f, -num, 0f) * Time.deltaTime;
				}
				if (key10)
				{
					parent.eulerAngles += new Vector3(0f, num, 0f) * Time.deltaTime;
				}
				if (key11)
				{
					parent.eulerAngles += new Vector3(-num, 0f, 0f) * Time.deltaTime;
				}
				if (key12)
				{
					parent.eulerAngles += new Vector3(num, 0f, 0f) * Time.deltaTime;
				}
				if (Mouse.current.rightButton.isPressed)
				{
					Vector3 eulerAngles = parent.rotation.eulerAngles;
					if (Movement.startX < 0f)
					{
						Movement.startX = eulerAngles.y;
						Movement.subThingy = Mouse.current.position.value.x / (float)Screen.width;
					}
					if (Movement.startY < 0f)
					{
						Movement.startY = eulerAngles.x;
						Movement.subThingyZ = Mouse.current.position.value.y / (float)Screen.height;
					}
					float num2 = Movement.startY - (Mouse.current.position.value.y / (float)Screen.height - Movement.subThingyZ) * 360f * 1.33f;
					float y = Movement.startX + (Mouse.current.position.value.x / (float)Screen.width - Movement.subThingy) * 360f * 1.33f;
					num2 = ((num2 > 180f) ? (num2 - 360f) : num2);
					num2 = Mathf.Clamp(num2, -90f, 90f);
					parent.rotation = Quaternion.Euler(num2, y, eulerAngles.z);
				}
				else
				{
					Movement.startX = -1f;
					Movement.startY = -1f;
				}
				float num3 = Movement.FlySpeed;
				if (key7)
				{
					num3 *= 2f;
				}
				else if (key8)
				{
					num3 /= 2f;
				}
				if (key)
				{
					GorillaTagger.Instance.rigidbody.transform.position += GTPlayer.Instance.GetControllerTransform(false).parent.forward * (Time.deltaTime * num3);
				}
				if (key3)
				{
					GorillaTagger.Instance.rigidbody.transform.position += GTPlayer.Instance.GetControllerTransform(false).parent.forward * (Time.deltaTime * -num3);
				}
				if (key2)
				{
					GorillaTagger.Instance.rigidbody.transform.position += GTPlayer.Instance.GetControllerTransform(false).parent.right * (Time.deltaTime * -num3);
				}
				if (key4)
				{
					GorillaTagger.Instance.rigidbody.transform.position += GTPlayer.Instance.GetControllerTransform(false).parent.right * (Time.deltaTime * num3);
				}
				if (key5)
				{
					GorillaTagger.Instance.rigidbody.transform.position += new Vector3(0f, Time.deltaTime * num3, 0f);
				}
				if (key6)
				{
					GorillaTagger.Instance.rigidbody.transform.position += new Vector3(0f, Time.deltaTime * -num3, 0f);
				}
				VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;
			}
			if (!key && !key2 && !key3 && !key4 && !key5 && !key6 && Movement.lastPosition != Vector3.zero && flag)
			{
				GorillaTagger.Instance.rigidbody.transform.position = Movement.lastPosition;
				return;
			}
			Movement.lastPosition = GorillaTagger.Instance.rigidbody.transform.position;
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x00030617 File Offset: 0x0002E817
		public static void EnableAdvancedWASDFly()
		{
			Movement.advancedWASDBaseCaptured = false;
			Movement.advancedWASDHandPositions.Clear();
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x0003062C File Offset: 0x0002E82C
		public static void AdvancedWASDFly()
		{
			GorillaTagger instance = GorillaTagger.Instance;
			if (instance == null || GTPlayer.Instance == null || instance.rigidbody == null || instance.headCollider == null || instance.leftHandTransform == null || instance.rightHandTransform == null)
			{
				return;
			}
			Rigidbody rigidbody = instance.rigidbody;
			Transform transform = rigidbody.transform;
			Transform transform2 = instance.headCollider.transform;
			Transform leftHandTransform = instance.leftHandTransform;
			Transform rightHandTransform = instance.rightHandTransform;
			if (!Movement.advancedWASDBaseCaptured)
			{
				Movement.advancedWASDBaseLeft = leftHandTransform.localPosition;
				Movement.advancedWASDBaseRight = rightHandTransform.localPosition;
				Movement.advancedWASDBaseCaptured = true;
			}
			Vector3 vector = Vector3.down * 0.5f - Vector3.right * 0.2f;
			Vector3 vector2 = Vector3.down * 0.5f + Vector3.right * 0.2f;
			if (UnityInput.GetKey(Key.Q))
			{
				vector += Vector3.forward * 0.2f + Vector3.up * 0.4f;
			}
			if (UnityInput.GetKey(Key.E))
			{
				vector2 += Vector3.forward * 0.2f + Vector3.up * 0.4f;
			}
			leftHandTransform.localPosition = Movement.advancedWASDBaseLeft + vector;
			rightHandTransform.localPosition = Movement.advancedWASDBaseRight + vector2;
			leftHandTransform.localRotation = Quaternion.Euler(40f, 0f, 0f);
			rightHandTransform.localRotation = Quaternion.Euler(40f, 0f, 0f);
			if (!Main.menu)
			{
				Mouse current = Mouse.current;
				if (current != null && current.rightButton.isPressed)
				{
					Vector2 vector3 = current.delta.ReadValue();
					transform.Rotate(Vector3.up, vector3.x * 0.08f, Space.World);
					transform2.Rotate(Vector3.right, -vector3.y * 0.08f, Space.Self);
					Cursor.lockState = CursorLockMode.Locked;
				}
				else
				{
					Cursor.lockState = CursorLockMode.None;
				}
				if (current != null && current.leftButton.isPressed)
				{
					Camera camera = (Main.TPC != null) ? Main.TPC : Camera.main;
					RaycastHit raycastHit;
					if (camera != null && Physics.Raycast(camera.ScreenPointToRay(current.position.ReadValue()), out raycastHit, 100f, GTPlayer.Instance.locomotionEnabledLayers, QueryTriggerInteraction.Ignore))
					{
						rightHandTransform.position = raycastHit.point;
					}
				}
			}
			Vector3 vector4 = Vector3.zero;
			if (UnityInput.GetKey(Key.W))
			{
				vector4 += transform2.forward;
			}
			if (UnityInput.GetKey(Key.S))
			{
				vector4 -= transform2.forward;
			}
			if (UnityInput.GetKey(Key.A))
			{
				vector4 -= transform2.right;
			}
			if (UnityInput.GetKey(Key.D))
			{
				vector4 += transform2.right;
			}
			if (UnityInput.GetKey(Key.Space))
			{
				vector4 += transform2.up;
			}
			float num = UnityInput.GetKey(Key.LeftShift) ? 40f : 10f;
			if (vector4 != Vector3.zero)
			{
				transform.position += vector4.normalized * (Time.deltaTime * num);
			}
			rigidbody.linearVelocity = Vector3.zero;
			rigidbody.angularVelocity = Vector3.zero;
			Movement.ResolveAdvancedWASDHandCollision(leftHandTransform);
			Movement.ResolveAdvancedWASDHandCollision(rightHandTransform);
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x000309C4 File Offset: 0x0002EBC4
		private static void ResolveAdvancedWASDHandCollision(Transform hand)
		{
			if (Vector3.Distance(hand.position, GorillaTagger.Instance.rigidbody.transform.position) > 2f)
			{
				Movement.advancedWASDHandPositions[hand] = hand.position;
				return;
			}
			Vector3 position;
			if (!Movement.advancedWASDHandPositions.TryGetValue(hand, out position))
			{
				position = hand.position;
			}
			Vector3 position2 = hand.position;
			Vector3 vector = position2 - position;
			float magnitude = vector.magnitude;
			if (magnitude > 0.0001f)
			{
				Vector3 normalized = vector.normalized;
				RaycastHit raycastHit;
				if (Physics.SphereCast(position, 0.075f, normalized, out raycastHit, magnitude + 0.0025f, GTPlayer.Instance.locomotionEnabledLayers, QueryTriggerInteraction.Ignore))
				{
					hand.position = raycastHit.point + raycastHit.normal * 0.0775f;
					Vector3 b = Vector3.ProjectOnPlane(position2 - hand.position, raycastHit.normal);
					RaycastHit raycastHit2;
					if (b.sqrMagnitude > 1E-06f && !Physics.SphereCast(hand.position, 0.075f, b.normalized, out raycastHit2, b.magnitude, GTPlayer.Instance.locomotionEnabledLayers, QueryTriggerInteraction.Ignore))
					{
						hand.position += b;
					}
				}
			}
			foreach (Collider collider in Physics.OverlapSphere(hand.position, 0.075f, GTPlayer.Instance.locomotionEnabledLayers, QueryTriggerInteraction.Ignore))
			{
				Vector3 a;
				float num;
				if (!(collider == null) && Physics.ComputePenetration(Movement.GetAdvancedWASDHandProbe(hand.position), hand.position, Quaternion.identity, collider, collider.transform.position, collider.transform.rotation, out a, out num))
				{
					hand.position += a * (num + 0.0025f);
				}
			}
			Movement.advancedWASDHandPositions[hand] = hand.position;
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00030BBC File Offset: 0x0002EDBC
		private static SphereCollider GetAdvancedWASDHandProbe(Vector3 position)
		{
			if (Movement.advancedWASDHandProbe == null)
			{
				Movement.advancedWASDHandProbe = new GameObject("SeralythReborn_AdvancedWASDHandProbe")
				{
					hideFlags = HideFlags.HideAndDontSave
				}.AddComponent<SphereCollider>();
				Movement.advancedWASDHandProbe.isTrigger = true;
			}
			Movement.advancedWASDHandProbe.radius = 0.075f;
			Movement.advancedWASDHandProbe.transform.position = position;
			return Movement.advancedWASDHandProbe;
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x00030C21 File Offset: 0x0002EE21
		public static void ApplyDriveSpeed(int index)
		{
			Movement.driveSpeed = Movement.DriveSpeedAmounts[index];
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x00030C2F File Offset: 0x0002EE2F
		public static void ApplyFastRopesSpeed(int index)
		{
			RopePatch.amplifier = Movement.FastRopesSpeedAmounts[index];
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x00030C40 File Offset: 0x0002EE40
		public static void Drive()
		{
			Vector2 leftJoystick = Main.leftJoystick;
			Movement.driveLerpDirection = Vector2.Lerp(Movement.driveLerpDirection, leftJoystick, 0.05f);
			Vector3 a = GorillaTagger.Instance.bodyCollider.transform.forward * Movement.driveLerpDirection.y + GorillaTagger.Instance.bodyCollider.transform.right * Movement.driveLerpDirection.x;
			RaycastHit raycastHit;
			Physics.Raycast(GorillaTagger.Instance.bodyCollider.transform.position - new Vector3(0f, 0.2f, 0f), Vector3.down, out raycastHit, 512f, GTPlayer.Instance.locomotionEnabledLayers);
			Vector3 vector = a * Movement.driveSpeed;
			if (raycastHit.distance < 0.2f && (Mathf.Abs(Movement.driveLerpDirection.x) > 0.05f || Mathf.Abs(Movement.driveLerpDirection.y) > 0.05f))
			{
				GorillaTagger.Instance.rigidbody.linearVelocity = new Vector3(vector.x, GorillaTagger.Instance.rigidbody.linearVelocity.y, vector.z);
			}
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x00030D7C File Offset: 0x0002EF7C
		public static void HardDrive()
		{
			bool enabled = Buttons.GetIndex("Elevated Sticky Drive").enabled;
			if ((Mathf.Abs(Main.leftJoystick.x) > 0.05f || Mathf.Abs(Main.leftJoystick.y) > 0.05f) && Main.closePosition == Vector3.zero)
			{
				Vector3 a = GorillaTagger.Instance.bodyCollider.transform.forward * Main.leftJoystick.y + GorillaTagger.Instance.bodyCollider.transform.right * Main.leftJoystick.x;
				Vector3 vector = GorillaTagger.Instance.bodyCollider.transform.position + Vector3.up * 5f + a * (Time.deltaTime * Movement.driveSpeed);
				RaycastHit raycastHit;
				Physics.Raycast(vector, Vector3.down, out raycastHit, 50f, GTPlayer.Instance.locomotionEnabledLayers);
				Main.TeleportPlayer(((raycastHit.point == Vector3.zero) ? vector : raycastHit.point) + Vector3.up * (enabled ? 0.7f : 0.2f), false);
				GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
			}
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x00030EE0 File Offset: 0x0002F0E0
		public static void Dash()
		{
			if (Main.rightPrimary && !Movement.previousDash)
			{
				GorillaTagger.Instance.rigidbody.linearVelocity += GTPlayer.Instance.headCollider.transform.forward * Movement.FlySpeed;
			}
			Movement.previousDash = Main.rightPrimary;
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00030F40 File Offset: 0x0002F140
		public static void ReverseVelocity()
		{
			if (Time.time < Movement.nextrevTime)
			{
				return;
			}
			if (Main.rightPrimary)
			{
				GorillaTagger.Instance.rigidbody.linearVelocity = -GorillaTagger.Instance.rigidbody.linearVelocity;
				Movement.nextrevTime = Time.time + Movement.revCooldown;
			}
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00030F94 File Offset: 0x0002F194
		public static void BirdFly()
		{
			if (Vector3.Distance(GorillaTagger.Instance.leftHandTransform.position, GorillaTagger.Instance.headCollider.transform.position) < 0.63f || Vector3.Distance(GorillaTagger.Instance.rightHandTransform.position, GorillaTagger.Instance.headCollider.transform.position) < 0.63f)
			{
				return;
			}
			if (Vector3.Distance(GorillaTagger.Instance.leftHandTransform.position, GorillaTagger.Instance.rightHandTransform.position) < 1f)
			{
				return;
			}
			RaycastHit raycastHit;
			if (Physics.Raycast(GorillaTagger.Instance.bodyCollider.attachedRigidbody.position, Vector3.down, out raycastHit, -1f))
			{
				return;
			}
			UnityEngine.XR.InputDevice deviceAtXRNode = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
			UnityEngine.XR.InputDevice deviceAtXRNode2 = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
			Vector3 vector;
			Vector3 vector2;
			if (deviceAtXRNode.TryGetFeatureValue(UnityEngine.XR.CommonUsages.deviceVelocity, out vector) && deviceAtXRNode2.TryGetFeatureValue(UnityEngine.XR.CommonUsages.deviceVelocity, out vector2))
			{
				if (Time.time - Movement.flapTime < 0.4f)
				{
					return;
				}
				if (vector.y < -1.2f && vector2.y < -1.2f)
				{
					float d = Mathf.Min(6f * ((Mathf.Abs(vector.y) + Mathf.Abs(vector2.y)) / 2f) / 1.2f, 9f);
					GorillaTagger.Instance.bodyCollider.attachedRigidbody.AddForce(Vector3.up * d, ForceMode.VelocityChange);
					Movement.flapTime = Time.time;
				}
			}
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x00031114 File Offset: 0x0002F314
		public static void IronMan()
		{
			Rigidbody rigidbody = GorillaTagger.Instance.rigidbody;
			if (Main.leftPrimary)
			{
				Vector3 a = Movement.FlySpeed * -GorillaTagger.Instance.leftHandTransform.right;
				rigidbody.AddForce(a * Time.deltaTime, ForceMode.VelocityChange);
				float amplitude = GorillaTagger.Instance.tapHapticStrength / 50f * rigidbody.linearVelocity.magnitude;
				GorillaTagger.Instance.StartVibration(true, amplitude, GorillaTagger.Instance.tapHapticDuration);
			}
			if (Main.rightPrimary)
			{
				Vector3 a2 = Movement.FlySpeed * GorillaTagger.Instance.rightHandTransform.right;
				rigidbody.AddForce(a2 * Time.deltaTime, ForceMode.VelocityChange);
				float amplitude2 = GorillaTagger.Instance.tapHapticStrength / 50f * rigidbody.linearVelocity.magnitude;
				GorillaTagger.Instance.StartVibration(false, amplitude2, GorillaTagger.Instance.tapHapticDuration);
			}
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x00031208 File Offset: 0x0002F408
		private static BalloonHoldable GetTargetBalloon()
		{
			foreach (BalloonHoldable balloonHoldable in Main.GetAllType<BalloonHoldable>(5f))
			{
				if (balloonHoldable.IsMyItem())
				{
					return balloonHoldable;
				}
			}
			if (Time.time > Movement.loaoalsode)
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>ERROR</color><color=grey>]</color> You must equip a balloon.", -1, true);
				Movement.loaoalsode = Time.time + 1f;
			}
			return null;
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x00031268 File Offset: 0x0002F468
		public static void SpiderMan()
		{
			if (Main.leftGrab)
			{
				if (!Movement.isLeftGrappling)
				{
					Movement.isLeftGrappling = true;
					GorillaTagger.Instance.rigidbody.linearVelocity += GorillaTagger.Instance.leftHandTransform.forward * 5f;
					if (NetworkSystem.Instance.InRoom)
					{
						GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.All, new object[]
						{
							89,
							true,
							999999f
						});
					}
					else
					{
						VRRig.LocalRig.PlayHandTapLocal(89, true, 999999f);
					}
					Main.RPCProtection();
					Movement.leftgrapplePoint = GorillaTagger.Instance.leftHandTransform.position + GorillaTagger.Instance.leftHandTransform.forward * 16f;
					Movement.leftjoint = GorillaTagger.Instance.gameObject.AddComponent<SpringJoint>();
					Movement.leftjoint.autoConfigureConnectedAnchor = false;
					Movement.leftjoint.connectedAnchor = Movement.leftgrapplePoint;
					float num = Vector3.Distance(GorillaTagger.Instance.rigidbody.position, Movement.leftgrapplePoint);
					Movement.leftjoint.maxDistance = num * 0.8f;
					Movement.leftjoint.minDistance = num * 0.25f;
					Movement.leftjoint.spring = 10f;
					Movement.leftjoint.damper = 50f;
					Movement.leftjoint.massScale = 12f;
				}
				GameObject gameObject = new GameObject("Line");
				LineRenderer lineRenderer = gameObject.AddComponent<LineRenderer>();
				if (Main.smoothLines)
				{
					lineRenderer.numCapVertices = 10;
					lineRenderer.numCornerVertices = 5;
				}
				Color red = Color.red;
				lineRenderer.startColor = red;
				lineRenderer.endColor = red;
				lineRenderer.startWidth = 0.025f;
				lineRenderer.endWidth = 0.025f;
				lineRenderer.positionCount = 2;
				lineRenderer.useWorldSpace = true;
				lineRenderer.SetPosition(0, GorillaTagger.Instance.leftHandTransform.position);
				lineRenderer.SetPosition(1, Movement.leftgrapplePoint);
				lineRenderer.material.shader = Shader.Find("GorillaTag/UberShader");
				Object.Destroy(gameObject, Time.deltaTime);
			}
			else
			{
				Vector3 position = GorillaTagger.Instance.leftHandTransform.position + GorillaTagger.Instance.leftHandTransform.forward * 16f;
				GameObject gameObject2 = new GameObject("Line");
				LineRenderer lineRenderer2 = gameObject2.AddComponent<LineRenderer>();
				if (Main.smoothLines)
				{
					lineRenderer2.numCapVertices = 10;
					lineRenderer2.numCornerVertices = 5;
				}
				lineRenderer2.material.shader = Shader.Find("Sprites/Default");
				lineRenderer2.startColor = Main.backgroundColor.GetCurrentColor(0f) - new Color32(0, 0, 0, 128);
				lineRenderer2.endColor = Main.backgroundColor.GetCurrentColor(0.5f) - new Color32(0, 0, 0, 128);
				lineRenderer2.startWidth = 0.025f;
				lineRenderer2.endWidth = 0.025f;
				lineRenderer2.positionCount = 2;
				lineRenderer2.useWorldSpace = true;
				lineRenderer2.SetPosition(0, GorillaTagger.Instance.leftHandTransform.position);
				lineRenderer2.SetPosition(1, position);
				Object.Destroy(gameObject2, Time.deltaTime);
				Movement.isLeftGrappling = false;
				Object.Destroy(Movement.leftjoint);
			}
			if (Main.rightGrab)
			{
				if (!Movement.isRightGrappling)
				{
					Movement.isRightGrappling = true;
					GorillaTagger.Instance.rigidbody.linearVelocity += GorillaTagger.Instance.rightHandTransform.forward * 5f;
					if (NetworkSystem.Instance.InRoom)
					{
						GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.All, new object[]
						{
							89,
							false,
							999999f
						});
						Main.RPCProtection();
					}
					else
					{
						VRRig.LocalRig.PlayHandTapLocal(89, false, 999999f);
					}
					Movement.rightgrapplePoint = GorillaTagger.Instance.rightHandTransform.position + GorillaTagger.Instance.rightHandTransform.forward * 16f;
					if (Movement.rightgrapplePoint == Vector3.zero)
					{
						Movement.rightgrapplePoint = GorillaTagger.Instance.rightHandTransform.position + GorillaTagger.Instance.rightHandTransform.forward * 512f;
					}
					Movement.rightjoint = GorillaTagger.Instance.gameObject.AddComponent<SpringJoint>();
					Movement.rightjoint.autoConfigureConnectedAnchor = false;
					Movement.rightjoint.connectedAnchor = Movement.rightgrapplePoint;
					float num2 = Vector3.Distance(GorillaTagger.Instance.rigidbody.position, Movement.rightgrapplePoint);
					Movement.rightjoint.maxDistance = num2 * 0.8f;
					Movement.rightjoint.minDistance = num2 * 0.25f;
					Movement.rightjoint.spring = 10f;
					Movement.rightjoint.damper = 50f;
					Movement.rightjoint.massScale = 12f;
				}
				GameObject gameObject3 = new GameObject("Line");
				LineRenderer lineRenderer3 = gameObject3.AddComponent<LineRenderer>();
				if (Main.smoothLines)
				{
					lineRenderer3.numCapVertices = 10;
					lineRenderer3.numCornerVertices = 5;
				}
				Color red2 = Color.red;
				lineRenderer3.startColor = red2;
				lineRenderer3.endColor = red2;
				lineRenderer3.startWidth = 0.025f;
				lineRenderer3.endWidth = 0.025f;
				lineRenderer3.positionCount = 2;
				lineRenderer3.useWorldSpace = true;
				lineRenderer3.SetPosition(0, GorillaTagger.Instance.rightHandTransform.position);
				lineRenderer3.SetPosition(1, Movement.rightgrapplePoint);
				lineRenderer3.material.shader = Shader.Find("GorillaTag/UberShader");
				Object.Destroy(gameObject3, Time.deltaTime);
				return;
			}
			Vector3 position2 = GorillaTagger.Instance.rightHandTransform.position + GorillaTagger.Instance.rightHandTransform.forward * 16f;
			GameObject gameObject4 = new GameObject("Line");
			LineRenderer lineRenderer4 = gameObject4.AddComponent<LineRenderer>();
			if (Main.smoothLines)
			{
				lineRenderer4.numCapVertices = 10;
				lineRenderer4.numCornerVertices = 5;
			}
			lineRenderer4.material.shader = Shader.Find("Sprites/Default");
			lineRenderer4.startColor = Main.backgroundColor.GetCurrentColor(0f) - new Color32(0, 0, 0, 128);
			lineRenderer4.endColor = Main.backgroundColor.GetCurrentColor(0.5f) - new Color32(0, 0, 0, 128);
			lineRenderer4.startWidth = 0.025f;
			lineRenderer4.endWidth = 0.025f;
			lineRenderer4.positionCount = 2;
			lineRenderer4.useWorldSpace = true;
			lineRenderer4.SetPosition(0, GorillaTagger.Instance.rightHandTransform.position);
			lineRenderer4.SetPosition(1, position2);
			Object.Destroy(gameObject4, Time.deltaTime);
			Movement.isRightGrappling = false;
			Object.Destroy(Movement.rightjoint);
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x00031954 File Offset: 0x0002FB54
		public static void GrapplingHooks()
		{
			if (Main.leftGrab)
			{
				if (!Movement.isLeftGrappling)
				{
					Movement.isLeftGrappling = true;
					GorillaTagger.Instance.rigidbody.linearVelocity += GorillaTagger.Instance.leftHandTransform.forward * 5f;
					if (NetworkSystem.Instance.InRoom)
					{
						GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.All, new object[]
						{
							89,
							true,
							999999f
						});
					}
					else
					{
						VRRig.LocalRig.PlayHandTapLocal(89, true, 999999f);
					}
					Main.RPCProtection();
					Movement.leftgrapplePoint = GorillaTagger.Instance.leftHandTransform.position + GorillaTagger.Instance.leftHandTransform.forward * 16f;
				}
				else
				{
					GorillaTagger.Instance.rigidbody.linearVelocity += Vector3.Normalize(Movement.leftgrapplePoint - GorillaTagger.Instance.leftHandTransform.position) * 0.5f;
				}
				GameObject gameObject = new GameObject("Line");
				LineRenderer lineRenderer = gameObject.AddComponent<LineRenderer>();
				if (Main.smoothLines)
				{
					lineRenderer.numCapVertices = 10;
					lineRenderer.numCornerVertices = 5;
				}
				Color red = Color.red;
				lineRenderer.startColor = red;
				lineRenderer.endColor = red;
				lineRenderer.startWidth = 0.025f;
				lineRenderer.endWidth = 0.025f;
				lineRenderer.positionCount = 2;
				lineRenderer.useWorldSpace = true;
				lineRenderer.SetPosition(0, GorillaTagger.Instance.leftHandTransform.position);
				lineRenderer.SetPosition(1, Movement.leftgrapplePoint);
				lineRenderer.material.shader = Shader.Find("GorillaTag/UberShader");
				Object.Destroy(gameObject, Time.deltaTime);
			}
			else
			{
				Vector3 position = GorillaTagger.Instance.leftHandTransform.position + GorillaTagger.Instance.leftHandTransform.forward * 16f;
				GameObject gameObject2 = new GameObject("Line");
				LineRenderer lineRenderer2 = gameObject2.AddComponent<LineRenderer>();
				if (Main.smoothLines)
				{
					lineRenderer2.numCapVertices = 10;
					lineRenderer2.numCornerVertices = 5;
				}
				lineRenderer2.material.shader = Shader.Find("Sprites/Default");
				lineRenderer2.startColor = Main.backgroundColor.GetCurrentColor(0f) - new Color32(0, 0, 0, 128);
				lineRenderer2.endColor = Main.backgroundColor.GetCurrentColor(0.5f) - new Color32(0, 0, 0, 128);
				lineRenderer2.startWidth = 0.025f;
				lineRenderer2.endWidth = 0.025f;
				lineRenderer2.positionCount = 2;
				lineRenderer2.useWorldSpace = true;
				lineRenderer2.SetPosition(0, GorillaTagger.Instance.leftHandTransform.position);
				lineRenderer2.SetPosition(1, position);
				Object.Destroy(gameObject2, Time.deltaTime);
				Movement.isLeftGrappling = false;
				Object.Destroy(Movement.leftjoint);
			}
			if (Main.rightGrab)
			{
				if (!Movement.isRightGrappling)
				{
					Movement.isRightGrappling = true;
					GorillaTagger.Instance.rigidbody.linearVelocity += GorillaTagger.Instance.rightHandTransform.forward * 5f;
					if (NetworkSystem.Instance.InRoom)
					{
						GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.All, new object[]
						{
							89,
							false,
							999999f
						});
						Main.RPCProtection();
					}
					else
					{
						VRRig.LocalRig.PlayHandTapLocal(89, false, 999999f);
					}
					Movement.rightgrapplePoint = GorillaTagger.Instance.rightHandTransform.position + GorillaTagger.Instance.rightHandTransform.forward * 16f;
				}
				else
				{
					GorillaTagger.Instance.rigidbody.linearVelocity += Vector3.Normalize(Movement.rightgrapplePoint - GorillaTagger.Instance.rightHandTransform.position) * 0.5f;
				}
				GameObject gameObject3 = new GameObject("Line");
				LineRenderer lineRenderer3 = gameObject3.AddComponent<LineRenderer>();
				if (Main.smoothLines)
				{
					lineRenderer3.numCapVertices = 10;
					lineRenderer3.numCornerVertices = 5;
				}
				Color red2 = Color.red;
				lineRenderer3.startColor = red2;
				lineRenderer3.endColor = red2;
				lineRenderer3.startWidth = 0.025f;
				lineRenderer3.endWidth = 0.025f;
				lineRenderer3.positionCount = 2;
				lineRenderer3.useWorldSpace = true;
				lineRenderer3.SetPosition(0, GorillaTagger.Instance.rightHandTransform.position);
				lineRenderer3.SetPosition(1, Movement.rightgrapplePoint);
				lineRenderer3.material.shader = Shader.Find("GorillaTag/UberShader");
				Object.Destroy(gameObject3, Time.deltaTime);
				return;
			}
			Vector3 position2 = GorillaTagger.Instance.rightHandTransform.position + GorillaTagger.Instance.rightHandTransform.forward * 16f;
			GameObject gameObject4 = new GameObject("Line");
			LineRenderer lineRenderer4 = gameObject4.AddComponent<LineRenderer>();
			if (Main.smoothLines)
			{
				lineRenderer4.numCapVertices = 10;
				lineRenderer4.numCornerVertices = 5;
			}
			lineRenderer4.material.shader = Shader.Find("Sprites/Default");
			lineRenderer4.startColor = Main.backgroundColor.GetCurrentColor(0f) - new Color32(0, 0, 0, 128);
			lineRenderer4.endColor = Main.backgroundColor.GetCurrentColor(0.5f) - new Color32(0, 0, 0, 128);
			lineRenderer4.startWidth = 0.025f;
			lineRenderer4.endWidth = 0.025f;
			lineRenderer4.positionCount = 2;
			lineRenderer4.useWorldSpace = true;
			lineRenderer4.SetPosition(0, GorillaTagger.Instance.rightHandTransform.position);
			lineRenderer4.SetPosition(1, position2);
			Object.Destroy(gameObject4, Time.deltaTime);
			Movement.isRightGrappling = false;
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x00031F3C File Offset: 0x0003013C
		public static void DisableSpiderMan()
		{
			Movement.isLeftGrappling = false;
			Object.Destroy(Movement.leftjoint);
			Movement.isRightGrappling = false;
			Object.Destroy(Movement.rightjoint);
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x00031F60 File Offset: 0x00030160
		public static void NetworkedGrappleMods()
		{
			if (Buttons.GetIndex("Spider Man").enabled || Buttons.GetIndex("Grappling Hooks").enabled)
			{
				if (Movement.isLeftGrappling || Movement.isRightGrappling)
				{
					BalloonHoldable targetBalloon = Movement.GetTargetBalloon();
					targetBalloon.balloonState = BalloonHoldable.BalloonStates.Normal;
					targetBalloon.maxDistanceFromOwner = float.MaxValue;
					targetBalloon.rigidbodyInstance.isKinematic = true;
					targetBalloon.gameObject.GetComponent<BalloonDynamics>().stringLength = 512f;
					targetBalloon.gameObject.GetComponent<BalloonDynamics>().stringStrength = 512f;
					targetBalloon.gameObject.GetComponent<BalloonDynamics>().enableDynamics = false;
					if (targetBalloon != null)
					{
						if ((Movement.isLeftGrappling || Movement.isRightGrappling) && !targetBalloon.lineRenderer.enabled)
						{
							targetBalloon.currentState = TransferrableObject.PositionState.InLeftHand;
						}
						if (Movement.isLeftGrappling)
						{
							targetBalloon.transform.position = Movement.leftgrapplePoint;
							targetBalloon.transform.LookAt(GorillaTagger.Instance.leftHandTransform.position);
							return;
						}
						targetBalloon.transform.position = Movement.rightgrapplePoint;
						targetBalloon.transform.LookAt(GorillaTagger.Instance.rightHandTransform.position);
						targetBalloon.transform.Rotate(Vector3.left, 90f, Space.Self);
						return;
					}
				}
				else
				{
					BalloonHoldable targetBalloon2 = Movement.GetTargetBalloon();
					BalloonHoldable.BalloonStates balloonState = targetBalloon2.balloonState;
					if (balloonState != BalloonHoldable.BalloonStates.Pop && balloonState != BalloonHoldable.BalloonStates.Waiting && balloonState != BalloonHoldable.BalloonStates.Refilling && balloonState != BalloonHoldable.BalloonStates.Returning)
					{
						targetBalloon2.balloonState = BalloonHoldable.BalloonStates.Normal;
					}
					targetBalloon2.rigidbodyInstance.isKinematic = false;
					targetBalloon2.gameObject.GetComponent<BalloonDynamics>().stringLength = 0.5f;
					targetBalloon2.gameObject.GetComponent<BalloonDynamics>().stringStrength = 0.9f;
					targetBalloon2.gameObject.GetComponent<BalloonDynamics>().enableDynamics = true;
					if (targetBalloon2 != null)
					{
						targetBalloon2.currentState = TransferrableObject.PositionState.Dropped;
					}
				}
			}
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x00032124 File Offset: 0x00030324
		public static bool IsOverlapping(Collider collider, Vector3 center, float radius)
		{
			Vector3 vector = collider.ClosestPoint(center);
			bool flag = vector == center;
			bool flag2 = (vector - center).sqrMagnitude <= radius * radius;
			return flag || flag2;
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0003215C File Offset: 0x0003035C
		public static bool IsOverlapping(Collider colliderA, Collider colliderB, float radius)
		{
			Vector3 vector = colliderB.ClosestPoint(colliderA.transform.position);
			Vector3 vector2 = colliderA.ClosestPoint(colliderB.transform.position);
			bool flag = vector2 == vector;
			bool flag2 = (vector2 - vector).sqrMagnitude <= radius * radius;
			return flag || flag2;
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x000321B0 File Offset: 0x000303B0
		public static void PortalGun()
		{
			if (Movement.portalGun == null)
			{
				Movement.portalGun = AssetUtilities.LoadObject<GameObject>("PortalGun");
				Movement.portalGun.transform.SetParent(VRRig.LocalRig.rightHandTransform.parent, false);
				AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Mods/Movement/PortalGun/portalgun_powerup.ogg", "Audio/Mods/Movement/PortalGun/portalgun_powerup.ogg", delegate(AudioClip clip)
				{
					Main.Play2DAudio(clip, (float)Main.buttonClickVolume / 10f);
				});
			}
			if (Movement.portalGun)
			{
				Transform transform = Movement.portalGun.transform.Find("PortalGun/Ray");
				RaycastHit raycastHit;
				Physics.Raycast(transform.position, transform.forward, out raycastHit, 512f, GTPlayer.Instance.locomotionEnabledLayers);
				if (Movement.crosshair == null)
				{
					Movement.crosshair = GameObject.CreatePrimitive(PrimitiveType.Sphere);
					Movement.crosshair.transform.localScale = new Vector3(0.025f, 0.025f, 0.025f);
					Movement.crosshair.GetComponent<Renderer>().material.color = Color.white;
					Object.Destroy(Movement.crosshair.GetComponent<Collider>());
				}
				if (Movement.crosshair)
				{
					Movement.crosshair.transform.position = ((raycastHit.point == Vector3.zero) ? (transform.transform.position + transform.transform.forward * 20f) : raycastHit.point);
				}
				if (Main.rightTrigger > 0.5f && Time.time > Movement.portalDelay)
				{
					GameObject gameObject = Movement.flipped ? Movement.bluePortal : Movement.orangePortal;
					if (gameObject && (Vector3.Distance(raycastHit.point, gameObject.transform.position) < 1f || raycastHit.point == Vector3.zero))
					{
						AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Mods/Movement/PortalGun/portal_invalid.ogg", "Audio/Mods/Movement/PortalGun/portal_invalid.ogg", delegate(AudioClip clip)
						{
							Main.Play2DAudio(clip, (float)Main.buttonClickVolume / 10f);
						});
						Movement.portalDelay = Time.time + 0.5f;
						return;
					}
					AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Mods/Movement/PortalGun/portalgun_blue.ogg", "Audio/Mods/Movement/PortalGun/portalgun_blue.ogg", delegate(AudioClip clip)
					{
						Main.Play2DAudio(clip, (float)Main.buttonClickVolume / 10f);
					});
					GameObject gameObject2;
					if (Movement.flipped)
					{
						if (Movement.orangePortal == null)
						{
							Movement.orangePortal = Movement.GetPortal(true);
						}
						gameObject2 = Movement.orangePortal;
					}
					else
					{
						if (Movement.bluePortal == null)
						{
							Movement.bluePortal = Movement.GetPortal(false);
						}
						gameObject2 = Movement.bluePortal;
					}
					gameObject2.transform.position = raycastHit.point + raycastHit.normal * 0.075f;
					gameObject2.transform.rotation = Quaternion.LookRotation(raycastHit.normal, Vector3.up) * Quaternion.Euler(90f, 0f, 0f);
					CoroutineManager.instance.StartCoroutine(Movement.AnimatePortalScale(gameObject2, 0.3f));
					Movement.portalDelay = Time.time + 0.5f;
				}
				if (Main.rightGrab && Time.time > Movement.flipDelay)
				{
					Movement.flipped = !Movement.flipped;
					Color32 c = Movement.flipped ? new Color32(byte.MaxValue, 150, 0, 1) : new Color32(0, 183, byte.MaxValue, 1);
					Movement.portalGun.transform.Find("PortalGun/Light").GetComponent<Renderer>().material.color = c;
					Movement.portalGun.transform.Find("PortalGun/Light/Tube").GetComponent<Renderer>().material.color = c;
					AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Mods/Movement/PortalGun/portalgun_fizzle.ogg", "Audio/Mods/Movement/PortalGun/portalgun_fizzle.ogg", delegate(AudioClip clip)
					{
						Main.Play2DAudio(clip, (float)Main.buttonClickVolume / 10f);
					});
					Movement.flipDelay = Time.time + 0.5f;
				}
				if (Movement.bluePortal && Movement.orangePortal)
				{
					GameObject gameObject3 = Movement.bluePortal.transform.Find("Rim/View").gameObject;
					GameObject gameObject4 = Movement.orangePortal.transform.Find("Rim/View").gameObject;
					if (!gameObject3.activeSelf)
					{
						gameObject3.SetActive(true);
						Movement.bluePortal.transform.Find("Rim/Static").gameObject.SetActive(false);
						if (Buttons.GetIndex("High Quality Portals").enabled)
						{
							Movement.UpdateCameraRes(Movement.bluePortal.transform.Find("Rim/Camera/Eye").GetComponent<Camera>());
						}
					}
					if (!gameObject4.activeSelf)
					{
						gameObject4.SetActive(true);
						Movement.orangePortal.transform.Find("Rim/Static").gameObject.SetActive(false);
						if (Buttons.GetIndex("High Quality Portals").enabled)
						{
							Movement.UpdateCameraRes(Movement.orangePortal.transform.Find("Rim/Camera/Eye").GetComponent<Camera>());
						}
					}
					if (gameObject3.activeSelf && gameObject4.activeSelf && !Movement.playedOpen)
					{
						string str = Movement.flipped ? "portal_open1.ogg" : "portal_open2.ogg";
						AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Mods/Movement/PortalGun/" + str, "Audio/Mods/Movement/PortalGun/" + str, delegate(AudioClip clip)
						{
							Main.Play2DAudio(clip, (float)Main.buttonClickVolume / 10f);
						});
						PortalTrigger orAddComponent = gameObject3.GetOrAddComponent<PortalTrigger>();
						PortalTrigger orAddComponent2 = gameObject4.GetOrAddComponent<PortalTrigger>();
						orAddComponent.destination = Movement.orangePortal;
						orAddComponent2.destination = Movement.bluePortal;
						Movement.playedOpen = true;
					}
				}
				if (Main.rightPrimary && (Movement.bluePortal || Movement.orangePortal))
				{
					AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Mods/Movement/PortalGun/portal_close.ogg", "Audio/Mods/Movement/PortalGun/portal_close.ogg", delegate(AudioClip clip)
					{
						Main.Play2DAudio(clip, (float)Main.buttonClickVolume / 10f);
					});
					Object.Destroy(Movement.bluePortal);
					Object.Destroy(Movement.orangePortal);
					Movement.playedOpen = false;
				}
			}
			if (Movement.bluePortal && Movement.orangePortal)
			{
				bool flag = false;
				GameObject[] array = new GameObject[]
				{
					Movement.bluePortal,
					Movement.orangePortal
				};
				for (int i = 0; i < array.Length; i++)
				{
					if (Vector3.Distance(array[i].transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 0.6f)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					if (!Movement.inPortal)
					{
						AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Mods/Movement/PortalGun/portal_enter1.ogg", "Audio/Mods/Movement/PortalGun/portal_enter1.ogg", delegate(AudioClip clip)
						{
							Main.Play2DAudio(clip, (float)Main.buttonClickVolume / 10f);
						});
					}
				}
				else if (Movement.inPortal)
				{
					AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Mods/Movement/PortalGun/portal_exit1.ogg", "Audio/Mods/Movement/PortalGun/portal_exit1.ogg", delegate(AudioClip clip)
					{
						Main.Play2DAudio(clip, (float)Main.buttonClickVolume / 10f);
					});
				}
				Movement.inPortal = flag;
				GTPlayer.Instance.leftHand.isHolding = false;
				array = new GameObject[]
				{
					Movement.bluePortal,
					Movement.orangePortal
				};
				for (int i = 0; i < array.Length; i++)
				{
					if (Movement.IsOverlapping(array[i].transform.Find("Rim/View").GetComponent<Collider>(), ControllerUtilities.GetTrueLeftHand().Item1, 0.1f))
					{
						GTPlayer.Instance.leftHand.isHolding = true;
						break;
					}
				}
				GTPlayer.Instance.rightHand.isHolding = false;
				array = new GameObject[]
				{
					Movement.bluePortal,
					Movement.orangePortal
				};
				for (int i = 0; i < array.Length; i++)
				{
					if (Movement.IsOverlapping(array[i].transform.Find("Rim/View").GetComponent<Collider>(), ControllerUtilities.GetTrueRightHand().Item1, 0.1f))
					{
						GTPlayer.Instance.rightHand.isHolding = true;
						break;
					}
				}
				GorillaTagger.Instance.bodyCollider.enabled = true;
				array = new GameObject[]
				{
					Movement.bluePortal,
					Movement.orangePortal
				};
				for (int i = 0; i < array.Length; i++)
				{
					if (Movement.IsOverlapping(array[i].transform.Find("Rim/View").GetComponent<Collider>(), GTPlayer.Instance.bodyCollider.transform.position, 0.05f))
					{
						GTPlayer.Instance.bodyCollider.enabled = false;
						return;
					}
				}
			}
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x00032A3F File Offset: 0x00030C3F
		public static GameObject GetPortal(bool orange)
		{
			return AssetUtilities.LoadObject<GameObject>(orange ? "OrangePortal" : "BluePortal").transform.Find("Portal").gameObject;
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x00032A69 File Offset: 0x00030C69
		public static IEnumerator TeleportPortal(GameObject portal)
		{
			Movement.<TeleportPortal>d__122 <TeleportPortal>d__ = new Movement.<TeleportPortal>d__122(0);
			<TeleportPortal>d__.portal = portal;
			return <TeleportPortal>d__;
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x00032A78 File Offset: 0x00030C78
		public static IEnumerator TeleportObject(GameObject obj, GameObject portal)
		{
			Movement.<TeleportObject>d__123 <TeleportObject>d__ = new Movement.<TeleportObject>d__123(0);
			<TeleportObject>d__.obj = obj;
			<TeleportObject>d__.portal = portal;
			return <TeleportObject>d__;
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00032A8E File Offset: 0x00030C8E
		public static IEnumerator AnimatePortalScale(GameObject portal, float duration)
		{
			Movement.<AnimatePortalScale>d__124 <AnimatePortalScale>d__ = new Movement.<AnimatePortalScale>d__124(0);
			<AnimatePortalScale>d__.portal = portal;
			<AnimatePortalScale>d__.duration = duration;
			return <AnimatePortalScale>d__;
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x00032AA4 File Offset: 0x00030CA4
		public static void UpdateCameraRes(Camera cam)
		{
			cam.targetTexture.width = cam.targetTexture.width * 5;
			cam.targetTexture.height = cam.targetTexture.height * 5;
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x00032AD6 File Offset: 0x00030CD6
		public static void DisablePortalGun()
		{
			Object.Destroy(Movement.portalGun);
			Object.Destroy(Movement.bluePortal);
			Object.Destroy(Movement.orangePortal);
			Object.Destroy(Movement.crosshair);
			Movement.playedOpen = false;
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x00032B08 File Offset: 0x00030D08
		public static void UpAndDown()
		{
			if (Main.rightTrigger > 0.5f || Main.rightGrab)
			{
				Movement.ZeroGravity();
			}
			if (Main.rightTrigger > 0.5f)
			{
				GorillaTagger.Instance.rigidbody.linearVelocity += Vector3.up * (Time.deltaTime * Movement.FlySpeed * 3f);
			}
			if (Main.rightGrab)
			{
				GorillaTagger.Instance.rigidbody.linearVelocity += Vector3.up * (Time.deltaTime * Movement.FlySpeed * -3f);
			}
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x00032BAC File Offset: 0x00030DAC
		public static void LeftAndRight()
		{
			if (Main.rightTrigger > 0.5f || Main.rightGrab)
			{
				Movement.ZeroGravity();
			}
			if (Main.rightTrigger > 0.5f)
			{
				GorillaTagger.Instance.rigidbody.linearVelocity += GorillaTagger.Instance.bodyCollider.transform.right * (Time.deltaTime * Movement.FlySpeed * -3f);
			}
			if (Main.rightGrab)
			{
				GorillaTagger.Instance.rigidbody.linearVelocity += GorillaTagger.Instance.bodyCollider.transform.right * (Time.deltaTime * Movement.FlySpeed * 3f);
			}
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x00032C6C File Offset: 0x00030E6C
		public static void ForwardsAndBackwards()
		{
			if (Main.rightTrigger > 0.5f || Main.rightGrab)
			{
				Movement.ZeroGravity();
			}
			if (Main.rightTrigger > 0.5f)
			{
				GorillaTagger.Instance.rigidbody.linearVelocity += GorillaTagger.Instance.bodyCollider.transform.forward * (Time.deltaTime * Movement.FlySpeed * 3f);
			}
			if (Main.rightGrab)
			{
				GorillaTagger.Instance.rigidbody.linearVelocity += GorillaTagger.Instance.bodyCollider.transform.forward * (Time.deltaTime * Movement.FlySpeed * -3f);
			}
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00032D2C File Offset: 0x00030F2C
		public static void AutoWalk()
		{
			Vector2 leftJoystick = Main.leftJoystick;
			float num = 0.45f;
			float num2 = 9f;
			if (Main.leftJoystickClick)
			{
				num2 *= 1.5f;
			}
			if (Mathf.Abs(leftJoystick.y) > 0.05f || Mathf.Abs(leftJoystick.x) > 0.05f)
			{
				GorillaTagger.Instance.leftHandTransform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.forward * (Mathf.Sin(Time.time * num2) * (leftJoystick.y * num)) + GorillaTagger.Instance.bodyCollider.transform.right * (Mathf.Sin(Time.time * num2) * (leftJoystick.x * num) - 0.2f) + new Vector3(0f, -0.3f + Mathf.Cos(Time.time * num2) * 0.2f, 0f);
				GorillaTagger.Instance.rightHandTransform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.forward * (-Mathf.Sin(Time.time * num2) * (leftJoystick.y * num)) + GorillaTagger.Instance.bodyCollider.transform.right * (-Mathf.Sin(Time.time * num2) * (leftJoystick.x * num) + 0.2f) + new Vector3(0f, -0.3f + Mathf.Cos(Time.time * num2) * -0.2f, 0f);
			}
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x00032EFC File Offset: 0x000310FC
		public static void AutoFunnyRun()
		{
			if (Main.rightGrab)
			{
				if (Main.bothHands)
				{
					float num = (float)Time.frameCount;
					GorillaTagger.Instance.rightHandTransform.position = GorillaTagger.Instance.headCollider.transform.position + GorillaTagger.Instance.headCollider.transform.forward * MathF.Cos(num) / 10f + new Vector3(0f, -0.5f - MathF.Sin(num) / 7f, 0f) + GorillaTagger.Instance.headCollider.transform.right * -0.05f;
					GorillaTagger.Instance.leftHandTransform.position = GorillaTagger.Instance.headCollider.transform.position + GorillaTagger.Instance.headCollider.transform.forward * MathF.Cos(num + 180f) / 10f + new Vector3(0f, -0.5f - MathF.Sin(num + 180f) / 7f, 0f) + GorillaTagger.Instance.headCollider.transform.right * 0.05f;
					return;
				}
				float x = (float)Time.frameCount;
				GorillaTagger.Instance.rightHandTransform.position = GorillaTagger.Instance.headCollider.transform.position + GorillaTagger.Instance.headCollider.transform.forward * MathF.Cos(x) / 10f + new Vector3(0f, -0.5f - MathF.Sin(x) / 7f, 0f);
			}
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x000330E4 File Offset: 0x000312E4
		public static void AutoPinchClimb()
		{
			if (Main.rightGrab)
			{
				float x = (float)Time.frameCount / 3f;
				GorillaTagger.Instance.rightHandTransform.position = GorillaTagger.Instance.headCollider.transform.position + GorillaTagger.Instance.headCollider.transform.right * (0.4f + MathF.Cos(x) * 0.4f) + GorillaTagger.Instance.headCollider.transform.up * (MathF.Sin(x) * 0.6f) + GorillaTagger.Instance.headCollider.transform.forward * 0.75f;
				GorillaTagger.Instance.leftHandTransform.position = GorillaTagger.Instance.headCollider.transform.position + GorillaTagger.Instance.headCollider.transform.right * -(0.4f + MathF.Cos(x) * 0.4f) + GorillaTagger.Instance.headCollider.transform.up * (MathF.Sin(x) * 0.6f) + GorillaTagger.Instance.headCollider.transform.forward * 0.75f;
			}
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0003324C File Offset: 0x0003144C
		public static void AutoElevatorClimb()
		{
			if (Main.rightGrab)
			{
				float x = (float)Time.frameCount / 3f;
				GorillaTagger.Instance.rightHandTransform.position = GorillaTagger.Instance.headCollider.transform.position + GorillaTagger.Instance.headCollider.transform.right * (0.4f + MathF.Cos(x) * 0.4f) + GorillaTagger.Instance.headCollider.transform.up * (MathF.Sin(x) * 0.6f) + GorillaTagger.Instance.headCollider.transform.forward * 0.75f;
			}
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x00033310 File Offset: 0x00031510
		public static Vector3[] GetAllTreeBranchPositions()
		{
			if (Movement.posArchive != null)
			{
				return Movement.posArchive.ToArray();
			}
			Movement.posArchive = new List<Vector3>();
			Vector3[] array = new Vector3[]
			{
				new Vector3(-2.383f, 3.784f, 0.738f),
				new Vector3(1.55f, 5.559f, -1.56f),
				new Vector3(-2.225f, 7.214f, 0.063f),
				new Vector3(1.365f, 6.62f, 0.82f),
				new Vector3(0.405f, 8.865f, -2.759f),
				new Vector3(-2.227f, 9.763f, 2.071f),
				new Vector3(2.421f, 10.91f, 1.313f),
				new Vector3(1.618f, 13.169f, -1.216f),
				new Vector3(2.175f, 12.959f, -0.229f),
				new Vector3(1.855f, 13.837f, 1.215f),
				new Vector3(-0.265f, 14.953f, 2.935f),
				new Vector3(-2.049f, 14.962f, -1.708f),
				new Vector3(-1.249f, 18.93f, -1.62f)
			};
			string[] array2 = new string[]
			{
				"Environment Objects/LocalObjects_Prefab/Forest/Terrain/SmallTrees/Group1",
				"Environment Objects/LocalObjects_Prefab/Forest/Terrain/SmallTrees/Group2"
			};
			for (int i = 0; i < array2.Length; i++)
			{
				GameObject @object = Main.GetObject(array2[i]);
				for (int j = 0; j < @object.transform.childCount; j++)
				{
					GameObject gameObject = @object.transform.GetChild(j).gameObject;
					Vector3 localScale = gameObject.transform.localScale;
					gameObject.transform.localScale *= 5f;
					foreach (Vector3 position in array)
					{
						Movement.posArchive.Add(gameObject.transform.TransformPoint(position));
					}
					gameObject.transform.localScale = localScale;
				}
			}
			return Movement.posArchive.ToArray();
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x00033588 File Offset: 0x00031788
		public static void AutoBranch()
		{
			bool flag = false;
			float num = 5f;
			float t = 0.3f;
			if (Main.rightGrab)
			{
				float num2 = float.MaxValue;
				Vector3 vector = Vector3.zero;
				Vector3 position = GorillaTagger.Instance.bodyCollider.transform.position;
				foreach (Vector3 vector2 in Movement.GetAllTreeBranchPositions())
				{
					float num3 = Vector3.Distance(position, vector2);
					float num4 = Vector3.Dot(vector2 - position, GorillaTagger.Instance.bodyCollider.transform.right);
					if (num3 < num2 && num4 > 0f)
					{
						num2 = num3;
						vector = vector2;
					}
				}
				if (num2 < num)
				{
					flag = true;
					Movement.rightPos = Vector3.Lerp(Movement.rightPos, vector, t);
				}
				else
				{
					Movement.rightPos = Vector3.Lerp(Movement.rightPos, GorillaTagger.Instance.rightHandTransform.position, t);
				}
				GorillaTagger.Instance.rightHandTransform.position = Movement.rightPos;
				Vector3 rhs = vector;
				num2 = float.MaxValue;
				vector = Vector3.zero;
				position = GorillaTagger.Instance.bodyCollider.transform.position;
				foreach (Vector3 vector3 in Movement.GetAllTreeBranchPositions())
				{
					float num5 = Vector3.Distance(position, vector3);
					float num6 = Vector3.Dot(vector3 - position, GorillaTagger.Instance.bodyCollider.transform.right);
					if (num5 < num2 && vector3 != rhs && num6 < 0f)
					{
						num2 = num5;
						vector = vector3;
					}
				}
				if (num2 < num)
				{
					flag = true;
					Movement.leftPos = Vector3.Lerp(Movement.leftPos, vector, t);
				}
				else
				{
					Movement.leftPos = Vector3.Lerp(Movement.leftPos, GorillaTagger.Instance.leftHandTransform.position, t);
				}
				GorillaTagger.Instance.leftHandTransform.position = Movement.leftPos;
			}
			else
			{
				Movement.leftPos = GorillaTagger.Instance.leftHandTransform.position;
				Movement.rightPos = GorillaTagger.Instance.rightHandTransform.position;
			}
			if (flag)
			{
				GorillaTagger.Instance.rigidbody.linearVelocity = GTPlayer.Instance.headCollider.transform.forward * 10f;
			}
			if (flag)
			{
				if (!Movement.lastOnBranch)
				{
					Movement.UpdateClipColliders(false);
				}
			}
			else if (Movement.lastOnBranch)
			{
				Movement.UpdateClipColliders(true);
			}
			Movement.lastOnBranch = flag;
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x000337ED File Offset: 0x000319ED
		public static void ForceTagFreeze()
		{
			GTPlayer.Instance.disableMovement = true;
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x000337FA File Offset: 0x000319FA
		public static void NoTagFreeze()
		{
			GTPlayer.Instance.disableMovement = false;
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x00033808 File Offset: 0x00031A08
		public static void FeatherFalling()
		{
			Rigidbody rigidbody = GorillaTagger.Instance.rigidbody;
			if (rigidbody.linearVelocity.magnitude > 0.1f || !GorillaTagger.Instance.IsGrounded(0.2f))
			{
				Vector3 a = rigidbody.linearVelocity * 4f;
				rigidbody.linearVelocity -= a * Time.fixedDeltaTime;
				if (GorillaTagger.Instance.IsGrounded(0.15f) && rigidbody.linearVelocity.y < 0f)
				{
					rigidbody.linearVelocity = new Vector3(rigidbody.linearVelocity.x, Mathf.Max(rigidbody.linearVelocity.y, -2f), rigidbody.linearVelocity.z);
				}
			}
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x000338CF File Offset: 0x00031ACF
		public static void LowGravity()
		{
			GorillaTagger.Instance.rigidbody.AddForce(Vector3.up * 6.66f, ForceMode.Acceleration);
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x000338F0 File Offset: 0x00031AF0
		public static void ZeroGravity()
		{
			GorillaTagger.Instance.rigidbody.AddForce(-Physics.gravity, ForceMode.Acceleration);
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x0003390C File Offset: 0x00031B0C
		public static void HighGravity()
		{
			GorillaTagger.Instance.rigidbody.AddForce(Vector3.down * 7.77f, ForceMode.Acceleration);
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x00033930 File Offset: 0x00031B30
		public static void ReverseGravity()
		{
			GTPlayer.Instance.SetGravityOverride(GTPlayer.Instance, delegate(GTPlayer p)
			{
				p.AddForce(-Physics.gravity, ForceMode.Acceleration);
			});
			Quaternion quaternion = Quaternion.Euler(180f, 0f, 0f);
			GTPlayerTransform.ApplyRotationOverride(quaternion, Time.frameCount);
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0003398C File Offset: 0x00031B8C
		public static void UnflipCharacter()
		{
			GTPlayer.Instance.UnsetGravityOverride(GTPlayer.Instance);
			Quaternion identity = Quaternion.identity;
			GTPlayerTransform.ApplyRotationOverride(identity, Time.frameCount);
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x000339BC File Offset: 0x00031BBC
		public static void Rewind()
		{
			if (Main.rightTrigger > 0.5f)
			{
				if (Movement.playerPositions.Count > 0)
				{
					List<object[]> list = Movement.playerPositions;
					object[] array = list[list.Count - 1];
					Main.TeleportPlayer((Vector3)array[0], false);
					GorillaTagger.Instance.leftHandTransform.position = (Vector3)array[1];
					GorillaTagger.Instance.leftHandTransform.rotation = (Quaternion)array[2];
					GorillaTagger.Instance.rightHandTransform.position = (Vector3)array[3];
					GorillaTagger.Instance.rightHandTransform.rotation = (Quaternion)array[4];
					GorillaTagger.Instance.rigidbody.linearVelocity = (Vector3)array[5] * -1f;
					Movement.playerPositions.RemoveAt(Movement.playerPositions.Count - 1);
					return;
				}
			}
			else
			{
				Movement.playerPositions.Add(new object[]
				{
					GorillaTagger.Instance.bodyCollider.transform.position,
					GorillaTagger.Instance.leftHandTransform.position,
					GorillaTagger.Instance.leftHandTransform.rotation,
					GorillaTagger.Instance.rightHandTransform.position,
					GorillaTagger.Instance.rightHandTransform.rotation,
					GorillaTagger.Instance.rigidbody.linearVelocity
				});
				if (Movement.playerPositions.Count > 8640)
				{
					Movement.playerPositions.RemoveAt(0);
				}
			}
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x00033B58 File Offset: 0x00031D58
		public static void ClearRewind()
		{
			Movement.playerPositions.Clear();
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x00033B64 File Offset: 0x00031D64
		public static void ApplyMacroPlaybackRange(int index)
		{
			Movement.macroPlaybackRange = Movement.MacroPlaybackRangeAmounts[index];
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x00033B74 File Offset: 0x00031D74
		public static string FormatMacroName(string input)
		{
			if (string.IsNullOrEmpty(input))
			{
				return input;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (char c in input)
			{
				stringBuilder.Append(char.IsLetterOrDigit(c) ? c : '-');
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x00033BC8 File Offset: 0x00031DC8
		public static void LoadMacros()
		{
			Movement.macros.Clear();
			foreach (string text in Directory.GetFiles("SeralythReborn/Macros"))
			{
				if (text.EndsWith(".json"))
				{
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
					Movement.Macro value = Movement.Macro.LoadJSON(File.ReadAllText(text));
					Movement.macros[fileNameWithoutExtension] = value;
				}
			}
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit Macros";
			buttonInfo.method = delegate()
			{
				Buttons.CurrentCategoryName = "Movement Mods";
			};
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the movement mods.";
			list.Add(buttonInfo);
			List<ButtonInfo> list2 = list;
			int num = 0;
			foreach (KeyValuePair<string, Movement.Macro> keyValuePair in Movement.macros)
			{
				Movement.Macro macro = keyValuePair.Value;
				string macroName = keyValuePair.Key;
				list2.Add(new ButtonInfo
				{
					buttonText = "Macro" + macroName,
					overlapText = macro.name,
					enabled = macro.enabled,
					enableMethod = delegate()
					{
						Movement.ToggleMacro(macroName, true);
					},
					method = delegate()
					{
						Movement.ExecuteMacroButton(macro);
					},
					disableMethod = delegate()
					{
						Movement.ToggleMacro(macroName, false);
					},
					toolTip = "Toggles on and off the " + macro.name + " macro."
				});
				num++;
			}
			List<ButtonInfo> list3 = list2;
			ButtonInfo[] array = new ButtonInfo[5];
			int num2 = 0;
			ButtonInfo buttonInfo2 = new ButtonInfo();
			buttonInfo2.buttonText = "Record <color=grey>[</color><color=green>LT</color><color=grey>]</color>";
			Action method;
			if ((method = Movement.<>O.<0>__RecordMacro) == null)
			{
				method = (Movement.<>O.<0>__RecordMacro = new Action(Movement.RecordMacro));
			}
			buttonInfo2.method = method;
			buttonInfo2.toolTip = "Record your macros with your <color=green>left trigger</color>.";
			array[num2] = buttonInfo2;
			int num3 = 1;
			ButtonInfo buttonInfo3 = new ButtonInfo();
			buttonInfo3.buttonText = "Open Macros Folder";
			Action method2;
			if ((method2 = Movement.<>O.<1>__OpenMacrosFolder) == null)
			{
				method2 = (Movement.<>O.<1>__OpenMacrosFolder = new Action(Movement.OpenMacrosFolder));
			}
			buttonInfo3.method = method2;
			buttonInfo3.isTogglable = false;
			buttonInfo3.toolTip = "Opens the folder in which your plugins are located.";
			array[num3] = buttonInfo3;
			int num4 = 2;
			ButtonInfo buttonInfo4 = new ButtonInfo();
			buttonInfo4.buttonText = "Reload Macros";
			Action method3;
			if ((method3 = Movement.<>O.<2>__LoadMacros) == null)
			{
				method3 = (Movement.<>O.<2>__LoadMacros = new Action(Movement.LoadMacros));
			}
			buttonInfo4.method = method3;
			buttonInfo4.isTogglable = false;
			buttonInfo4.toolTip = "Reloads your macros.";
			array[num4] = buttonInfo4;
			int num5 = 3;
			ButtonInfo buttonInfo5 = new ButtonInfo();
			buttonInfo5.buttonText = "Enable All Macros";
			buttonInfo5.method = delegate()
			{
				foreach (KeyValuePair<string, Movement.Macro> keyValuePair2 in Movement.macros)
				{
					string key = keyValuePair2.Key;
					keyValuePair2.Value.enabled = true;
					Movement.ToggleMacro(key, true);
				}
				Movement.LoadMacros();
			};
			buttonInfo5.isTogglable = false;
			buttonInfo5.toolTip = "Enables all macros.";
			array[num5] = buttonInfo5;
			int num6 = 4;
			ButtonInfo buttonInfo6 = new ButtonInfo();
			buttonInfo6.buttonText = "Disable All Macro";
			buttonInfo6.method = delegate()
			{
				foreach (KeyValuePair<string, Movement.Macro> keyValuePair2 in Movement.macros)
				{
					string key = keyValuePair2.Key;
					keyValuePair2.Value.enabled = false;
					Movement.ToggleMacro(key, false);
				}
				Movement.StopMacro();
				Movement.LoadMacros();
			};
			buttonInfo6.isTogglable = false;
			buttonInfo6.toolTip = "Disables all macros.";
			array[num6] = buttonInfo6;
			list3.AddRange(array);
			Buttons.buttons[Buttons.GetCategory("Macros")] = list2.ToArray();
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x00033F14 File Offset: 0x00032114
		public static void OpenMacrosFolder()
		{
			Process.Start(FileUtilities.GetGamePath() + "/SeralythReborn/Macros");
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x00033F2C File Offset: 0x0003212C
		public static void ToggleMacro(string macroName, bool enabled)
		{
			string path = "SeralythReborn/Macros/" + macroName + ".json";
			if (!File.Exists(path))
			{
				return;
			}
			Movement.Macro macro = Movement.macros[macroName];
			macro.enabled = enabled;
			File.WriteAllText(path, macro.DumpJSON());
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x00033F74 File Offset: 0x00032174
		public static void RecordMacro()
		{
			if (Main.leftTrigger > 0.5f)
			{
				if (!Movement.recordingMacro)
				{
					Movement.recordingData.Clear();
					Movement.recordingMacro = true;
					NotificationManager.SendNotification("<color=grey>[</color><color=green>RECORDING</color><color=grey>]</color> Started recording...", -1, true);
				}
				ControllerInputPoller.instance.leftControllerIndexFloat = 0f;
				if (Movement.recordingMacro && Time.time > Movement.positionDelay)
				{
					Movement.positionDelay = Time.time + 0.05f;
					Movement.recordingData.Add(Movement.PlayerPosition.CurrentPosition());
				}
				if (Movement.recordingMacro && Movement.recordingData.Count > 0)
				{
					Movement.VisualizePlayerPosition(Movement.recordingData[0], Color.green, 0.15f, 2000L);
					return;
				}
			}
			else if (Movement.recordingMacro)
			{
				Movement.recordingMacro = false;
				NotificationManager.SendNotification("<color=grey>[</color><color=green>RECORDING</color><color=grey>]</color> Stopped recording.", -1, true);
				Movement.FinalizeRecording();
			}
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x0003404C File Offset: 0x0003224C
		public static void FinalizeRecording()
		{
			List<Movement.PlayerPosition> savedRecordingData = Movement.recordingData;
			Action <>9__1;
			Main.Prompt("Would you like to save your macro?", delegate
			{
				string message = "Please name your macro:";
				Action accept;
				if ((accept = <>9__1) == null)
				{
					accept = (<>9__1 = delegate()
					{
						string text = Main.keyboardInput;
						if (text.IsNullOrEmpty())
						{
							text = string.Format("Macro #{0}", Movement.macros.Count + 1);
						}
						Movement.Macro macro = new Movement.Macro
						{
							name = text,
							positions = savedRecordingData,
							enabled = true,
							macroStepDuration = 0.05f
						};
						File.WriteAllText(Path.Combine("SeralythReborn", "Macros", Movement.FormatMacroName(text) + ".json"), macro.DumpJSON());
						Movement.LoadMacros();
					});
				}
				Main.PromptText(message, accept, null, "Done", "Cancel");
			}, null, "Yes", "No");
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x0003408B File Offset: 0x0003228B
		public static IEnumerator PlayMacro(Movement.Macro macro, int startFromPosition = 0)
		{
			Movement.<PlayMacro>d__170 <PlayMacro>d__ = new Movement.<PlayMacro>d__170(0);
			<PlayMacro>d__.macro = macro;
			<PlayMacro>d__.startFromPosition = startFromPosition;
			return <PlayMacro>d__;
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x000340A1 File Offset: 0x000322A1
		public static void StopMacro()
		{
			if (Movement.activeMacro != null)
			{
				CoroutineManager.instance.StopCoroutine(Movement.activeMacro);
				Movement.activeMacro = null;
			}
			NotificationManager.information.Remove("Macro Time");
			NotificationManager.information.Remove("Macro Name");
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x000340E0 File Offset: 0x000322E0
		public static void VisualizePlayerPosition(Movement.PlayerPosition position, Color color, float alpha = 0.15f, long indexIdOffset = 0L)
		{
			Visuals.Visualize(PrimitiveType.Cube, position.position, Quaternion.LookRotation(position.velocity), new Vector3(0.1f, 0.1f, 0.25f), color, new long?(-39228393L + indexIdOffset), alpha, 0f);
			Visuals.Visualize(PrimitiveType.Cube, position.position + position.velocity.normalized * 0.125f, Quaternion.LookRotation(position.velocity), new Vector3(0.15f, 0.15f, 0.05f), color, new long?(-48492012L + indexIdOffset), alpha, 0f);
			Visuals.Visualize(PrimitiveType.Sphere, position.leftHand.Item1, Quaternion.identity, new Vector3(0.15f, 0.15f, 0.15f), color, new long?(-58692092L + indexIdOffset), alpha, 0f);
			Visuals.Visualize(PrimitiveType.Sphere, position.rightHand.Item1, Quaternion.identity, new Vector3(0.15f, 0.15f, 0.15f), color, new long?(-65843922L + indexIdOffset), alpha, 0f);
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x00034204 File Offset: 0x00032404
		public static void ExecuteMacroButton(Movement.Macro macro)
		{
			Movement.didMacro = (Movement.midpointMacros && (Movement.didMacro ? (Main.rightTrigger >= 0.5f) : (Movement.activeMacro != null)));
			if (Main.rightTrigger < 0.5f || Movement.activeMacro != null || Movement.didMacro)
			{
				return;
			}
			int num = 0;
			if (Movement.midpointMacros)
			{
				num = Enumerable.FirstOrDefault(Enumerable.OrderBy(Enumerable.Select(macro.positions, (Movement.PlayerPosition position, int index) => new
				{
					position = position,
					index = index,
					distance = Vector3.Distance(GorillaTagger.Instance.bodyCollider.transform.position, position.position)
				}), x => x.distance)).index;
			}
			Movement.PlayerPosition playerPosition = macro.positions[num];
			if (Movement.frameStepper)
			{
				if (Main.rightTriggerPressed && !Movement.frameStepperNotified)
				{
					NotificationManager.SendNotification("<color=grey>[</color><color=green>MACRO</color><color=grey>]</color> Frame Stepper is on. Hit the A button to progress instead.", -1, true);
					Movement.frameStepperNotified = true;
				}
				if (!Movement.frameCompleted && Main.rightPrimary)
				{
					Movement.frameCompleted = true;
				}
				if (!Movement.frameCompleted)
				{
					Movement.VisualizePlayerPosition(playerPosition, Color.white, 0.05f, 0L);
					return;
				}
				Movement.frameCompleted = false;
			}
			bool flag = !Movement.directionBased || (GorillaTagger.Instance.rigidbody.linearVelocity.magnitude > 2f && Vector3.Angle(playerPosition.velocity.normalized, GorillaTagger.Instance.rigidbody.linearVelocity.normalized) < 70f);
			Movement.VisualizePlayerPosition(playerPosition, flag ? Main.buttonColors[1].GetCurrentColor(0f) : Color.white, flag ? 0.15f : 0.05f, 0L);
			if (flag)
			{
				Visuals.Visualize(PrimitiveType.Sphere, playerPosition.position, Quaternion.identity, new Vector3(1f, 1f, 1f), Main.buttonColors[1].GetCurrentColor(0f), new long?(-1L), 0.05f, 0f);
				if (Vector3.Distance(GorillaTagger.Instance.bodyCollider.transform.position, playerPosition.position) < 1f)
				{
					Movement.activeMacro = CoroutineManager.instance.StartCoroutine(Movement.PlayMacro(macro, num));
				}
				return;
			}
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x0003443B File Offset: 0x0003263B
		public static void ApplyWallWalkStrength(int index)
		{
			Movement.wallWalkStrength = Movement.WallWalkStrengthAmounts[index];
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x0003444C File Offset: 0x0003264C
		public static void WallWalk()
		{
			if (GTPlayer.Instance.IsHandTouching(true) || GTPlayer.Instance.IsHandTouching(false))
			{
				RaycastHit lastHitInfoHand = GTPlayer.Instance.lastHitInfoHand;
				Movement.walkPos = lastHitInfoHand.point;
				Movement.walkNormal = lastHitInfoHand.normal;
			}
			bool flag = Movement.bothWallWalk ? (Main.leftGrab || Main.rightGrab) : (Movement.leftWallWalk ? Main.leftGrab : Main.rightGrab);
			if (Movement.walkPos != Vector3.zero && flag)
			{
				GorillaTagger.Instance.rigidbody.AddForce(Movement.walkNormal * -Movement.wallWalkStrength, ForceMode.Acceleration);
				Movement.ZeroGravity();
			}
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x000344FC File Offset: 0x000326FC
		public static void LegitimateWallWalk()
		{
			float maxDistance = 0.2f;
			float d = -2f;
			if (Main.leftGrab && (Movement.leftWallWalk || Main.bothHands))
			{
				RaycastHit lastHitInfoHand = GTPlayer.Instance.lastHitInfoHand;
				RaycastHit raycastHit;
				if (Physics.Raycast(ControllerUtilities.GetTrueLeftHand().Item1, -lastHitInfoHand.normal, out raycastHit, maxDistance, GTPlayer.Instance.locomotionEnabledLayers))
				{
					GorillaTagger.Instance.rigidbody.AddForce(raycastHit.normal * d, ForceMode.Acceleration);
				}
			}
			if (Main.rightGrab && (!Movement.leftWallWalk || Main.bothHands))
			{
				RaycastHit lastHitInfoHand2 = GTPlayer.Instance.lastHitInfoHand;
				RaycastHit raycastHit2;
				if (Physics.Raycast(ControllerUtilities.GetTrueRightHand().Item1, -lastHitInfoHand2.normal, out raycastHit2, maxDistance, GTPlayer.Instance.locomotionEnabledLayers))
				{
					GorillaTagger.Instance.rigidbody.AddForce(raycastHit2.normal * d, ForceMode.Acceleration);
				}
			}
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x000345F0 File Offset: 0x000327F0
		public static void SpiderWalk()
		{
			if (GTPlayer.Instance.IsHandTouching(true) || GTPlayer.Instance.IsHandTouching(false))
			{
				RaycastHit lastHitInfoHand = GTPlayer.Instance.lastHitInfoHand;
				Vector3 normalized = lastHitInfoHand.normal.normalized;
				Movement.tappedRot = Quaternion.LookRotation(Vector3.Cross(Vector3.right, normalized), normalized);
			}
			float t = 1f - Mathf.Exp(-5f * Time.deltaTime);
			Movement.spiderRot = Quaternion.Slerp(Movement.spiderRot, Movement.tappedRot, t);
			GTPlayerTransform.ApplyRotationOverride(Movement.spiderRot, Time.frameCount);
			GTPlayer.Instance.SetGravityOverride(GTPlayer.Instance, delegate(GTPlayer p)
			{
				p.AddForce(Movement.spiderRot * Physics.gravity, ForceMode.Acceleration);
			});
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x000346B1 File Offset: 0x000328B1
		public static void TeleportToRandom()
		{
			Main.closePosition = Vector3.zero;
			Main.TeleportPlayer(RigUtilities.GetRandomVRRig(false).transform.position, false);
			GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x000346E7 File Offset: 0x000328E7
		public static void TeleportToPlayer(NetPlayer plr)
		{
			Main.TeleportPlayer(RigUtilities.GetVRRigFromPlayer(plr).headMesh.transform.position, false);
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x00034704 File Offset: 0x00032904
		public static void ExitTeleportToMap()
		{
			Buttons.CurrentCategoryName = "Movement Mods";
			Main.pageNumber = Movement.rememberPageNumber;
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x0003471C File Offset: 0x0003291C
		public static void EnterTeleportToMap()
		{
			Movement.rememberPageNumber = Main.pageNumber;
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit Teleport to Map";
			Action method;
			if ((method = Movement.<>O.<3>__ExitTeleportToMap) == null)
			{
				method = (Movement.<>O.<3>__ExitTeleportToMap = new Action(Movement.ExitTeleportToMap));
			}
			buttonInfo.method = method;
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the movement mods.";
			list.Add(buttonInfo);
			List<ButtonInfo> list2 = list;
			using (Dictionary<string, GTZone>.Enumerator enumerator = Movement.mapData.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, GTZone> entry = enumerator.Current;
					list2.Add(new ButtonInfo
					{
						buttonText = "TeleportMap" + list2.Count.ToString(),
						overlapText = entry.Key,
						method = delegate()
						{
							Movement.TeleportToMap(entry.Value);
						},
						isTogglable = false,
						toolTip = "Teleports you to the " + entry.Key + " map."
					});
				}
			}
			Buttons.buttons[Buttons.GetCategory("Temporary Category")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Temporary Category";
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00034864 File Offset: 0x00032A64
		public static void TeleportToMap(GTZone zone)
		{
			GorillaNetworkJoinTrigger gorillaNetworkJoinTrigger = Enumerable.FirstOrDefault<GorillaNetworkJoinTrigger>(PhotonNetworkController.Instance.allJoinTriggers, (GorillaNetworkJoinTrigger t) => t.zone == zone);
			ZoneManagement.SetActiveZone(zone);
			if (gorillaNetworkJoinTrigger != null)
			{
				gorillaNetworkJoinTrigger.OnBoxTriggered();
			}
			Main.TeleportPlayer((gorillaNetworkJoinTrigger != null) ? gorillaNetworkJoinTrigger.transform.position : VRRig.LocalRig.transform.position, false);
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x000348D8 File Offset: 0x00032AD8
		public static void TeleportGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true) && !Movement.previousTeleportTrigger)
				{
					Main.closePosition = Vector3.zero;
					Main.TeleportPlayer(item.transform.position + Vector3.up, false);
					GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
				}
				Movement.previousTeleportTrigger = Main.GetGunInput(true);
			}
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00034954 File Offset: 0x00032B54
		public static void Airstrike()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true) && !Movement.previousTeleportTrigger)
				{
					GorillaTagger.Instance.rigidbody.linearVelocity = new Vector3(0f, -20f, 0f);
					Main.TeleportPlayer(item.transform.position + new Vector3(0f, 30f, 0f), false);
					GorillaTagger.Instance.rigidbody.linearVelocity = new Vector3(0f, -20f, 0f);
				}
				Movement.previousTeleportTrigger = Main.GetGunInput(true);
			}
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00034A0C File Offset: 0x00032C0C
		public static void Checkpoint()
		{
			if (Main.rightGrab)
			{
				if (Movement.CheckPoint == null)
				{
					Movement.CheckPoint = GameObject.CreatePrimitive(PrimitiveType.Sphere);
					Object.Destroy(Movement.CheckPoint.GetComponent<SphereCollider>());
					Movement.CheckPoint.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
				}
				Movement.CheckPoint.transform.position = GorillaTagger.Instance.rightHandTransform.position;
			}
			if (Movement.CheckPoint != null)
			{
				if (Main.rightPrimary)
				{
					Movement.CheckPoint.GetComponent<Renderer>().material.color = Main.backgroundColor.GetColor(0);
					Main.TeleportPlayer(Movement.CheckPoint.transform.position, false);
					GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
					return;
				}
				Movement.CheckPoint.GetComponent<Renderer>().material.color = Main.buttonColors[0].GetColor(0);
			}
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00034B06 File Offset: 0x00032D06
		public static void DisableCheckpoint()
		{
			if (Movement.CheckPoint != null)
			{
				Object.Destroy(Movement.CheckPoint);
				Movement.CheckPoint = null;
			}
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x00034B28 File Offset: 0x00032D28
		public static void AdvancedCheckpoints()
		{
			if (Main.rightGrab)
			{
				bool flag = false;
				using (IEnumerator<GameObject> enumerator = Enumerable.Where<GameObject>(Movement.checkpoints, (GameObject checkpoint) => Vector3.Distance(GorillaTagger.Instance.rightHandTransform.position, checkpoint.transform.position) < 0.2f).GetEnumerator())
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
					gameObject2.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
					gameObject2.transform.position = GorillaTagger.Instance.rightHandTransform.position;
					gameObject2.GetComponent<Renderer>().material.shader = Shader.Find("GUI/Text Shader");
					gameObject2.GetComponent<Renderer>().material.color = Main.backgroundColor.GetCurrentColor(0f);
					TextMeshPro textMeshPro = new GameObject("Label")
					{
						transform = 
						{
							parent = gameObject2.transform,
							localPosition = Vector3.zero
						}
					}.AddComponent<TextMeshPro>();
					Renderer component = textMeshPro.GetComponent<Renderer>();
					component.GetComponent<Renderer>().material.shader = Shader.Find("GUI/Text Shader");
					textMeshPro.fontSize = 1.2f;
					textMeshPro.SafeSetFont(Main.activeFont);
					textMeshPro.SafeSetFontStyle(Main.activeFontStyle);
					textMeshPro.alignment = TextAlignmentOptions.Center;
					textMeshPro.Chams();
					textMeshPro.color = Color.white;
					textMeshPro.text = (Movement.checkpoints.Count + 1).ToString();
					component.material.renderQueue = gameObject2.GetComponent<Renderer>().material.renderQueue + 2;
					Movement.checkpoints.Add(gameObject2);
				}
			}
			if (Main.rightTrigger > 0.5f)
			{
				foreach (GameObject gameObject3 in Enumerable.Where<GameObject>(Enumerable.ToList<GameObject>(Movement.checkpoints), (GameObject checkpoint) => Vector3.Distance(GorillaTagger.Instance.rightHandTransform.position, checkpoint.transform.position) < 0.2f))
				{
					Movement.checkpoints.Remove(gameObject3);
					Object.Destroy(gameObject3);
				}
			}
			if (Main.rightPrimary)
			{
				Main.TeleportPlayer(Movement.checkpoints[Movement.selectedCheckpoint].transform.position, false);
			}
			foreach (GameObject gameObject4 in Movement.checkpoints)
			{
				gameObject4.GetComponent<Renderer>().material.color = Main.backgroundColor.GetCurrentColor(0f);
				GameObject gameObject5 = gameObject4.transform.Find("Label").gameObject;
				gameObject5.transform.LookAt(Camera.main.transform.position);
				gameObject5.transform.Rotate(0f, 180f, 0f);
			}
			if (Mathf.Abs(Main.rightJoystick.y) > 0.5f && Time.time > Movement.selectedCheckpointDelay)
			{
				Movement.selectedCheckpointDelay = Time.time + 0.2f;
				Movement.selectedCheckpoint += ((Main.rightJoystick.y > 0f) ? 1 : -1);
				if (Movement.selectedCheckpoint < 0)
				{
					Movement.selectedCheckpoint = Movement.checkpoints.Count - 1;
				}
			}
			if (Movement.selectedCheckpoint < 0 && Movement.checkpoints.Count > 0)
			{
				Movement.selectedCheckpoint = 0;
			}
			if (Movement.selectedCheckpoint > Movement.checkpoints.Count - 1)
			{
				Movement.selectedCheckpoint = 0;
			}
			Visuals.GetLabel("CheckpointLabel", false, (Movement.selectedCheckpoint + 1).ToString(), Color.white);
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00034F1C File Offset: 0x0003311C
		public static void DisableAdvancedCheckpoints()
		{
			Movement.selectedCheckpoint = 0;
			foreach (GameObject obj in Movement.checkpoints)
			{
				Object.Destroy(obj);
			}
			Movement.checkpoints.Clear();
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00034F7C File Offset: 0x0003317C
		public static void Bomb()
		{
			if (Main.rightGrab)
			{
				if (Movement.BombObject == null)
				{
					Movement.BombObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
					Object.Destroy(Movement.BombObject.GetComponent<SphereCollider>());
					Movement.BombObject.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
				}
				Movement.BombObject.transform.position = GorillaTagger.Instance.rightHandTransform.position;
			}
			if (Movement.BombObject != null)
			{
				if (Main.rightPrimary)
				{
					Vector3 a = GorillaTagger.Instance.bodyCollider.transform.position - Movement.BombObject.transform.position;
					a.Normalize();
					GorillaTagger.Instance.rigidbody.linearVelocity += 25f * a;
					Object.Destroy(Movement.BombObject);
					Movement.BombObject = null;
					return;
				}
				Movement.BombObject.GetComponent<Renderer>().material.color = Main.buttonColors[0].GetColor(0);
			}
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00035096 File Offset: 0x00033296
		public static void DisableBomb()
		{
			if (Movement.BombObject != null)
			{
				Object.Destroy(Movement.BombObject);
				Movement.BombObject = null;
			}
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x000350B8 File Offset: 0x000332B8
		public static void EnderPearl()
		{
			if (Main.rightGrab || Main.leftGrab)
			{
				if (Movement.pearl == null)
				{
					Movement.pearl = GameObject.CreatePrimitive(PrimitiveType.Cube);
					Object.Destroy(Movement.pearl.GetComponent<Collider>());
					Movement.pearl.transform.localScale = new Vector3(0.1f, 0.1f, 0.01f);
					if (Movement.pearlmat == null)
					{
						Movement.pearlmat = new Material(Shader.Find("Universal Render Pipeline/Unlit"))
						{
							color = Color.white
						};
						if (Movement.pearltxt == null)
						{
							Movement.pearltxt = AssetUtilities.LoadTextureFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Images/Mods/Movement/pearl.png", "Images/Mods/Movement/pearl.png");
							Movement.pearltxt.filterMode = FilterMode.Point;
							Movement.pearltxt.wrapMode = TextureWrapMode.Clamp;
						}
						Movement.pearlmat.mainTexture = Movement.pearltxt;
						Movement.pearlmat.SetFloat("_Surface", 1f);
						Movement.pearlmat.SetFloat("_Blend", 0f);
						Movement.pearlmat.SetFloat("_SrcBlend", 5f);
						Movement.pearlmat.SetFloat("_DstBlend", 10f);
						Movement.pearlmat.SetFloat("_ZWrite", 0f);
						Movement.pearlmat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
						Movement.pearlmat.renderQueue = 3000;
					}
					Movement.pearl.GetComponent<Renderer>().material = Movement.pearlmat;
				}
				if (Movement.pearl.GetComponent<Rigidbody>() != null)
				{
					Object.Destroy(Movement.pearl.GetComponent<Rigidbody>());
				}
				Movement.isrighthandedpearl = Main.rightGrab;
				Movement.pearl.transform.position = (Main.rightGrab ? GorillaTagger.Instance.rightHandTransform.position : GorillaTagger.Instance.leftHandTransform.position);
			}
			else if (Movement.pearl != null)
			{
				if (Movement.pearl.GetComponent<Rigidbody>() == null)
				{
					(Movement.pearl.AddComponent(typeof(Rigidbody)) as Rigidbody).linearVelocity = (Movement.isrighthandedpearl ? GTPlayer.Instance.RightHand.velocityTracker.GetAverageVelocity(true, 0f, false) : GTPlayer.Instance.LeftHand.velocityTracker.GetAverageVelocity(true, 0f, false));
				}
				RaycastHit raycastHit;
				Physics.Raycast(Movement.pearl.transform.position, Movement.pearl.GetComponent<Rigidbody>().linearVelocity, out raycastHit, 0.25f, GTPlayer.Instance.locomotionEnabledLayers);
				if (raycastHit.collider != null)
				{
					Main.TeleportPlayer(Movement.pearl.transform.position, false);
					if (NetworkSystem.Instance.InRoom)
					{
						GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.All, new object[]
						{
							84,
							true,
							999999f
						});
					}
					else
					{
						VRRig.LocalRig.PlayHandTapLocal(84, true, 999999f);
					}
					Main.RPCProtection();
					Object.Destroy(Movement.pearl);
				}
			}
			if (Movement.pearl != null)
			{
				Movement.pearl.transform.LookAt(GorillaTagger.Instance.headCollider.transform.position);
				Rigidbody component = Movement.pearl.GetComponent<Rigidbody>();
				if (component == null)
				{
					return;
				}
				component.AddForce(Vector3.up * (Time.deltaTime * (6.66f / Time.deltaTime)), ForceMode.Acceleration);
			}
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x0003543B File Offset: 0x0003363B
		public static void DestroyEnderPearl()
		{
			if (Movement.pearl != null)
			{
				Object.Destroy(Movement.pearl);
			}
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00035454 File Offset: 0x00033654
		public static void SpeedBoost()
		{
			float num = Movement.jspeed;
			float num2 = Movement.jmulti;
			if (Buttons.GetIndex("Factored Speed Boost").enabled)
			{
				num = num / 6.5f * GTPlayer.Instance.maxJumpSpeed;
				num2 = num2 / 1.1f * GTPlayer.Instance.jumpMultiplier;
			}
			if (!Buttons.GetIndex("Disable Max Speed Modification").enabled)
			{
				GTPlayer.Instance.maxJumpSpeed = num;
			}
			GTPlayer.Instance.jumpMultiplier = num2;
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x000354CB File Offset: 0x000336CB
		public static void FunMove()
		{
			GorillaTagger.Instance.rigidbody.linearVelocity += GorillaTagger.Instance.rigidbody.linearVelocity * Time.deltaTime;
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x00035500 File Offset: 0x00033700
		public static void DynamicSpeedBoost()
		{
			bool isTagged = VRRig.LocalRig.IsTagged();
			VRRig vrrig = Enumerable.FirstOrDefault<VRRig>(Enumerable.OrderBy<VRRig, float>(Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, delegate(VRRig rig)
			{
				if (!(rig != null) || rig.isLocal)
				{
					return false;
				}
				if (!isTagged)
				{
					return rig.IsTagged();
				}
				return !rig.IsTagged();
			}), (VRRig rig) => Vector3.Distance(rig.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)));
			float num = (vrrig == null) ? float.MaxValue : Vector3.Distance(GorillaTagger.Instance.bodyCollider.transform.position, vrrig.transform.position);
			if (num < 15f)
			{
				float num2 = Movement.jspeed;
				float num3 = Movement.jmulti;
				if (Buttons.GetIndex("Factored Speed Boost").enabled)
				{
					num2 = num2 / 6.5f * GTPlayer.Instance.maxJumpSpeed;
					num3 = num3 / 1.1f * GTPlayer.Instance.jumpMultiplier;
				}
				num2 = Mathf.Lerp(GTPlayer.Instance.maxJumpSpeed, num2, Mathf.Clamp(num, 1f, 15f) / 15f);
				num3 = Mathf.Lerp(GTPlayer.Instance.jumpMultiplier, num3, Mathf.Clamp(num, 1f, 15f) / 15f);
				if (!Buttons.GetIndex("Disable Max Speed Modification").enabled)
				{
					GTPlayer.Instance.maxJumpSpeed = num2;
				}
				GTPlayer.Instance.jumpMultiplier = num3;
			}
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00035661 File Offset: 0x00033861
		public static void AlwaysMaxVelocity()
		{
			if (Buttons.GetIndex("Uncap Max Velocity").enabled)
			{
				Main.Toggle("Uncap Max Velocity", false, false);
				return;
			}
			GTPlayer.Instance.jumpMultiplier = 99999f;
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x00035690 File Offset: 0x00033890
		public static void DisableVelocityCap()
		{
			Movement.playspace = Enumerable.FirstOrDefault<Playspace>(Main.GetAllType<Playspace>(5f));
			Movement.playspace.enabled = false;
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x000356B4 File Offset: 0x000338B4
		public static void UpdateClipColliders(bool enabled)
		{
			MeshCollider[] array = Resources.FindObjectsOfTypeAll<MeshCollider>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].enabled = enabled;
			}
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x000356E0 File Offset: 0x000338E0
		public static void Noclip()
		{
			if (Buttons.GetIndex("Grip Noclip").enabled ? Main.rightGrab : (Main.rightTrigger > 0.5f || Buttons.GetIndex("Constant Noclip").enabled))
			{
				if (!Movement.noclip)
				{
					Movement.noclip = true;
					Movement.UpdateClipColliders(false);
					return;
				}
			}
			else if (Movement.noclip)
			{
				Movement.noclip = false;
				Movement.UpdateClipColliders(true);
			}
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x0003574C File Offset: 0x0003394C
		public static void RemoveForestColliders()
		{
			Transform transform = Main.GetObject("Environment Objects/LocalObjects_Prefab/ForestToHoverboard/TurnOnInForestAndHoverboard/ForestDome_CollisionOnly").transform;
			if (transform == null)
			{
				return;
			}
			for (int i = 2; i < 4; i++)
			{
				GameObject gameObject = transform.transform.GetChild(i).gameObject;
				gameObject.SetActive(false);
				Movement.forestColliders.Add(gameObject);
			}
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x000357A4 File Offset: 0x000339A4
		public static void RestoreForestColliders()
		{
			foreach (GameObject gameObject in Movement.forestColliders)
			{
				gameObject.SetActive(true);
			}
			Movement.forestColliders.Clear();
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00035800 File Offset: 0x00033A00
		public static void Invisible()
		{
			bool rightSecondary = Main.rightSecondary;
			if (Buttons.GetIndex("Non-Togglable Invisible").enabled)
			{
				Movement.invisMonke = rightSecondary;
			}
			if (Movement.invisMonke)
			{
				VRRig.LocalRig.enabled = false;
				VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position - Vector3.up * 99999f;
			}
			if (rightSecondary && !Movement.lastHit2)
			{
				Movement.invisMonke = !Movement.invisMonke;
				if (Movement.invisMonke)
				{
					Movement.wasDisabledAlready = VRRig.LocalRig.enabled;
				}
				else
				{
					VRRig.LocalRig.enabled = Movement.wasDisabledAlready;
				}
			}
			Movement.lastHit2 = rightSecondary;
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x000358B8 File Offset: 0x00033AB8
		public static void Ghost()
		{
			bool rightPrimary = Main.rightPrimary;
			if (Buttons.GetIndex("Non-Togglable Ghost").enabled)
			{
				Movement.ghostMonke = rightPrimary;
			}
			VRRig.LocalRig.enabled = !Movement.ghostMonke;
			if (rightPrimary && !Movement.lastHit)
			{
				Movement.ghostMonke = !Movement.ghostMonke;
			}
			Movement.lastHit = rightPrimary;
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x00035911 File Offset: 0x00033B11
		public static void EnableRig()
		{
			VRRig.LocalRig.enabled = true;
			Main.ghostException = false;
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x00035924 File Offset: 0x00033B24
		public static void RigGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(null).Item2;
				if (Main.GetGunInput(true))
				{
					VRRig.LocalRig.enabled = false;
					VRRig.LocalRig.transform.position = item.transform.position + new Vector3(0f, 1f, 0f);
					return;
				}
				VRRig.LocalRig.enabled = true;
			}
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x000359A0 File Offset: 0x00033BA0
		public static void GrabRig()
		{
			if (Main.rightGrab)
			{
				VRRig.LocalRig.enabled = false;
				VRRig.LocalRig.transform.position = GorillaTagger.Instance.rightHandTransform.position;
				VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
				return;
			}
			VRRig.LocalRig.enabled = true;
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x00035A08 File Offset: 0x00033C08
		public static void EnableSpazRig()
		{
			Main.ghostException = true;
			Movement.offsetLH = VRRig.LocalRig.leftHand.trackingPositionOffset;
			Movement.offsetRH = VRRig.LocalRig.rightHand.trackingPositionOffset;
			Movement.offsetH = VRRig.LocalRig.head.trackingPositionOffset;
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x00035A58 File Offset: 0x00033C58
		public static void SpazRig()
		{
			if (Main.rightPrimary)
			{
				float range = 0.1f;
				Main.ghostException = true;
				VRRig.LocalRig.leftHand.trackingPositionOffset = Movement.offsetLH + RandomUtilities.RandomVector3(range);
				VRRig.LocalRig.rightHand.trackingPositionOffset = Movement.offsetRH + RandomUtilities.RandomVector3(range);
				VRRig.LocalRig.head.trackingPositionOffset = Movement.offsetH + RandomUtilities.RandomVector3(range);
				return;
			}
			Main.ghostException = false;
			VRRig.LocalRig.leftHand.trackingPositionOffset = Movement.offsetLH;
			VRRig.LocalRig.rightHand.trackingPositionOffset = Movement.offsetRH;
			VRRig.LocalRig.head.trackingPositionOffset = Movement.offsetH;
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x00035B18 File Offset: 0x00033D18
		public static void DisableSpazRig()
		{
			Main.ghostException = false;
			VRRig.LocalRig.leftHand.trackingPositionOffset = Movement.offsetLH;
			VRRig.LocalRig.rightHand.trackingPositionOffset = Movement.offsetRH;
			VRRig.LocalRig.head.trackingPositionOffset = Movement.offsetH;
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x00035B68 File Offset: 0x00033D68
		public static void SpazHands()
		{
			if (Main.rightPrimary)
			{
				VRRig.LocalRig.enabled = false;
				VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
				VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
				VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;
				VRRig.LocalRig.leftHand.rigTarget.transform.rotation = RandomUtilities.RandomQuaternion(360f);
				VRRig.LocalRig.rightHand.rigTarget.transform.rotation = RandomUtilities.RandomQuaternion(360f);
				VRRig.LocalRig.leftHand.rigTarget.transform.position = GorillaTagger.Instance.leftHandTransform.position + VRRig.LocalRig.leftHand.rigTarget.transform.forward * 3f;
				VRRig.LocalRig.rightHand.rigTarget.transform.position = GorillaTagger.Instance.rightHandTransform.position + VRRig.LocalRig.rightHand.rigTarget.transform.forward * 3f;
				return;
			}
			VRRig.LocalRig.enabled = true;
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x00035D08 File Offset: 0x00033F08
		public static void SpazRealHands()
		{
			if (Main.rightPrimary)
			{
				GTPlayer.Instance.GetControllerTransform(true).rotation = RandomUtilities.RandomQuaternion(360f);
				GTPlayer.Instance.GetControllerTransform(true).position = GorillaTagger.Instance.leftHandTransform.position + GTPlayer.Instance.GetControllerTransform(true).forward * 3f;
				GTPlayer.Instance.GetControllerTransform(false).rotation = RandomUtilities.RandomQuaternion(360f);
				GTPlayer.Instance.GetControllerTransform(false).position = GorillaTagger.Instance.rightHandTransform.position + GTPlayer.Instance.GetControllerTransform(false).forward * 3f;
				return;
			}
			VRRig.LocalRig.enabled = true;
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00035DDC File Offset: 0x00033FDC
		public static void FreezeRigLimbs()
		{
			VRRig.LocalRig.enabled = false;
			VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
			VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x00035E54 File Offset: 0x00034054
		public static void FixRigHandRotation()
		{
			VRRig.LocalRig.leftHand.rigTarget.transform.rotation *= Quaternion.Euler(VRRig.LocalRig.leftHand.trackingRotationOffset);
			VRRig.LocalRig.rightHand.rigTarget.transform.rotation *= Quaternion.Euler(VRRig.LocalRig.rightHand.trackingRotationOffset);
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00035ED4 File Offset: 0x000340D4
		public static void FreezeRigBody()
		{
			VRRig.LocalRig.enabled = false;
			ValueTuple<Vector3, Quaternion, Vector3, Vector3, Vector3> trueLeftHand = ControllerUtilities.GetTrueLeftHand();
			Vector3 item = trueLeftHand.Item1;
			Quaternion item2 = trueLeftHand.Item2;
			ValueTuple<Vector3, Quaternion, Vector3, Vector3, Vector3> trueRightHand = ControllerUtilities.GetTrueRightHand();
			Vector3 item3 = trueRightHand.Item1;
			Quaternion item4 = trueRightHand.Item2;
			VRRig.LocalRig.leftHand.rigTarget.transform.position = item;
			VRRig.LocalRig.rightHand.rigTarget.transform.position = item3;
			VRRig.LocalRig.leftHand.rigTarget.transform.rotation = item2;
			VRRig.LocalRig.rightHand.rigTarget.transform.rotation = item4;
			Movement.FixRigHandRotation();
			VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00035FAC File Offset: 0x000341AC
		public static void FreezeRig()
		{
			if (Movement.startPosition == null)
			{
				Movement.startPosition = new Vector3?(VRRig.LocalRig.transform.position);
			}
			VRRig.LocalRig.enabled = true;
			VRRig.LocalRig.PostTick();
			VRRig.LocalRig.transform.position = Movement.startPosition.Value;
			VRRig.LocalRig.enabled = false;
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x00036018 File Offset: 0x00034218
		public static void ParalyzeRig()
		{
			VRRig.LocalRig.enabled = false;
			VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
			VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
			VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;
			VRRig.LocalRig.leftHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * -0.08f + GorillaTagger.Instance.bodyCollider.transform.up * 0.12f;
			VRRig.LocalRig.rightHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * 0.08f + GorillaTagger.Instance.bodyCollider.transform.up * 0.12f;
			VRRig.LocalRig.leftHand.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation * Quaternion.Euler(0f, 180f, 180f);
			VRRig.LocalRig.rightHand.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation * Quaternion.Euler(0f, 180f, 180f);
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x00036230 File Offset: 0x00034430
		public static void ChickenRig()
		{
			VRRig.LocalRig.enabled = false;
			VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
			VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
			VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.headCollider.transform.rotation;
			VRRig.LocalRig.leftHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * 0.2f + GorillaTagger.Instance.bodyCollider.transform.up * -0.2f;
			VRRig.LocalRig.rightHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * -0.2f + GorillaTagger.Instance.bodyCollider.transform.up * -0.2f;
			VRRig.LocalRig.leftHand.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
			VRRig.LocalRig.rightHand.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x00036414 File Offset: 0x00034614
		public static void AmputateRig()
		{
			VRRig.LocalRig.enabled = false;
			VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
			VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
			VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation * Quaternion.Euler(160f, 90f, 0f);
			VRRig.LocalRig.leftHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * -0.08f + GorillaTagger.Instance.bodyCollider.transform.up * 0.12f;
			VRRig.LocalRig.rightHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * 0.08f + GorillaTagger.Instance.bodyCollider.transform.up * 0.12f;
			VRRig.LocalRig.leftHand.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation * Quaternion.Euler(0f, 180f, 180f);
			VRRig.LocalRig.rightHand.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation * Quaternion.Euler(0f, 180f, 180f);
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x00036644 File Offset: 0x00034844
		public static void DecapitateRigUpdate()
		{
			VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation * Quaternion.Euler(160f, 90f, 0f);
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x00036697 File Offset: 0x00034897
		public static void SetBodyPatch(bool enabled, int mode = 0)
		{
			TorsoPatch.enabled = enabled;
			TorsoPatch.mode = mode;
			if (!enabled && Movement.recBodyRotary != null)
			{
				Object.Destroy(Movement.recBodyRotary);
			}
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x000366C0 File Offset: 0x000348C0
		public static void RecRoomBody()
		{
			Movement.SetBodyPatch(true, 3);
			if (Movement.recBodyRotary == null)
			{
				Movement.recBodyRotary = new GameObject("ii_recBodyRotary");
			}
			Movement.recBodyRotary.transform.rotation = Quaternion.Lerp(Movement.recBodyRotary.transform.rotation, Quaternion.Euler(0f, GorillaTagger.Instance.headCollider.transform.rotation.eulerAngles.y, 0f), Time.deltaTime * 6.5f);
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x00036750 File Offset: 0x00034950
		public static void FreezeBodyRotation()
		{
			Movement.SetBodyPatch(true, 3);
			if (Movement.recBodyRotary == null)
			{
				Movement.recBodyRotary = new GameObject("ii_recBodyRotary");
			}
			Movement.recBodyRotary.transform.rotation = (Main.rightGrab ? Movement.recBodyRotary.transform.rotation : Quaternion.Euler(0f, GorillaTagger.Instance.headCollider.transform.rotation.eulerAngles.y, 0f));
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x000367D8 File Offset: 0x000349D8
		public static void AutoDance()
		{
			if (Main.rightPrimary)
			{
				VRRig.LocalRig.enabled = false;
				Vector3 b = GorillaTagger.Instance.bodyCollider.transform.right * (Mathf.Cos((float)Time.frameCount / 20f) * 0.3f) + new Vector3(0f, Mathf.Abs(Mathf.Sin((float)Time.frameCount / 20f) * 0.2f), 0f);
				VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f) + b;
				VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
				VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
				VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.forward * 0.2f + VRRig.LocalRig.transform.right * -0.4f + VRRig.LocalRig.transform.up * (0.3f + Mathf.Sin((float)Time.frameCount / 20f) * 0.2f);
				VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.forward * 0.2f + VRRig.LocalRig.transform.right * 0.4f + VRRig.LocalRig.transform.up * (0.3f + Mathf.Sin((float)Time.frameCount / 20f) * -0.2f);
				VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
				VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
				Movement.FixRigHandRotation();
				return;
			}
			VRRig.LocalRig.enabled = true;
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00036A84 File Offset: 0x00034C84
		public static void AutoGriddy()
		{
			if (Main.rightPrimary)
			{
				VRRig.LocalRig.enabled = false;
				Vector3 b = VRRig.LocalRig.transform.forward * (5f * Time.deltaTime);
				VRRig.LocalRig.transform.position = VRRig.LocalRig.transform.position + b;
				VRRig.LocalRig.head.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
				VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * -0.33f + VRRig.LocalRig.transform.forward * (0.5f * Mathf.Cos((float)Time.frameCount / 10f)) + VRRig.LocalRig.transform.up * (-0.5f * Mathf.Abs(Mathf.Sin((float)Time.frameCount / 10f)));
				VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * 0.33f + VRRig.LocalRig.transform.forward * (0.5f * Mathf.Cos((float)Time.frameCount / 10f)) + VRRig.LocalRig.transform.up * (-0.5f * Mathf.Abs(Mathf.Sin((float)Time.frameCount / 10f)));
				VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
				VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
				Movement.FixRigHandRotation();
				return;
			}
			VRRig.LocalRig.enabled = true;
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x00036CCC File Offset: 0x00034ECC
		public static void AutoTPose()
		{
			if (Main.rightPrimary)
			{
				VRRig.LocalRig.enabled = false;
				VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
				VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
				VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
				VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * -1f;
				VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * 1f;
				VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
				VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
				Movement.FixRigHandRotation();
				return;
			}
			VRRig.LocalRig.enabled = true;
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00036E68 File Offset: 0x00035068
		public static void Helicopter()
		{
			if (Main.rightPrimary)
			{
				VRRig.LocalRig.enabled = false;
				VRRig.LocalRig.transform.position += new Vector3(0f, 0.05f, 0f);
				VRRig.LocalRig.transform.rotation = Quaternion.Euler(VRRig.LocalRig.transform.rotation.eulerAngles + new Vector3(0f, 10f, 0f));
				VRRig.LocalRig.head.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
				VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * -1f;
				VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * 1f;
				VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
				VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
				Movement.FixRigHandRotation();
				return;
			}
			VRRig.LocalRig.enabled = true;
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00037014 File Offset: 0x00035214
		public static void Beyblade()
		{
			if (Main.rightPrimary)
			{
				VRRig.LocalRig.enabled = false;
				VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
				VRRig.LocalRig.transform.rotation = Quaternion.Euler(VRRig.LocalRig.transform.rotation.eulerAngles + new Vector3(0f, 10f, 0f));
				VRRig.LocalRig.head.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
				VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * -1f;
				VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * 1f;
				VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
				VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
				Movement.FixRigHandRotation();
				return;
			}
			VRRig.LocalRig.enabled = true;
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x000371CC File Offset: 0x000353CC
		public static void StillBeyblade()
		{
			if (Main.rightPrimary)
			{
				if (Movement.stillBeybladeStartPos == Vector3.zero)
				{
					Movement.stillBeybladeStartPos = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
				}
				VRRig.LocalRig.enabled = false;
				VRRig.LocalRig.transform.position = Movement.stillBeybladeStartPos;
				VRRig.LocalRig.transform.rotation = Quaternion.Euler(VRRig.LocalRig.transform.rotation.eulerAngles + new Vector3(0f, 10f, 0f));
				VRRig.LocalRig.head.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
				VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * -1f;
				VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * 1f;
				VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
				VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
				Movement.FixRigHandRotation();
				return;
			}
			Movement.stillBeybladeStartPos = Vector3.zero;
			VRRig.LocalRig.enabled = true;
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x000373A8 File Offset: 0x000355A8
		public static void TorsoPatch_VRRigLateUpdate()
		{
			VRRig.LocalRig.transform.rotation *= Quaternion.Euler(0f, Time.time * 180f % 360f, 0f);
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x000373E4 File Offset: 0x000355E4
		public static void Fan()
		{
			if (Main.rightPrimary)
			{
				VRRig.LocalRig.enabled = false;
				VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
				VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
				VRRig.LocalRig.head.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
				VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + (VRRig.LocalRig.transform.up * (Mathf.Cos(Time.time * 15f) * 2f) + VRRig.LocalRig.transform.right * (Mathf.Sin(Time.time * 15f) * 2f));
				VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position - (VRRig.LocalRig.transform.up * (Mathf.Cos(Time.time * 15f) * 2f) + VRRig.LocalRig.transform.right * (Mathf.Sin(Time.time * 15f) * 2f));
				VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
				VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
				Movement.FixRigHandRotation();
				return;
			}
			VRRig.LocalRig.enabled = true;
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x000375FC File Offset: 0x000357FC
		public static void GhostAnimations()
		{
			VRRig.LocalRig.enabled = false;
			if (Movement.headPos == Vector3.zero)
			{
				Movement.headPos = GorillaTagger.Instance.headCollider.transform.position;
			}
			if (Movement.headRot == Vector3.zero)
			{
				Movement.headRot = GorillaTagger.Instance.headCollider.transform.rotation.eulerAngles;
			}
			if (Movement.handPos_L == Vector3.zero)
			{
				Movement.handPos_L = GorillaTagger.Instance.leftHandTransform.transform.position;
			}
			if (Movement.handRot_L == Vector3.zero)
			{
				Movement.handRot_L = GorillaTagger.Instance.leftHandTransform.transform.rotation.eulerAngles;
			}
			if (Movement.handPos_R == Vector3.zero)
			{
				Movement.handPos_R = GorillaTagger.Instance.rightHandTransform.transform.position;
			}
			if (Movement.handRot_R == Vector3.zero)
			{
				Movement.handRot_R = GorillaTagger.Instance.rightHandTransform.transform.rotation.eulerAngles;
			}
			float d = 0.01f;
			float maxDegreesDelta = 2f;
			float num = 0.05f;
			float num2 = 11.5f;
			if (Vector3.Distance(Movement.headPos, GorillaTagger.Instance.headCollider.transform.position) > num)
			{
				Movement.headPos += Vector3.Normalize(GorillaTagger.Instance.headCollider.transform.position - Movement.headPos) * d;
			}
			if (Quaternion.Angle(Quaternion.Euler(Movement.headRot), GorillaTagger.Instance.headCollider.transform.rotation) > num2)
			{
				Movement.headRot = Quaternion.RotateTowards(Quaternion.Euler(Movement.headRot), GorillaTagger.Instance.headCollider.transform.rotation, maxDegreesDelta).eulerAngles;
			}
			if (Vector3.Distance(Movement.handPos_L, GorillaTagger.Instance.leftHandTransform.transform.position) > num)
			{
				Movement.handPos_L += Vector3.Normalize(GorillaTagger.Instance.leftHandTransform.transform.position - Movement.handPos_L) * d;
			}
			if (Quaternion.Angle(Quaternion.Euler(Movement.handRot_L), GorillaTagger.Instance.leftHandTransform.transform.rotation) > num2)
			{
				Movement.handRot_L = Quaternion.RotateTowards(Quaternion.Euler(Movement.handRot_L), GorillaTagger.Instance.leftHandTransform.transform.rotation, maxDegreesDelta).eulerAngles;
			}
			if (Vector3.Distance(Movement.handPos_R, GorillaTagger.Instance.rightHandTransform.transform.position) > num)
			{
				Movement.handPos_R += Vector3.Normalize(GorillaTagger.Instance.rightHandTransform.transform.position - Movement.handPos_R) * d;
			}
			if (Quaternion.Angle(Quaternion.Euler(Movement.handRot_R), GorillaTagger.Instance.rightHandTransform.transform.rotation) > num2)
			{
				Movement.handRot_R = Quaternion.RotateTowards(Quaternion.Euler(Movement.handRot_R), GorillaTagger.Instance.rightHandTransform.transform.rotation, maxDegreesDelta).eulerAngles;
			}
			VRRig.LocalRig.transform.position = Movement.headPos - new Vector3(0f, 0.15f, 0f);
			VRRig.LocalRig.transform.rotation = Quaternion.Euler(new Vector3(0f, Movement.headRot.y, 0f));
			VRRig.LocalRig.head.rigTarget.transform.rotation = Quaternion.Euler(Movement.headRot);
			VRRig.LocalRig.leftHand.rigTarget.transform.position = Movement.handPos_L;
			VRRig.LocalRig.rightHand.rigTarget.transform.position = Movement.handPos_R;
			VRRig.LocalRig.leftHand.rigTarget.transform.rotation = Quaternion.Euler(Movement.handRot_L);
			VRRig.LocalRig.rightHand.rigTarget.transform.rotation = Quaternion.Euler(Movement.handRot_R);
			VRRig.LocalRig.leftIndex.calcT = Main.leftTrigger;
			VRRig.LocalRig.leftMiddle.calcT = (Main.leftGrab > false);
			VRRig.LocalRig.leftThumb.calcT = (float)((Main.leftPrimary || Main.leftSecondary) ? 1 : 0);
			VRRig.LocalRig.leftIndex.LerpFinger(1f, false);
			VRRig.LocalRig.leftMiddle.LerpFinger(1f, false);
			VRRig.LocalRig.leftThumb.LerpFinger(1f, false);
			VRRig.LocalRig.rightIndex.calcT = Main.rightTrigger;
			VRRig.LocalRig.rightMiddle.calcT = (Main.rightGrab > false);
			VRRig.LocalRig.rightThumb.calcT = (float)((Main.rightPrimary || Main.rightSecondary) ? 1 : 0);
			VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
			VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
			VRRig.LocalRig.rightThumb.LerpFinger(1f, false);
			Movement.FixRigHandRotation();
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x00037B74 File Offset: 0x00035D74
		public static void DisableGhostAnimations()
		{
			Movement.headPos = Vector3.zero;
			Movement.headRot = Vector3.zero;
			Movement.handPos_L = Vector3.zero;
			Movement.handRot_L = Vector3.zero;
			Movement.handPos_R = Vector3.zero;
			Movement.handRot_R = Vector3.zero;
			VRRig.LocalRig.enabled = true;
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x00037BC8 File Offset: 0x00035DC8
		public static void MinecraftAnimations()
		{
			VRRig.LocalRig.enabled = false;
			VRRig.LocalRig.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + new Vector3(0f, 0.15f, 0f);
			VRRig.LocalRig.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
			VRRig.LocalRig.head.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
			VRRig.LocalRig.leftHand.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
			VRRig.LocalRig.rightHand.rigTarget.transform.rotation = GorillaTagger.Instance.bodyCollider.transform.rotation;
			if (Main.rightPrimary)
			{
				VRRig.LocalRig.leftHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * -0.25f + GorillaTagger.Instance.bodyCollider.transform.up * -1f + GorillaTagger.Instance.bodyCollider.transform.forward * Mathf.Sin((float)Time.frameCount / 10f);
				VRRig.LocalRig.rightHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * 0.25f + GorillaTagger.Instance.bodyCollider.transform.up * -1f + -(GorillaTagger.Instance.bodyCollider.transform.forward * Mathf.Sin((float)Time.frameCount / 10f));
			}
			else
			{
				VRRig.LocalRig.leftHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * -0.25f + GorillaTagger.Instance.bodyCollider.transform.up * -1f;
				VRRig.LocalRig.rightHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * 0.25f + GorillaTagger.Instance.bodyCollider.transform.up * -1f;
			}
			if (Main.rightSecondary)
			{
				VRRig.LocalRig.rightHand.rigTarget.transform.position = GorillaTagger.Instance.bodyCollider.transform.position + GorillaTagger.Instance.bodyCollider.transform.right * 0.25f + Vector3.Lerp(GorillaTagger.Instance.rightHandTransform.forward, -GorillaTagger.Instance.rightHandTransform.up, 0.5f) * 2f;
				VRRig.LocalRig.rightHand.rigTarget.transform.rotation = GorillaTagger.Instance.rightHandTransform.rotation;
			}
			Movement.FixRigHandRotation();
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x00037FC7 File Offset: 0x000361C7
		public static void StareAtNearby()
		{
			VRRig.LocalRig.head.rigTarget.LookAt(RigUtilities.GetClosestVRRig().headMesh.transform.position);
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x00037FF1 File Offset: 0x000361F1
		public static void StareAtTarget()
		{
			VRRig.LocalRig.head.rigTarget.LookAt(Main.lockTarget.headMesh.transform.position);
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x0003801C File Offset: 0x0003621C
		public static void StareAtGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						if (!Movement.hasAdded)
						{
							Movement.hasAdded = true;
							Action value;
							if ((value = Movement.<>O.<4>__StareAtTarget) == null)
							{
								value = (Movement.<>O.<4>__StareAtTarget = new Action(Movement.StareAtTarget));
							}
							TorsoPatch.VRRigLateUpdate += value;
						}
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
				if (Movement.hasAdded)
				{
					Movement.hasAdded = false;
					Action value2;
					if ((value2 = Movement.<>O.<4>__StareAtTarget) == null)
					{
						value2 = (Movement.<>O.<4>__StareAtTarget = new Action(Movement.StareAtTarget));
					}
					TorsoPatch.VRRigLateUpdate -= value2;
				}
			}
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x000380E2 File Offset: 0x000362E2
		public static void StareAtAll()
		{
			SerializePatch.OverrideSerialization = delegate()
			{
				Main.MassSerialize(true, new PhotonView[]
				{
					VRRig.LocalRig.GetPhotonView()
				}, 0, 0f);
				Quaternion rotation = VRRig.LocalRig.head.rigTarget.transform.rotation;
				foreach (NetPlayer netPlayer in NetworkSystem.Instance.PlayerListOthers)
				{
					VRRig.LocalRig.head.rigTarget.transform.rotation = Quaternion.LookRotation(Vector3.Normalize(RigUtilities.GetVRRigFromPlayer(netPlayer).headMesh.transform.position));
					Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
					{
						TargetActors = new int[]
						{
							netPlayer.ActorNumber
						}
					}, 0, 0f);
				}
				Main.RPCProtection();
				VRRig.LocalRig.head.rigTarget.transform.rotation = rotation;
				return false;
			};
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x00038108 File Offset: 0x00036308
		public static void EyeContact()
		{
			foreach (VRRig vrrig in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.IsLocal(true)))
			{
				RaycastHit raycastHit;
				if (Physics.SphereCast(vrrig.headMesh.transform.position + vrrig.headMesh.transform.forward * 0.25f, 0.25f, vrrig.headMesh.transform.forward, out raycastHit, 512f, Main.NoInvisLayerMask()))
				{
					VRRig.LocalRig.head.rigTarget.LookAt(vrrig.headMesh.transform.position);
					break;
				}
			}
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x000381F4 File Offset: 0x000363F4
		public static void EnableFloatingRig()
		{
			Movement.offsetH = VRRig.LocalRig.head.trackingPositionOffset;
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x0003820C File Offset: 0x0003640C
		public static void FloatingRig()
		{
			VRRig.LocalRig.head.trackingPositionOffset = Movement.offsetH + new Vector3(0f, 0.65f + Mathf.Sin((float)Time.frameCount / 40f) * 0.2f, 0f);
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0003825E File Offset: 0x0003645E
		public static void DisableFloatingRig()
		{
			VRRig.LocalRig.head.trackingPositionOffset = Movement.offsetH;
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00038274 File Offset: 0x00036474
		public static void Bees()
		{
			VRRig.LocalRig.enabled = false;
			if (Time.time > Movement.beesDelay)
			{
				VRRig randomVRRig = RigUtilities.GetRandomVRRig(false);
				VRRig.LocalRig.transform.position = randomVRRig.transform.position + Vector3.up;
				VRRig.LocalRig.leftHand.rigTarget.transform.position = randomVRRig.transform.position;
				VRRig.LocalRig.rightHand.rigTarget.transform.position = randomVRRig.transform.position;
				Movement.beesDelay = Time.time + 0.777f;
			}
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x00038320 File Offset: 0x00036520
		public static void SizeChanger()
		{
			float num = 0.05f;
			if (!Buttons.GetIndex("Disable Size Changer Buttons").enabled)
			{
				if (Main.leftTrigger > 0.5f)
				{
					num = 0.2f;
				}
				if (Main.leftGrab)
				{
					num = 0.01f;
				}
				if (Main.rightTrigger > 0.5f)
				{
					Movement.sizeScale += num;
				}
				if (Main.rightGrab)
				{
					Movement.sizeScale -= num;
				}
				if (Main.rightPrimary)
				{
					Movement.sizeScale = 1f;
				}
			}
			if (Movement.sizeScale < 0.05f)
			{
				Movement.sizeScale = 0.05f;
			}
			VRRig.LocalRig.transform.localScale = Vector3.one * Movement.sizeScale;
			VRRig.LocalRig.NativeScale = Movement.sizeScale;
			GTPlayer.Instance.nativeScale = Movement.sizeScale;
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x000383F4 File Offset: 0x000365F4
		public static void DisableSizeChanger()
		{
			Movement.sizeScale = 1f;
			VRRig.LocalRig.transform.localScale = Vector3.one * Movement.sizeScale;
			VRRig.LocalRig.NativeScale = Movement.sizeScale;
			GTPlayer.Instance.nativeScale = Movement.sizeScale;
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x00038448 File Offset: 0x00036648
		public static void SilentRotate(bool enable, Quaternion rot)
		{
			if (enable)
			{
				if (SerializePatch.OverrideSerialization == null)
				{
					SerializePatch.OverrideSerialization = delegate()
					{
						if (!NetworkSystem.Instance.InRoom)
						{
							return true;
						}
						Quaternion rotation = VRRig.LocalRig.transform.rotation;
						VRRig.LocalRig.transform.rotation = rot;
						Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), null, 0, 0f);
						VRRig.LocalRig.transform.rotation = rotation;
						return false;
					};
					return;
				}
			}
			else if (!enable)
			{
				SerializePatch.OverrideSerialization = null;
			}
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x00038487 File Offset: 0x00036687
		public static void Rotate(Quaternion rot)
		{
			VRRig.LocalRig.transform.rotation = rot;
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x00038499 File Offset: 0x00036699
		public static void VRRigLateUpdate_Dinnerbone()
		{
			VRRig.LocalRig.transform.RotateAround(VRRig.LocalRig.bodyTransform.position, VRRig.LocalRig.bodyTransform.forward, 180f);
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x000384CD File Offset: 0x000366CD
		public static void VRRigLateUpdate_SpazBody()
		{
			Movement.Rotate(Random.rotation);
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x000384DC File Offset: 0x000366DC
		public static void VRRigLateUpdate_FakeFBT()
		{
			Movement.Rotate(Camera.main.transform.rotation);
			VRRig.LocalRig.head.MapMine(VRRig.LocalRig.lastScaleFactor, VRRig.LocalRig.playerOffsetTransform);
			VRRig.LocalRig.leftHand.MapMine(VRRig.LocalRig.lastScaleFactor, VRRig.LocalRig.playerOffsetTransform);
			VRRig.LocalRig.rightHand.MapMine(VRRig.LocalRig.lastScaleFactor, VRRig.LocalRig.playerOffsetTransform);
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x00038568 File Offset: 0x00036768
		public static void VRRigLateUpdate_Control()
		{
			if (Main.rightJoystickClick || Main.leftJoystickClick || UnityInput.GetKeyDown(Key.Enter))
			{
				Movement.vrrigJoystickRot = null;
			}
			Vector2 rightJoystick = Main.rightJoystick;
			Vector2 leftJoystick = Main.leftJoystick;
			Vector2 vector = (leftJoystick.sqrMagnitude > rightJoystick.sqrMagnitude) ? leftJoystick : rightJoystick;
			Vector2 zero = Vector2.zero;
			if (UnityInput.GetKey(Key.LeftArrow))
			{
				zero.x -= 1f;
			}
			if (UnityInput.GetKey(Key.RightArrow))
			{
				zero.x += 1f;
			}
			if (UnityInput.GetKey(Key.UpArrow))
			{
				zero.y += 1f;
			}
			if (UnityInput.GetKey(Key.DownArrow))
			{
				zero.y -= 1f;
			}
			if (zero.sqrMagnitude > 0f)
			{
				zero.Normalize();
			}
			if (zero.sqrMagnitude > vector.sqrMagnitude)
			{
				vector = zero;
			}
			if ((double)vector.sqrMagnitude > 0.0025)
			{
				if (Movement.vrrigJoystickRot == null)
				{
					Movement.vrrigJoystickRot = new Quaternion?(VRRig.LocalRig.transform.rotation);
				}
				float angle = vector.x * 200f * (float)Buttons.GetIndex("Joystick Rotation Speed").GetValue<int>() * Time.deltaTime;
				float angle2 = -vector.y * 200f * (float)Buttons.GetIndex("Joystick Rotation Speed").GetValue<int>() * Time.deltaTime;
				Quaternion quaternion = Movement.vrrigJoystickRot.Value;
				quaternion = Quaternion.AngleAxis(angle, Vector3.up) * quaternion;
				Vector3 axis = quaternion * Vector3.right;
				quaternion = Quaternion.AngleAxis(angle2, axis) * quaternion;
				quaternion.Normalize();
				Movement.vrrigJoystickRot = new Quaternion?(quaternion);
			}
			if (Movement.vrrigJoystickRot != null)
			{
				VRRig.LocalRig.transform.rotation = Movement.vrrigJoystickRot.Value;
			}
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x00038744 File Offset: 0x00036944
		public static void ControlBodyRotation()
		{
			if (Main.rightJoystickClick || Main.leftJoystickClick || UnityInput.GetKeyDown(Key.Enter))
			{
				Movement.bodyJoystickRot = null;
			}
			Vector2 rightJoystick = Main.rightJoystick;
			Vector2 leftJoystick = Main.leftJoystick;
			Vector2 vector = (leftJoystick.sqrMagnitude > rightJoystick.sqrMagnitude) ? leftJoystick : rightJoystick;
			Vector2 zero = Vector2.zero;
			if (UnityInput.GetKey(Key.LeftArrow))
			{
				zero.x -= 1f;
			}
			if (UnityInput.GetKey(Key.RightArrow))
			{
				zero.x += 1f;
			}
			if (UnityInput.GetKey(Key.UpArrow))
			{
				zero.y += 1f;
			}
			if (UnityInput.GetKey(Key.DownArrow))
			{
				zero.y -= 1f;
			}
			if (zero.sqrMagnitude > 0f)
			{
				zero.Normalize();
			}
			if (zero.sqrMagnitude > vector.sqrMagnitude)
			{
				vector = zero;
			}
			float num = 200f;
			float num2 = 200f;
			if ((double)vector.sqrMagnitude > 0.0025)
			{
				if (Movement.bodyJoystickRot == null)
				{
					Movement.bodyJoystickRot = new Quaternion?(VRRig.LocalRig.transform.rotation);
				}
				float angle = vector.x * num * (float)Buttons.GetIndex("Joystick Rotation Speed").GetValue<int>() * Time.deltaTime;
				float angle2 = -vector.y * num2 * (float)Buttons.GetIndex("Joystick Rotation Speed").GetValue<int>() * Time.deltaTime;
				Quaternion quaternion = Movement.bodyJoystickRot.Value;
				quaternion = Quaternion.AngleAxis(angle, Vector3.up) * quaternion;
				Vector3 axis = quaternion * Vector3.right;
				quaternion = Quaternion.AngleAxis(angle2, axis) * quaternion;
				quaternion.Normalize();
				Movement.bodyJoystickRot = new Quaternion?(quaternion);
			}
			if (Movement.bodyJoystickRot != null)
			{
				VRRig.LocalRig.transform.rotation = Movement.bodyJoystickRot.Value;
			}
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x00038928 File Offset: 0x00036B28
		public static void Flip()
		{
			bool enabled = Buttons.GetIndex("Silent Flip").enabled;
			if (!Movement.flipping && (Main.rightPrimary || Main.rightSecondary) && VRRig.LocalRig.enabled && GTPlayer.Instance.playerRigidBody)
			{
				Movement.flipping = true;
				Movement.flipStart = Time.time;
				Movement.flipAxis = (Main.rightPrimary ? VRRig.LocalRig.transform.right : (-VRRig.LocalRig.transform.right));
				GTPlayer instance = GTPlayer.Instance;
				Quaternion? quaternion;
				if (instance == null)
				{
					quaternion = null;
				}
				else
				{
					Rigidbody playerRigidBody = instance.playerRigidBody;
					quaternion = ((playerRigidBody != null) ? new Quaternion?(playerRigidBody.rotation) : null);
				}
				Movement.flipFrom = (quaternion ?? Quaternion.identity);
			}
			if (!Movement.flipping)
			{
				return;
			}
			float num = (Time.time - Movement.flipStart) / 1f;
			if (num >= 1f)
			{
				Movement.flipping = false;
				if (enabled)
				{
					VRRig.LocalRig.transform.rotation = Movement.flipFrom;
					return;
				}
				GTPlayerTransform.ApplyRotationOverride(Movement.flipFrom, Time.frameCount);
				return;
			}
			else
			{
				Quaternion rhs = Quaternion.AngleAxis(-360f * num, Movement.flipAxis) * Movement.flipFrom;
				if (enabled)
				{
					VRRig.LocalRig.transform.rotation = Quaternion.Euler(0f, GorillaTagger.Instance.bodyCollider.transform.eulerAngles.y, 0f) * rhs;
					return;
				}
				GTPlayerTransform.ApplyRotationOverride(rhs, Time.frameCount);
				return;
			}
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x00038AD0 File Offset: 0x00036CD0
		public static void SpiderCrawl()
		{
			GorillaTagger.Instance.headCollider.transform.rotation = Quaternion.Euler(-270f, GorillaTagger.Instance.headCollider.transform.rotation.eulerAngles.y, 0f);
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x00038B24 File Offset: 0x00036D24
		public static void UpwardsBody()
		{
			GorillaTagger.Instance.headCollider.transform.rotation = Quaternion.Euler(-180f, GorillaTagger.Instance.headCollider.transform.rotation.eulerAngles.y, GorillaTagger.Instance.headCollider.transform.rotation.eulerAngles.z);
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x00038B94 File Offset: 0x00036D94
		public static void SlipSlap()
		{
			foreach (GorillaSurfaceOverride gorillaSurfaceOverride in Main.GetAllType<GorillaSurfaceOverride>(5f))
			{
				float num = (gorillaSurfaceOverride.slidePercentageOverride > 0f) ? gorillaSurfaceOverride.slidePercentageOverride : GTPlayer.Instance.materialData[gorillaSurfaceOverride.overrideIndex].slidePercent;
				if (num > 0f)
				{
					Movement.velocityArchive[gorillaSurfaceOverride] = gorillaSurfaceOverride.extraVelMultiplier;
					gorillaSurfaceOverride.extraVelMultiplier += num;
				}
			}
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x00038C18 File Offset: 0x00036E18
		public static void DisableSlipSlap()
		{
			foreach (KeyValuePair<GorillaSurfaceOverride, float> keyValuePair in Movement.velocityArchive)
			{
				keyValuePair.Key.extraVelMultiplier = keyValuePair.Value;
			}
			Movement.velocityArchive.Clear();
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x00038C80 File Offset: 0x00036E80
		public static void StickyHands()
		{
			if (Movement.stickpart == null)
			{
				Movement.stickpart = GameObject.CreatePrimitive(PrimitiveType.Sphere);
				Main.FixStickyColliders(Movement.stickpart);
				Movement.stickpart.transform.localScale = new Vector3(0.15f, 0.15f, 0.15f);
				Movement.stickpart.GetComponent<Renderer>().enabled = false;
			}
			if (GTPlayer.Instance.IsHandTouching(true))
			{
				Movement.stickpart.transform.position = ControllerUtilities.GetTrueLeftHand().Item1;
			}
			if (GTPlayer.Instance.IsHandTouching(false))
			{
				Movement.stickpart.transform.position = ControllerUtilities.GetTrueRightHand().Item1;
			}
			if (GTPlayer.Instance.IsHandTouching(true) && GTPlayer.Instance.IsHandTouching(false))
			{
				Movement.stickpart.transform.position = Vector3.zero;
			}
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x00038D5C File Offset: 0x00036F5C
		public static void DisableStickyHands()
		{
			if (Movement.stickpart != null)
			{
				Object.Destroy(Movement.stickpart);
				Movement.stickpart = null;
			}
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x00038D7C File Offset: 0x00036F7C
		public static void ClimbyHands()
		{
			if (Movement.climb == null)
			{
				Movement.climb = new GameObject("GR");
				Movement.climb.AddComponent<GorillaClimbable>();
			}
			if (Main.leftGrab)
			{
				if (GTPlayer.Instance.IsHandTouching(true) && !Movement.leftisclimbing)
				{
					Movement.climb.transform.position = GorillaTagger.Instance.leftHandTransform.position;
					Movement.leftisclimbing = true;
					GTPlayer.Instance.BeginClimbing(Movement.climb.AddComponent<GorillaClimbable>(), Main.GetObject("Player Objects/Player VR Controller/GorillaPlayer/TurnParent/LeftHand Controller/GorillaHandClimber").GetComponent<GorillaHandClimber>(), null);
				}
			}
			else
			{
				Movement.leftisclimbing = false;
			}
			if (Main.rightGrab)
			{
				if (GTPlayer.Instance.IsHandTouching(false) && !Movement.rightisclimbing)
				{
					Movement.climb.transform.position = GorillaTagger.Instance.rightHandTransform.position;
					Movement.rightisclimbing = true;
					GTPlayer.Instance.BeginClimbing(Movement.climb.AddComponent<GorillaClimbable>(), Main.GetObject("Player Objects/Player VR Controller/GorillaPlayer/TurnParent/RightHand Controller/GorillaHandClimber").GetComponent<GorillaHandClimber>(), null);
					return;
				}
			}
			else
			{
				Movement.rightisclimbing = false;
			}
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x00038E85 File Offset: 0x00037085
		public static void DisableClimbyHands()
		{
			if (Movement.climb != null)
			{
				Object.Destroy(Movement.climb);
				Movement.climb = null;
			}
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x00038EA4 File Offset: 0x000370A4
		public static void SetHandEnabled(bool value)
		{
			GTPlayer.Instance.leftHand.isHolding = !value;
			GTPlayer.Instance.rightHand.isHolding = !value;
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x00038ECC File Offset: 0x000370CC
		public static void EnableSlideControl()
		{
			Movement.oldSlide = GTPlayer.Instance.slideControl;
			GTPlayer.Instance.slideControl = 1f;
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x00038EEC File Offset: 0x000370EC
		public static void EnableWeakSlideControl()
		{
			Movement.oldSlide = GTPlayer.Instance.slideControl;
			GTPlayer.Instance.slideControl = Movement.oldSlide * 2f;
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x00038F12 File Offset: 0x00037112
		public static void DisableSlideControl()
		{
			GTPlayer.Instance.slideControl = Movement.oldSlide;
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x00038F24 File Offset: 0x00037124
		public static void PunchMod()
		{
			int num = -1;
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal))
			{
				num++;
				Vector3 position = VRRig.LocalRig.bodyTransform.position;
				Movement.<PunchMod>g__HandlePunch|331_1(vrrig2.rightHandTransform, ref Movement.lastRight[num], position);
				Movement.<PunchMod>g__HandlePunch|331_1(vrrig2.leftHandTransform, ref Movement.lastLeft[num], position);
			}
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x00038FD0 File Offset: 0x000371D0
		public static void Telekinesis()
		{
			if (Movement.sithlord == null)
			{
				using (List<VRRig>.Enumerator enumerator = VRRigExtensions.ActiveRigs.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						VRRig vrrig = enumerator.Current;
						try
						{
							if (!vrrig.isLocal)
							{
								if (vrrig.rightIndex.calcT < 0.5f && vrrig.rightMiddle.calcT > 0.5f)
								{
									Vector3 up = vrrig.transform.Find("rig/hand.R").up;
									RaycastHit raycastHit;
									Physics.SphereCast(vrrig.rightHandTransform.position + up * 0.1f, 0.3f, up, out raycastHit, 512f, Main.NoInvisLayerMask());
									VRRig componentInParent = raycastHit.collider.GetComponentInParent<VRRig>();
									if (componentInParent && componentInParent.isLocal)
									{
										Movement.sithlord = vrrig;
										Movement.sithright = true;
										Movement.sithdist = raycastHit.distance;
									}
								}
								if (vrrig.leftIndex.calcT < 0.5f && vrrig.leftMiddle.calcT > 0.5f)
								{
									Vector3 up2 = vrrig.transform.Find("rig/hand.L").up;
									RaycastHit raycastHit2;
									Physics.SphereCast(vrrig.leftHandTransform.position + up2 * 0.1f, 0.3f, up2, out raycastHit2, 512f, Main.NoInvisLayerMask());
									VRRig componentInParent2 = raycastHit2.collider.GetComponentInParent<VRRig>();
									if (componentInParent2 && componentInParent2.isLocal)
									{
										Movement.sithlord = vrrig;
										Movement.sithright = false;
										Movement.sithdist = raycastHit2.distance;
									}
								}
							}
						}
						catch
						{
						}
					}
					return;
				}
			}
			if (Movement.sithright ? (Movement.sithlord.rightIndex.calcT < 0.5f && Movement.sithlord.rightMiddle.calcT > 0.5f) : (Movement.sithlord.leftMiddle.calcT < 0.5f && Movement.sithlord.leftMiddle.calcT > 0.5f))
			{
				Transform transform = Movement.sithright ? Movement.sithlord.rightHandTransform : Movement.sithlord.leftHandTransform;
				Vector3 a = Movement.sithright ? Movement.sithlord.transform.Find("rig/hand.R").up : Movement.sithlord.transform.Find("rig/hand.L").up;
				Main.TeleportPlayer(Vector3.Lerp(GorillaTagger.Instance.bodyCollider.transform.position, transform.position + a * Movement.sithdist, 0.1f), false);
				GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
				Movement.ZeroGravity();
				return;
			}
			Movement.sithlord = null;
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x000392E8 File Offset: 0x000374E8
		public static void SafetyBubble()
		{
			foreach (VRRig vrrig in Enumerable.OrderBy<VRRig, float>(Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => rig != null && !rig.isLocal), (VRRig rig) => Vector3.Distance(rig.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)))
			{
				if (Vector3.Distance(vrrig.transform.position, GorillaTagger.Instance.bodyCollider.transform.position) < 2f)
				{
					Vector3 vector = GorillaTagger.Instance.bodyCollider.transform.position - vrrig.transform.position;
					vector = new Vector3(vector.x, 0f, vector.z).normalized;
					Main.TeleportPlayer(GorillaTagger.Instance.bodyCollider.transform.position + vector * 2f, false);
				}
			}
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x00039414 File Offset: 0x00037614
		public static void SolidPlayers()
		{
			List<VRRig> list = new List<VRRig>();
			foreach (VRRig item in Movement.RigColliders.Keys)
			{
				if (!VRRigExtensions.ActiveRigs.Contains(item))
				{
					list.Add(item);
				}
			}
			foreach (GameObject obj in Enumerable.SelectMany<VRRig, GameObject>(list, (VRRig removeRig) => Movement.RigColliders[removeRig]))
			{
				Object.Destroy(obj);
			}
			foreach (VRRig key in list)
			{
				Movement.RigColliders.Remove(key);
			}
			list.Clear();
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal))
			{
				List<GameObject> list2;
				if (!Movement.RigColliders.TryGetValue(vrrig2, out list2))
				{
					list2 = new List<GameObject>();
					GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
					list2.Add(gameObject);
					gameObject.GetComponent<Renderer>().enabled = false;
					gameObject.transform.localScale = new Vector3(0.3f, 0.55f, 0.3f);
					for (int i = 0; i < 19; i++)
					{
						GameObject gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
						list2.Add(gameObject2);
						gameObject2.GetComponent<Renderer>().enabled = false;
						gameObject2.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
					}
					Movement.RigColliders[vrrig2] = list2;
				}
				list2[0].transform.position = vrrig2.head.rigTarget.transform.position + new Vector3(0f, -0.12f, 0f);
				list2[0].transform.rotation = vrrig2.transform.rotation;
				for (int j = 0; j < 19; j++)
				{
					GameObject gameObject3 = list2[j + 1];
					Vector3 position = vrrig2.mainSkin.bones[Visuals.bones[j * 2]].position;
					Vector3 position2 = vrrig2.mainSkin.bones[Visuals.bones[j * 2 + 1]].position;
					gameObject3.transform.position = Vector3.Lerp(position, position2, 0.5f);
					gameObject3.transform.LookAt(position2);
					gameObject3.transform.localScale = new Vector3(0.2f, 0.2f, Vector3.Distance(position, position2));
				}
			}
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x00039778 File Offset: 0x00037978
		public static void DisableSolidPlayers()
		{
			foreach (GameObject obj in Enumerable.SelectMany<List<GameObject>, GameObject>(Movement.RigColliders.Values, (List<GameObject> gameObjects) => gameObjects))
			{
				Object.Destroy(obj);
			}
			Movement.RigColliders.Clear();
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x000397F4 File Offset: 0x000379F4
		public static void ApplyPullModPower(int index)
		{
			Movement.pullPower = Movement.PullModPowers[index];
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x00039804 File Offset: 0x00037A04
		public static void ProcessPullHand(bool left)
		{
			if (left ? (!Main.leftGrab) : (!Main.rightGrab))
			{
				return;
			}
			bool flag = GTPlayer.Instance.IsHandTouching(left);
			bool flag2;
			Movement.previousTouchingGround.TryGetValue(left, out flag2);
			if (!flag && flag2)
			{
				Vector3 normal = GTPlayer.Instance.lastHitInfoHand.normal;
				Vector3 vector = GorillaTagger.Instance.rigidbody.linearVelocity.X_Z();
				GTPlayer.Instance.transform.position += (vector - normal * Vector3.Dot(vector, normal)).normalized * (vector.magnitude / GTPlayer.Instance.maxJumpSpeed * (Movement.pullPower * 5f)) * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f);
			}
			Movement.previousTouchingGround[left] = flag;
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x000398F5 File Offset: 0x00037AF5
		public static void PullMod()
		{
			Movement.ProcessPullHand(false);
			Movement.ProcessPullHand(true);
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x00039904 File Offset: 0x00037B04
		public static void ThrowControllers()
		{
			if (Main.leftPrimary)
			{
				if (Movement.leftThrow != null)
				{
					GTPlayer.Instance.GetControllerTransform(true).position = Movement.leftThrow.transform.position;
					GTPlayer.Instance.GetControllerTransform(true).rotation = Movement.leftThrow.transform.rotation;
					goto IL_160;
				}
				Movement.leftThrow = GameObject.CreatePrimitive(PrimitiveType.Cube);
				Movement.leftThrow.GetComponent<Renderer>().enabled = false;
				Object.Destroy(Movement.leftThrow.GetComponent<BoxCollider>());
				Movement.leftThrow.transform.position = GTPlayer.Instance.GetControllerTransform(true).position;
				Movement.leftThrow.transform.rotation = GTPlayer.Instance.GetControllerTransform(true).rotation;
				Rigidbody rigidbody = Movement.leftThrow.AddComponent(typeof(Rigidbody)) as Rigidbody;
				rigidbody.linearVelocity = GTPlayer.Instance.LeftHand.velocityTracker.GetAverageVelocity(true, 0f, false);
				try
				{
					if (Main.GetObject("Player Objects/Player VR Controller/GorillaPlayer/TurnParent/LeftHand Controller").GetComponent<GorillaVelocityEstimator>() == null)
					{
						Main.GetObject("Player Objects/Player VR Controller/GorillaPlayer/TurnParent/LeftHand Controller").AddComponent<GorillaVelocityEstimator>();
					}
					rigidbody.angularVelocity = Main.GetObject("Player Objects/Player VR Controller/GorillaPlayer/TurnParent/LeftHand Controller").GetComponent<GorillaVelocityEstimator>().angularVelocity;
					goto IL_160;
				}
				catch
				{
					goto IL_160;
				}
			}
			if (Movement.leftThrow != null)
			{
				Object.Destroy(Movement.leftThrow);
				Movement.leftThrow = null;
			}
			IL_160:
			if (Main.rightPrimary)
			{
				if (Movement.rightThrow != null)
				{
					GTPlayer.Instance.GetControllerTransform(false).position = Movement.rightThrow.transform.position;
					GTPlayer.Instance.GetControllerTransform(false).rotation = Movement.rightThrow.transform.rotation;
					return;
				}
				Movement.rightThrow = GameObject.CreatePrimitive(PrimitiveType.Cube);
				Movement.rightThrow.GetComponent<Renderer>().enabled = false;
				Object.Destroy(Movement.rightThrow.GetComponent<BoxCollider>());
				Movement.rightThrow.transform.position = GTPlayer.Instance.GetControllerTransform(false).position;
				Movement.rightThrow.transform.rotation = GTPlayer.Instance.GetControllerTransform(false).rotation;
				Rigidbody rigidbody2 = Movement.rightThrow.AddComponent(typeof(Rigidbody)) as Rigidbody;
				rigidbody2.linearVelocity = GTPlayer.Instance.RightHand.velocityTracker.GetAverageVelocity(true, 0f, false);
				try
				{
					if (Main.GetObject("Player Objects/Player VR Controller/GorillaPlayer/TurnParent/RightHand Controller").GetComponent<GorillaVelocityEstimator>() == null)
					{
						Main.GetObject("Player Objects/Player VR Controller/GorillaPlayer/TurnParent/RightHand Controller").AddComponent<GorillaVelocityEstimator>();
					}
					rigidbody2.angularVelocity = Main.GetObject("Player Objects/Player VR Controller/GorillaPlayer/TurnParent/RightHand Controller").GetComponent<GorillaVelocityEstimator>().angularVelocity;
					return;
				}
				catch
				{
					return;
				}
			}
			if (Movement.rightThrow != null)
			{
				Object.Destroy(Movement.rightThrow);
				Movement.rightThrow = null;
			}
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x00039BEC File Offset: 0x00037DEC
		public static void EnableControllerFlick()
		{
			Movement.flickLeft = GameObject.CreatePrimitive(PrimitiveType.Cube);
			Object.Destroy(Movement.flickLeft.GetComponent<BoxCollider>());
			Movement.flickLeft.GetComponent<Renderer>().enabled = false;
			Movement.flickLeft.AddComponent<GorillaVelocityTracker>();
			Rigidbody rigidbody = Movement.flickLeft.AddComponent<Rigidbody>();
			rigidbody.isKinematic = true;
			rigidbody.useGravity = false;
			Movement.flickRight = GameObject.CreatePrimitive(PrimitiveType.Cube);
			Object.Destroy(Movement.flickRight.GetComponent<BoxCollider>());
			Movement.flickRight.GetComponent<Renderer>().enabled = false;
			Movement.flickRight.AddComponent<GorillaVelocityTracker>();
			Rigidbody rigidbody2 = Movement.flickRight.AddComponent<Rigidbody>();
			rigidbody2.isKinematic = true;
			rigidbody2.useGravity = false;
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x00039C91 File Offset: 0x00037E91
		public static void DisableControllerFlick()
		{
			Object.Destroy(Movement.flickLeft);
			Object.Destroy(Movement.flickRight);
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x00039CA8 File Offset: 0x00037EA8
		public static void ControllerFlick()
		{
			if (Main.leftPrimary)
			{
				if (Movement.initialRotationLeft == Quaternion.identity)
				{
					Movement.initialRotationLeft = GorillaTagger.Instance.leftHandTransform.rotation;
				}
				Rigidbody component = Movement.flickLeft.GetComponent<Rigidbody>();
				if (component.isKinematic)
				{
					component.isKinematic = false;
					component.linearVelocity = component.GetComponent<GorillaVelocityTracker>().GetAverageVelocity(true, 0f, false);
				}
				GorillaTagger.Instance.leftHandTransform.position = GorillaTagger.Instance.headCollider.transform.position - Movement.flickLeft.transform.position;
				GorillaTagger.Instance.leftHandTransform.rotation = Movement.initialRotationLeft;
			}
			else
			{
				Movement.flickLeft.GetComponent<Rigidbody>().isKinematic = true;
				Movement.flickLeft.transform.position = GorillaTagger.Instance.headCollider.transform.position - GorillaTagger.Instance.leftHandTransform.position;
				Movement.initialRotationLeft = Quaternion.identity;
			}
			if (Main.rightPrimary)
			{
				if (Movement.initialRotationRight == Quaternion.identity)
				{
					Movement.initialRotationRight = GorillaTagger.Instance.rightHandTransform.rotation;
				}
				Rigidbody component2 = Movement.flickRight.GetComponent<Rigidbody>();
				if (component2.isKinematic)
				{
					component2.isKinematic = false;
					component2.linearVelocity = component2.GetComponent<GorillaVelocityTracker>().GetAverageVelocity(true, 0f, false);
				}
				GorillaTagger.Instance.rightHandTransform.position = GorillaTagger.Instance.headCollider.transform.position - Movement.flickRight.transform.position;
				GorillaTagger.Instance.rightHandTransform.rotation = Movement.initialRotationRight;
				return;
			}
			Movement.flickRight.GetComponent<Rigidbody>().isKinematic = true;
			Movement.flickRight.transform.position = GorillaTagger.Instance.headCollider.transform.position - GorillaTagger.Instance.rightHandTransform.position;
			Movement.initialRotationRight = Quaternion.identity;
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x00039EB4 File Offset: 0x000380B4
		public static void StickLongArms()
		{
			GTPlayer.Instance.GetControllerTransform(true).transform.position = GorillaTagger.Instance.leftHandTransform.position + GorillaTagger.Instance.leftHandTransform.forward * ((Movement.armlength - 0.917f) * GTPlayer.Instance.scale);
			GTPlayer.Instance.GetControllerTransform(false).transform.position = GorillaTagger.Instance.rightHandTransform.position + GorillaTagger.Instance.rightHandTransform.forward * ((Movement.armlength - 0.917f) * GTPlayer.Instance.scale);
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x00039F68 File Offset: 0x00038168
		public static void EnableSteamLongArms()
		{
			if (Movement.passWorldScaleCheck)
			{
				Vector3 point = ControllerInputPoller.DevicePosition(XRNode.Head);
				Vector3 to = ControllerInputPoller.DevicePosition(XRNode.LeftHand);
				Vector3 to2 = ControllerInputPoller.DevicePosition(XRNode.RightHand);
				bool flag = GTPlayer.Instance.RightHand.velocityTracker.GetAverageVelocity(true, 0f, false).magnitude < 2f && GTPlayer.Instance.LeftHand.velocityTracker.GetAverageVelocity(true, 0f, false).magnitude < 2f;
				bool flag2 = point.Distance(to) < 0.2f && point.Distance(to2) < 0.2f && flag;
				if (flag2 && !Movement.wasHandsNearHead)
				{
					Movement.lastFramePosition = new Vector3?(GorillaTagger.Instance.bodyCollider.transform.position);
					Movement.DisableSteamLongArms();
				}
				if (!flag2 && Movement.wasHandsNearHead && Movement.lastFramePosition != null)
				{
					Main.TeleportPlayer(Movement.lastFramePosition.Value, false);
					Movement.lastFramePosition = null;
				}
				Movement.wasHandsNearHead = flag2;
			}
			GTPlayer.Instance.transform.localScale = Vector3.one * (VRRig.LocalRig.NativeScale * Movement.armlength);
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x0003A09B File Offset: 0x0003829B
		public static void DisableSteamLongArms()
		{
			GTPlayer.Instance.transform.localScale = Vector3.one * VRRig.LocalRig.NativeScale;
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x0003A0C0 File Offset: 0x000382C0
		public static void Extenders()
		{
			Movement.extendingTime += (Main.rightJoystickClick ? (0f - Time.unscaledDeltaTime) : Time.unscaledDeltaTime);
			if (Movement.extendingTime > 1f)
			{
				Movement.extendingTime = 1f;
			}
			if (Movement.extendingTime < 0f)
			{
				Movement.extendingTime = 0f;
			}
			float num = (Movement.armlength - 1f) * Movement.extendingTime + 1f;
			GTPlayer.Instance.transform.localScale = new Vector3(num, num, num);
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x0003A14C File Offset: 0x0003834C
		public static void MultipliedLongArms()
		{
			GTPlayer.Instance.GetControllerTransform(true).transform.position = GorillaTagger.Instance.headCollider.transform.position - (GorillaTagger.Instance.headCollider.transform.position - GorillaTagger.Instance.leftHandTransform.position) * Movement.armlength;
			GTPlayer.Instance.GetControllerTransform(false).transform.position = GorillaTagger.Instance.headCollider.transform.position - (GorillaTagger.Instance.headCollider.transform.position - GorillaTagger.Instance.rightHandTransform.position) * Movement.armlength;
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x0003A21C File Offset: 0x0003841C
		public static void VerticalLongArms()
		{
			Vector3 b = GorillaTagger.Instance.headCollider.transform.position - GorillaTagger.Instance.leftHandTransform.position;
			b.y *= Movement.armlength;
			Vector3 b2 = GorillaTagger.Instance.headCollider.transform.position - GorillaTagger.Instance.rightHandTransform.position;
			b2.y *= Movement.armlength;
			GTPlayer.Instance.GetControllerTransform(true).transform.position = GorillaTagger.Instance.headCollider.transform.position - b;
			GTPlayer.Instance.GetControllerTransform(false).transform.position = GorillaTagger.Instance.headCollider.transform.position - b2;
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x0003A2FC File Offset: 0x000384FC
		public static void HorizontalLongArms()
		{
			Vector3 b = GorillaTagger.Instance.headCollider.transform.position - GorillaTagger.Instance.leftHandTransform.position;
			b.x *= Movement.armlength;
			b.z *= Movement.armlength;
			Vector3 b2 = GorillaTagger.Instance.headCollider.transform.position - GorillaTagger.Instance.rightHandTransform.position;
			b2.x *= Movement.armlength;
			b2.z *= Movement.armlength;
			GTPlayer.Instance.GetControllerTransform(true).position = GorillaTagger.Instance.headCollider.transform.position - b;
			GTPlayer.Instance.GetControllerTransform(false).position = GorillaTagger.Instance.headCollider.transform.position - b2;
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x0003A3F0 File Offset: 0x000385F0
		public static void CreateVelocityTrackers()
		{
			Movement.lvT = GameObject.CreatePrimitive(PrimitiveType.Cube);
			Object.Destroy(Movement.lvT.GetComponent<BoxCollider>());
			Movement.lvT.GetComponent<Renderer>().enabled = false;
			Movement.lvT.AddComponent<GorillaVelocityTracker>();
			Movement.rvT = GameObject.CreatePrimitive(PrimitiveType.Cube);
			Object.Destroy(Movement.rvT.GetComponent<BoxCollider>());
			Movement.rvT.GetComponent<Renderer>().enabled = false;
			Movement.rvT.AddComponent<GorillaVelocityTracker>();
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x0003A467 File Offset: 0x00038667
		public static void DestroyVelocityTrackers()
		{
			Object.Destroy(Movement.lvT);
			Object.Destroy(Movement.rvT);
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x0003A47D File Offset: 0x0003867D
		public static void ApplyPredictionAmount(int index)
		{
			Movement.predCount = Movement.PredictionAmounts[index];
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x0003A48C File Offset: 0x0003868C
		public static void VelocityLongArms()
		{
			Movement.lvT.transform.position = GorillaTagger.Instance.headCollider.transform.position - GorillaTagger.Instance.leftHandTransform.position;
			Movement.rvT.transform.position = GorillaTagger.Instance.headCollider.transform.position - GorillaTagger.Instance.rightHandTransform.position;
			GTPlayer.Instance.GetControllerTransform(true).transform.position -= Movement.lvT.GetComponent<GorillaVelocityTracker>().GetAverageVelocity(true, 0f, false) * Movement.predCount;
			GTPlayer.Instance.GetControllerTransform(false).transform.position -= Movement.rvT.GetComponent<GorillaVelocityTracker>().GetAverageVelocity(true, 0f, false) * Movement.predCount;
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x0003A587 File Offset: 0x00038787
		public static void ApplyFakeLagStrength(int index)
		{
			Movement.fakeLagDelay = (float)index / 10f;
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x0003A598 File Offset: 0x00038798
		public static void FakeLag()
		{
			PlayerSerializePatch.delay = (Buttons.GetIndex("Fake Lag Others").enabled ? new float?(Movement.fakeLagDelay) : null);
			Func<bool> overrideSerialization;
			if (Buttons.GetIndex("Disable Fake Lag Self").enabled)
			{
				overrideSerialization = null;
			}
			else
			{
				overrideSerialization = delegate()
				{
					Main.MassSerialize(true, null, 0, Movement.fakeLagDelay);
					return false;
				};
			}
			SerializePatch.OverrideSerialization = overrideSerialization;
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x0003A608 File Offset: 0x00038808
		public static void LagRange()
		{
			bool isTagged = VRRig.LocalRig.IsTagged();
			VRRig vrrig = Enumerable.FirstOrDefault<VRRig>(Enumerable.OrderBy<VRRig, float>(Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, delegate(VRRig rig)
			{
				if (!(rig != null) || rig.isLocal)
				{
					return false;
				}
				if (!isTagged)
				{
					return rig.IsTagged();
				}
				return !rig.IsTagged();
			}), (VRRig rig) => Vector3.Distance(rig.transform.position, GorillaTagger.Instance.bodyCollider.transform.position)));
			float num = (vrrig == null) ? float.MaxValue : Vector3.Distance(GorillaTagger.Instance.bodyCollider.transform.position, vrrig.transform.position);
			if (num < 15f)
			{
				float num2 = Mathf.Clamp(num, 1f, 15f) / 15f;
				PhotonNetwork.SerializationRate = 4 + (int)Math.Ceiling((double)(num2 * 6f));
			}
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x0003A6D4 File Offset: 0x000388D4
		public static void Blink()
		{
			SerializePatch.OverrideSerialization = (() => false);
			PlayerSerializePatch.stopSerialization = true;
			Movement.isBlinking = true;
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x0003A706 File Offset: 0x00038906
		public static void DisableBlink()
		{
			SerializePatch.OverrideSerialization = null;
			PlayerSerializePatch.stopSerialization = false;
			Movement.isBlinking = false;
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x0003A71A File Offset: 0x0003891A
		public static void ApplyTimerSpeed(int index)
		{
			Movement.timerPower = (float)index / 10f;
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x0003A729 File Offset: 0x00038929
		public static void Timer()
		{
			GTPlayer.Instance.debugMovement = true;
			Time.timeScale = Movement.timerPower;
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x0003A740 File Offset: 0x00038940
		public static void FlickJump()
		{
			if (Main.rightPrimary)
			{
				GTPlayer.Instance.GetControllerTransform(false).transform.position = GorillaTagger.Instance.rightHandTransform.position + new Vector3(0f, -1.5f, 0f);
			}
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x0003A794 File Offset: 0x00038994
		public static void PlayspaceAbuse()
		{
			if (Main.rightPrimary)
			{
				float value = Movement.keepVelocityUntil.GetValueOrDefault();
				if (Movement.keepVelocityUntil == null)
				{
					value = Time.time + 0.5f;
					Movement.keepVelocityUntil = new float?(value);
				}
				Vector3 value2 = Movement.velocity.GetValueOrDefault();
				if (Movement.velocity == null)
				{
					value2 = GorillaTagger.Instance.rigidbody.linearVelocity;
					Movement.velocity = new Vector3?(value2);
				}
				float time = Time.time;
				float? num = Movement.keepVelocityUntil;
				if (time < num.GetValueOrDefault() & num != null)
				{
					GorillaTagger.Instance.rigidbody.linearVelocity = Movement.velocity.Value;
				}
				value2 = Movement.longJumpPower.GetValueOrDefault();
				if (Movement.longJumpPower == null)
				{
					value2 = (GorillaTagger.Instance.rigidbody.linearVelocity * Movement.playspaceAbusePower).X_Z();
					Movement.longJumpPower = new Vector3?(value2);
				}
				GTPlayer.Instance.transform.position += Movement.longJumpPower.Value;
				return;
			}
			Movement.longJumpPower = null;
			Movement.velocity = null;
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x0003A8C0 File Offset: 0x00038AC0
		public static void BunnyHop()
		{
			RaycastHit raycastHit;
			Physics.Raycast(GorillaTagger.Instance.bodyCollider.transform.position - new Vector3(0f, 0.2f, 0f), Vector3.down, out raycastHit, 512f, GTPlayer.Instance.locomotionEnabledLayers);
			if (raycastHit.distance < 0.15f)
			{
				GorillaTagger.Instance.rigidbody.linearVelocity = new Vector3(GorillaTagger.Instance.rigidbody.linearVelocity.x, GTPlayer.Instance.jumpMultiplier * 2.7272727f, GorillaTagger.Instance.rigidbody.linearVelocity.z);
			}
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x0003A978 File Offset: 0x00038B78
		public static void Strafe()
		{
			Vector3 a = Buttons.GetIndex("Hand Oriented Strafe").enabled ? new Vector3(-GorillaTagger.Instance.rightHandTransform.up.x, 0f, -GorillaTagger.Instance.rightHandTransform.up.z).normalized : GorillaTagger.Instance.bodyCollider.transform.forward;
			float maxJumpSpeed = GTPlayer.Instance.maxJumpSpeed;
			Vector3 vector = a * maxJumpSpeed;
			GorillaTagger.Instance.rigidbody.linearVelocity = new Vector3(vector.x, GorillaTagger.Instance.rigidbody.linearVelocity.y, vector.z);
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x0003AA30 File Offset: 0x00038C30
		public static void DynamicStrafe()
		{
			Vector3 a = Buttons.GetIndex("Hand Oriented Strafe").enabled ? new Vector3(-GorillaTagger.Instance.rightHandTransform.up.x, 0f, -GorillaTagger.Instance.rightHandTransform.up.z).normalized : GorillaTagger.Instance.bodyCollider.transform.forward;
			float magnitude = new Vector3(GorillaTagger.Instance.rigidbody.linearVelocity.x, 0f, GorillaTagger.Instance.rigidbody.linearVelocity.z).magnitude;
			Vector3 vector = a * magnitude;
			GorillaTagger.Instance.rigidbody.linearVelocity = new Vector3(vector.x, GorillaTagger.Instance.rigidbody.linearVelocity.y, vector.z);
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x0003AB18 File Offset: 0x00038D18
		public static void GroundHelper()
		{
			if (Main.rightGrab)
			{
				Vector3 linearVelocity = GorillaTagger.Instance.rigidbody.linearVelocity;
				if (linearVelocity.y > 0f)
				{
					GorillaTagger.Instance.rigidbody.linearVelocity = new Vector3(linearVelocity.x, 0f, linearVelocity.z);
				}
			}
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x0003AB6E File Offset: 0x00038D6E
		public static void LowFPSMovement()
		{
			GTPlayer.Instance.velocityHistorySize = 12;
			GTPlayer.Instance.InitializeValues();
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x0003AB88 File Offset: 0x00038D88
		public static void PreBouncy()
		{
			Movement.preBounciness = GorillaTagger.Instance.bodyCollider.material.bounciness;
			Movement.whateverthisis = GorillaTagger.Instance.bodyCollider.material.bounceCombine;
			Movement.preFrictiness = GorillaTagger.Instance.bodyCollider.material.dynamicFriction;
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x0003ABE0 File Offset: 0x00038DE0
		public static void Bouncy()
		{
			GorillaTagger.Instance.bodyCollider.material.bounciness = 1f;
			GorillaTagger.Instance.bodyCollider.material.bounceCombine = PhysicsMaterialCombine.Maximum;
			GorillaTagger.Instance.bodyCollider.material.dynamicFriction = 0f;
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x0003AC34 File Offset: 0x00038E34
		public static void PostBouncy()
		{
			GorillaTagger.Instance.bodyCollider.material.bounciness = Movement.preBounciness;
			GorillaTagger.Instance.bodyCollider.material.bounceCombine = Movement.whateverthisis;
			GorillaTagger.Instance.bodyCollider.material.dynamicFriction = Movement.preFrictiness;
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x0003AC8C File Offset: 0x00038E8C
		public static void DisableWater()
		{
			WaterVolume[] allType = Main.GetAllType<WaterVolume>(5f);
			for (int i = 0; i < allType.Length; i++)
			{
				allType[i].gameObject.layer = LayerMask.NameToLayer("TransparentFX");
			}
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x0003ACCC File Offset: 0x00038ECC
		public static void SolidWater()
		{
			WaterVolume[] allType = Main.GetAllType<WaterVolume>(5f);
			for (int i = 0; i < allType.Length; i++)
			{
				allType[i].gameObject.layer = LayerMask.NameToLayer("Default");
			}
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x0003AD0C File Offset: 0x00038F0C
		public static void FixWater()
		{
			WaterVolume[] allType = Main.GetAllType<WaterVolume>(5f);
			for (int i = 0; i < allType.Length; i++)
			{
				allType[i].gameObject.layer = LayerMask.NameToLayer("Water");
			}
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x0003AD4C File Offset: 0x00038F4C
		public static void AirSwim()
		{
			if (Movement.airSwimPart == null)
			{
				Movement.airSwimPart = Object.Instantiate<GameObject>(Main.GetObject("Environment Objects/LocalObjects_Prefab/ForestToBeach/ForestToBeach_Prefab_V4/ForestToBeach_Geo/CaveWaterVolume"));
				Movement.airSwimPart.transform.localScale = new Vector3(5f, 5f, 5f);
				Movement.airSwimPart.GetComponent<Renderer>().enabled = false;
				return;
			}
			GTPlayer.Instance.audioManager.UnsetMixerSnapshot(0.1f);
			Movement.airSwimPart.transform.position = GorillaTagger.Instance.headCollider.transform.position + new Vector3(0f, 2.5f, 0f);
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0003ADFE File Offset: 0x00038FFE
		public static void DisableAirSwim()
		{
			if (Movement.airSwimPart != null)
			{
				Object.Destroy(Movement.airSwimPart);
			}
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x0003AE18 File Offset: 0x00039018
		public static void SetSwimSpeed(float speed = 3f)
		{
			GTPlayer.Instance.swimmingParamsList.ForEach(delegate(PlayerSwimmingParameters s)
			{
				s.swimmingVelocityOutOfWaterDrainRate = speed;
			});
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x0003AE50 File Offset: 0x00039050
		public static void LiquidRunHelper(bool enable)
		{
			if (enable)
			{
				Movement.waterSurfaceJumpAmount = Enumerable.ToList<float>(Enumerable.Select<PlayerSwimmingParameters, float>(GTPlayer.Instance.swimmingParamsList, (PlayerSwimmingParameters s) => s.waterSurfaceJumpAmount));
				Movement.waterSurfaceJumpMaxSpeed = Enumerable.ToList<float>(Enumerable.Select<PlayerSwimmingParameters, float>(GTPlayer.Instance.swimmingParamsList, (PlayerSwimmingParameters s) => s.waterSurfaceJumpMaxSpeed));
				GTPlayer.Instance.swimmingParamsList.ForEach(delegate(PlayerSwimmingParameters s)
				{
					s.waterSurfaceJumpAmount = 1.25f;
					s.waterSurfaceJumpMaxSpeed = 4.333f;
				});
				return;
			}
			for (int i = 0; i < GTPlayer.Instance.swimmingParamsList.Count; i++)
			{
				GTPlayer.Instance.swimmingParamsList[i].waterSurfaceJumpAmount = Movement.waterSurfaceJumpAmount[i];
				GTPlayer.Instance.swimmingParamsList[i].waterSurfaceJumpMaxSpeed = Movement.waterSurfaceJumpMaxSpeed[i];
			}
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x0003AF5C File Offset: 0x0003915C
		public static void PiggybackGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Main.TeleportPlayer(Main.lockTarget.transform.position + new Vector3(0f, 0.5f, 0f), false);
					GorillaTagger.Instance.rigidbody.linearVelocity = Vector3.zero;
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
			}
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x0003B01E File Offset: 0x0003921E
		public static void PiggybackAll()
		{
			SerializePatch.OverrideSerialization = delegate()
			{
				Main.MassSerialize(true, new PhotonView[]
				{
					VRRig.LocalRig.GetPhotonView()
				}, 0, 0f);
				Vector3 position = VRRig.LocalRig.transform.position;
				foreach (NetPlayer netPlayer in NetworkSystem.Instance.PlayerListOthers)
				{
					VRRig.LocalRig.transform.position = RigUtilities.GetVRRigFromPlayer(netPlayer).headMesh.transform.position;
					Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
					{
						TargetActors = new int[]
						{
							netPlayer.ActorNumber
						}
					}, 0, 0f);
				}
				Main.RPCProtection();
				VRRig.LocalRig.transform.position = position;
				return false;
			};
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x0003B044 File Offset: 0x00039244
		public static void CopyMovementGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Movement.CopyMovementPlayer(Main.lockTarget.GetPlayer(), true);
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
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

		// Token: 0x0600069A RID: 1690 RVA: 0x0003B0DC File Offset: 0x000392DC
		public static void CopyMovementPlayer(NetPlayer player, bool fingers = true)
		{
			VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(player);
			VRRig.LocalRig.enabled = false;
			VRRig.LocalRig.transform.position = vrrigFromPlayer.syncPos;
			VRRig.LocalRig.transform.rotation = vrrigFromPlayer.syncRotation;
			VRRig.LocalRig.leftHand.rigTarget.transform.position = vrrigFromPlayer.leftHand.rigTarget.transform.position;
			VRRig.LocalRig.rightHand.rigTarget.transform.position = vrrigFromPlayer.rightHand.rigTarget.transform.position;
			VRRig.LocalRig.leftHand.rigTarget.transform.rotation = vrrigFromPlayer.leftHand.rigTarget.transform.rotation;
			VRRig.LocalRig.rightHand.rigTarget.transform.rotation = vrrigFromPlayer.rightHand.rigTarget.transform.rotation;
			if (fingers)
			{
				VRRig.LocalRig.leftIndex.calcT = vrrigFromPlayer.leftIndex.calcT;
				VRRig.LocalRig.leftMiddle.calcT = vrrigFromPlayer.leftMiddle.calcT;
				VRRig.LocalRig.leftThumb.calcT = vrrigFromPlayer.leftThumb.calcT;
				VRRig.LocalRig.leftIndex.LerpFinger(1f, false);
				VRRig.LocalRig.leftMiddle.LerpFinger(1f, false);
				VRRig.LocalRig.leftThumb.LerpFinger(1f, false);
				VRRig.LocalRig.rightIndex.calcT = vrrigFromPlayer.rightIndex.calcT;
				VRRig.LocalRig.rightMiddle.calcT = vrrigFromPlayer.rightMiddle.calcT;
				VRRig.LocalRig.rightThumb.calcT = vrrigFromPlayer.rightThumb.calcT;
				VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
				VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
				VRRig.LocalRig.rightThumb.LerpFinger(1f, false);
			}
			VRRig.LocalRig.head.rigTarget.transform.rotation = vrrigFromPlayer.head.rigTarget.transform.rotation;
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x0003B32B File Offset: 0x0003952B
		public static void CopyMovementAll()
		{
			SerializePatch.OverrideSerialization = delegate()
			{
				Main.MassSerialize(true, new PhotonView[]
				{
					VRRig.LocalRig.GetPhotonView()
				}, 0, 0f);
				Vector3 position = VRRig.LocalRig.transform.position;
				Quaternion rotation = VRRig.LocalRig.transform.rotation;
				Vector3 position2 = VRRig.LocalRig.leftHand.rigTarget.position;
				Quaternion rotation2 = VRRig.LocalRig.leftHand.rigTarget.rotation;
				Vector3 position3 = VRRig.LocalRig.rightHand.rigTarget.position;
				Quaternion rotation3 = VRRig.LocalRig.rightHand.rigTarget.rotation;
				Quaternion rotation4 = VRRig.LocalRig.head.rigTarget.transform.rotation;
				foreach (NetPlayer netPlayer in NetworkSystem.Instance.PlayerListOthers)
				{
					Movement.CopyMovementPlayer(netPlayer, false);
					Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
					{
						TargetActors = new int[]
						{
							netPlayer.ActorNumber
						}
					}, 0, 0f);
				}
				Main.RPCProtection();
				VRRig.LocalRig.enabled = true;
				VRRig.LocalRig.transform.position = position;
				VRRig.LocalRig.transform.rotation = rotation;
				VRRig.LocalRig.leftHand.rigTarget.position = position2;
				VRRig.LocalRig.leftHand.rigTarget.rotation = rotation2;
				VRRig.LocalRig.rightHand.rigTarget.position = position3;
				VRRig.LocalRig.rightHand.rigTarget.rotation = rotation3;
				VRRig.LocalRig.head.rigTarget.transform.rotation = rotation4;
				return false;
			};
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x0003B354 File Offset: 0x00039554
		public static void FollowPlayer(NetPlayer player, bool fingers = true)
		{
			VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(player);
			VRRig.LocalRig.enabled = false;
			Vector3 a = vrrigFromPlayer.transform.position - VRRig.LocalRig.transform.position;
			a.Normalize();
			Vector3 position = VRRig.LocalRig.transform.position + a * (Movement.FlySpeed / 2f * Time.deltaTime);
			VRRig.LocalRig.transform.position = position;
			VRRig.LocalRig.transform.LookAt(vrrigFromPlayer.transform.position);
			VRRig.LocalRig.head.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
			VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * -1f;
			VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * 1f;
			VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
			VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
			Movement.FixRigHandRotation();
			if (fingers)
			{
				VRRig.LocalRig.leftIndex.calcT = 0f;
				VRRig.LocalRig.leftMiddle.calcT = 0f;
				VRRig.LocalRig.leftThumb.calcT = 0f;
				VRRig.LocalRig.leftIndex.LerpFinger(1f, false);
				VRRig.LocalRig.leftMiddle.LerpFinger(1f, false);
				VRRig.LocalRig.leftThumb.LerpFinger(1f, false);
				VRRig.LocalRig.rightIndex.calcT = 0f;
				VRRig.LocalRig.rightMiddle.calcT = 0f;
				VRRig.LocalRig.rightThumb.calcT = 0f;
				VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
				VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
				VRRig.LocalRig.rightThumb.LerpFinger(1f, false);
			}
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x0003B5F8 File Offset: 0x000397F8
		public static void FollowPlayerGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Movement.FollowPlayer(Main.lockTarget.GetPlayer(), true);
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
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

		// Token: 0x0600069E RID: 1694 RVA: 0x0003B690 File Offset: 0x00039890
		public static void FollowAllPlayers()
		{
			SerializePatch.OverrideSerialization = delegate()
			{
				Main.MassSerialize(true, new PhotonView[]
				{
					VRRig.LocalRig.GetPhotonView()
				}, 0, 0f);
				Vector3 position = VRRig.LocalRig.transform.position;
				Quaternion rotation = VRRig.LocalRig.transform.rotation;
				Vector3 position2 = VRRig.LocalRig.leftHand.rigTarget.position;
				Quaternion rotation2 = VRRig.LocalRig.leftHand.rigTarget.rotation;
				Vector3 position3 = VRRig.LocalRig.rightHand.rigTarget.position;
				Quaternion rotation3 = VRRig.LocalRig.rightHand.rigTarget.rotation;
				Quaternion rotation4 = VRRig.LocalRig.head.rigTarget.transform.rotation;
				foreach (NetPlayer netPlayer in NetworkSystem.Instance.PlayerListOthers)
				{
					VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(netPlayer);
					Vector3 vector = Movement.followPositions.GetValueOrDefault(vrrigFromPlayer, position);
					Vector3 a = vrrigFromPlayer.transform.position - vector;
					a.Normalize();
					vector += a * (Movement.FlySpeed / 2f * Time.deltaTime);
					Movement.followPositions.Remove(vrrigFromPlayer);
					Movement.followPositions.Add(vrrigFromPlayer, vector);
					VRRig.LocalRig.transform.position = vector;
					VRRig.LocalRig.transform.LookAt(vrrigFromPlayer.transform.position);
					VRRig.LocalRig.head.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
					VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * -1f;
					VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * 1f;
					VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
					VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
					Movement.FixRigHandRotation();
					Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
					{
						TargetActors = new int[]
						{
							netPlayer.ActorNumber
						}
					}, 0, 0f);
				}
				Main.RPCProtection();
				VRRig.LocalRig.transform.position = position;
				VRRig.LocalRig.transform.rotation = rotation;
				VRRig.LocalRig.leftHand.rigTarget.position = position2;
				VRRig.LocalRig.leftHand.rigTarget.rotation = rotation2;
				VRRig.LocalRig.rightHand.rigTarget.position = position3;
				VRRig.LocalRig.rightHand.rigTarget.rotation = rotation3;
				VRRig.LocalRig.head.rigTarget.transform.rotation = rotation4;
				return false;
			};
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x0003B6B8 File Offset: 0x000398B8
		public static void OrbitPlayerGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					VRRig.LocalRig.enabled = false;
					VRRig.LocalRig.transform.position = Main.lockTarget.transform.position + new Vector3(Mathf.Cos((float)Time.frameCount / 20f), 0.5f, Mathf.Sin((float)Time.frameCount / 20f));
					VRRig.LocalRig.transform.LookAt(Main.lockTarget.transform.position);
					VRRig.LocalRig.head.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
					VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * -1f;
					VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * 1f;
					VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
					VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
					Movement.FixRigHandRotation();
					VRRig.LocalRig.leftIndex.calcT = 0f;
					VRRig.LocalRig.leftMiddle.calcT = 0f;
					VRRig.LocalRig.leftThumb.calcT = 0f;
					VRRig.LocalRig.leftIndex.LerpFinger(1f, false);
					VRRig.LocalRig.leftMiddle.LerpFinger(1f, false);
					VRRig.LocalRig.leftThumb.LerpFinger(1f, false);
					VRRig.LocalRig.rightIndex.calcT = 0f;
					VRRig.LocalRig.rightMiddle.calcT = 0f;
					VRRig.LocalRig.rightThumb.calcT = 0f;
					VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
					VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
					VRRig.LocalRig.rightThumb.LerpFinger(1f, false);
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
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

		// Token: 0x060006A0 RID: 1696 RVA: 0x0003B9C0 File Offset: 0x00039BC0
		public static void OrbitAllPlayers()
		{
			SerializePatch.OverrideSerialization = delegate()
			{
				Main.MassSerialize(true, new PhotonView[]
				{
					VRRig.LocalRig.GetPhotonView()
				}, 0, 0f);
				Vector3 position = VRRig.LocalRig.transform.position;
				Quaternion rotation = VRRig.LocalRig.transform.rotation;
				Vector3 position2 = VRRig.LocalRig.leftHand.rigTarget.position;
				Quaternion rotation2 = VRRig.LocalRig.leftHand.rigTarget.rotation;
				Vector3 position3 = VRRig.LocalRig.rightHand.rigTarget.position;
				Quaternion rotation3 = VRRig.LocalRig.rightHand.rigTarget.rotation;
				Quaternion rotation4 = VRRig.LocalRig.head.rigTarget.transform.rotation;
				foreach (NetPlayer netPlayer in NetworkSystem.Instance.PlayerListOthers)
				{
					VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(netPlayer);
					VRRig.LocalRig.transform.position = vrrigFromPlayer.transform.position + new Vector3(Mathf.Cos((float)Time.frameCount / 20f), 0.5f, Mathf.Sin((float)Time.frameCount / 20f));
					VRRig.LocalRig.transform.LookAt(vrrigFromPlayer.transform.position);
					VRRig.LocalRig.head.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
					VRRig.LocalRig.leftHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * -1f;
					VRRig.LocalRig.rightHand.rigTarget.transform.position = VRRig.LocalRig.transform.position + VRRig.LocalRig.transform.right * 1f;
					VRRig.LocalRig.leftHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
					VRRig.LocalRig.rightHand.rigTarget.transform.rotation = VRRig.LocalRig.transform.rotation;
					Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
					{
						TargetActors = new int[]
						{
							netPlayer.ActorNumber
						}
					}, 0, 0f);
				}
				Main.RPCProtection();
				VRRig.LocalRig.transform.position = position;
				VRRig.LocalRig.transform.rotation = rotation;
				VRRig.LocalRig.leftHand.rigTarget.position = position2;
				VRRig.LocalRig.leftHand.rigTarget.rotation = rotation2;
				VRRig.LocalRig.rightHand.rigTarget.position = position3;
				VRRig.LocalRig.rightHand.rigTarget.rotation = rotation3;
				VRRig.LocalRig.head.rigTarget.transform.rotation = rotation4;
				return false;
			};
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x0003B9E8 File Offset: 0x00039BE8
		public static void JumpscareGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					VRRig.LocalRig.enabled = false;
					VRRig.LocalRig.transform.position = Main.lockTarget.headMesh.transform.position + Main.lockTarget.headMesh.transform.forward * Random.Range(0.1f, 0.5f);
					VRRig.LocalRig.head.rigTarget.transform.LookAt(Main.lockTarget.headMesh.transform.position);
					Quaternion rotation = VRRig.LocalRig.head.rigTarget.transform.rotation;
					VRRig.LocalRig.transform.rotation = rotation;
					VRRig.LocalRig.leftHand.rigTarget.transform.position = Main.lockTarget.headMesh.transform.position + Main.lockTarget.headMesh.transform.right * 0.2f;
					VRRig.LocalRig.rightHand.rigTarget.transform.position = Main.lockTarget.headMesh.transform.position + Main.lockTarget.headMesh.transform.right * -0.2f;
					VRRig.LocalRig.head.rigTarget.transform.rotation = rotation;
					VRRig.LocalRig.leftHand.rigTarget.transform.rotation = Quaternion.Euler(VRRig.LocalRig.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
					VRRig.LocalRig.rightHand.rigTarget.transform.rotation = Quaternion.Euler(VRRig.LocalRig.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
					Movement.FixRigHandRotation();
					VRRig.LocalRig.leftIndex.calcT = 0f;
					VRRig.LocalRig.leftMiddle.calcT = 0f;
					VRRig.LocalRig.leftThumb.calcT = 0f;
					VRRig.LocalRig.leftIndex.LerpFinger(1f, false);
					VRRig.LocalRig.leftMiddle.LerpFinger(1f, false);
					VRRig.LocalRig.leftThumb.LerpFinger(1f, false);
					VRRig.LocalRig.rightIndex.calcT = 0f;
					VRRig.LocalRig.rightMiddle.calcT = 0f;
					VRRig.LocalRig.rightThumb.calcT = 0f;
					VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
					VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
					VRRig.LocalRig.rightThumb.LerpFinger(1f, false);
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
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

		// Token: 0x060006A2 RID: 1698 RVA: 0x0003BD80 File Offset: 0x00039F80
		public static void JumpscareAll()
		{
			SerializePatch.OverrideSerialization = delegate()
			{
				Main.MassSerialize(true, new PhotonView[]
				{
					VRRig.LocalRig.GetPhotonView()
				}, 0, 0f);
				Vector3 position = VRRig.LocalRig.transform.position;
				Quaternion rotation = VRRig.LocalRig.transform.rotation;
				Vector3 position2 = VRRig.LocalRig.leftHand.rigTarget.position;
				Quaternion rotation2 = VRRig.LocalRig.leftHand.rigTarget.rotation;
				Vector3 position3 = VRRig.LocalRig.rightHand.rigTarget.position;
				Quaternion rotation3 = VRRig.LocalRig.rightHand.rigTarget.rotation;
				Quaternion rotation4 = VRRig.LocalRig.head.rigTarget.transform.rotation;
				foreach (NetPlayer netPlayer in NetworkSystem.Instance.PlayerListOthers)
				{
					VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(netPlayer);
					VRRig.LocalRig.transform.position = vrrigFromPlayer.headMesh.transform.position + vrrigFromPlayer.headMesh.transform.forward * Random.Range(0.1f, 0.5f);
					VRRig.LocalRig.head.rigTarget.transform.LookAt(vrrigFromPlayer.headMesh.transform.position);
					Quaternion rotation5 = VRRig.LocalRig.head.rigTarget.transform.rotation;
					VRRig.LocalRig.transform.rotation = rotation5;
					VRRig.LocalRig.leftHand.rigTarget.transform.position = vrrigFromPlayer.headMesh.transform.position + vrrigFromPlayer.headMesh.transform.right * 0.2f;
					VRRig.LocalRig.rightHand.rigTarget.transform.position = vrrigFromPlayer.headMesh.transform.position + vrrigFromPlayer.headMesh.transform.right * -0.2f;
					VRRig.LocalRig.head.rigTarget.transform.rotation = rotation5;
					VRRig.LocalRig.leftHand.rigTarget.transform.rotation = Quaternion.Euler(VRRig.LocalRig.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
					VRRig.LocalRig.rightHand.rigTarget.transform.rotation = Quaternion.Euler(VRRig.LocalRig.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
					Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
					{
						TargetActors = new int[]
						{
							netPlayer.ActorNumber
						}
					}, 0, 0f);
				}
				Main.RPCProtection();
				VRRig.LocalRig.transform.position = position;
				VRRig.LocalRig.transform.rotation = rotation;
				VRRig.LocalRig.leftHand.rigTarget.position = position2;
				VRRig.LocalRig.leftHand.rigTarget.rotation = rotation2;
				VRRig.LocalRig.rightHand.rigTarget.position = position3;
				VRRig.LocalRig.rightHand.rigTarget.rotation = rotation3;
				VRRig.LocalRig.head.rigTarget.transform.rotation = rotation4;
				return false;
			};
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x0003BDA8 File Offset: 0x00039FA8
		public static void AnnoyPlayerGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					VRRig.LocalRig.enabled = false;
					Vector3 position = Main.lockTarget.transform.position + RandomUtilities.RandomVector3(1f);
					VRRig.LocalRig.transform.position = position;
					VRRig.LocalRig.transform.LookAt(Main.lockTarget.transform.position);
					VRRig.LocalRig.head.rigTarget.transform.rotation = RandomUtilities.RandomQuaternion(360f);
					VRRig.LocalRig.leftHand.rigTarget.transform.position = Main.lockTarget.transform.position + RandomUtilities.RandomVector3(1f);
					VRRig.LocalRig.rightHand.rigTarget.transform.position = Main.lockTarget.transform.position + RandomUtilities.RandomVector3(1f);
					VRRig.LocalRig.leftHand.rigTarget.transform.rotation = RandomUtilities.RandomQuaternion(360f);
					VRRig.LocalRig.rightHand.rigTarget.transform.rotation = RandomUtilities.RandomQuaternion(360f);
					VRRig.LocalRig.leftIndex.calcT = 0f;
					VRRig.LocalRig.leftMiddle.calcT = 0f;
					VRRig.LocalRig.leftThumb.calcT = 0f;
					VRRig.LocalRig.leftIndex.LerpFinger(1f, false);
					VRRig.LocalRig.leftMiddle.LerpFinger(1f, false);
					VRRig.LocalRig.leftThumb.LerpFinger(1f, false);
					VRRig.LocalRig.rightIndex.calcT = 0f;
					VRRig.LocalRig.rightMiddle.calcT = 0f;
					VRRig.LocalRig.rightThumb.calcT = 0f;
					VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
					VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
					VRRig.LocalRig.rightThumb.LerpFinger(1f, false);
					Sound.SoundSpam(337, true);
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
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

		// Token: 0x060006A4 RID: 1700 RVA: 0x0003C069 File Offset: 0x0003A269
		public static void AnnoyAllPlayers()
		{
			SerializePatch.OverrideSerialization = delegate()
			{
				Main.MassSerialize(true, new PhotonView[]
				{
					VRRig.LocalRig.GetPhotonView()
				}, 0, 0f);
				Vector3 position = VRRig.LocalRig.transform.position;
				Quaternion rotation = VRRig.LocalRig.transform.rotation;
				Vector3 position2 = VRRig.LocalRig.leftHand.rigTarget.position;
				Quaternion rotation2 = VRRig.LocalRig.leftHand.rigTarget.rotation;
				Vector3 position3 = VRRig.LocalRig.rightHand.rigTarget.position;
				Quaternion rotation3 = VRRig.LocalRig.rightHand.rigTarget.rotation;
				Quaternion rotation4 = VRRig.LocalRig.head.rigTarget.transform.rotation;
				foreach (NetPlayer netPlayer in NetworkSystem.Instance.PlayerListOthers)
				{
					VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(netPlayer);
					Vector3 position4 = vrrigFromPlayer.transform.position + RandomUtilities.RandomVector3(1f);
					VRRig.LocalRig.transform.position = position4;
					VRRig.LocalRig.transform.LookAt(vrrigFromPlayer.transform.position);
					VRRig.LocalRig.head.rigTarget.transform.rotation = RandomUtilities.RandomQuaternion(360f);
					VRRig.LocalRig.leftHand.rigTarget.transform.position = vrrigFromPlayer.transform.position + RandomUtilities.RandomVector3(1f);
					VRRig.LocalRig.rightHand.rigTarget.transform.position = vrrigFromPlayer.transform.position + RandomUtilities.RandomVector3(1f);
					VRRig.LocalRig.leftHand.rigTarget.transform.rotation = RandomUtilities.RandomQuaternion(360f);
					VRRig.LocalRig.rightHand.rigTarget.transform.rotation = RandomUtilities.RandomQuaternion(360f);
					Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
					{
						TargetActors = new int[]
						{
							netPlayer.ActorNumber
						}
					}, 0, 0f);
				}
				Main.RPCProtection();
				VRRig.LocalRig.transform.position = position;
				VRRig.LocalRig.transform.rotation = rotation;
				VRRig.LocalRig.leftHand.rigTarget.position = position2;
				VRRig.LocalRig.leftHand.rigTarget.rotation = rotation2;
				VRRig.LocalRig.rightHand.rigTarget.position = position3;
				VRRig.LocalRig.rightHand.rigTarget.rotation = rotation3;
				VRRig.LocalRig.head.rigTarget.transform.rotation = rotation4;
				return false;
			};
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x0003C090 File Offset: 0x0003A290
		public static void ConfusePlayerGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					VRRig.LocalRig.enabled = false;
					VRRig.LocalRig.transform.position = Main.lockTarget.transform.position - new Vector3(0f, 2f, 0f);
					if (Time.time > Fun.splashDel)
					{
						GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlaySplashEffect", Main.lockTarget.GetPlayer(), new object[]
						{
							Main.lockTarget.transform.position + RandomUtilities.RandomVector3(0.5f),
							RandomUtilities.RandomQuaternion(360f),
							4f,
							100f,
							true,
							false
						});
						Main.RPCProtection();
						Fun.splashDel = Time.time + 0.1f;
					}
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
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

		// Token: 0x060006A6 RID: 1702 RVA: 0x0003C20F File Offset: 0x0003A40F
		public static void ConfuseAllPlayers()
		{
			SerializePatch.OverrideSerialization = delegate()
			{
				Main.MassSerialize(true, new PhotonView[]
				{
					VRRig.LocalRig.GetPhotonView()
				}, 0, 0f);
				Vector3 position = VRRig.LocalRig.transform.position;
				foreach (NetPlayer netPlayer in NetworkSystem.Instance.PlayerListOthers)
				{
					VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(netPlayer);
					VRRig.LocalRig.transform.position = vrrigFromPlayer.transform.position - Vector3.up * 2f;
					Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
					{
						TargetActors = new int[]
						{
							netPlayer.ActorNumber
						}
					}, 0, 0f);
				}
				Main.RPCProtection();
				VRRig.LocalRig.transform.position = position;
				return false;
			};
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x0003C238 File Offset: 0x0003A438
		public static void ConfuseAllPlayersSplash()
		{
			if (Time.time > Fun.splashDel)
			{
				Fun.splashDel = Time.time + 0.05f;
				VRRig randomVRRig = RigUtilities.GetRandomVRRig(false);
				GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlaySplashEffect", randomVRRig.GetPlayer(), new object[]
				{
					randomVRRig.transform.position + RandomUtilities.RandomVector3(0.5f),
					RandomUtilities.RandomQuaternion(360f),
					4f,
					100f,
					true,
					false
				});
			}
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x0003C2EB File Offset: 0x0003A4EB
		public static void ApplyTinnitusHz(int index)
		{
			Movement.targetHz = 4000 + index * 500;
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x0003C300 File Offset: 0x0003A500
		public static AudioClip CreateTinnitusSound(int targetHz, float seconds = 180f)
		{
			int outputRate = VoiceManager.Get(1, null).OutputRate;
			int num = Mathf.Clamp(targetHz, 1, outputRate / 2 - 1);
			int num2 = Mathf.CeilToInt((float)outputRate * seconds);
			AudioClip audioClip = AudioClip.Create("tinnitus", num2, 1, outputRate, false);
			float[] array = new float[num2];
			double num3 = (double)num / (double)outputRate;
			for (int i = 0; i < num2; i++)
			{
				array[i] = (float)Math.Sin(6.283185307179586 * (double)num * (double)i / (double)outputRate);
			}
			audioClip.SetData(array, 0);
			return audioClip;
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x0003C388 File Offset: 0x0003A588
		public static void TinnitusGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true) && !Main.gunLocked)
					{
						if (!NetworkSystem.Instance.InRoom)
						{
							return;
						}
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						if (Movement.tinnitus.Count == 0)
						{
							AudioClip audioClip = Movement.CreateTinnitusSound(Movement.targetHz, 180f);
							VoiceManager.Clip clip = VoiceManager.Get(1, null).AudioClip(audioClip, false);
							clip.Looping = true;
							Movement.tinnitus[clip.Id] = clip;
						}
						NetworkSystem.Instance.VoiceConnection.PrimaryRecorder.DebugEchoMode = Movement.tinnitusSelf;
						SerializePatch.OverrideSerialization = delegate()
						{
							NetPlayer target = Main.lockTarget.GetPlayer();
							Main.MassSerialize(true, new PhotonView[]
							{
								VRRig.LocalRig.GetPhotonView()
							}, 0, 0f);
							Vector3 position = VRRig.LocalRig.transform.position;
							VRRig.LocalRig.transform.position = Main.lockTarget.transform.position - Main.lockTarget.headMesh.transform.forward * 0.2f;
							Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
							{
								TargetActors = new int[]
								{
									target.ActorNumber
								}
							}, 0, 0f);
							VRRig.LocalRig.transform.position = new Vector3(Random.Range(-99999f, 99999f), 99999f, Random.Range(-99999f, 99999f));
							PhotonView photonView = VRRig.LocalRig.GetPhotonView();
							RaiseEventOptions raiseEventOptions = new RaiseEventOptions();
							raiseEventOptions.TargetActors = Enumerable.ToArray<int>(Enumerable.Select<Player, int>(Enumerable.Where<Player>(PhotonNetwork.PlayerList, (Player plr) => plr.ActorNumber != target.ActorNumber), (Player plr) => plr.ActorNumber));
							Main.SendSerialize(photonView, raiseEventOptions, 0, 0f);
							Main.RPCProtection();
							VRRig.LocalRig.transform.position = position;
							return false;
						};
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
				Sound.FixMicrophone();
				SerializePatch.OverrideSerialization = null;
			}
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x0003C4A4 File Offset: 0x0003A6A4
		public static void TinnitusAll()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			if (Movement.tinnitus.Count == 0)
			{
				AudioClip audioClip = Movement.CreateTinnitusSound(Movement.targetHz, 180f);
				VoiceManager.Clip clip = VoiceManager.Get(1, null).AudioClip(audioClip, false);
				clip.Looping = true;
				Movement.tinnitus[clip.Id] = clip;
			}
			NetworkSystem.Instance.VoiceConnection.PrimaryRecorder.DebugEchoMode = Movement.tinnitusSelf;
			SerializePatch.OverrideSerialization = delegate()
			{
				Main.MassSerialize(true, new PhotonView[]
				{
					VRRig.LocalRig.GetPhotonView()
				}, 0, 0f);
				Vector3 position = VRRig.LocalRig.transform.position;
				foreach (NetPlayer netPlayer in NetworkSystem.Instance.PlayerListOthers)
				{
					VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(netPlayer);
					VRRig.LocalRig.transform.position = vrrigFromPlayer.transform.position - vrrigFromPlayer.headMesh.transform.forward * 0.2f;
					Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
					{
						TargetActors = new int[]
						{
							netPlayer.ActorNumber
						}
					}, 0, 0f);
				}
				Main.RPCProtection();
				VRRig.LocalRig.transform.position = position;
				return false;
			};
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x0003C540 File Offset: 0x0003A740
		public static void DisableTinnitus()
		{
			SerializePatch.OverrideSerialization = null;
			foreach (VoiceManager.Clip clip in Movement.tinnitus.Values)
			{
				VoiceManager.Get(1, null).StopAudioClip(clip);
			}
			Movement.tinnitus.Clear();
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x0003C5B0 File Offset: 0x0003A7B0
		public static void OverstimulateGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					if (Time.time > Fun.splashDel)
					{
						GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlaySplashEffect", Main.lockTarget.GetPlayer(), new object[]
						{
							Main.lockTarget.headMesh.transform.TransformPoint(Vector3.forward * 0.2f),
							RandomUtilities.RandomQuaternion(360f),
							4f,
							100f,
							true,
							false
						});
						Fun.splashDel = Time.time + 0.1f;
					}
					if (Random.Range(0f, 1f) > 0.5f)
					{
						if (Time.time > Movement.soundSpamDelay)
						{
							Movement.soundSpamDelay = Time.time + 0.1f;
							GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", Main.lockTarget.GetPhotonPlayer(), new object[]
							{
								Random.Range(336, 338),
								false,
								999999f
							});
						}
					}
					else if (Time.time > Movement.soundSpamDelay)
					{
						int[] array = new int[]
						{
							Random.Range(40, 54),
							Random.Range(214, 221)
						};
						Movement.soundSpamDelay = Time.time + 0.1f;
						GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", Main.lockTarget.GetPhotonPlayer(), new object[]
						{
							array[Random.Range(0, 1)],
							false,
							999999f
						});
					}
					if (Time.time > Movement.hoverboardSpawnDelay)
					{
						Movement.hoverboardSpawnDelay = Time.time + 0.25f;
						FreeHoverboardManager.DataPerPlayer orCreatePlayerData = FreeHoverboardManager.instance.GetOrCreatePlayerData(NetworkSystem.Instance.LocalPlayer.ActorNumber);
						int num = orCreatePlayerData.board0.gameObject.activeSelf ? ((!orCreatePlayerData.board1.gameObject.activeSelf) ? 1 : (1 - FreeHoverboardManager.instance.localPlayerLastSpawnedBoardIndex)) : 0;
						FreeHoverboardManager.instance.photonView.RPC("DropBoard_RPC", Main.lockTarget.GetPhotonPlayer(), new object[]
						{
							num == 1,
							BitPackUtils.PackWorldPosForNetwork(Main.lockTarget.headMesh.transform.TransformPoint(Vector3.forward * 0.2f)),
							BitPackUtils.PackQuaternionForNetwork(RandomUtilities.RandomQuaternion(360f)),
							BitPackUtils.PackWorldPosForNetwork(RandomUtilities.RandomVector3(3f)),
							BitPackUtils.PackWorldPosForNetwork(RandomUtilities.RandomVector3(3f)),
							BitPackUtils.PackColorForNetwork(RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue))
						});
						FreeHoverboardManager.instance.localPlayerLastSpawnedBoardIndex = num;
					}
					Main.RPCProtection();
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true) && !Main.gunLocked)
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						SerializePatch.OverrideSerialization = delegate()
						{
							NetPlayer target = Main.lockTarget.GetPlayer();
							Main.MassSerialize(true, new PhotonView[]
							{
								VRRig.LocalRig.GetPhotonView()
							}, 0, 0f);
							Vector3 position = VRRig.LocalRig.transform.position;
							VRRig.LocalRig.transform.position = Main.lockTarget.transform.position + RandomUtilities.RandomVector3(1f);
							Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
							{
								TargetActors = new int[]
								{
									target.ActorNumber
								}
							}, 0, 0f);
							Main.RPCProtection();
							VRRig.LocalRig.transform.position = position;
							PhotonView photonView = VRRig.LocalRig.GetPhotonView();
							RaiseEventOptions raiseEventOptions = new RaiseEventOptions();
							raiseEventOptions.TargetActors = Enumerable.ToArray<int>(Enumerable.Select<Player, int>(Enumerable.Where<Player>(PhotonNetwork.PlayerList, (Player plr) => plr.ActorNumber != target.ActorNumber), (Player plr) => plr.ActorNumber));
							Main.SendSerialize(photonView, raiseEventOptions, 0, 0f);
							return false;
						};
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
				SerializePatch.OverrideSerialization = null;
			}
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x0003C980 File Offset: 0x0003AB80
		public static void OverstimulateAll()
		{
			if (SerializePatch.OverrideSerialization == null)
			{
				SerializePatch.OverrideSerialization = delegate()
				{
					Main.MassSerialize(true, new PhotonView[]
					{
						VRRig.LocalRig.GetPhotonView()
					}, 0, 0f);
					Vector3 position = VRRig.LocalRig.transform.position;
					foreach (NetPlayer netPlayer in NetworkSystem.Instance.PlayerListOthers)
					{
						VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(netPlayer);
						VRRig.LocalRig.transform.position = vrrigFromPlayer.transform.position + RandomUtilities.RandomVector3(1f);
						Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
						{
							TargetActors = new int[]
							{
								netPlayer.ActorNumber
							}
						}, 0, 0f);
					}
					Main.RPCProtection();
					VRRig.LocalRig.transform.position = position;
					return false;
				};
			}
			VRRig randomVRRig = RigUtilities.GetRandomVRRig(false);
			if (Time.time > Fun.splashDel)
			{
				GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlaySplashEffect", RigUtilities.GetPlayerFromVRRig(randomVRRig), new object[]
				{
					randomVRRig.headMesh.transform.TransformPoint(Vector3.forward * 0.2f),
					RandomUtilities.RandomQuaternion(360f),
					4f,
					100f,
					true,
					false
				});
				Fun.splashDel = Time.time + 0.1f;
			}
			if (Random.Range(0f, 1f) > 0.5f)
			{
				if (Time.time > Movement.soundSpamDelay)
				{
					Movement.soundSpamDelay = Time.time + 0.1f;
					GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", randomVRRig.GetPhotonPlayer(), new object[]
					{
						Random.Range(336, 338),
						false,
						999999f
					});
				}
			}
			else if (Time.time > Movement.soundSpamDelay)
			{
				int[] array = new int[]
				{
					Random.Range(40, 54),
					Random.Range(214, 221)
				};
				Movement.soundSpamDelay = Time.time + 0.1f;
				GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", randomVRRig.GetPhotonPlayer(), new object[]
				{
					array[Random.Range(0, 1)],
					false,
					999999f
				});
			}
			if (Time.time > Movement.hoverboardSpawnDelay)
			{
				Movement.hoverboardSpawnDelay = Time.time + 0.25f;
				FreeHoverboardManager.DataPerPlayer orCreatePlayerData = FreeHoverboardManager.instance.GetOrCreatePlayerData(NetworkSystem.Instance.LocalPlayer.ActorNumber);
				int num = orCreatePlayerData.board0.gameObject.activeSelf ? ((!orCreatePlayerData.board1.gameObject.activeSelf) ? 1 : (1 - FreeHoverboardManager.instance.localPlayerLastSpawnedBoardIndex)) : 0;
				FreeHoverboardManager.instance.photonView.RPC("DropBoard_RPC", randomVRRig.GetPhotonPlayer(), new object[]
				{
					num == 1,
					BitPackUtils.PackWorldPosForNetwork(randomVRRig.headMesh.transform.TransformPoint(Vector3.forward * 0.2f)),
					BitPackUtils.PackQuaternionForNetwork(RandomUtilities.RandomQuaternion(360f)),
					BitPackUtils.PackWorldPosForNetwork(RandomUtilities.RandomVector3(3f)),
					BitPackUtils.PackWorldPosForNetwork(RandomUtilities.RandomVector3(3f)),
					BitPackUtils.PackColorForNetwork(RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue))
				});
				FreeHoverboardManager.instance.localPlayerLastSpawnedBoardIndex = num;
			}
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x0003CCB4 File Offset: 0x0003AEB4
		public static void ShutdownHeadsetGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					Fun.HoverboardScreenTarget(Main.lockTarget, Color.black);
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Mods/Fun/shutdown.ogg", "Audio/Mods/Fun/shutdown.ogg", delegate(AudioClip clip)
						{
							Sound.PlayAudio(clip, false);
						});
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

		// Token: 0x060006B0 RID: 1712 RVA: 0x0003CD7C File Offset: 0x0003AF7C
		public static void ShutdownHeadsetAll()
		{
			Fun.HoverboardScreenAll(Color.black);
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x0003CD88 File Offset: 0x0003AF88
		public static void ReverseSchizophrenicGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true) && !Main.gunLocked)
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						SerializePatch.OverrideSerialization = delegate()
						{
							NetPlayer target = Main.lockTarget.GetPlayer();
							Main.MassSerialize(true, new PhotonView[]
							{
								VRRig.LocalRig.GetPhotonView()
							}, 0, 0f);
							Vector3 position = VRRig.LocalRig.transform.position;
							PhotonView photonView = VRRig.LocalRig.GetPhotonView();
							RaiseEventOptions raiseEventOptions = new RaiseEventOptions();
							raiseEventOptions.TargetActors = Enumerable.ToArray<int>(Enumerable.Select<Player, int>(Enumerable.Where<Player>(PhotonNetwork.PlayerList, (Player plr) => plr.ActorNumber != target.ActorNumber), (Player plr) => plr.ActorNumber));
							Main.SendSerialize(photonView, raiseEventOptions, 0, 0f);
							VRRig.LocalRig.transform.position = new Vector3(Random.Range(-99999f, 99999f), 99999f, Random.Range(-99999f, 99999f));
							Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
							{
								TargetActors = new int[]
								{
									target.ActorNumber
								}
							}, 0, 0f);
							Main.RPCProtection();
							VRRig.LocalRig.transform.position = position;
							return false;
						};
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
				SerializePatch.OverrideSerialization = null;
			}
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x0003CE24 File Offset: 0x0003B024
		public static void SchizophrenicGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true) && !Main.gunLocked)
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						SerializePatch.OverrideSerialization = delegate()
						{
							NetPlayer target = Main.lockTarget.GetPlayer();
							Main.MassSerialize(true, new PhotonView[]
							{
								VRRig.LocalRig.GetPhotonView()
							}, 0, 0f);
							Vector3 position = VRRig.LocalRig.transform.position;
							Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
							{
								TargetActors = new int[]
								{
									target.ActorNumber
								}
							}, 0, 0f);
							VRRig.LocalRig.transform.position = new Vector3(Random.Range(-99999f, 99999f), 99999f, Random.Range(-99999f, 99999f));
							PhotonView photonView = VRRig.LocalRig.GetPhotonView();
							RaiseEventOptions raiseEventOptions = new RaiseEventOptions();
							raiseEventOptions.TargetActors = Enumerable.ToArray<int>(Enumerable.Select<Player, int>(Enumerable.Where<Player>(PhotonNetwork.PlayerList, (Player plr) => plr.ActorNumber != target.ActorNumber), (Player plr) => plr.ActorNumber));
							Main.SendSerialize(photonView, raiseEventOptions, 0, 0f);
							Main.RPCProtection();
							VRRig.LocalRig.transform.position = position;
							return false;
						};
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				Main.gunLocked = false;
				SerializePatch.OverrideSerialization = null;
			}
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x0003CEC0 File Offset: 0x0003B0C0
		public static void IntercourseGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					VRRig.LocalRig.enabled = false;
					if (!Buttons.GetIndex("Reverse Intercourse").enabled)
					{
						VRRig.LocalRig.transform.position = Main.lockTarget.transform.position + Main.lockTarget.transform.forward * -(0.2f + Mathf.Sin((float)Time.frameCount / 8f) * 0.1f);
						VRRig.LocalRig.transform.rotation = Main.lockTarget.transform.rotation;
						VRRig.LocalRig.leftHand.rigTarget.transform.position = Main.lockTarget.transform.position + Main.lockTarget.transform.right * -0.2f + Main.lockTarget.transform.up * -0.4f;
						VRRig.LocalRig.rightHand.rigTarget.transform.position = Main.lockTarget.transform.position + Main.lockTarget.transform.right * 0.2f + Main.lockTarget.transform.up * -0.4f;
						VRRig.LocalRig.leftHand.rigTarget.transform.rotation = Main.lockTarget.transform.rotation;
						VRRig.LocalRig.rightHand.rigTarget.transform.rotation = Main.lockTarget.transform.rotation;
					}
					else
					{
						VRRig.LocalRig.transform.position = Main.lockTarget.transform.position + Main.lockTarget.transform.forward * (0.2f + Mathf.Sin((float)Time.frameCount / 8f) * 0.1f);
						VRRig.LocalRig.transform.rotation = Main.lockTarget.transform.rotation;
						VRRig.LocalRig.leftHand.rigTarget.transform.position = Main.lockTarget.transform.position + Main.lockTarget.transform.right * -0.2f + Main.lockTarget.transform.up * -0.4f;
						VRRig.LocalRig.rightHand.rigTarget.transform.position = Main.lockTarget.transform.position + Main.lockTarget.transform.right * 0.2f + Main.lockTarget.transform.up * -0.4f;
						VRRig.LocalRig.leftHand.rigTarget.transform.rotation = Quaternion.Euler(Main.lockTarget.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
						VRRig.LocalRig.rightHand.rigTarget.transform.rotation = Quaternion.Euler(Main.lockTarget.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
						VRRig.LocalRig.head.rigTarget.transform.rotation = Main.lockTarget.transform.rotation;
					}
					Movement.FixRigHandRotation();
					Movement.IntercourseNoises();
					VRRig.LocalRig.leftIndex.calcT = 0f;
					VRRig.LocalRig.leftMiddle.calcT = 0f;
					VRRig.LocalRig.leftThumb.calcT = 0f;
					VRRig.LocalRig.leftIndex.LerpFinger(1f, false);
					VRRig.LocalRig.leftMiddle.LerpFinger(1f, false);
					VRRig.LocalRig.leftThumb.LerpFinger(1f, false);
					VRRig.LocalRig.rightIndex.calcT = 0f;
					VRRig.LocalRig.rightMiddle.calcT = 0f;
					VRRig.LocalRig.rightThumb.calcT = 0f;
					VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
					VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
					VRRig.LocalRig.rightThumb.LerpFinger(1f, false);
					VRRig.LocalRig.head.rigTarget.transform.rotation = Main.lockTarget.transform.rotation;
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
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

		// Token: 0x060006B4 RID: 1716 RVA: 0x0003D428 File Offset: 0x0003B628
		public static void IntercourseNoises()
		{
			if (Time.frameCount % 45 == 0)
			{
				if (NetworkSystem.Instance.InRoom)
				{
					GorillaTagger.Instance.myVRRig.SendRPC("RPC_PlayHandTap", RpcTarget.All, new object[]
					{
						64,
						true,
						999999f
					});
					if (Buttons.GetIndex("Splash Intercourse").enabled)
					{
						Fun.BetaWaterSplash(VRRig.LocalRig.transform.position, VRRig.LocalRig.transform.rotation, 4f, 100f, true, false, null, false);
					}
					Main.RPCProtection();
					return;
				}
				VRRig.LocalRig.PlayHandTapLocal(64, true, 999999f);
			}
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x0003D4E6 File Offset: 0x0003B6E6
		public static void IntercourseAll()
		{
			SerializePatch.OverrideSerialization = delegate()
			{
				Main.MassSerialize(true, new PhotonView[]
				{
					VRRig.LocalRig.GetPhotonView()
				}, 0, 0f);
				Vector3 position = VRRig.LocalRig.transform.position;
				Quaternion rotation = VRRig.LocalRig.transform.rotation;
				Vector3 position2 = VRRig.LocalRig.leftHand.rigTarget.position;
				Quaternion rotation2 = VRRig.LocalRig.leftHand.rigTarget.rotation;
				Vector3 position3 = VRRig.LocalRig.rightHand.rigTarget.position;
				Quaternion rotation3 = VRRig.LocalRig.rightHand.rigTarget.rotation;
				Quaternion rotation4 = VRRig.LocalRig.head.rigTarget.transform.rotation;
				foreach (NetPlayer netPlayer in NetworkSystem.Instance.PlayerListOthers)
				{
					VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(netPlayer);
					if (!Buttons.GetIndex("Reverse Intercourse").enabled)
					{
						VRRig.LocalRig.transform.position = vrrigFromPlayer.transform.position + vrrigFromPlayer.transform.forward * -(0.2f + Mathf.Sin((float)Time.frameCount / 8f) * 0.1f);
						VRRig.LocalRig.transform.rotation = vrrigFromPlayer.transform.rotation;
						VRRig.LocalRig.leftHand.rigTarget.transform.position = vrrigFromPlayer.transform.position + vrrigFromPlayer.transform.right * -0.2f + vrrigFromPlayer.transform.up * -0.4f;
						VRRig.LocalRig.rightHand.rigTarget.transform.position = vrrigFromPlayer.transform.position + vrrigFromPlayer.transform.right * 0.2f + vrrigFromPlayer.transform.up * -0.4f;
						VRRig.LocalRig.leftHand.rigTarget.transform.rotation = vrrigFromPlayer.transform.rotation;
						VRRig.LocalRig.rightHand.rigTarget.transform.rotation = vrrigFromPlayer.transform.rotation;
					}
					else
					{
						VRRig.LocalRig.transform.position = vrrigFromPlayer.transform.position + vrrigFromPlayer.transform.forward * (0.2f + Mathf.Sin((float)Time.frameCount / 8f) * 0.1f);
						VRRig.LocalRig.transform.rotation = vrrigFromPlayer.transform.rotation;
						VRRig.LocalRig.leftHand.rigTarget.transform.position = vrrigFromPlayer.transform.position + vrrigFromPlayer.transform.right * -0.2f + vrrigFromPlayer.transform.up * -0.4f;
						VRRig.LocalRig.rightHand.rigTarget.transform.position = vrrigFromPlayer.transform.position + vrrigFromPlayer.transform.right * 0.2f + vrrigFromPlayer.transform.up * -0.4f;
						VRRig.LocalRig.leftHand.rigTarget.transform.rotation = Quaternion.Euler(vrrigFromPlayer.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
						VRRig.LocalRig.rightHand.rigTarget.transform.rotation = Quaternion.Euler(vrrigFromPlayer.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
						VRRig.LocalRig.head.rigTarget.transform.rotation = vrrigFromPlayer.transform.rotation;
					}
					Movement.FixRigHandRotation();
					Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
					{
						TargetActors = new int[]
						{
							netPlayer.ActorNumber
						}
					}, 0, 0f);
				}
				Main.RPCProtection();
				VRRig.LocalRig.transform.position = position;
				VRRig.LocalRig.transform.rotation = rotation;
				VRRig.LocalRig.leftHand.rigTarget.position = position2;
				VRRig.LocalRig.leftHand.rigTarget.rotation = rotation2;
				VRRig.LocalRig.rightHand.rigTarget.position = position3;
				VRRig.LocalRig.rightHand.rigTarget.rotation = rotation3;
				VRRig.LocalRig.head.rigTarget.transform.rotation = rotation4;
				return false;
			};
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x0003D50C File Offset: 0x0003B70C
		public static void PromptForSex()
		{
			Main.Prompt("You have to be age verified to use this mod. Would you like to proceed to the age verification process?", delegate
			{
				NotificationManager.SendNotification("<color=grey>[</color><color=red>SEX</color><color=grey>]</color> A browser tab has been opened on your computer.", -1, true);
				Main.PromptSingle("A browser tab has been opened on your computer. Please go and verify your age.", null, "Ok frick off buddy");
				Application.OpenURL("https://seralyth.software/age_verification");
				CoroutineManager.instance.StartCoroutine(Movement.Sex());
			}, null, "Yes", "No");
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x0003D542 File Offset: 0x0003B742
		public static IEnumerator Sex()
		{
			return new Movement.<Sex>d__456(0);
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x0003D54C File Offset: 0x0003B74C
		public static void HeadGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					VRRig.LocalRig.enabled = false;
					if (!Buttons.GetIndex("Reverse Intercourse").enabled)
					{
						VRRig.LocalRig.transform.position = Main.lockTarget.transform.position + Main.lockTarget.transform.forward * (0.2f + Mathf.Sin((float)Time.frameCount / 8f) * 0.1f) + Main.lockTarget.transform.up * -0.4f;
						VRRig.LocalRig.transform.rotation = Quaternion.Euler(Main.lockTarget.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
						VRRig.LocalRig.leftHand.rigTarget.transform.position = Main.lockTarget.transform.position + Main.lockTarget.transform.right * 0.2f + Main.lockTarget.transform.up * -0.4f;
						VRRig.LocalRig.rightHand.rigTarget.transform.position = Main.lockTarget.transform.position + Main.lockTarget.transform.right * -0.2f + Main.lockTarget.transform.up * -0.4f;
						VRRig.LocalRig.leftHand.rigTarget.transform.rotation = Quaternion.Euler(Main.lockTarget.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
						VRRig.LocalRig.rightHand.rigTarget.transform.rotation = Quaternion.Euler(Main.lockTarget.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
						VRRig.LocalRig.head.rigTarget.transform.rotation = Quaternion.Euler(Main.lockTarget.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
					}
					else
					{
						VRRig.LocalRig.transform.position = Main.lockTarget.transform.position + Main.lockTarget.transform.forward * (0.2f + Mathf.Sin((float)Time.frameCount / 8f) * 0.1f) + Main.lockTarget.transform.up * 0.4f;
						VRRig.LocalRig.transform.rotation = Quaternion.Euler(Main.lockTarget.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
						VRRig.LocalRig.leftHand.rigTarget.transform.position = Main.lockTarget.transform.position + Main.lockTarget.transform.right * 0.2f + Main.lockTarget.transform.up * 0.4f;
						VRRig.LocalRig.rightHand.rigTarget.transform.position = Main.lockTarget.transform.position + Main.lockTarget.transform.right * -0.2f + Main.lockTarget.transform.up * 0.4f;
						VRRig.LocalRig.leftHand.rigTarget.transform.rotation = Quaternion.Euler(Main.lockTarget.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
						VRRig.LocalRig.rightHand.rigTarget.transform.rotation = Quaternion.Euler(Main.lockTarget.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
						VRRig.LocalRig.head.rigTarget.transform.rotation = Quaternion.Euler(Main.lockTarget.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
					}
					VRRig.LocalRig.leftIndex.calcT = 0f;
					VRRig.LocalRig.leftMiddle.calcT = 0f;
					VRRig.LocalRig.leftThumb.calcT = 0f;
					VRRig.LocalRig.leftIndex.LerpFinger(1f, false);
					VRRig.LocalRig.leftMiddle.LerpFinger(1f, false);
					VRRig.LocalRig.leftThumb.LerpFinger(1f, false);
					VRRig.LocalRig.rightIndex.calcT = 0f;
					VRRig.LocalRig.rightMiddle.calcT = 0f;
					VRRig.LocalRig.rightThumb.calcT = 0f;
					VRRig.LocalRig.rightIndex.LerpFinger(1f, false);
					VRRig.LocalRig.rightMiddle.LerpFinger(1f, false);
					VRRig.LocalRig.rightThumb.LerpFinger(1f, false);
					Movement.FixRigHandRotation();
					Movement.IntercourseNoises();
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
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

		// Token: 0x060006B9 RID: 1721 RVA: 0x0003DBD1 File Offset: 0x0003BDD1
		public static void HeadAll()
		{
			SerializePatch.OverrideSerialization = delegate()
			{
				Main.MassSerialize(true, new PhotonView[]
				{
					VRRig.LocalRig.GetPhotonView()
				}, 0, 0f);
				Vector3 position = VRRig.LocalRig.transform.position;
				Quaternion rotation = VRRig.LocalRig.transform.rotation;
				Vector3 position2 = VRRig.LocalRig.leftHand.rigTarget.position;
				Quaternion rotation2 = VRRig.LocalRig.leftHand.rigTarget.rotation;
				Vector3 position3 = VRRig.LocalRig.rightHand.rigTarget.position;
				Quaternion rotation3 = VRRig.LocalRig.rightHand.rigTarget.rotation;
				Quaternion rotation4 = VRRig.LocalRig.head.rigTarget.transform.rotation;
				foreach (NetPlayer netPlayer in NetworkSystem.Instance.PlayerListOthers)
				{
					VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(netPlayer);
					if (!Buttons.GetIndex("Reverse Intercourse").enabled)
					{
						VRRig.LocalRig.transform.position = vrrigFromPlayer.transform.position + vrrigFromPlayer.transform.forward * (0.2f + Mathf.Sin((float)Time.frameCount / 8f) * 0.1f) + vrrigFromPlayer.transform.up * -0.4f;
						VRRig.LocalRig.transform.rotation = Quaternion.Euler(vrrigFromPlayer.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
						VRRig.LocalRig.leftHand.rigTarget.transform.position = vrrigFromPlayer.transform.position + vrrigFromPlayer.transform.right * 0.2f + vrrigFromPlayer.transform.up * -0.4f;
						VRRig.LocalRig.rightHand.rigTarget.transform.position = vrrigFromPlayer.transform.position + vrrigFromPlayer.transform.right * -0.2f + vrrigFromPlayer.transform.up * -0.4f;
						VRRig.LocalRig.leftHand.rigTarget.transform.rotation = Quaternion.Euler(vrrigFromPlayer.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
						VRRig.LocalRig.rightHand.rigTarget.transform.rotation = Quaternion.Euler(vrrigFromPlayer.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
						VRRig.LocalRig.head.rigTarget.transform.rotation = Quaternion.Euler(vrrigFromPlayer.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
					}
					else
					{
						VRRig.LocalRig.transform.position = vrrigFromPlayer.transform.position + vrrigFromPlayer.transform.forward * (0.2f + Mathf.Sin((float)Time.frameCount / 8f) * 0.1f) + vrrigFromPlayer.transform.up * 0.4f;
						VRRig.LocalRig.transform.rotation = Quaternion.Euler(vrrigFromPlayer.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
						VRRig.LocalRig.leftHand.rigTarget.transform.position = vrrigFromPlayer.transform.position + vrrigFromPlayer.transform.right * 0.2f + vrrigFromPlayer.transform.up * 0.4f;
						VRRig.LocalRig.rightHand.rigTarget.transform.position = vrrigFromPlayer.transform.position + vrrigFromPlayer.transform.right * -0.2f + vrrigFromPlayer.transform.up * 0.4f;
						VRRig.LocalRig.leftHand.rigTarget.transform.rotation = Quaternion.Euler(vrrigFromPlayer.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
						VRRig.LocalRig.rightHand.rigTarget.transform.rotation = Quaternion.Euler(vrrigFromPlayer.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
						VRRig.LocalRig.head.rigTarget.transform.rotation = Quaternion.Euler(vrrigFromPlayer.transform.rotation.eulerAngles + new Vector3(0f, 180f, 0f));
					}
					Movement.FixRigHandRotation();
					Main.SendSerialize(VRRig.LocalRig.GetPhotonView(), new RaiseEventOptions
					{
						TargetActors = new int[]
						{
							netPlayer.ActorNumber
						}
					}, 0, 0f);
				}
				Main.RPCProtection();
				VRRig.LocalRig.transform.position = position;
				VRRig.LocalRig.transform.rotation = rotation;
				VRRig.LocalRig.leftHand.rigTarget.position = position2;
				VRRig.LocalRig.leftHand.rigTarget.rotation = rotation2;
				VRRig.LocalRig.rightHand.rigTarget.position = position3;
				VRRig.LocalRig.rightHand.rigTarget.rotation = rotation3;
				VRRig.LocalRig.head.rigTarget.transform.rotation = rotation4;
				return false;
			};
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x0003DBF7 File Offset: 0x0003BDF7
		public static void RemoveCopy()
		{
			Main.gunLocked = false;
			Main.lockTarget = null;
			VRRig.LocalRig.enabled = true;
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x0003DC10 File Offset: 0x0003BE10
		public static void SpazHead()
		{
			if (VRRig.LocalRig.enabled)
			{
				VRRig.LocalRig.head.trackingRotationOffset.x = Random.Range(0f, 360f);
				VRRig.LocalRig.head.trackingRotationOffset.y = Random.Range(0f, 360f);
				VRRig.LocalRig.head.trackingRotationOffset.z = Random.Range(0f, 360f);
				return;
			}
			VRRig.LocalRig.head.rigTarget.transform.rotation = RandomUtilities.RandomQuaternion(360f);
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x0003DCB8 File Offset: 0x0003BEB8
		public static void RandomSpazHead()
		{
			if (Movement.headspazType)
			{
				Movement.SpazHead();
				if (Time.time > Movement.headspazDelay)
				{
					Movement.headspazType = false;
					Movement.headspazDelay = Time.time + Random.Range(1000f, 4000f) / 1000f;
					return;
				}
			}
			else
			{
				Fun.FixHead();
				if (Time.time > Movement.headspazDelay)
				{
					Movement.headspazType = true;
					Movement.headspazDelay = Time.time + Random.Range(200f, 1000f) / 1000f;
				}
			}
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x0003DD3B File Offset: 0x0003BF3B
		public static void EnableSpazHead()
		{
			Movement.headoffs = VRRig.LocalRig.head.trackingPositionOffset;
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x0003DD54 File Offset: 0x0003BF54
		public static void SpazHeadPosition()
		{
			VRRig.LocalRig.head.trackingPositionOffset = Movement.headoffs + new Vector3(Random.Range(-0.1f, 0.1f), Random.Range(-0.1f, 0.1f), Random.Range(-0.1f, 0.1f));
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x0003DDAC File Offset: 0x0003BFAC
		public static void FixHeadPosition()
		{
			VRRig.LocalRig.head.trackingPositionOffset = Movement.headoffs;
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x0003DDC4 File Offset: 0x0003BFC4
		public static void RandomSpazHeadPosition()
		{
			if (Movement.headspazType)
			{
				Movement.SpazHeadPosition();
				if (Time.time > Movement.headspazDelay)
				{
					Movement.headspazType = false;
					Movement.headspazDelay = Time.time + Random.Range(1000f, 4000f) / 1000f;
					return;
				}
			}
			else
			{
				Movement.FixHeadPosition();
				if (Time.time > Movement.headspazDelay)
				{
					Movement.headspazType = true;
					Movement.headspazDelay = Time.time + Random.Range(200f, 1000f) / 1000f;
				}
			}
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x0003DE48 File Offset: 0x0003C048
		public static void LaggyRig()
		{
			VRRig.LocalRig.enabled = false;
			Main.ghostException = true;
			if (Time.time > Movement.laggyRigDelay)
			{
				VRRig.LocalRig.enabled = true;
				VRRig.LocalRig.PostTick();
				VRRig.LocalRig.enabled = false;
				Movement.laggyRigDelay = Time.time + 0.5f;
			}
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x0003DEA4 File Offset: 0x0003C0A4
		public static void UpdateRig()
		{
			VRRig.LocalRig.enabled = false;
			Main.ghostException = true;
			if (Main.rightPrimary && !Movement.wasRightPrimaryPressed)
			{
				VRRig.LocalRig.enabled = true;
				VRRig.LocalRig.PostTick();
				VRRig.LocalRig.enabled = false;
			}
			Movement.wasRightPrimaryPressed = Main.rightPrimary;
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x0003DEFA File Offset: 0x0003C0FA
		public static void ApplyMultiplicationAmount(int index)
		{
			Movement.multiplicationAmount = index;
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x0003E6BC File Offset: 0x0003C8BC
		[CompilerGenerated]
		internal static void <PunchMod>g__HandlePunch|331_1(Transform handTransform, ref Vector3 lastPos, Vector3 localBodyPos)
		{
			Vector3 position = handTransform.position;
			if (Vector3.Distance(position, localBodyPos) < 0.25f)
			{
				if (Buttons.GetIndex("Graphic Punch Mod").enabled)
				{
					Projectiles.SendProjectile(Projectiles.FindProjectile("Apple"), VRRig.LocalRig.headMesh.transform.position, Vector3.down * 600f, new Color?(new Color32(100, 0, 0, byte.MaxValue)), null, Projectiles.ThrowableHand.Dynamic, false);
				}
				GorillaTagger.Instance.rigidbody.linearVelocity += Vector3.Normalize(position - lastPos) * 10f;
			}
			lastPos = position;
		}

		// Token: 0x04000268 RID: 616
		public static int platformMode;

		// Token: 0x04000269 RID: 617
		public static readonly string[] PlatformTypeNames = new string[]
		{
			"Normal",
			"Invisible",
			"Rainbow",
			"Random Color",
			"Noclip",
			"Glass",
			"Projectile"
		};

		// Token: 0x0400026A RID: 618
		public static int platformShape;

		// Token: 0x0400026B RID: 619
		public static readonly string[] PlatformShapeNames = new string[]
		{
			"Sphere",
			"Cube",
			"Cylinder",
			"Legacy",
			"Small",
			"Long",
			"1x1",
			"Massive"
		};

		// Token: 0x0400026C RID: 620
		public static int flySpeedCycle = 1;

		// Token: 0x0400026D RID: 621
		public static float _flySpeed = 10f;

		// Token: 0x0400026E RID: 622
		public static int speedboostCycle = 1;

		// Token: 0x0400026F RID: 623
		public static float jspeed = 7.5f;

		// Token: 0x04000270 RID: 624
		public static float jmulti = 1.1f;

		// Token: 0x04000271 RID: 625
		public static int longarmCycle = 2;

		// Token: 0x04000272 RID: 626
		public static float armlength = 1.25f;

		// Token: 0x04000273 RID: 627
		public static GameObject leftplat;

		// Token: 0x04000274 RID: 628
		public static GameObject rightplat;

		// Token: 0x04000275 RID: 629
		private static readonly Dictionary<bool, List<GameObject>> frozonicPlatforms = new Dictionary<bool, List<GameObject>>();

		// Token: 0x04000276 RID: 630
		private static readonly Dictionary<bool, int> platformIndex = new Dictionary<bool, int>();

		// Token: 0x04000277 RID: 631
		public static readonly float[] SpeedBoostAmounts = new float[]
		{
			2f,
			7.5f,
			8f,
			9f,
			200f
		};

		// Token: 0x04000278 RID: 632
		public static readonly float[] SpeedBoostMultipliers = new float[]
		{
			0.5f,
			1.1f,
			1.5f,
			2f,
			10f
		};

		// Token: 0x04000279 RID: 633
		public static readonly string[] SpeedBoostNames = new string[]
		{
			"Slow",
			"Normal",
			"Middle",
			"Fast",
			"Ultra Fast"
		};

		// Token: 0x0400027A RID: 634
		public static readonly float[] FlySpeedAmounts = new float[]
		{
			5f,
			10f,
			30f,
			60f,
			0.5f
		};

		// Token: 0x0400027B RID: 635
		public static readonly string[] FlySpeedNames = new string[]
		{
			"Slow",
			"Normal",
			"Fast",
			"Extra Fast",
			"Extra Slow"
		};

		// Token: 0x0400027C RID: 636
		public static int playspaceAbuseIndex;

		// Token: 0x0400027D RID: 637
		public static readonly float[] PlayspaceAbuseAmounts = new float[]
		{
			0.004f,
			0.01f,
			0.1f,
			0.001f,
			0.002f
		};

		// Token: 0x0400027E RID: 638
		public static readonly string[] PlayspaceAbuseNames = new string[]
		{
			"Normal",
			"Fast",
			"Extra Fast",
			"Extra Slow",
			"Slow"
		};

		// Token: 0x0400027F RID: 639
		public static readonly float[] ArmLengthAmounts = new float[]
		{
			0.75f,
			1.1f,
			1.25f,
			1.5f,
			2f
		};

		// Token: 0x04000280 RID: 640
		public static readonly string[] ArmLengthNames = new string[]
		{
			"Shorter",
			"Unnoticable",
			"Normal",
			"Long",
			"Extreme"
		};

		// Token: 0x04000281 RID: 641
		public static bool noclip;

		// Token: 0x04000282 RID: 642
		public static float startX = -1f;

		// Token: 0x04000283 RID: 643
		public static float startY = -1f;

		// Token: 0x04000284 RID: 644
		public static float subThingy;

		// Token: 0x04000285 RID: 645
		public static float subThingyZ;

		// Token: 0x04000286 RID: 646
		public static Vector3 lastPosition = Vector3.zero;

		// Token: 0x04000287 RID: 647
		private const float AdvancedWASDFlyMouseSensitivity = 0.08f;

		// Token: 0x04000288 RID: 648
		private const float AdvancedWASDFlySpeed = 10f;

		// Token: 0x04000289 RID: 649
		private const float AdvancedWASDFlyBoostSpeed = 40f;

		// Token: 0x0400028A RID: 650
		private const float AdvancedWASDFlyHandRadius = 0.075f;

		// Token: 0x0400028B RID: 651
		private const float AdvancedWASDFlySkinWidth = 0.0025f;

		// Token: 0x0400028C RID: 652
		private const float AdvancedWASDFlyHandIgnoreDistance = 2f;

		// Token: 0x0400028D RID: 653
		private static readonly Dictionary<Transform, Vector3> advancedWASDHandPositions = new Dictionary<Transform, Vector3>();

		// Token: 0x0400028E RID: 654
		private static SphereCollider advancedWASDHandProbe;

		// Token: 0x0400028F RID: 655
		private static Vector3 advancedWASDBaseLeft;

		// Token: 0x04000290 RID: 656
		private static Vector3 advancedWASDBaseRight;

		// Token: 0x04000291 RID: 657
		private static bool advancedWASDBaseCaptured;

		// Token: 0x04000292 RID: 658
		private static float driveSpeed;

		// Token: 0x04000293 RID: 659
		public static int driveInt;

		// Token: 0x04000294 RID: 660
		public static readonly float[] DriveSpeedAmounts = new float[]
		{
			10f,
			30f,
			50f,
			100f,
			3f
		};

		// Token: 0x04000295 RID: 661
		public static readonly string[] DriveSpeedNames = new string[]
		{
			"Normal",
			"Fast",
			"Ultra Fast",
			"The Flash",
			"Slow"
		};

		// Token: 0x04000296 RID: 662
		public static int fastRopesInt;

		// Token: 0x04000297 RID: 663
		public static readonly float[] FastRopesSpeedAmounts = new float[]
		{
			5f,
			10f,
			30f
		};

		// Token: 0x04000298 RID: 664
		public static readonly string[] FastRopesSpeedNames = new string[]
		{
			"Normal",
			"Fast",
			"Ultra Fast"
		};

		// Token: 0x04000299 RID: 665
		public static Vector2 driveLerpDirection = Vector2.zero;

		// Token: 0x0400029A RID: 666
		private static bool previousDash;

		// Token: 0x0400029B RID: 667
		private static readonly float revCooldown = 0.5f;

		// Token: 0x0400029C RID: 668
		private static float nextrevTime = 0f;

		// Token: 0x0400029D RID: 669
		private static float flapTime;

		// Token: 0x0400029E RID: 670
		private static float loaoalsode;

		// Token: 0x0400029F RID: 671
		public static Vector3 rightgrapplePoint;

		// Token: 0x040002A0 RID: 672
		public static Vector3 leftgrapplePoint;

		// Token: 0x040002A1 RID: 673
		public static SpringJoint rightjoint;

		// Token: 0x040002A2 RID: 674
		public static SpringJoint leftjoint;

		// Token: 0x040002A3 RID: 675
		public static bool isLeftGrappling;

		// Token: 0x040002A4 RID: 676
		public static bool isRightGrappling;

		// Token: 0x040002A5 RID: 677
		public static GameObject portalGun;

		// Token: 0x040002A6 RID: 678
		public static GameObject bluePortal;

		// Token: 0x040002A7 RID: 679
		public static GameObject orangePortal;

		// Token: 0x040002A8 RID: 680
		public static GameObject crosshair;

		// Token: 0x040002A9 RID: 681
		public static bool playedOpen;

		// Token: 0x040002AA RID: 682
		public static bool flipped;

		// Token: 0x040002AB RID: 683
		public static bool inPortal;

		// Token: 0x040002AC RID: 684
		public static float portalDelay;

		// Token: 0x040002AD RID: 685
		public static float flipDelay;

		// Token: 0x040002AE RID: 686
		private static List<Vector3> posArchive;

		// Token: 0x040002AF RID: 687
		public static Vector3 leftPos = Vector3.zero;

		// Token: 0x040002B0 RID: 688
		public static Vector3 rightPos = Vector3.zero;

		// Token: 0x040002B1 RID: 689
		public static bool lastOnBranch;

		// Token: 0x040002B2 RID: 690
		private static readonly List<object[]> playerPositions = new List<object[]>();

		// Token: 0x040002B3 RID: 691
		public static float macroPlaybackRange = 1f;

		// Token: 0x040002B4 RID: 692
		public static int macroPlaybackRangeIndex = 1;

		// Token: 0x040002B5 RID: 693
		public static readonly float[] MacroPlaybackRangeAmounts = new float[]
		{
			0.5f,
			1f,
			2f,
			3f,
			0.25f
		};

		// Token: 0x040002B6 RID: 694
		public static readonly string[] MacroPlaybackRangeNames = new string[]
		{
			"Small",
			"Normal",
			"Large",
			"Extra Large",
			"Extra Small"
		};

		// Token: 0x040002B7 RID: 695
		public static Dictionary<string, Movement.Macro> macros = new Dictionary<string, Movement.Macro>();

		// Token: 0x040002B8 RID: 696
		public static bool recordingMacro;

		// Token: 0x040002B9 RID: 697
		public static float positionDelay;

		// Token: 0x040002BA RID: 698
		public const float defaultMacroStep = 0.05f;

		// Token: 0x040002BB RID: 699
		public static List<Movement.PlayerPosition> recordingData = new List<Movement.PlayerPosition>();

		// Token: 0x040002BC RID: 700
		public static Coroutine activeMacro;

		// Token: 0x040002BD RID: 701
		public static bool frameStepper;

		// Token: 0x040002BE RID: 702
		public static bool midpointMacros;

		// Token: 0x040002BF RID: 703
		public static bool didMacro;

		// Token: 0x040002C0 RID: 704
		public static bool directionBased;

		// Token: 0x040002C1 RID: 705
		private static bool frameCompleted;

		// Token: 0x040002C2 RID: 706
		private static bool frameStepperNotified;

		// Token: 0x040002C3 RID: 707
		private static Vector3 walkPos;

		// Token: 0x040002C4 RID: 708
		private static Vector3 walkNormal;

		// Token: 0x040002C5 RID: 709
		public static int wallWalkStrengthIndex = 2;

		// Token: 0x040002C6 RID: 710
		private static float wallWalkStrength = 9.81f;

		// Token: 0x040002C7 RID: 711
		public static bool leftWallWalk;

		// Token: 0x040002C8 RID: 712
		public static bool bothWallWalk;

		// Token: 0x040002C9 RID: 713
		public static readonly float[] WallWalkStrengthAmounts = new float[]
		{
			2f,
			5f,
			9.81f,
			15f,
			50f
		};

		// Token: 0x040002CA RID: 714
		public static readonly string[] WallWalkStrengthNames = new string[]
		{
			"Very Weak",
			"Weak",
			"Normal",
			"Strong",
			"Very Strong"
		};

		// Token: 0x040002CB RID: 715
		private static Quaternion spiderRot;

		// Token: 0x040002CC RID: 716
		private static Quaternion tappedRot;

		// Token: 0x040002CD RID: 717
		private static int rememberPageNumber;

		// Token: 0x040002CE RID: 718
		public static readonly Dictionary<string, GTZone> mapData = new Dictionary<string, GTZone>
		{
			{
				"Forest",
				GTZone.forest
			},
			{
				"Ranked Forest",
				GTZone.ranked
			},
			{
				"City",
				GTZone.city
			},
			{
				"Canyons",
				GTZone.canyon
			},
			{
				"Clouds",
				GTZone.skyJungle
			},
			{
				"Caves",
				GTZone.cave
			},
			{
				"Beach",
				GTZone.beach
			},
			{
				"Mountains",
				GTZone.mountain
			},
			{
				"Basement",
				GTZone.basement
			},
			{
				"Metropolis",
				GTZone.Metropolis
			},
			{
				"Arcade",
				GTZone.arcade
			},
			{
				"Critters",
				GTZone.critters
			},
			{
				"Skate Park",
				GTZone.hoverboard
			},
			{
				"Monke Blocks",
				GTZone.monkeBlocks
			},
			{
				"Ghost Reactor",
				GTZone.ghostReactor
			},
			{
				"Rotating",
				GTZone.rotating
			},
			{
				"Bayou",
				GTZone.bayou
			},
			{
				"Virtual Stump",
				GTZone.customMaps
			},
			{
				"GTFC",
				GTZone.GTFC
			},
			{
				"Lava Forest",
				GTZone.VIMExperience1
			},
			{
				"Space Map",
				GTZone.spaceMap
			}
		};

		// Token: 0x040002CF RID: 719
		public static bool previousTeleportTrigger;

		// Token: 0x040002D0 RID: 720
		public static GameObject CheckPoint;

		// Token: 0x040002D1 RID: 721
		public static int selectedCheckpoint = -1;

		// Token: 0x040002D2 RID: 722
		public static float selectedCheckpointDelay;

		// Token: 0x040002D3 RID: 723
		public static readonly List<GameObject> checkpoints = new List<GameObject>();

		// Token: 0x040002D4 RID: 724
		public static GameObject BombObject;

		// Token: 0x040002D5 RID: 725
		private static GameObject pearl;

		// Token: 0x040002D6 RID: 726
		private static Texture2D pearltxt;

		// Token: 0x040002D7 RID: 727
		private static Material pearlmat;

		// Token: 0x040002D8 RID: 728
		private static bool isrighthandedpearl;

		// Token: 0x040002D9 RID: 729
		public static Playspace playspace;

		// Token: 0x040002DA RID: 730
		private static readonly HashSet<MeshCollider> colliders = new HashSet<MeshCollider>();

		// Token: 0x040002DB RID: 731
		public static readonly List<GameObject> forestColliders = new List<GameObject>();

		// Token: 0x040002DC RID: 732
		public static bool wasDisabledAlready;

		// Token: 0x040002DD RID: 733
		public static bool invisMonke;

		// Token: 0x040002DE RID: 734
		public static bool lastHit;

		// Token: 0x040002DF RID: 735
		public static bool lastHit2;

		// Token: 0x040002E0 RID: 736
		private static bool ghostMonke;

		// Token: 0x040002E1 RID: 737
		public static Vector3 offsetLH = Vector3.zero;

		// Token: 0x040002E2 RID: 738
		public static Vector3 offsetRH = Vector3.zero;

		// Token: 0x040002E3 RID: 739
		public static Vector3 offsetH = Vector3.zero;

		// Token: 0x040002E4 RID: 740
		public static Vector3? startPosition;

		// Token: 0x040002E5 RID: 741
		public static GameObject recBodyRotary;

		// Token: 0x040002E6 RID: 742
		public static Vector3 stillBeybladeStartPos = Vector3.zero;

		// Token: 0x040002E7 RID: 743
		private static Vector3 headPos = Vector3.zero;

		// Token: 0x040002E8 RID: 744
		private static Vector3 headRot = Vector3.zero;

		// Token: 0x040002E9 RID: 745
		private static Vector3 handPos_L = Vector3.zero;

		// Token: 0x040002EA RID: 746
		private static Vector3 handRot_L = Vector3.zero;

		// Token: 0x040002EB RID: 747
		private static Vector3 handPos_R = Vector3.zero;

		// Token: 0x040002EC RID: 748
		private static Vector3 handRot_R = Vector3.zero;

		// Token: 0x040002ED RID: 749
		private static bool hasAdded;

		// Token: 0x040002EE RID: 750
		public static float beesDelay;

		// Token: 0x040002EF RID: 751
		public static float sizeScale = 1f;

		// Token: 0x040002F0 RID: 752
		private static Quaternion? vrrigJoystickRot;

		// Token: 0x040002F1 RID: 753
		private static Quaternion? bodyJoystickRot;

		// Token: 0x040002F2 RID: 754
		private static bool flipping;

		// Token: 0x040002F3 RID: 755
		private static float flipStart;

		// Token: 0x040002F4 RID: 756
		private static Quaternion flipFrom;

		// Token: 0x040002F5 RID: 757
		private static Vector3 flipAxis;

		// Token: 0x040002F6 RID: 758
		private const float flipDuration = 1f;

		// Token: 0x040002F7 RID: 759
		private static readonly Dictionary<GorillaSurfaceOverride, float> velocityArchive = new Dictionary<GorillaSurfaceOverride, float>();

		// Token: 0x040002F8 RID: 760
		public static GameObject stickpart;

		// Token: 0x040002F9 RID: 761
		private static bool leftisclimbing;

		// Token: 0x040002FA RID: 762
		private static bool rightisclimbing;

		// Token: 0x040002FB RID: 763
		private static GameObject climb;

		// Token: 0x040002FC RID: 764
		public static float oldSlide;

		// Token: 0x040002FD RID: 765
		public static readonly Vector3[] lastLeft = new Vector3[]
		{
			Vector3.zero,
			Vector3.zero,
			Vector3.zero,
			Vector3.zero,
			Vector3.zero,
			Vector3.zero,
			Vector3.zero,
			Vector3.zero,
			Vector3.zero,
			Vector3.zero
		};

		// Token: 0x040002FE RID: 766
		public static readonly Vector3[] lastRight = new Vector3[]
		{
			Vector3.zero,
			Vector3.zero,
			Vector3.zero,
			Vector3.zero,
			Vector3.zero,
			Vector3.zero,
			Vector3.zero,
			Vector3.zero,
			Vector3.zero,
			Vector3.zero
		};

		// Token: 0x040002FF RID: 767
		private static VRRig sithlord;

		// Token: 0x04000300 RID: 768
		private static bool sithright;

		// Token: 0x04000301 RID: 769
		private static float sithdist = 1f;

		// Token: 0x04000302 RID: 770
		public static readonly Dictionary<VRRig, List<GameObject>> RigColliders = new Dictionary<VRRig, List<GameObject>>();

		// Token: 0x04000303 RID: 771
		public static int pullPowerInt;

		// Token: 0x04000304 RID: 772
		public static readonly float[] PullModPowers = new float[]
		{
			0.05f,
			0.1f,
			0.2f,
			0.4f
		};

		// Token: 0x04000305 RID: 773
		public static readonly string[] PullModPowerNames = new string[]
		{
			"Normal",
			"Medium",
			"Strong",
			"Powerful"
		};

		// Token: 0x04000306 RID: 774
		private static float pullPower = 0.05f;

		// Token: 0x04000307 RID: 775
		private static readonly Dictionary<bool, bool> previousTouchingGround = new Dictionary<bool, bool>();

		// Token: 0x04000308 RID: 776
		public static GameObject leftThrow;

		// Token: 0x04000309 RID: 777
		public static GameObject rightThrow;

		// Token: 0x0400030A RID: 778
		public static GameObject flickLeft;

		// Token: 0x0400030B RID: 779
		public static GameObject flickRight;

		// Token: 0x0400030C RID: 780
		private static Quaternion initialRotationLeft = Quaternion.identity;

		// Token: 0x0400030D RID: 781
		private static Quaternion initialRotationRight = Quaternion.identity;

		// Token: 0x0400030E RID: 782
		public static bool passWorldScaleCheck;

		// Token: 0x0400030F RID: 783
		private static Vector3? lastFramePosition;

		// Token: 0x04000310 RID: 784
		private static bool wasHandsNearHead;

		// Token: 0x04000311 RID: 785
		public static float extendingTime;

		// Token: 0x04000312 RID: 786
		public static GameObject lvT;

		// Token: 0x04000313 RID: 787
		public static GameObject rvT;

		// Token: 0x04000314 RID: 788
		public static float predCount = 0.0125f;

		// Token: 0x04000315 RID: 789
		public static int predInt = 1;

		// Token: 0x04000316 RID: 790
		public static readonly float[] PredictionAmounts = new float[]
		{
			0.00625f,
			0.0125f,
			0.025f,
			0.05f
		};

		// Token: 0x04000317 RID: 791
		public static readonly string[] PredictionAmountNames = new string[]
		{
			"Low",
			"Normal",
			"High",
			"Extreme"
		};

		// Token: 0x04000318 RID: 792
		public static int fakeLagDelayIndex = 10;

		// Token: 0x04000319 RID: 793
		private static float fakeLagDelay = 1f;

		// Token: 0x0400031A RID: 794
		public static bool isBlinking;

		// Token: 0x0400031B RID: 795
		public static int timerPowerIndex = 15;

		// Token: 0x0400031C RID: 796
		private static float timerPower = 1.5f;

		// Token: 0x0400031D RID: 797
		public static Vector3? longJumpPower;

		// Token: 0x0400031E RID: 798
		public static float? keepVelocityUntil;

		// Token: 0x0400031F RID: 799
		public static Vector3? velocity;

		// Token: 0x04000320 RID: 800
		public static float playspaceAbusePower = 0.004f;

		// Token: 0x04000321 RID: 801
		private static float preBounciness;

		// Token: 0x04000322 RID: 802
		private static PhysicsMaterialCombine whateverthisis = PhysicsMaterialCombine.Maximum;

		// Token: 0x04000323 RID: 803
		private static float preFrictiness;

		// Token: 0x04000324 RID: 804
		public static GameObject airSwimPart;

		// Token: 0x04000325 RID: 805
		private static List<float> waterSurfaceJumpAmount;

		// Token: 0x04000326 RID: 806
		private static List<float> waterSurfaceJumpMaxSpeed;

		// Token: 0x04000327 RID: 807
		public static readonly Dictionary<VRRig, Vector3> followPositions = new Dictionary<VRRig, Vector3>();

		// Token: 0x04000328 RID: 808
		public static bool tinnitusSelf;

		// Token: 0x04000329 RID: 809
		public static int targetHz = 4000;

		// Token: 0x0400032A RID: 810
		public static Dictionary<Guid, VoiceManager.Clip> tinnitus = new Dictionary<Guid, VoiceManager.Clip>();

		// Token: 0x0400032B RID: 811
		private static float hoverboardSpawnDelay;

		// Token: 0x0400032C RID: 812
		private static float soundSpamDelay;

		// Token: 0x0400032D RID: 813
		public static float headspazDelay;

		// Token: 0x0400032E RID: 814
		public static bool headspazType;

		// Token: 0x0400032F RID: 815
		private static Vector3 headoffs = Vector3.zero;

		// Token: 0x04000330 RID: 816
		public static float laggyRigDelay;

		// Token: 0x04000331 RID: 817
		public static bool wasRightPrimaryPressed;

		// Token: 0x04000332 RID: 818
		public static int multiplicationAmount = 15;

		// Token: 0x02000223 RID: 547
		public struct PlayerPosition
		{
			// Token: 0x0600123D RID: 4669 RVA: 0x000C05AC File Offset: 0x000BE7AC
			public readonly void MoveTo()
			{
				Main.TeleportPlayer(this.position, false);
				GorillaTagger.Instance.rigidbody.linearVelocity = this.velocity;
				GorillaTagger.Instance.leftHandTransform.position = this.leftHand.Item1;
				GorillaTagger.Instance.leftHandTransform.rotation = this.leftHand.Item2;
				GorillaTagger.Instance.rightHandTransform.position = this.rightHand.Item1;
				GorillaTagger.Instance.rightHandTransform.rotation = this.rightHand.Item2;
				ControllerInputPoller.instance.leftControllerGripFloat = (this.leftGrip ? 1f : 0f);
				ControllerInputPoller.instance.rightControllerGripFloat = (this.rightGrip ? 1f : 0f);
				ControllerInputPoller.instance.leftControllerIndexFloat = (this.leftTrigger ? 1f : 0f);
				ControllerInputPoller.instance.rightControllerIndexFloat = (this.rightTrigger ? 1f : 0f);
			}

			// Token: 0x0600123E RID: 4670 RVA: 0x000C06C4 File Offset: 0x000BE8C4
			public static Movement.PlayerPosition CurrentPosition()
			{
				return new Movement.PlayerPosition
				{
					position = GorillaTagger.Instance.bodyCollider.transform.position,
					velocity = GorillaTagger.Instance.rigidbody.linearVelocity,
					leftHand = new ValueTuple<Vector3, Quaternion>(GorillaTagger.Instance.leftHandTransform.position, GorillaTagger.Instance.leftHandTransform.rotation),
					rightHand = new ValueTuple<Vector3, Quaternion>(GorillaTagger.Instance.rightHandTransform.position, GorillaTagger.Instance.rightHandTransform.rotation),
					leftGrip = Main.leftGrab,
					rightGrip = Main.rightGrab,
					leftTrigger = false,
					rightTrigger = (Main.rightTrigger > 0.5f)
				};
			}

			// Token: 0x0600123F RID: 4671 RVA: 0x000C0794 File Offset: 0x000BE994
			public readonly JObject ToJObject()
			{
				JObject jobject = new JObject();
				jobject["position"] = Movement.PlayerPosition.Vec3ToJObject(this.position);
				jobject["velocity"] = Movement.PlayerPosition.Vec3ToJObject(this.velocity);
				string text = "leftHand";
				JObject jobject2 = new JObject();
				jobject2["position"] = Movement.PlayerPosition.Vec3ToJObject(this.leftHand.Item1);
				jobject2["rotation"] = Movement.PlayerPosition.QuatToJObject(this.leftHand.Item2);
				jobject[text] = jobject2;
				string text2 = "rightHand";
				JObject jobject3 = new JObject();
				jobject3["position"] = Movement.PlayerPosition.Vec3ToJObject(this.rightHand.Item1);
				jobject3["rotation"] = Movement.PlayerPosition.QuatToJObject(this.rightHand.Item2);
				jobject[text2] = jobject3;
				jobject["leftGrip"] = this.leftGrip;
				jobject["rightGrip"] = this.rightGrip;
				jobject["leftTrigger"] = this.leftTrigger;
				jobject["rightTrigger"] = this.rightTrigger;
				return jobject;
			}

			// Token: 0x06001240 RID: 4672 RVA: 0x000C08B8 File Offset: 0x000BEAB8
			public static Movement.PlayerPosition FromJObject(JObject obj)
			{
				Movement.PlayerPosition result = new Movement.PlayerPosition
				{
					position = Movement.PlayerPosition.JObjectToVec3((JObject)obj["position"]),
					velocity = Movement.PlayerPosition.JObjectToVec3((JObject)obj["velocity"]),
					leftHand = new ValueTuple<Vector3, Quaternion>(Movement.PlayerPosition.JObjectToVec3((JObject)obj["leftHand"]["position"]), Movement.PlayerPosition.JObjectToQuat((JObject)obj["leftHand"]["rotation"])),
					rightHand = new ValueTuple<Vector3, Quaternion>(Movement.PlayerPosition.JObjectToVec3((JObject)obj["rightHand"]["position"]), Movement.PlayerPosition.JObjectToQuat((JObject)obj["rightHand"]["rotation"]))
				};
				if (obj["leftGrip"] != null)
				{
					result.leftGrip = (bool)obj["leftGrip"];
				}
				if (obj["rightGrip"] != null)
				{
					result.rightGrip = (bool)obj["rightGrip"];
				}
				if (obj["leftTrigger"] != null)
				{
					result.leftTrigger = (bool)obj["leftTrigger"];
				}
				if (obj["rightTrigger"] != null)
				{
					result.rightTrigger = (bool)obj["rightTrigger"];
				}
				return result;
			}

			// Token: 0x06001241 RID: 4673 RVA: 0x000C0A2C File Offset: 0x000BEC2C
			private static JObject Vec3ToJObject(Vector3 v)
			{
				JObject jobject = new JObject();
				jobject["x"] = v.x;
				jobject["y"] = v.y;
				jobject["z"] = v.z;
				return jobject;
			}

			// Token: 0x06001242 RID: 4674 RVA: 0x000C0A80 File Offset: 0x000BEC80
			private static Vector3 JObjectToVec3(JObject obj)
			{
				return new Vector3((float)obj["x"], (float)obj["y"], (float)obj["z"]);
			}

			// Token: 0x06001243 RID: 4675 RVA: 0x000C0ABC File Offset: 0x000BECBC
			private static JObject QuatToJObject(Quaternion q)
			{
				JObject jobject = new JObject();
				jobject["x"] = q.x;
				jobject["y"] = q.y;
				jobject["z"] = q.z;
				jobject["w"] = q.w;
				return jobject;
			}

			// Token: 0x06001244 RID: 4676 RVA: 0x000C0B28 File Offset: 0x000BED28
			private static Quaternion JObjectToQuat(JObject obj)
			{
				return new Quaternion((float)obj["x"], (float)obj["y"], (float)obj["z"], (float)obj["w"]);
			}

			// Token: 0x04000AE0 RID: 2784
			public Vector3 position;

			// Token: 0x04000AE1 RID: 2785
			public Vector3 velocity;

			// Token: 0x04000AE2 RID: 2786
			[TupleElementNames(new string[]
			{
				"position",
				"rotation"
			})]
			public ValueTuple<Vector3, Quaternion> leftHand;

			// Token: 0x04000AE3 RID: 2787
			[TupleElementNames(new string[]
			{
				"position",
				"rotation"
			})]
			public ValueTuple<Vector3, Quaternion> rightHand;

			// Token: 0x04000AE4 RID: 2788
			public bool leftGrip;

			// Token: 0x04000AE5 RID: 2789
			public bool rightGrip;

			// Token: 0x04000AE6 RID: 2790
			public bool leftTrigger;

			// Token: 0x04000AE7 RID: 2791
			public bool rightTrigger;
		}

		// Token: 0x02000224 RID: 548
		public class Macro
		{
			// Token: 0x06001245 RID: 4677 RVA: 0x000C0B80 File Offset: 0x000BED80
			public string DumpJSON()
			{
				JObject jobject = new JObject();
				jobject["name"] = this.name;
				jobject["enabled"] = this.enabled;
				jobject["positions"] = new JArray(this.positions.ConvertAll<JObject>((Movement.PlayerPosition p) => p.ToJObject()));
				jobject["step-time"] = this.macroStepDuration;
				return jobject.ToString();
			}

			// Token: 0x06001246 RID: 4678 RVA: 0x000C0C14 File Offset: 0x000BEE14
			public static Movement.Macro LoadJSON(string json)
			{
				JObject jobject = JObject.Parse(json);
				Movement.Macro macro = new Movement.Macro
				{
					name = (string)jobject["name"],
					enabled = (bool)jobject["enabled"],
					positions = new List<Movement.PlayerPosition>()
				};
				foreach (JToken jtoken in ((JArray)jobject["positions"]))
				{
					macro.positions.Add(Movement.PlayerPosition.FromJObject((JObject)jtoken));
				}
				JToken jtoken2;
				macro.macroStepDuration = (jobject.TryGetValue("step-time", ref jtoken2) ? ((float)jtoken2) : 0.1f);
				return macro;
			}

			// Token: 0x04000AE8 RID: 2792
			public List<Movement.PlayerPosition> positions;

			// Token: 0x04000AE9 RID: 2793
			public float macroStepDuration;

			// Token: 0x04000AEA RID: 2794
			public string name;

			// Token: 0x04000AEB RID: 2795
			public bool enabled;
		}

		// Token: 0x02000225 RID: 549
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000AEC RID: 2796
			public static Action <0>__RecordMacro;

			// Token: 0x04000AED RID: 2797
			public static Action <1>__OpenMacrosFolder;

			// Token: 0x04000AEE RID: 2798
			public static Action <2>__LoadMacros;

			// Token: 0x04000AEF RID: 2799
			public static Action <3>__ExitTeleportToMap;

			// Token: 0x04000AF0 RID: 2800
			public static Action <4>__StareAtTarget;
		}
	}
}
