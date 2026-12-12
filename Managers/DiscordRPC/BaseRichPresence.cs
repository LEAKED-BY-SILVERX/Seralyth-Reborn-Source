using System;
using System.Text;
using SeralythReborn.Managers.DiscordRPC.Exceptions;
using SeralythReborn.Managers.DiscordRPC.Helper;
using Valve.Newtonsoft.Json;

namespace SeralythReborn.Managers.DiscordRPC
{
	// Token: 0x020000D1 RID: 209
	[JsonObject(MemberSerialization = 1)]
	[Serializable]
	public class BaseRichPresence
	{
		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000C62 RID: 3170 RVA: 0x000AD7B8 File Offset: 0x000AB9B8
		// (set) Token: 0x06000C63 RID: 3171 RVA: 0x000AD7C0 File Offset: 0x000AB9C0
		[JsonProperty("state", NullValueHandling = 1)]
		public string State
		{
			get
			{
				return this._state;
			}
			set
			{
				if (!BaseRichPresence.ValidateString(value, out this._state, false, 128, null))
				{
					throw new StringOutOfRangeException("State", 0, 128);
				}
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000C64 RID: 3172 RVA: 0x000AD7E8 File Offset: 0x000AB9E8
		// (set) Token: 0x06000C65 RID: 3173 RVA: 0x000AD7F0 File Offset: 0x000AB9F0
		[JsonProperty("state_url", NullValueHandling = 1)]
		public string StateUrl
		{
			get
			{
				return this._stateUrl;
			}
			set
			{
				if (!BaseRichPresence.ValidateString(value, out this._stateUrl, false, 256, null))
				{
					throw new StringOutOfRangeException(256);
				}
				if (!BaseRichPresence.ValidateUrl(this._stateUrl))
				{
					throw new ArgumentException("Url must be a valid URI");
				}
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000C66 RID: 3174 RVA: 0x000AD82A File Offset: 0x000ABA2A
		// (set) Token: 0x06000C67 RID: 3175 RVA: 0x000AD832 File Offset: 0x000ABA32
		[JsonProperty("details", NullValueHandling = 1)]
		public string Details
		{
			get
			{
				return this._details;
			}
			set
			{
				if (!BaseRichPresence.ValidateString(value, out this._details, false, 128, null))
				{
					throw new StringOutOfRangeException(128);
				}
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000C68 RID: 3176 RVA: 0x000AD854 File Offset: 0x000ABA54
		// (set) Token: 0x06000C69 RID: 3177 RVA: 0x000AD85C File Offset: 0x000ABA5C
		[JsonProperty("details_url", NullValueHandling = 1)]
		public string DetailsUrl
		{
			get
			{
				return this._detailsUrl;
			}
			set
			{
				if (!BaseRichPresence.ValidateString(value, out this._detailsUrl, false, 256, null))
				{
					throw new StringOutOfRangeException(256);
				}
				if (!BaseRichPresence.ValidateUrl(this._detailsUrl))
				{
					throw new ArgumentException("Url must be a valid URI");
				}
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000C6A RID: 3178 RVA: 0x000AD896 File Offset: 0x000ABA96
		// (set) Token: 0x06000C6B RID: 3179 RVA: 0x000AD89E File Offset: 0x000ABA9E
		[JsonProperty("timestamps", NullValueHandling = 1)]
		public Timestamps Timestamps { get; set; }

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000C6C RID: 3180 RVA: 0x000AD8A7 File Offset: 0x000ABAA7
		// (set) Token: 0x06000C6D RID: 3181 RVA: 0x000AD8AF File Offset: 0x000ABAAF
		[JsonProperty("assets", NullValueHandling = 1)]
		public Assets Assets { get; set; }

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000C6E RID: 3182 RVA: 0x000AD8B8 File Offset: 0x000ABAB8
		// (set) Token: 0x06000C6F RID: 3183 RVA: 0x000AD8C0 File Offset: 0x000ABAC0
		[JsonProperty("party", NullValueHandling = 1)]
		public Party Party { get; set; }

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000C70 RID: 3184 RVA: 0x000AD8C9 File Offset: 0x000ABAC9
		// (set) Token: 0x06000C71 RID: 3185 RVA: 0x000AD8D1 File Offset: 0x000ABAD1
		[JsonProperty("secrets", NullValueHandling = 1)]
		public Secrets Secrets { get; set; }

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000C72 RID: 3186 RVA: 0x000AD8DA File Offset: 0x000ABADA
		// (set) Token: 0x06000C73 RID: 3187 RVA: 0x000AD8E2 File Offset: 0x000ABAE2
		[JsonProperty("type", NullValueHandling = 1)]
		public ActivityType Type { get; set; }

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000C74 RID: 3188 RVA: 0x000AD8EB File Offset: 0x000ABAEB
		// (set) Token: 0x06000C75 RID: 3189 RVA: 0x000AD8F3 File Offset: 0x000ABAF3
		[JsonProperty("status_display_type", NullValueHandling = 1)]
		public StatusDisplayType StatusDisplay { get; set; }

		// Token: 0x06000C76 RID: 3190 RVA: 0x000AD8FC File Offset: 0x000ABAFC
		public bool HasTimestamps()
		{
			return this.Timestamps != null && (this.Timestamps.Start != null || this.Timestamps.End != null);
		}

		// Token: 0x06000C77 RID: 3191 RVA: 0x000AD93D File Offset: 0x000ABB3D
		public bool HasAssets()
		{
			return this.Assets != null;
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x000AD948 File Offset: 0x000ABB48
		public bool HasParty()
		{
			return this.Party != null && this.Party.ID != null;
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x000AD962 File Offset: 0x000ABB62
		public bool HasSecrets()
		{
			return this.Secrets != null && (this.Secrets.Join != null || this.Secrets.SpectateSecret != null);
		}

		// Token: 0x06000C7A RID: 3194 RVA: 0x000AD98C File Offset: 0x000ABB8C
		internal static bool ValidateString(string str, out string result, bool useBytes, int length, Encoding encoding = null)
		{
			result = str;
			if (str == null)
			{
				return true;
			}
			string text = str.Trim();
			if ((useBytes && !text.WithinLength(length, encoding)) || text.Length > length)
			{
				return false;
			}
			result = text.GetNullOrString();
			return true;
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x000AD9CC File Offset: 0x000ABBCC
		internal static bool ValidateUrl(string url)
		{
			Uri uri;
			return string.IsNullOrEmpty(url) || Uri.TryCreate(url, UriKind.Absolute, out uri);
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x000AD9EC File Offset: 0x000ABBEC
		public static implicit operator bool(BaseRichPresence presence)
		{
			return presence != null;
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x000AD9F4 File Offset: 0x000ABBF4
		internal virtual bool Matches(RichPresence other)
		{
			if (other == null)
			{
				return false;
			}
			if (this.State != other.State || this.StateUrl != other.StateUrl || this.Details != other.Details || this.DetailsUrl != other.DetailsUrl || this.Type != other.Type)
			{
				return false;
			}
			if (this.Timestamps != null)
			{
				if (other.Timestamps != null)
				{
					ulong? num = other.Timestamps.StartUnixMilliseconds;
					ulong? num2 = this.Timestamps.StartUnixMilliseconds;
					if (num.GetValueOrDefault() == num2.GetValueOrDefault() & num != null == (num2 != null))
					{
						num2 = other.Timestamps.EndUnixMilliseconds;
						num = this.Timestamps.EndUnixMilliseconds;
						if (num2.GetValueOrDefault() == num.GetValueOrDefault() & num2 != null == (num != null))
						{
							goto IL_F6;
						}
					}
				}
				return false;
			}
			if (other.Timestamps != null)
			{
				return false;
			}
			IL_F6:
			if (this.Secrets != null)
			{
				if (other.Secrets == null || other.Secrets.Join != this.Secrets.Join || other.Secrets.SpectateSecret != this.Secrets.SpectateSecret)
				{
					return false;
				}
			}
			else if (other.Secrets != null)
			{
				return false;
			}
			if (this.Party != null)
			{
				if (other.Party == null || other.Party.ID != this.Party.ID || other.Party.Max != this.Party.Max || other.Party.Size != this.Party.Size || other.Party.Privacy != this.Party.Privacy)
				{
					return false;
				}
			}
			else if (other.Party != null)
			{
				return false;
			}
			if (this.Assets != null)
			{
				if (other.Assets == null || other.Assets.LargeImageKey != this.Assets.LargeImageKey || other.Assets.LargeImageText != this.Assets.LargeImageText || other.Assets.LargeImageUrl != this.Assets.LargeImageUrl || other.Assets.SmallImageKey != this.Assets.SmallImageKey || other.Assets.SmallImageText != this.Assets.SmallImageText || other.Assets.SmallImageUrl != this.Assets.SmallImageUrl)
				{
					return false;
				}
			}
			else if (other.Assets != null)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x000ADCA4 File Offset: 0x000ABEA4
		public RichPresence ToRichPresence()
		{
			RichPresence richPresence = new RichPresence
			{
				State = this.State,
				StateUrl = this.StateUrl,
				Details = this.Details,
				DetailsUrl = this.DetailsUrl,
				Type = this.Type,
				StatusDisplay = this.StatusDisplay,
				Party = ((!this.HasParty()) ? this.Party : null),
				Secrets = ((!this.HasSecrets()) ? this.Secrets : null)
			};
			if (this.HasAssets())
			{
				richPresence.Assets = new Assets
				{
					SmallImageKey = this.Assets.SmallImageKey,
					SmallImageText = this.Assets.SmallImageText,
					SmallImageUrl = this.Assets.SmallImageUrl,
					LargeImageKey = this.Assets.LargeImageKey,
					LargeImageText = this.Assets.LargeImageText,
					LargeImageUrl = this.Assets.LargeImageUrl
				};
			}
			if (this.HasTimestamps())
			{
				richPresence.Timestamps = new Timestamps();
				if (this.Timestamps.Start != null)
				{
					richPresence.Timestamps.Start = this.Timestamps.Start;
				}
				if (this.Timestamps.End != null)
				{
					richPresence.Timestamps.End = this.Timestamps.End;
				}
			}
			return richPresence;
		}

		// Token: 0x040006F2 RID: 1778
		protected internal string _state;

		// Token: 0x040006F3 RID: 1779
		protected internal string _stateUrl;

		// Token: 0x040006F4 RID: 1780
		protected internal string _details;

		// Token: 0x040006F5 RID: 1781
		protected internal string _detailsUrl;
	}
}
