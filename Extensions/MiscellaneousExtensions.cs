using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Photon.Pun;
using Photon.Realtime;
using SeralythReborn.Menu;
using SeralythReborn.Utilities;
using UnityEngine;

namespace SeralythReborn.Extensions
{
	// Token: 0x02000116 RID: 278
	public static class MiscellaneousExtensions
	{
		// Token: 0x06000E1E RID: 3614 RVA: 0x000B1B10 File Offset: 0x000AFD10
		public static bool CanCallNow(this FXSystemSettings settings, int index, float? time = null)
		{
			CallLimiter callLimiter = settings.GetCallLimiter(index);
			float? num = time;
			return callLimiter.CanCallNow((num != null) ? new double?((double)num.GetValueOrDefault()) : null, settings.GetCallLimitType(index).UseNetWorkTime);
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x000B1B58 File Offset: 0x000AFD58
		public static float GetDelay(this FXSystemSettings settings, int index)
		{
			return settings.GetCallLimiter(index).GetDelay(settings.GetCallLimitType(index).UseNetWorkTime);
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x000B1B72 File Offset: 0x000AFD72
		public static CallLimiter GetCallLimiter(this FXSystemSettings settings, int index)
		{
			return settings.callSettings[index].CallLimitSettings;
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x000B1B81 File Offset: 0x000AFD81
		public static CallLimitType<CallLimiter> GetCallLimitType(this FXSystemSettings settings, int index)
		{
			return settings.callSettings[index];
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x000B1B8B File Offset: 0x000AFD8B
		public static void Serialize(this PhotonView view, RaiseEventOptions options = null, int timeOffset = 0)
		{
			Main.SendSerialize(view, options, timeOffset, 0f);
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x000B1B9A File Offset: 0x000AFD9A
		public static string ToHex(this Color input)
		{
			return Main.ColorToHex(input);
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x000B1BA4 File Offset: 0x000AFDA4
		public static string ToRichRGBString(this Color input, int roundAmount = 255)
		{
			return string.Format("<color=red>{0}</color> <color=green>{1}</color> <color=blue>{2}</color>", Math.Round((double)(input.r * (float)roundAmount)), Math.Round((double)(input.g * (float)roundAmount)), Math.Round((double)(input.b * (float)roundAmount)));
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x000B1BF8 File Offset: 0x000AFDF8
		public static string ToRGBString(this Color input, int roundAmount = 255)
		{
			return string.Format("{0} {1} {2}", Math.Round((double)(input.r * (float)roundAmount)), Math.Round((double)(input.g * (float)roundAmount)), Math.Round((double)(input.b * (float)roundAmount)));
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x000B1C4C File Offset: 0x000AFE4C
		public static string Key(this KeyCode key)
		{
			if (key >= KeyCode.A && key <= KeyCode.Z)
			{
				return key.ToString().ToLower();
			}
			if (key >= KeyCode.Alpha0 && key <= KeyCode.Alpha9)
			{
				return ((char)(48 + (key - KeyCode.Alpha0))).ToString();
			}
			string result;
			if (MiscellaneousExtensions.normalMap.TryGetValue(key, out result))
			{
				return result;
			}
			if (key == KeyCode.Tab)
			{
				return "\t";
			}
			if (key == KeyCode.Return || key == KeyCode.KeypadEnter)
			{
				return "\n";
			}
			return "";
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x000B1CC8 File Offset: 0x000AFEC8
		public static string ShiftedKey(this KeyCode key)
		{
			if (key >= KeyCode.A && key <= KeyCode.Z)
			{
				return key.ToString();
			}
			string result;
			if (!MiscellaneousExtensions.shiftMap.TryGetValue(key, out result))
			{
				return key.Key();
			}
			return result;
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x000B1D04 File Offset: 0x000AFF04
		public static IEnumerable<GameObject> Children(this Transform t)
		{
			List<GameObject> list = new List<GameObject>();
			for (int i = 0; i < t.childCount; i++)
			{
				list.Add(t.GetChild(i).gameObject);
			}
			return list;
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x000B1D3B File Offset: 0x000AFF3B
		public static void Play(this AudioClip clip, float volume = 1f)
		{
			Main.Play2DAudio(clip, volume);
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x000B1D44 File Offset: 0x000AFF44
		public static void PlayAt(this AudioClip clip, Vector3 position, float volume = 1f)
		{
			Main.PlayPositionAudio(clip, position, volume, 1f);
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x000B1D54 File Offset: 0x000AFF54
		public static void RequestGrab(this GameEntity gameEntity, bool isLeftHand, Vector3 localPosition, Quaternion localRotation, GameEntityManager manager = null)
		{
			if ((manager ?? ManagerRegistry.GhostReactor.GameEntityManager).IsAuthority())
			{
				(manager ?? ManagerRegistry.GhostReactor.GameEntityManager).photonView.RPC("GrabEntityRPC", RpcTarget.All, new object[]
				{
					gameEntity.id,
					isLeftHand,
					BitPackUtils.PackHandPosRotForNetwork(localPosition, localRotation),
					NetworkSystem.Instance.LocalPlayer.GetPlayer()
				});
				return;
			}
			(manager ?? ManagerRegistry.GhostReactor.GameEntityManager).RequestGrabEntity(gameEntity.id, isLeftHand, localPosition, localRotation);
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x000B1DE8 File Offset: 0x000AFFE8
		public static void RequestThrow(this GameEntity gameEntity, bool isLeftHand, Vector3 position, Quaternion rotation, Vector3 velocity, Vector3 angVelocity, GameEntityManager manager = null)
		{
			GameEntityManager gameEntityManager = manager ?? ManagerRegistry.GhostReactor.GameEntityManager;
			if (gameEntityManager.IsAuthority())
			{
				gameEntityManager.photonView.RPC("ThrowEntityRPC", RpcTarget.All, new object[]
				{
					gameEntity.id,
					isLeftHand,
					position,
					rotation,
					velocity,
					angVelocity,
					NetworkSystem.Instance.LocalPlayer.GetPlayer(),
					PhotonNetwork.Time
				});
				return;
			}
			gameEntityManager.photonView.RPC("RequestThrowEntityRPC", RpcTarget.MasterClient, new object[]
			{
				gameEntityManager.GetNetIdFromEntityId(gameEntity.id),
				isLeftHand,
				position,
				rotation,
				velocity,
				angVelocity
			});
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x000B1ED7 File Offset: 0x000B00D7
		public static int CreateTypeNetId(this GameEntityManager manager, int typeId)
		{
			return manager.CreateNetId(1 + manager.FactoryGetBuiltInEntityCountById(typeId));
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x000B1EE8 File Offset: 0x000B00E8
		public static int GetInvalidNetId(this GameEntityManager manager)
		{
			return manager.GetNetIdFromEntityId(GameEntityId.Invalid);
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x000B1EF5 File Offset: 0x000B00F5
		public static bool TryGetComponentInParent<T>(this Component component, out T result) where T : Component
		{
			result = component.GetComponentInParent<T>();
			return result != null;
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x000B1F14 File Offset: 0x000B0114
		public static bool TryGetComponentInParent<T>(this GameObject obj, out T result) where T : Component
		{
			result = obj.GetComponentInParent<T>();
			return result != null;
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x000B1F33 File Offset: 0x000B0133
		public static bool TryGetKey<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key, out TKey actualKey)
		{
			if (dictionary != null)
			{
				return MiscellaneousExtensions.TryGetKeyInternal<TKey, TValue>(dictionary, key, out actualKey, null);
			}
			throw new ArgumentNullException("dictionary");
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x000B1F4C File Offset: 0x000B014C
		public static bool TryGetKey<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key, out TKey actualKey, IEqualityComparer<TKey> comparer)
		{
			if (dictionary != null)
			{
				return MiscellaneousExtensions.TryGetKeyInternal<TKey, TValue>(dictionary, key, out actualKey, comparer);
			}
			throw new ArgumentNullException("dictionary");
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x000B1F68 File Offset: 0x000B0168
		public static bool TryGetKey<TKey, TValue>(this IEnumerable<KeyValuePair<TKey, TValue>> pairs, TKey key, out TKey actualKey, IEqualityComparer<TKey> comparer = null)
		{
			if (pairs == null)
			{
				throw new ArgumentNullException("pairs");
			}
			if (comparer == null)
			{
				comparer = EqualityComparer<TKey>.Default;
			}
			foreach (KeyValuePair<TKey, TValue> keyValuePair in pairs)
			{
				if (comparer.Equals(keyValuePair.Key, key))
				{
					actualKey = keyValuePair.Key;
					return true;
				}
			}
			actualKey = default(TKey);
			return false;
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x000B1FEC File Offset: 0x000B01EC
		public static bool TryGetKeyByValue(this Dictionary<string, string> dict, string value, out string key)
		{
			Func<KeyValuePair<string, string>, bool> <>9__0;
			Func<KeyValuePair<string, string>, bool> func;
			if ((func = <>9__0) == null)
			{
				func = (<>9__0 = ((KeyValuePair<string, string> kv) => string.Equals(kv.Value, value, StringComparison.OrdinalIgnoreCase)));
			}
			using (IEnumerator<KeyValuePair<string, string>> enumerator = Enumerable.Where<KeyValuePair<string, string>>(dict, func).GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					KeyValuePair<string, string> keyValuePair = enumerator.Current;
					key = keyValuePair.Key;
					return true;
				}
			}
			key = null;
			return false;
		}

		// Token: 0x06000E35 RID: 3637 RVA: 0x000B2074 File Offset: 0x000B0274
		private static bool TryGetKeyInternal<TKey, TValue>(IDictionary<TKey, TValue> dictionary, TKey key, out TKey actualKey, IEqualityComparer<TKey> comparer)
		{
			if (comparer == null)
			{
				comparer = (MiscellaneousExtensions.TryGetComparerFromDictionary<TKey, TValue>(dictionary) ?? EqualityComparer<TKey>.Default);
			}
			foreach (TKey tkey in dictionary.Keys)
			{
				if (comparer.Equals(tkey, key))
				{
					actualKey = tkey;
					return true;
				}
			}
			actualKey = default(TKey);
			return false;
		}

		// Token: 0x06000E36 RID: 3638 RVA: 0x000B20F0 File Offset: 0x000B02F0
		private static IEqualityComparer<TKey> TryGetComparerFromDictionary<TKey, TValue>(IDictionary<TKey, TValue> dictionary)
		{
			Dictionary<TKey, TValue> dictionary2 = dictionary as Dictionary<TKey, TValue>;
			if (dictionary2 != null)
			{
				return dictionary2.Comparer;
			}
			PropertyInfo property = dictionary.GetType().GetProperty("Comparer", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (property == null || !typeof(IEqualityComparer<TKey>).IsAssignableFrom(property.PropertyType))
			{
				return null;
			}
			return property.GetValue(dictionary) as IEqualityComparer<TKey>;
		}

		// Token: 0x040007B4 RID: 1972
		private static readonly Dictionary<KeyCode, string> normalMap = new Dictionary<KeyCode, string>
		{
			{
				KeyCode.Space,
				" "
			},
			{
				KeyCode.Comma,
				","
			},
			{
				KeyCode.Period,
				"."
			},
			{
				KeyCode.Slash,
				"/"
			},
			{
				KeyCode.Backslash,
				"\\"
			},
			{
				KeyCode.Minus,
				"-"
			},
			{
				KeyCode.Equals,
				"="
			},
			{
				KeyCode.Semicolon,
				";"
			},
			{
				KeyCode.Quote,
				"'"
			},
			{
				KeyCode.LeftBracket,
				"["
			},
			{
				KeyCode.RightBracket,
				"]"
			}
		};

		// Token: 0x040007B5 RID: 1973
		private static readonly Dictionary<KeyCode, string> shiftMap = new Dictionary<KeyCode, string>
		{
			{
				KeyCode.Alpha1,
				"!"
			},
			{
				KeyCode.Alpha2,
				"@"
			},
			{
				KeyCode.Alpha3,
				"#"
			},
			{
				KeyCode.Alpha4,
				"$"
			},
			{
				KeyCode.Alpha5,
				"%"
			},
			{
				KeyCode.Alpha6,
				"^"
			},
			{
				KeyCode.Alpha7,
				"&"
			},
			{
				KeyCode.Alpha8,
				"*"
			},
			{
				KeyCode.Alpha9,
				"("
			},
			{
				KeyCode.Alpha0,
				")"
			},
			{
				KeyCode.Minus,
				"_"
			},
			{
				KeyCode.Equals,
				"+"
			},
			{
				KeyCode.LeftBracket,
				"{"
			},
			{
				KeyCode.RightBracket,
				"}"
			},
			{
				KeyCode.Backslash,
				"|"
			},
			{
				KeyCode.Semicolon,
				":"
			},
			{
				KeyCode.Quote,
				"\""
			},
			{
				KeyCode.Comma,
				"<"
			},
			{
				KeyCode.Period,
				">"
			},
			{
				KeyCode.Slash,
				"?"
			}
		};
	}
}
