using System;
using Valve.Newtonsoft.Json;

namespace SeralythReborn.Managers.DiscordRPC
{
	// Token: 0x020000D7 RID: 215
	public class User
	{
		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000CB2 RID: 3250 RVA: 0x000AE683 File Offset: 0x000AC883
		// (set) Token: 0x06000CB3 RID: 3251 RVA: 0x000AE68B File Offset: 0x000AC88B
		[JsonProperty("id")]
		public ulong ID { get; private set; }

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000CB4 RID: 3252 RVA: 0x000AE694 File Offset: 0x000AC894
		// (set) Token: 0x06000CB5 RID: 3253 RVA: 0x000AE69C File Offset: 0x000AC89C
		[JsonProperty("username")]
		public string Username { get; private set; }

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000CB6 RID: 3254 RVA: 0x000AE6A5 File Offset: 0x000AC8A5
		// (set) Token: 0x06000CB7 RID: 3255 RVA: 0x000AE6AD File Offset: 0x000AC8AD
		[JsonProperty("discriminator")]
		[Obsolete("Discord no longer uses discriminators.")]
		public int Discriminator { get; private set; }

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000CB8 RID: 3256 RVA: 0x000AE6B6 File Offset: 0x000AC8B6
		// (set) Token: 0x06000CB9 RID: 3257 RVA: 0x000AE6BE File Offset: 0x000AC8BE
		[JsonProperty("global_name")]
		public string DisplayName { get; private set; }

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000CBA RID: 3258 RVA: 0x000AE6C7 File Offset: 0x000AC8C7
		// (set) Token: 0x06000CBB RID: 3259 RVA: 0x000AE6CF File Offset: 0x000AC8CF
		[JsonProperty("avatar")]
		public string Avatar { get; private set; }

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000CBC RID: 3260 RVA: 0x000AE6D8 File Offset: 0x000AC8D8
		public bool IsAvatarAnimated
		{
			get
			{
				return this.Avatar != null && this.Avatar.StartsWith("a_");
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000CBD RID: 3261 RVA: 0x000AE6F4 File Offset: 0x000AC8F4
		// (set) Token: 0x06000CBE RID: 3262 RVA: 0x000AE6FC File Offset: 0x000AC8FC
		[JsonProperty("avatar_decoration_data")]
		public User.AvatarDecorationData? AvatarDecoration { get; private set; }

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000CBF RID: 3263 RVA: 0x000AE705 File Offset: 0x000AC905
		// (set) Token: 0x06000CC0 RID: 3264 RVA: 0x000AE70D File Offset: 0x000AC90D
		[JsonProperty("bot")]
		public bool Bot { get; private set; }

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000CC1 RID: 3265 RVA: 0x000AE716 File Offset: 0x000AC916
		// (set) Token: 0x06000CC2 RID: 3266 RVA: 0x000AE71E File Offset: 0x000AC91E
		[JsonProperty("flags", NullValueHandling = 1)]
		public User.Flag Flags { get; private set; }

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000CC3 RID: 3267 RVA: 0x000AE727 File Offset: 0x000AC927
		// (set) Token: 0x06000CC4 RID: 3268 RVA: 0x000AE72F File Offset: 0x000AC92F
		[JsonProperty("premium_type", NullValueHandling = 1)]
		public User.PremiumType Premium { get; private set; }

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000CC5 RID: 3269 RVA: 0x000AE738 File Offset: 0x000AC938
		// (set) Token: 0x06000CC6 RID: 3270 RVA: 0x000AE740 File Offset: 0x000AC940
		public string CdnEndpoint { get; private set; }

		// Token: 0x06000CC7 RID: 3271 RVA: 0x000AE749 File Offset: 0x000AC949
		internal User()
		{
			this.CdnEndpoint = "cdn.discordapp.com";
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x000AE75C File Offset: 0x000AC95C
		internal void SetConfiguration(Configuration configuration)
		{
			this.CdnEndpoint = configuration.CdnHost;
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x000AE76A File Offset: 0x000AC96A
		public string GetAvatarURL()
		{
			return this.GetAvatarURL(User.AvatarFormat.PNG, User.AvatarSize.x128);
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x000AE778 File Offset: 0x000AC978
		public string GetAvatarURL(User.AvatarFormat format)
		{
			return this.GetAvatarURL(format, User.AvatarSize.x128);
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x000AE788 File Offset: 0x000AC988
		public string GetAvatarURL(User.AvatarFormat format, User.AvatarSize size)
		{
			string text = string.Format("/avatars/{0}/{1}", this.ID, this.Avatar);
			if (string.IsNullOrEmpty(this.Avatar))
			{
				if (format != User.AvatarFormat.PNG)
				{
					throw new BadImageFormatException("The user has no avatar and the requested format " + format.ToString() + " is not supported. (Only supports PNG).");
				}
				int num = (int)((this.ID >> 22) % 6UL);
				if (this.Discriminator > 0)
				{
					num = this.Discriminator % 5;
				}
				text = string.Format("/embed/avatars/{0}", num);
			}
			return string.Format("https://{0}{1}{2}?size={3}&animated=true", new object[]
			{
				this.CdnEndpoint,
				text,
				this.GetAvatarExtension(format),
				(int)size
			});
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x000AE844 File Offset: 0x000ACA44
		public string GetAvatarDecorationURL()
		{
			return this.GetAvatarDecorationURL(User.AvatarFormat.PNG);
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x000AE850 File Offset: 0x000ACA50
		public string GetAvatarDecorationURL(User.AvatarFormat format)
		{
			if (this.AvatarDecoration == null)
			{
				return null;
			}
			string arg = "/avatar-decoration-presets/" + this.AvatarDecoration.Value.Asset;
			return string.Format("https://{0}{1}{2}", this.CdnEndpoint, arg, this.GetAvatarExtension(format));
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x000AE8A8 File Offset: 0x000ACAA8
		public string GetAvatarExtension(User.AvatarFormat format)
		{
			return "." + format.ToString().ToLowerInvariant();
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x000AE8C8 File Offset: 0x000ACAC8
		public override string ToString()
		{
			if (!string.IsNullOrEmpty(this.DisplayName))
			{
				return this.DisplayName;
			}
			if (this.Discriminator != 0)
			{
				return this.Username + "#" + this.Discriminator.ToString("D4");
			}
			return this.Username;
		}

		// Token: 0x02000300 RID: 768
		public enum AvatarFormat
		{
			// Token: 0x04000F6A RID: 3946
			PNG,
			// Token: 0x04000F6B RID: 3947
			JPEG,
			// Token: 0x04000F6C RID: 3948
			WebP,
			// Token: 0x04000F6D RID: 3949
			GIF
		}

		// Token: 0x02000301 RID: 769
		public enum AvatarSize
		{
			// Token: 0x04000F6F RID: 3951
			x16 = 16,
			// Token: 0x04000F70 RID: 3952
			x32 = 32,
			// Token: 0x04000F71 RID: 3953
			x64 = 64,
			// Token: 0x04000F72 RID: 3954
			x128 = 128,
			// Token: 0x04000F73 RID: 3955
			x256 = 256,
			// Token: 0x04000F74 RID: 3956
			x512 = 512,
			// Token: 0x04000F75 RID: 3957
			x1024 = 1024,
			// Token: 0x04000F76 RID: 3958
			x2048 = 2048
		}

		// Token: 0x02000302 RID: 770
		public struct AvatarDecorationData
		{
			// Token: 0x170001DC RID: 476
			// (get) Token: 0x06001CD5 RID: 7381 RVA: 0x000D6B96 File Offset: 0x000D4D96
			// (set) Token: 0x06001CD6 RID: 7382 RVA: 0x000D6B9E File Offset: 0x000D4D9E
			[JsonProperty("asset")]
			public string Asset { readonly get; private set; }

			// Token: 0x170001DD RID: 477
			// (get) Token: 0x06001CD7 RID: 7383 RVA: 0x000D6BA7 File Offset: 0x000D4DA7
			// (set) Token: 0x06001CD8 RID: 7384 RVA: 0x000D6BAF File Offset: 0x000D4DAF
			[JsonProperty("skuId")]
			public string SKU { readonly get; private set; }
		}

		// Token: 0x02000303 RID: 771
		[Flags]
		public enum Flag
		{
			// Token: 0x04000F7A RID: 3962
			None = 0,
			// Token: 0x04000F7B RID: 3963
			Employee = 1,
			// Token: 0x04000F7C RID: 3964
			Partner = 2,
			// Token: 0x04000F7D RID: 3965
			HypeSquad = 4,
			// Token: 0x04000F7E RID: 3966
			BugHunter = 8,
			// Token: 0x04000F7F RID: 3967
			HouseBravery = 64,
			// Token: 0x04000F80 RID: 3968
			HouseBrilliance = 128,
			// Token: 0x04000F81 RID: 3969
			HouseBalance = 256,
			// Token: 0x04000F82 RID: 3970
			EarlySupporter = 512,
			// Token: 0x04000F83 RID: 3971
			TeamUser = 1024,
			// Token: 0x04000F84 RID: 3972
			BugHunterLevel2 = 16384,
			// Token: 0x04000F85 RID: 3973
			VerifiedBot = 65536,
			// Token: 0x04000F86 RID: 3974
			VerifiedDeveloper = 131072,
			// Token: 0x04000F87 RID: 3975
			CertifiedModerator = 262144,
			// Token: 0x04000F88 RID: 3976
			BotHttpInteractions = 524288,
			// Token: 0x04000F89 RID: 3977
			ActiveDeveloper = 4194304
		}

		// Token: 0x02000304 RID: 772
		public enum PremiumType
		{
			// Token: 0x04000F8B RID: 3979
			None,
			// Token: 0x04000F8C RID: 3980
			NitroClassic,
			// Token: 0x04000F8D RID: 3981
			Nitro,
			// Token: 0x04000F8E RID: 3982
			NitroBasic
		}
	}
}
