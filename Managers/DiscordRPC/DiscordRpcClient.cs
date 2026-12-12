using System;
using System.Diagnostics;
using SeralythReborn.Managers.DiscordRPC.Events;
using SeralythReborn.Managers.DiscordRPC.Exceptions;
using SeralythReborn.Managers.DiscordRPC.IO;
using SeralythReborn.Managers.DiscordRPC.Logging;
using SeralythReborn.Managers.DiscordRPC.Message;
using SeralythReborn.Managers.DiscordRPC.RPC;
using SeralythReborn.Managers.DiscordRPC.RPC.Commands;
using SeralythReborn.Managers.DiscordRPC.RPC.Payload;

namespace SeralythReborn.Managers.DiscordRPC
{
	// Token: 0x020000CC RID: 204
	public sealed class DiscordRpcClient : IDisposable
	{
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000BE0 RID: 3040 RVA: 0x000AC108 File Offset: 0x000AA308
		// (set) Token: 0x06000BE1 RID: 3041 RVA: 0x000AC110 File Offset: 0x000AA310
		public bool HasRegisteredUriScheme { get; private set; }

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000BE2 RID: 3042 RVA: 0x000AC119 File Offset: 0x000AA319
		// (set) Token: 0x06000BE3 RID: 3043 RVA: 0x000AC121 File Offset: 0x000AA321
		public string ApplicationID { get; private set; }

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000BE4 RID: 3044 RVA: 0x000AC12A File Offset: 0x000AA32A
		// (set) Token: 0x06000BE5 RID: 3045 RVA: 0x000AC132 File Offset: 0x000AA332
		public string SteamID { get; private set; }

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000BE6 RID: 3046 RVA: 0x000AC13B File Offset: 0x000AA33B
		// (set) Token: 0x06000BE7 RID: 3047 RVA: 0x000AC143 File Offset: 0x000AA343
		public int ProcessID { get; private set; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000BE8 RID: 3048 RVA: 0x000AC14C File Offset: 0x000AA34C
		// (set) Token: 0x06000BE9 RID: 3049 RVA: 0x000AC154 File Offset: 0x000AA354
		public int MaxQueueSize { get; private set; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000BEA RID: 3050 RVA: 0x000AC15D File Offset: 0x000AA35D
		// (set) Token: 0x06000BEB RID: 3051 RVA: 0x000AC165 File Offset: 0x000AA365
		public bool IsDisposed { get; private set; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000BEC RID: 3052 RVA: 0x000AC16E File Offset: 0x000AA36E
		// (set) Token: 0x06000BED RID: 3053 RVA: 0x000AC176 File Offset: 0x000AA376
		public ILogger Logger
		{
			get
			{
				return this._logger;
			}
			set
			{
				this._logger = value;
				if (this.connection != null)
				{
					this.connection.Logger = value;
				}
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000BEE RID: 3054 RVA: 0x000AC193 File Offset: 0x000AA393
		// (set) Token: 0x06000BEF RID: 3055 RVA: 0x000AC19B File Offset: 0x000AA39B
		public bool AutoEvents { get; private set; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000BF0 RID: 3056 RVA: 0x000AC1A4 File Offset: 0x000AA3A4
		// (set) Token: 0x06000BF1 RID: 3057 RVA: 0x000AC1AC File Offset: 0x000AA3AC
		public bool SkipIdenticalPresence { get; set; }

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000BF2 RID: 3058 RVA: 0x000AC1B5 File Offset: 0x000AA3B5
		// (set) Token: 0x06000BF3 RID: 3059 RVA: 0x000AC1BD File Offset: 0x000AA3BD
		public int TargetPipe { get; private set; }

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000BF4 RID: 3060 RVA: 0x000AC1C6 File Offset: 0x000AA3C6
		// (set) Token: 0x06000BF5 RID: 3061 RVA: 0x000AC1CE File Offset: 0x000AA3CE
		public RichPresence CurrentPresence { get; private set; }

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000BF6 RID: 3062 RVA: 0x000AC1D7 File Offset: 0x000AA3D7
		// (set) Token: 0x06000BF7 RID: 3063 RVA: 0x000AC1DF File Offset: 0x000AA3DF
		public EventType Subscription { get; private set; }

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000BF8 RID: 3064 RVA: 0x000AC1E8 File Offset: 0x000AA3E8
		// (set) Token: 0x06000BF9 RID: 3065 RVA: 0x000AC1F0 File Offset: 0x000AA3F0
		public User CurrentUser { get; private set; }

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000BFA RID: 3066 RVA: 0x000AC1F9 File Offset: 0x000AA3F9
		// (set) Token: 0x06000BFB RID: 3067 RVA: 0x000AC201 File Offset: 0x000AA401
		public Configuration Configuration { get; private set; }

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000BFC RID: 3068 RVA: 0x000AC20A File Offset: 0x000AA40A
		// (set) Token: 0x06000BFD RID: 3069 RVA: 0x000AC212 File Offset: 0x000AA412
		public bool IsInitialized { get; private set; }

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000BFE RID: 3070 RVA: 0x000AC21B File Offset: 0x000AA41B
		// (set) Token: 0x06000BFF RID: 3071 RVA: 0x000AC223 File Offset: 0x000AA423
		public bool ShutdownOnly
		{
			get
			{
				return this._shutdownOnly;
			}
			set
			{
				this._shutdownOnly = value;
				if (this.connection != null)
				{
					this.connection.ShutdownOnly = value;
				}
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000C00 RID: 3072 RVA: 0x000AC240 File Offset: 0x000AA440
		// (remove) Token: 0x06000C01 RID: 3073 RVA: 0x000AC278 File Offset: 0x000AA478
		public event OnReadyEvent OnReady;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000C02 RID: 3074 RVA: 0x000AC2B0 File Offset: 0x000AA4B0
		// (remove) Token: 0x06000C03 RID: 3075 RVA: 0x000AC2E8 File Offset: 0x000AA4E8
		public event OnCloseEvent OnClose;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000C04 RID: 3076 RVA: 0x000AC320 File Offset: 0x000AA520
		// (remove) Token: 0x06000C05 RID: 3077 RVA: 0x000AC358 File Offset: 0x000AA558
		public event OnErrorEvent OnError;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000C06 RID: 3078 RVA: 0x000AC390 File Offset: 0x000AA590
		// (remove) Token: 0x06000C07 RID: 3079 RVA: 0x000AC3C8 File Offset: 0x000AA5C8
		public event OnPresenceUpdateEvent OnPresenceUpdate;

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000C08 RID: 3080 RVA: 0x000AC400 File Offset: 0x000AA600
		// (remove) Token: 0x06000C09 RID: 3081 RVA: 0x000AC438 File Offset: 0x000AA638
		public event OnSubscribeEvent OnSubscribe;

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000C0A RID: 3082 RVA: 0x000AC470 File Offset: 0x000AA670
		// (remove) Token: 0x06000C0B RID: 3083 RVA: 0x000AC4A8 File Offset: 0x000AA6A8
		public event OnUnsubscribeEvent OnUnsubscribe;

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000C0C RID: 3084 RVA: 0x000AC4E0 File Offset: 0x000AA6E0
		// (remove) Token: 0x06000C0D RID: 3085 RVA: 0x000AC518 File Offset: 0x000AA718
		public event OnJoinEvent OnJoin;

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06000C0E RID: 3086 RVA: 0x000AC550 File Offset: 0x000AA750
		// (remove) Token: 0x06000C0F RID: 3087 RVA: 0x000AC588 File Offset: 0x000AA788
		[Obsolete("Spectating is no longer supported by Discord.")]
		public event OnSpectateEvent OnSpectate;

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x06000C10 RID: 3088 RVA: 0x000AC5C0 File Offset: 0x000AA7C0
		// (remove) Token: 0x06000C11 RID: 3089 RVA: 0x000AC5F8 File Offset: 0x000AA7F8
		public event OnJoinRequestedEvent OnJoinRequested;

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06000C12 RID: 3090 RVA: 0x000AC630 File Offset: 0x000AA830
		// (remove) Token: 0x06000C13 RID: 3091 RVA: 0x000AC668 File Offset: 0x000AA868
		public event OnConnectionEstablishedEvent OnConnectionEstablished;

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06000C14 RID: 3092 RVA: 0x000AC6A0 File Offset: 0x000AA8A0
		// (remove) Token: 0x06000C15 RID: 3093 RVA: 0x000AC6D8 File Offset: 0x000AA8D8
		public event OnConnectionFailedEvent OnConnectionFailed;

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06000C16 RID: 3094 RVA: 0x000AC710 File Offset: 0x000AA910
		// (remove) Token: 0x06000C17 RID: 3095 RVA: 0x000AC748 File Offset: 0x000AA948
		public event OnRpcMessageEvent OnRpcMessage;

		// Token: 0x06000C18 RID: 3096 RVA: 0x000AC77D File Offset: 0x000AA97D
		public DiscordRpcClient(string applicationID) : this(applicationID, -1, null, true, null)
		{
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x000AC78C File Offset: 0x000AA98C
		public DiscordRpcClient(string applicationID, int pipe = -1, ILogger logger = null, bool autoEvents = true, INamedPipeClient client = null)
		{
			if (string.IsNullOrEmpty(applicationID))
			{
				throw new ArgumentNullException("applicationID");
			}
			this.ApplicationID = applicationID.Trim();
			this.TargetPipe = pipe;
			this.ProcessID = Process.GetCurrentProcess().Id;
			this.HasRegisteredUriScheme = false;
			this.AutoEvents = autoEvents;
			this.SkipIdenticalPresence = true;
			this._logger = (logger ?? new NullLogger());
			this.connection = new RpcConnection(this.ApplicationID, this.ProcessID, this.TargetPipe, client ?? new ManagedNamedPipeClient(), autoEvents ? 0U : 128U, 512U)
			{
				ShutdownOnly = this._shutdownOnly,
				Logger = this._logger
			};
			this.connection.OnRpcMessage += delegate(object sender, IMessage msg)
			{
				if (this.OnRpcMessage != null)
				{
					this.OnRpcMessage(this, msg);
				}
				if (this.AutoEvents)
				{
					this.ProcessMessage(msg);
				}
			};
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x000AC878 File Offset: 0x000AAA78
		public IMessage[] Invoke()
		{
			if (this.AutoEvents)
			{
				this.Logger.Error("Cannot Invoke client when AutomaticallyInvokeEvents has been set.", Array.Empty<object>());
				return new IMessage[0];
			}
			foreach (IMessage message in this.connection.DequeueMessages())
			{
				this.ProcessMessage(message);
			}
			IMessage[] array;
			return array;
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x000AC8D0 File Offset: 0x000AAAD0
		private void ProcessMessage(IMessage message)
		{
			if (message == null)
			{
				return;
			}
			switch (message.Type)
			{
			case MessageType.Ready:
			{
				ReadyMessage readyMessage = message as ReadyMessage;
				if (readyMessage != null)
				{
					object sync = this._sync;
					lock (sync)
					{
						this.Configuration = readyMessage.Configuration;
						this.CurrentUser = readyMessage.User;
					}
					this.SynchronizeState();
				}
				if (this.OnReady != null)
				{
					this.OnReady(this, message as ReadyMessage);
					return;
				}
				break;
			}
			case MessageType.Close:
				if (this.OnClose != null)
				{
					this.OnClose(this, message as CloseMessage);
					return;
				}
				break;
			case MessageType.Error:
				if (this.OnError != null)
				{
					this.OnError(this, message as ErrorMessage);
					return;
				}
				break;
			case MessageType.PresenceUpdate:
			{
				object sync = this._sync;
				lock (sync)
				{
					PresenceMessage presenceMessage = message as PresenceMessage;
					if (presenceMessage != null)
					{
						if (presenceMessage.Presence == null)
						{
							this.CurrentPresence = null;
						}
						else if (this.CurrentPresence == null)
						{
							this.CurrentPresence = new RichPresence().Merge(presenceMessage.Presence);
						}
						else
						{
							this.CurrentPresence.Merge(presenceMessage.Presence);
						}
						presenceMessage.Presence = this.CurrentPresence;
					}
				}
				if (this.OnPresenceUpdate != null)
				{
					this.OnPresenceUpdate(this, message as PresenceMessage);
					return;
				}
				break;
			}
			case MessageType.Subscribe:
			{
				object sync = this._sync;
				lock (sync)
				{
					SubscribeMessage subscribeMessage = message as SubscribeMessage;
					this.Subscription |= subscribeMessage.Event;
				}
				if (this.OnSubscribe != null)
				{
					this.OnSubscribe(this, message as SubscribeMessage);
					return;
				}
				break;
			}
			case MessageType.Unsubscribe:
			{
				object sync = this._sync;
				lock (sync)
				{
					UnsubscribeMessage unsubscribeMessage = message as UnsubscribeMessage;
					this.Subscription &= ~unsubscribeMessage.Event;
				}
				if (this.OnUnsubscribe != null)
				{
					this.OnUnsubscribe(this, message as UnsubscribeMessage);
					return;
				}
				break;
			}
			case MessageType.Join:
				if (this.OnJoin != null)
				{
					this.OnJoin(this, message as JoinMessage);
					return;
				}
				break;
			case MessageType.Spectate:
				if (this.OnSpectate != null)
				{
					this.OnSpectate(this, message as SpectateMessage);
					return;
				}
				break;
			case MessageType.JoinRequest:
				if (this.Configuration != null)
				{
					JoinRequestMessage joinRequestMessage = message as JoinRequestMessage;
					if (joinRequestMessage != null)
					{
						joinRequestMessage.User.SetConfiguration(this.Configuration);
					}
				}
				if (this.OnJoinRequested != null)
				{
					this.OnJoinRequested(this, message as JoinRequestMessage);
					return;
				}
				break;
			case MessageType.ConnectionEstablished:
				if (this.OnConnectionEstablished != null)
				{
					this.OnConnectionEstablished(this, message as ConnectionEstablishedMessage);
					return;
				}
				break;
			case MessageType.ConnectionFailed:
				if (this.OnConnectionFailed != null)
				{
					this.OnConnectionFailed(this, message as ConnectionFailedMessage);
					return;
				}
				break;
			default:
				this.Logger.Error("Message was queued with no appropriate handle! {0}", new object[]
				{
					message.Type
				});
				break;
			}
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x000ACC14 File Offset: 0x000AAE14
		public void Respond(JoinRequestMessage request, bool acceptRequest)
		{
			this.Respond(request.User.ID, acceptRequest);
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x000ACC28 File Offset: 0x000AAE28
		public void Respond(User user, bool acceptRequest)
		{
			this.Respond(user.ID, acceptRequest);
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x000ACC38 File Offset: 0x000AAE38
		public void Respond(ulong userID, bool acceptRequest)
		{
			if (this.IsDisposed)
			{
				throw new ObjectDisposedException("Discord IPC Client");
			}
			if (this.connection == null)
			{
				throw new ObjectDisposedException("Connection", "Cannot initialize as the connection has been deinitialized");
			}
			if (!this.IsInitialized)
			{
				throw new UninitializedException();
			}
			this.connection.EnqueueCommand(new RespondCommand
			{
				Accept = acceptRequest,
				UserID = userID.ToString()
			});
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x000ACCA4 File Offset: 0x000AAEA4
		public void SetPresence(RichPresence presence)
		{
			if (this.IsDisposed)
			{
				throw new ObjectDisposedException("Discord IPC Client");
			}
			if (this.connection == null)
			{
				throw new ObjectDisposedException("Connection", "Cannot initialize as the connection has been deinitialized");
			}
			if (!this.IsInitialized)
			{
				this.Logger.Warning("The client is not yet initialized, storing the presence as a state instead.", Array.Empty<object>());
			}
			if (presence == null)
			{
				if (!this.SkipIdenticalPresence || this.CurrentPresence != null)
				{
					this.connection.EnqueueCommand(new PresenceCommand
					{
						PID = this.ProcessID,
						Presence = null
					});
				}
			}
			else
			{
				if (presence.HasSecrets() && !this.HasRegisteredUriScheme)
				{
					throw new BadPresenceException("Cannot send a presence with secrets as this object has not registered a URI scheme. Please enable the uri scheme registration in the DiscordRpcClient constructor.");
				}
				if (presence.HasParty() && presence.Party.Max < presence.Party.Size)
				{
					throw new BadPresenceException("Presence maximum party size cannot be smaller than the current size.");
				}
				if (presence.HasSecrets() && !presence.HasParty())
				{
					this.Logger.Warning("The presence has set the secrets but no buttons will show as there is no party available.", Array.Empty<object>());
				}
				if (!this.SkipIdenticalPresence || !presence.Matches(this.CurrentPresence))
				{
					this.connection.EnqueueCommand(new PresenceCommand
					{
						PID = this.ProcessID,
						Presence = presence.Clone()
					});
				}
			}
			object sync = this._sync;
			lock (sync)
			{
				this.CurrentPresence = ((presence != null) ? presence.Clone() : null);
			}
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x000ACE20 File Offset: 0x000AB020
		public RichPresence Update(Action<RichPresence> func)
		{
			if (!this.IsInitialized)
			{
				throw new UninitializedException();
			}
			object sync = this._sync;
			RichPresence richPresence;
			lock (sync)
			{
				richPresence = ((this.CurrentPresence == null) ? new RichPresence() : this.CurrentPresence.Clone());
			}
			func(richPresence);
			this.SetPresence(richPresence);
			return richPresence;
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x000ACE94 File Offset: 0x000AB094
		public RichPresence UpdateType(ActivityType type)
		{
			return this.Update(delegate(RichPresence p)
			{
				p.Type = type;
			});
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x000ACEC0 File Offset: 0x000AB0C0
		public RichPresence UpdateStatusDisplayType(StatusDisplayType type)
		{
			return this.Update(delegate(RichPresence p)
			{
				p.StatusDisplay = type;
			});
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x000ACEEC File Offset: 0x000AB0EC
		public RichPresence UpdateButtons(Button[] buttons = null)
		{
			return this.Update(delegate(RichPresence p)
			{
				p.Buttons = buttons;
			});
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x000ACF18 File Offset: 0x000AB118
		public RichPresence SetButton(Button button, int index = 0)
		{
			return this.Update(delegate(RichPresence p)
			{
				p.Buttons[index] = button;
			});
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x000ACF4C File Offset: 0x000AB14C
		public RichPresence UpdateDetails(string details)
		{
			return this.Update(delegate(RichPresence p)
			{
				p.Details = details;
			});
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x000ACF78 File Offset: 0x000AB178
		public RichPresence UpdateState(string state)
		{
			return this.Update(delegate(RichPresence p)
			{
				p.State = state;
			});
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x000ACFA4 File Offset: 0x000AB1A4
		public RichPresence UpdateParty(Party party)
		{
			return this.Update(delegate(RichPresence p)
			{
				p.Party = party;
			});
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x000ACFD0 File Offset: 0x000AB1D0
		public RichPresence UpdatePartySize(int size)
		{
			return this.Update(delegate(RichPresence p)
			{
				if (p.Party == null)
				{
					throw new BadPresenceException("Cannot set the size of the party if the party does not exist");
				}
				p.Party.Size = size;
			});
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x000ACFFC File Offset: 0x000AB1FC
		public RichPresence UpdatePartySize(int size, int max)
		{
			return this.Update(delegate(RichPresence p)
			{
				if (p.Party == null)
				{
					throw new BadPresenceException("Cannot set the size of the party if the party does not exist");
				}
				p.Party.Size = size;
				p.Party.Max = max;
			});
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x000AD030 File Offset: 0x000AB230
		public RichPresence UpdateLargeAsset(string key = null, string tooltip = null)
		{
			return this.Update(delegate(RichPresence p)
			{
				if (p.Assets == null)
				{
					p.Assets = new Assets();
				}
				p.Assets.LargeImageKey = (key ?? p.Assets.LargeImageKey);
				p.Assets.LargeImageText = (tooltip ?? p.Assets.LargeImageText);
			});
		}

		// Token: 0x06000C2B RID: 3115 RVA: 0x000AD064 File Offset: 0x000AB264
		public RichPresence UpdateSmallAsset(string key = null, string tooltip = null)
		{
			return this.Update(delegate(RichPresence p)
			{
				if (p.Assets == null)
				{
					p.Assets = new Assets();
				}
				p.Assets.SmallImageKey = (key ?? p.Assets.SmallImageKey);
				p.Assets.SmallImageText = (tooltip ?? p.Assets.SmallImageText);
			});
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x000AD098 File Offset: 0x000AB298
		public RichPresence UpdateSecrets(Secrets secrets)
		{
			return this.Update(delegate(RichPresence p)
			{
				p.Secrets = secrets;
			});
		}

		// Token: 0x06000C2D RID: 3117 RVA: 0x000AD0C4 File Offset: 0x000AB2C4
		public RichPresence UpdateStartTime()
		{
			return this.UpdateStartTime(DateTime.UtcNow);
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x000AD0D4 File Offset: 0x000AB2D4
		public RichPresence UpdateStartTime(DateTime time)
		{
			return this.Update(delegate(RichPresence p)
			{
				if (p.Timestamps == null)
				{
					p.Timestamps = new Timestamps();
				}
				p.Timestamps.Start = new DateTime?(time);
			});
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x000AD100 File Offset: 0x000AB300
		public RichPresence UpdateEndTime()
		{
			return this.UpdateEndTime(DateTime.UtcNow);
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x000AD110 File Offset: 0x000AB310
		public RichPresence UpdateEndTime(DateTime time)
		{
			return this.Update(delegate(RichPresence p)
			{
				if (p.Timestamps == null)
				{
					p.Timestamps = new Timestamps();
				}
				p.Timestamps.End = new DateTime?(time);
			});
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x000AD13C File Offset: 0x000AB33C
		public RichPresence UpdateClearTime()
		{
			return this.Update(delegate(RichPresence p)
			{
				p.Timestamps = null;
			});
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x000AD164 File Offset: 0x000AB364
		public void ClearPresence()
		{
			if (this.IsDisposed)
			{
				throw new ObjectDisposedException("Discord IPC Client");
			}
			if (!this.IsInitialized)
			{
				throw new UninitializedException();
			}
			if (this.connection == null)
			{
				throw new ObjectDisposedException("Connection", "Cannot initialize as the connection has been deinitialized");
			}
			this.SetPresence(null);
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x000AD1B1 File Offset: 0x000AB3B1
		public void Subscribe(EventType type)
		{
			this.SetSubscription(this.Subscription | type);
		}

		// Token: 0x06000C34 RID: 3124 RVA: 0x000AD1C1 File Offset: 0x000AB3C1
		public void Unsubscribe(EventType type)
		{
			this.SetSubscription(this.Subscription & ~type);
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x000AD1D4 File Offset: 0x000AB3D4
		public void SetSubscription(EventType type)
		{
			if (this.IsInitialized)
			{
				this.SubscribeToTypes(this.Subscription & ~type, true);
				this.SubscribeToTypes(~this.Subscription & type, false);
			}
			else
			{
				this.Logger.Warning("Client has not yet initialized, but events are being subscribed too. Storing them as state instead.", Array.Empty<object>());
			}
			object sync = this._sync;
			lock (sync)
			{
				this.Subscription = type;
			}
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x000AD254 File Offset: 0x000AB454
		private void SubscribeToTypes(EventType type, bool isUnsubscribe)
		{
			if (type == EventType.None)
			{
				return;
			}
			if (this.IsDisposed)
			{
				throw new ObjectDisposedException("Discord IPC Client");
			}
			if (!this.IsInitialized)
			{
				throw new UninitializedException();
			}
			if (this.connection == null)
			{
				throw new ObjectDisposedException("Connection", "Cannot initialize as the connection has been deinitialized");
			}
			if (!this.HasRegisteredUriScheme)
			{
				throw new InvalidConfigurationException("Cannot subscribe/unsubscribe to an event as this application has not registered a URI Scheme. Call RegisterUriScheme().");
			}
			if ((type & EventType.Spectate) == EventType.Spectate)
			{
				this.connection.EnqueueCommand(new SubscribeCommand
				{
					Event = ServerEvent.ActivitySpectate,
					IsUnsubscribe = isUnsubscribe
				});
			}
			if ((type & EventType.Join) == EventType.Join)
			{
				this.connection.EnqueueCommand(new SubscribeCommand
				{
					Event = ServerEvent.ActivityJoin,
					IsUnsubscribe = isUnsubscribe
				});
			}
			if ((type & EventType.JoinRequest) == EventType.JoinRequest)
			{
				this.connection.EnqueueCommand(new SubscribeCommand
				{
					Event = ServerEvent.ActivityJoinRequest,
					IsUnsubscribe = isUnsubscribe
				});
			}
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x000AD31D File Offset: 0x000AB51D
		public void SynchronizeState()
		{
			if (!this.IsInitialized)
			{
				throw new UninitializedException();
			}
			this.SetPresence(this.CurrentPresence);
			if (this.HasRegisteredUriScheme)
			{
				this.SubscribeToTypes(this.Subscription, false);
			}
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x000AD350 File Offset: 0x000AB550
		public bool Initialize()
		{
			if (this.IsDisposed)
			{
				throw new ObjectDisposedException("Discord IPC Client");
			}
			if (this.IsInitialized)
			{
				throw new UninitializedException("Cannot initialize a client that is already initialized");
			}
			if (this.connection != null)
			{
				return this.IsInitialized = this.connection.AttemptConnection();
			}
			throw new ObjectDisposedException("Connection", "Cannot initialize as the connection has been deinitialized");
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x000AD3AF File Offset: 0x000AB5AF
		public void Deinitialize()
		{
			if (!this.IsInitialized)
			{
				throw new UninitializedException("Cannot deinitialize a client that has not been initalized.");
			}
			this.connection.Close();
			this.IsInitialized = false;
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x000AD3D6 File Offset: 0x000AB5D6
		public void Dispose()
		{
			if (this.IsDisposed)
			{
				return;
			}
			if (this.IsInitialized)
			{
				this.Deinitialize();
			}
			this.IsDisposed = true;
		}

		// Token: 0x040006C4 RID: 1732
		private ILogger _logger;

		// Token: 0x040006C8 RID: 1736
		private readonly RpcConnection connection;

		// Token: 0x040006CE RID: 1742
		private bool _shutdownOnly = true;

		// Token: 0x040006CF RID: 1743
		private readonly object _sync = new object();
	}
}
