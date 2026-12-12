using System;
using Valve.Newtonsoft.Json;

namespace SeralythReborn.Managers.DiscordRPC
{
	// Token: 0x020000D2 RID: 210
	public sealed class RichPresence : BaseRichPresence
	{
		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000C80 RID: 3200 RVA: 0x000ADE18 File Offset: 0x000AC018
		// (set) Token: 0x06000C81 RID: 3201 RVA: 0x000ADE20 File Offset: 0x000AC020
		[JsonProperty("buttons", NullValueHandling = 1)]
		public Button[] Buttons { get; set; }

		// Token: 0x06000C82 RID: 3202 RVA: 0x000ADE29 File Offset: 0x000AC029
		public bool HasButtons()
		{
			return this.Buttons != null && this.Buttons.Length != 0;
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x000ADE3F File Offset: 0x000AC03F
		public RichPresence WithState(string state)
		{
			base.State = state;
			return this;
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x000ADE49 File Offset: 0x000AC049
		public RichPresence WithStateUrl(string stateUrl)
		{
			base.StateUrl = stateUrl;
			return this;
		}

		// Token: 0x06000C85 RID: 3205 RVA: 0x000ADE53 File Offset: 0x000AC053
		public RichPresence WithDetails(string details)
		{
			base.Details = details;
			return this;
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x000ADE5D File Offset: 0x000AC05D
		public RichPresence WithDetailsUrl(string detailsUrl)
		{
			base.DetailsUrl = detailsUrl;
			return this;
		}

		// Token: 0x06000C87 RID: 3207 RVA: 0x000ADE67 File Offset: 0x000AC067
		public RichPresence WithType(ActivityType type)
		{
			base.Type = type;
			return this;
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x000ADE71 File Offset: 0x000AC071
		public RichPresence WithStatusDisplay(StatusDisplayType statusDisplay)
		{
			base.StatusDisplay = statusDisplay;
			return this;
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x000ADE7B File Offset: 0x000AC07B
		public RichPresence WithTimestamps(Timestamps timestamps)
		{
			base.Timestamps = timestamps;
			return this;
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x000ADE85 File Offset: 0x000AC085
		public RichPresence WithAssets(Assets assets)
		{
			base.Assets = assets;
			return this;
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x000ADE8F File Offset: 0x000AC08F
		public RichPresence WithParty(Party party)
		{
			base.Party = party;
			return this;
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x000ADE99 File Offset: 0x000AC099
		public RichPresence WithSecrets(Secrets secrets)
		{
			base.Secrets = secrets;
			return this;
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x000ADEA3 File Offset: 0x000AC0A3
		public RichPresence WithButtons(Button topButton, Button bottomButton = null)
		{
			Button[] buttons;
			if (topButton == null || bottomButton == null)
			{
				if (topButton != null || bottomButton != null)
				{
					(buttons = new Button[1])[0] = (topButton ?? bottomButton);
				}
				else
				{
					buttons = null;
				}
			}
			else
			{
				Button[] array = new Button[2];
				array[0] = topButton;
				buttons = array;
				array[1] = bottomButton;
			}
			this.Buttons = buttons;
			return this;
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x000ADEDC File Offset: 0x000AC0DC
		public RichPresence Clone()
		{
			RichPresence richPresence = new RichPresence();
			richPresence.State = ((this._state != null) ? (this._state.Clone() as string) : null);
			richPresence.StateUrl = ((this._stateUrl != null) ? (this._stateUrl.Clone() as string) : null);
			richPresence.Details = ((this._details != null) ? (this._details.Clone() as string) : null);
			richPresence.DetailsUrl = ((this._detailsUrl != null) ? (this._detailsUrl.Clone() as string) : null);
			richPresence.Type = base.Type;
			richPresence.StatusDisplay = base.StatusDisplay;
			richPresence.Buttons = ((!this.HasButtons()) ? null : (this.Buttons.Clone() as Button[]));
			Secrets secrets2;
			if (base.HasSecrets())
			{
				Secrets secrets = new Secrets();
				secrets.Join = ((base.Secrets.Join != null) ? (base.Secrets.Join.Clone() as string) : null);
				secrets2 = secrets;
				secrets.SpectateSecret = ((base.Secrets.SpectateSecret != null) ? (base.Secrets.SpectateSecret.Clone() as string) : null);
			}
			else
			{
				secrets2 = null;
			}
			richPresence.Secrets = secrets2;
			Timestamps timestamps2;
			if (base.HasTimestamps())
			{
				Timestamps timestamps = new Timestamps();
				timestamps.Start = base.Timestamps.Start;
				timestamps2 = timestamps;
				timestamps.End = base.Timestamps.End;
			}
			else
			{
				timestamps2 = null;
			}
			richPresence.Timestamps = timestamps2;
			Assets assets2;
			if (base.HasAssets())
			{
				Assets assets = new Assets();
				assets.LargeImageKey = ((base.Assets.LargeImageKey != null) ? (base.Assets.LargeImageKey.Clone() as string) : null);
				assets.LargeImageText = ((base.Assets.LargeImageText != null) ? (base.Assets.LargeImageText.Clone() as string) : null);
				assets.LargeImageUrl = ((base.Assets.LargeImageUrl != null) ? (base.Assets.LargeImageUrl.Clone() as string) : null);
				assets.SmallImageKey = ((base.Assets.SmallImageKey != null) ? (base.Assets.SmallImageKey.Clone() as string) : null);
				assets.SmallImageText = ((base.Assets.SmallImageText != null) ? (base.Assets.SmallImageText.Clone() as string) : null);
				assets2 = assets;
				assets.SmallImageUrl = ((base.Assets.SmallImageUrl != null) ? (base.Assets.SmallImageUrl.Clone() as string) : null);
			}
			else
			{
				assets2 = null;
			}
			richPresence.Assets = assets2;
			Party party2;
			if (base.HasParty())
			{
				Party party = new Party();
				party.ID = base.Party.ID;
				party.Size = base.Party.Size;
				party.Max = base.Party.Max;
				party2 = party;
				party.Privacy = base.Party.Privacy;
			}
			else
			{
				party2 = null;
			}
			richPresence.Party = party2;
			return richPresence;
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x000AE1C4 File Offset: 0x000AC3C4
		internal RichPresence Merge(BaseRichPresence presence)
		{
			this._state = presence.State;
			this._stateUrl = presence.StateUrl;
			this._details = presence.Details;
			this._detailsUrl = presence.DetailsUrl;
			base.Type = presence.Type;
			base.StatusDisplay = presence.StatusDisplay;
			base.Party = presence.Party;
			base.Timestamps = presence.Timestamps;
			base.Secrets = presence.Secrets;
			if (presence.HasAssets())
			{
				if (!base.HasAssets())
				{
					base.Assets = presence.Assets;
				}
				else
				{
					base.Assets.Merge(presence.Assets);
				}
			}
			else
			{
				base.Assets = null;
			}
			return this;
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x000AE278 File Offset: 0x000AC478
		internal override bool Matches(RichPresence other)
		{
			if (!base.Matches(other))
			{
				return false;
			}
			if (this.Buttons == null ^ other.Buttons == null)
			{
				return false;
			}
			if (this.Buttons != null)
			{
				if (this.Buttons.Length != other.Buttons.Length)
				{
					return false;
				}
				for (int i = 0; i < this.Buttons.Length; i++)
				{
					Button button = this.Buttons[i];
					Button button2 = other.Buttons[i];
					if (button.Label != button2.Label || button.Url != button2.Url)
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x000AE311 File Offset: 0x000AC511
		public static implicit operator bool(RichPresence presesnce)
		{
			return presesnce != null;
		}
	}
}
