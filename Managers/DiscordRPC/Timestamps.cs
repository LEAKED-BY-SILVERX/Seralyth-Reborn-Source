using System;
using Valve.Newtonsoft.Json;

namespace SeralythReborn.Managers.DiscordRPC
{
	// Token: 0x020000D6 RID: 214
	[Serializable]
	public class Timestamps
	{
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000CA2 RID: 3234 RVA: 0x000AE448 File Offset: 0x000AC648
		public static Timestamps Now
		{
			get
			{
				return new Timestamps(DateTime.UtcNow);
			}
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x000AE454 File Offset: 0x000AC654
		public static Timestamps FromTimeSpan(double seconds)
		{
			return Timestamps.FromTimeSpan(TimeSpan.FromSeconds(seconds));
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x000AE461 File Offset: 0x000AC661
		public static Timestamps FromTimeSpan(TimeSpan timespan)
		{
			return new Timestamps
			{
				Start = new DateTime?(DateTime.UtcNow),
				End = new DateTime?(DateTime.UtcNow + timespan)
			};
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000CA5 RID: 3237 RVA: 0x000AE48E File Offset: 0x000AC68E
		// (set) Token: 0x06000CA6 RID: 3238 RVA: 0x000AE496 File Offset: 0x000AC696
		[JsonIgnore]
		public DateTime? Start { get; set; }

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000CA7 RID: 3239 RVA: 0x000AE49F File Offset: 0x000AC69F
		// (set) Token: 0x06000CA8 RID: 3240 RVA: 0x000AE4A7 File Offset: 0x000AC6A7
		[JsonIgnore]
		public DateTime? End { get; set; }

		// Token: 0x06000CA9 RID: 3241 RVA: 0x000AE4B0 File Offset: 0x000AC6B0
		public Timestamps()
		{
			this.Start = null;
			this.End = null;
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x000AE4E4 File Offset: 0x000AC6E4
		public Timestamps(DateTime start)
		{
			this.Start = new DateTime?(start);
			this.End = null;
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x000AE512 File Offset: 0x000AC712
		public Timestamps(DateTime start, DateTime end)
		{
			this.Start = new DateTime?(start);
			this.End = new DateTime?(end);
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000CAC RID: 3244 RVA: 0x000AE534 File Offset: 0x000AC734
		// (set) Token: 0x06000CAD RID: 3245 RVA: 0x000AE574 File Offset: 0x000AC774
		[JsonProperty("start", NullValueHandling = 1)]
		public ulong? StartUnixMilliseconds
		{
			get
			{
				if (this.Start == null)
				{
					return null;
				}
				return new ulong?(Timestamps.ToUnixMilliseconds(this.Start.Value));
			}
			set
			{
				this.Start = ((value != null) ? new DateTime?(Timestamps.FromUnixMilliseconds(value.Value)) : null);
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000CAE RID: 3246 RVA: 0x000AE5AC File Offset: 0x000AC7AC
		// (set) Token: 0x06000CAF RID: 3247 RVA: 0x000AE5EC File Offset: 0x000AC7EC
		[JsonProperty("end", NullValueHandling = 1)]
		public ulong? EndUnixMilliseconds
		{
			get
			{
				if (this.End == null)
				{
					return null;
				}
				return new ulong?(Timestamps.ToUnixMilliseconds(this.End.Value));
			}
			set
			{
				this.End = ((value != null) ? new DateTime?(Timestamps.FromUnixMilliseconds(value.Value)) : null);
			}
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x000AE624 File Offset: 0x000AC824
		public static DateTime FromUnixMilliseconds(ulong unixTime)
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			return dateTime.AddMilliseconds(Convert.ToDouble(unixTime));
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x000AE650 File Offset: 0x000AC850
		public static ulong ToUnixMilliseconds(DateTime date)
		{
			DateTime d = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			return Convert.ToUInt64((date - d).TotalMilliseconds);
		}
	}
}
