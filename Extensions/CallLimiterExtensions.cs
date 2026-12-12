using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace SeralythReborn.Extensions
{
	// Token: 0x02000115 RID: 277
	public static class CallLimiterExtensions
	{
		// Token: 0x06000E19 RID: 3609 RVA: 0x000B196C File Offset: 0x000AFB6C
		public static CallLimiter Clone(this CallLimiter limiter)
		{
			return new CallLimiter
			{
				callHistoryLength = limiter.callHistoryLength,
				timeCooldown = limiter.timeCooldown,
				maxLatency = limiter.maxLatency,
				oldTimeIndex = limiter.oldTimeIndex,
				blockCall = limiter.blockCall,
				blockStartTime = limiter.blockStartTime,
				callTimeHistory = (float[])limiter.callTimeHistory.Clone()
			};
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x000B19DC File Offset: 0x000AFBDC
		public static float GetDelay(this CallLimiter limiter, bool usesNetworkTime = false)
		{
			if (((limiter != null) ? limiter.callTimeHistory : null) == null || limiter.callHistoryLength <= 0)
			{
				return 0f;
			}
			float num = limiter.callTimeHistory[limiter.oldTimeIndex];
			if (num == -3.4028235E+38f)
			{
				return 0f;
			}
			float num2 = (usesNetworkTime && NetworkSystem.Instance.IsOnline) ? ((float)NetworkSystem.Instance.ServerTimestamp / 1000f) : Time.time;
			return Mathf.Max(0f, num - num2);
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x000B1A58 File Offset: 0x000AFC58
		public static bool CanCallNow(this CallLimiter limiter, double? time = null, bool usesNetworkTime = false)
		{
			if (limiter == null)
			{
				return false;
			}
			CallLimiter value = CallLimiterExtensions.shadows.GetValue(limiter, (CallLimiter rl) => rl.Clone());
			if (usesNetworkTime && NetworkSystem.Instance.IsOnline)
			{
				return value.CheckCallServerTime(time ?? ((double)((float)NetworkSystem.Instance.ServerTimestamp / 1000f)));
			}
			return value.CheckCallTime((float)(time ?? ((double)Time.time)));
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x000B1AF2 File Offset: 0x000AFCF2
		public static void Remove(this CallLimiter limiter)
		{
			if (limiter == null)
			{
				return;
			}
			CallLimiterExtensions.shadows.Remove(limiter);
		}

		// Token: 0x040007B3 RID: 1971
		private static readonly ConditionalWeakTable<CallLimiter, CallLimiter> shadows = new ConditionalWeakTable<CallLimiter, CallLimiter>();
	}
}
