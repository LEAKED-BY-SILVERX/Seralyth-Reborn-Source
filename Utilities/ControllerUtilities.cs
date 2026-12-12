using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GorillaLocomotion;
using UnityEngine;
using UnityEngine.XR;

namespace SeralythReborn.Utilities
{
	// Token: 0x02000031 RID: 49
	public class ControllerUtilities
	{
		// Token: 0x0600018E RID: 398 RVA: 0x0000E928 File Offset: 0x0000CB28
		public static ControllerUtilities.ControllerType GetControllerType(bool left)
		{
			ControllerUtilities.ControllerType result;
			try
			{
				if (!XRSettings.isDeviceActive)
				{
					result = ControllerUtilities.ControllerType.Unknown;
				}
				else
				{
					InputDevice inputDevice = left ? ControllerInputPoller.instance.leftControllerDevice : ControllerInputPoller.instance.rightControllerDevice;
					ControllerUtilities.ControllerInfo controllerInfo;
					if (ControllerUtilities.controllerInfo.TryGetValue(left, out controllerInfo) && Time.time <= controllerInfo.dataCacheTime + 1f)
					{
						result = controllerInfo.type;
					}
					else
					{
						string name = inputDevice.name;
						ControllerUtilities.ControllerType type = ControllerUtilities.ControllerType.Unknown;
						foreach (KeyValuePair<string, ControllerUtilities.ControllerType> keyValuePair in ControllerUtilities.controllerNames)
						{
							if (name.IndexOf(keyValuePair.Key, StringComparison.OrdinalIgnoreCase) >= 0)
							{
								type = keyValuePair.Value;
								break;
							}
						}
						controllerInfo = new ControllerUtilities.ControllerInfo
						{
							type = type,
							dataCacheTime = Time.time
						};
						ControllerUtilities.controllerInfo[left] = controllerInfo;
						result = controllerInfo.type;
					}
				}
			}
			catch
			{
				result = ControllerUtilities.ControllerType.Unknown;
			}
			return result;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0000EA40 File Offset: 0x0000CC40
		public static ControllerUtilities.ControllerType GetLeftControllerType()
		{
			return ControllerUtilities.GetControllerType(true);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000EA48 File Offset: 0x0000CC48
		public static ControllerUtilities.ControllerType GetRightControllerType()
		{
			return ControllerUtilities.GetControllerType(false);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0000EA50 File Offset: 0x0000CC50
		[return: TupleElementNames(new string[]
		{
			"position",
			"rotation",
			"up",
			"forward",
			"right"
		})]
		public static ValueTuple<Vector3, Quaternion, Vector3, Vector3, Vector3> GetTrueHandPosition(bool left)
		{
			Transform transform = left ? GorillaTagger.Instance.leftHandTransform : GorillaTagger.Instance.rightHandTransform;
			GTPlayer.HandState handState = left ? GTPlayer.Instance.LeftHand : GTPlayer.Instance.RightHand;
			Quaternion quaternion = transform.rotation * handState.handRotOffset;
			return new ValueTuple<Vector3, Quaternion, Vector3, Vector3, Vector3>(transform.position + transform.rotation * (handState.handOffset * GTPlayer.Instance.scale), quaternion, quaternion * Vector3.up, quaternion * Vector3.forward, quaternion * Vector3.right);
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000EAF5 File Offset: 0x0000CCF5
		[return: TupleElementNames(new string[]
		{
			"position",
			"rotation",
			"up",
			"forward",
			"right"
		})]
		public static ValueTuple<Vector3, Quaternion, Vector3, Vector3, Vector3> GetTrueLeftHand()
		{
			return ControllerUtilities.GetTrueHandPosition(true);
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0000EAFD File Offset: 0x0000CCFD
		[return: TupleElementNames(new string[]
		{
			"position",
			"rotation",
			"up",
			"forward",
			"right"
		})]
		public static ValueTuple<Vector3, Quaternion, Vector3, Vector3, Vector3> GetTrueRightHand()
		{
			return ControllerUtilities.GetTrueHandPosition(false);
		}

		// Token: 0x040000EF RID: 239
		private static readonly Dictionary<bool, ControllerUtilities.ControllerInfo> controllerInfo = new Dictionary<bool, ControllerUtilities.ControllerInfo>
		{
			{
				true,
				new ControllerUtilities.ControllerInfo
				{
					type = ControllerUtilities.ControllerType.Unknown,
					dataCacheTime = -1f
				}
			},
			{
				false,
				new ControllerUtilities.ControllerInfo
				{
					type = ControllerUtilities.ControllerType.Unknown,
					dataCacheTime = -1f
				}
			}
		};

		// Token: 0x040000F0 RID: 240
		private static readonly Dictionary<string, ControllerUtilities.ControllerType> controllerNames = new Dictionary<string, ControllerUtilities.ControllerType>
		{
			{
				"quest2",
				ControllerUtilities.ControllerType.Quest2
			},
			{
				"quest3",
				ControllerUtilities.ControllerType.Quest3
			},
			{
				"knuckles",
				ControllerUtilities.ControllerType.ValveIndex
			},
			{
				"vive",
				ControllerUtilities.ControllerType.VIVE
			}
		};

		// Token: 0x02000156 RID: 342
		public enum ControllerType
		{
			// Token: 0x040008F8 RID: 2296
			Unknown,
			// Token: 0x040008F9 RID: 2297
			Quest2,
			// Token: 0x040008FA RID: 2298
			Quest3,
			// Token: 0x040008FB RID: 2299
			ValveIndex,
			// Token: 0x040008FC RID: 2300
			VIVE
		}

		// Token: 0x02000157 RID: 343
		private struct ControllerInfo
		{
			// Token: 0x040008FD RID: 2301
			public ControllerUtilities.ControllerType type;

			// Token: 0x040008FE RID: 2302
			public float dataCacheTime;
		}
	}
}
