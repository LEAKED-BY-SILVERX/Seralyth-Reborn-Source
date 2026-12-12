using System;
using System.Collections.Generic;
using Photon.Voice;
using SeralythReborn.Mods;
using UnityEngine;

namespace SeralythReborn.Managers
{
	// Token: 0x020000CA RID: 202
	public class VoiceManager : IAudioReader<float>, IDataReader<float>, IDisposable, IAudioDesc
	{
		// Token: 0x06000BB6 RID: 2998 RVA: 0x000AB278 File Offset: 0x000A9478
		public VoiceManager(int loopLength = 1, string device = null)
		{
			this.loopLength = Mathf.Max(1, loopLength);
			if (VoiceManager.Instance == null)
			{
				VoiceManager.Instance = this;
			}
			this.StartRecording(device);
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000BB7 RID: 2999 RVA: 0x000AB314 File Offset: 0x000A9514
		public IReadOnlyList<VoiceManager.Clip> AudioClips
		{
			get
			{
				object obj = this.audioClipsLock;
				IReadOnlyList<VoiceManager.Clip> result;
				lock (obj)
				{
					result = this.audioClips.ToArray();
				}
				return result;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000BB8 RID: 3000 RVA: 0x000AB35C File Offset: 0x000A955C
		// (set) Token: 0x06000BB9 RID: 3001 RVA: 0x000AB364 File Offset: 0x000A9564
		public bool MuteMicrophone
		{
			get
			{
				return this.muteMicrophone;
			}
			set
			{
				this.muteMicrophone = value;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000BBA RID: 3002 RVA: 0x000AB36D File Offset: 0x000A956D
		// (set) Token: 0x06000BBB RID: 3003 RVA: 0x000AB375 File Offset: 0x000A9575
		public int SamplingRate
		{
			get
			{
				return this.samplingRate;
			}
			set
			{
				this.samplingRate = Mathf.Max(8000, value);
				this.RestartMicrophone();
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000BBC RID: 3004 RVA: 0x000AB38F File Offset: 0x000A958F
		// (set) Token: 0x06000BBD RID: 3005 RVA: 0x000AB397 File Offset: 0x000A9597
		public int OutputRate
		{
			get
			{
				return this.outputRate;
			}
			set
			{
				this.outputRate = Mathf.Max(8000, value);
				this.RestartMicrophone();
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000BBE RID: 3006 RVA: 0x000AB3B1 File Offset: 0x000A95B1
		// (set) Token: 0x06000BBF RID: 3007 RVA: 0x000AB3B9 File Offset: 0x000A95B9
		public float Gain
		{
			get
			{
				return this.gain;
			}
			set
			{
				this.gain = Mathf.Max(0f, value);
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000BC0 RID: 3008 RVA: 0x000AB3CC File Offset: 0x000A95CC
		// (set) Token: 0x06000BC1 RID: 3009 RVA: 0x000AB3D4 File Offset: 0x000A95D4
		public float ClipVolume
		{
			get
			{
				return this.clipVolume;
			}
			set
			{
				this.clipVolume = Mathf.Max(0f, value);
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000BC2 RID: 3010 RVA: 0x000AB3E7 File Offset: 0x000A95E7
		// (set) Token: 0x06000BC3 RID: 3011 RVA: 0x000AB3EF File Offset: 0x000A95EF
		public float Pitch
		{
			get
			{
				return this.pitch;
			}
			set
			{
				this.pitch = Mathf.Max(0.1f, value);
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000BC4 RID: 3012 RVA: 0x000AB402 File Offset: 0x000A9602
		// (set) Token: 0x06000BC5 RID: 3013 RVA: 0x000AB40A File Offset: 0x000A960A
		public float ClipSpeed
		{
			get
			{
				return this.clipSpeed;
			}
			set
			{
				this.clipSpeed = Mathf.Max(0.1f, value);
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000BC6 RID: 3014 RVA: 0x000AB41D File Offset: 0x000A961D
		// (set) Token: 0x06000BC7 RID: 3015 RVA: 0x000AB425 File Offset: 0x000A9625
		public bool PostProcessClip { get; set; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000BC8 RID: 3016 RVA: 0x000AB42E File Offset: 0x000A962E
		public int Channels
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000BC9 RID: 3017 RVA: 0x000AB431 File Offset: 0x000A9631
		public string Error
		{
			get
			{
				return this.error;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000BCA RID: 3018 RVA: 0x000AB439 File Offset: 0x000A9639
		public string CurrentDevice
		{
			get
			{
				return this.currentDevice;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000BCB RID: 3019 RVA: 0x000AB441 File Offset: 0x000A9641
		// (set) Token: 0x06000BCC RID: 3020 RVA: 0x000AB448 File Offset: 0x000A9648
		public static VoiceManager Instance { get; private set; }

		// Token: 0x06000BCD RID: 3021 RVA: 0x000AB450 File Offset: 0x000A9650
		public static VoiceManager Get(int loopLength = 1, string device = null)
		{
			VoiceManager result;
			if ((result = VoiceManager.Instance) == null)
			{
				result = (VoiceManager.Instance = new VoiceManager(loopLength, device));
			}
			return result;
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x000AB468 File Offset: 0x000A9668
		public bool StartRecording(string device = null)
		{
			this.error = null;
			if (Microphone.devices == null || Microphone.devices.Length == 0)
			{
				this.error = "No microphone devices found";
				LogManager.LogWarning(this.error);
				return false;
			}
			if (string.IsNullOrEmpty(device))
			{
				this.currentDevice = Microphone.devices[0];
			}
			else
			{
				bool flag = false;
				for (int i = 0; i < Microphone.devices.Length; i++)
				{
					if (Microphone.devices[i] == device)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					this.error = "Microphone device '" + device + "' not found";
					LogManager.LogError(this.error);
					return false;
				}
				this.currentDevice = device;
			}
			if (Microphone.IsRecording(this.currentDevice))
			{
				Microphone.End(this.currentDevice);
			}
			this.microphoneClip = Microphone.Start(this.currentDevice, true, this.loopLength, this.samplingRate);
			if (this.microphoneClip == null)
			{
				this.error = "Failed to start microphone '" + this.currentDevice + "'";
				LogManager.LogError(this.error);
				return false;
			}
			this.lastSamplePosition = 0;
			this.step = (float)this.samplingRate / (float)this.OutputRate;
			this.resamplePointer = 0f;
			return true;
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x000AB5A4 File Offset: 0x000A97A4
		public bool StopRecording()
		{
			if (!string.IsNullOrEmpty(this.currentDevice) && Microphone.IsRecording(this.currentDevice))
			{
				Microphone.End(this.currentDevice);
			}
			this.microphoneClip = null;
			this.lastSamplePosition = 0;
			this.resamplePointer = 0f;
			return true;
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x000AB5F0 File Offset: 0x000A97F0
		public bool SwitchMicrophone(string device)
		{
			return this.StopRecording() && this.StartRecording(device);
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x000AB603 File Offset: 0x000A9803
		public bool RestartMicrophone()
		{
			return this.StopRecording() && this.StartRecording(this.currentDevice);
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x000AB61C File Offset: 0x000A981C
		public VoiceManager.Clip AudioClip(AudioClip audioClip, bool disableMicrophone = false)
		{
			if (audioClip == null)
			{
				return null;
			}
			Guid id = Guid.NewGuid();
			int num = Mathf.Max(1, audioClip.channels);
			float[] array = new float[audioClip.samples * num];
			audioClip.GetData(array, 0);
			VoiceManager.Clip result;
			try
			{
				if (audioClip.frequency != this.OutputRate)
				{
					array = VoiceManager.Resample(array, audioClip.frequency, this.OutputRate, num);
				}
				VoiceManager.Clip clip = new VoiceManager.Clip
				{
					Id = id,
					Source = audioClip,
					Samples = array,
					Channels = num,
					Step = 1f,
					MuteMicrophone = disableMicrophone,
					Volume = this.clipVolume,
					Speed = this.clipSpeed,
					Looping = Sound.LoopAudio
				};
				object obj = this.audioClipsLock;
				lock (obj)
				{
					this.audioClips.Add(clip);
				}
				result = clip;
			}
			catch (Exception arg)
			{
				LogManager.LogError(string.Format("Failed to insert audio clip: {0}", arg));
				result = null;
			}
			return result;
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x000AB740 File Offset: 0x000A9940
		public VoiceManager.Clip GetAudioClip(Guid id)
		{
			object obj = this.audioClipsLock;
			VoiceManager.Clip result;
			lock (obj)
			{
				int num = this.audioClips.FindIndex((VoiceManager.Clip c) => c.Id == id);
				if (num == -1)
				{
					result = null;
				}
				else
				{
					result = this.audioClips[num];
				}
			}
			return result;
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x000AB7B8 File Offset: 0x000A99B8
		public static float[] Resample(float[] source, int sourceRate, int targetRate, int channels)
		{
			if (source == null || source.Length == 0 || sourceRate <= 0 || sourceRate == targetRate)
			{
				return source;
			}
			int num = Mathf.Max(1, source.Length / channels);
			float num2 = (float)num / (float)sourceRate;
			int num3 = Mathf.Max(1, Mathf.RoundToInt(num2 * (float)targetRate));
			float[] array = new float[num3 * channels];
			if (num == 1 || num3 == 1)
			{
				for (int i = 0; i < channels; i++)
				{
					if (i >= array.Length)
					{
						break;
					}
					array[i] = source[Mathf.Clamp(i, 0, source.Length - 1)];
				}
			}
			else
			{
				float num4 = ((float)num - 1f) / ((float)num3 - 1f);
				for (int j = 0; j < num3; j++)
				{
					float num5 = (float)j * num4;
					int num6 = Mathf.Clamp((int)num5, 0, num - 1);
					int num7 = Mathf.Clamp(num6 + 1, 0, num - 1);
					float t = num5 - (float)num6;
					for (int k = 0; k < channels; k++)
					{
						int num8 = j * channels + k;
						int num9 = Mathf.Clamp(num6 * channels + k, 0, source.Length - 1);
						int num10 = Mathf.Clamp(num7 * channels + k, 0, source.Length - 1);
						array[num8] = Mathf.Lerp(source[num9], source[num10], t);
					}
				}
			}
			return array;
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x000AB8E4 File Offset: 0x000A9AE4
		public bool StopAudioClip(VoiceManager.Clip clip)
		{
			if (clip == null)
			{
				return false;
			}
			object obj = this.audioClipsLock;
			bool result;
			lock (obj)
			{
				result = this.audioClips.Remove(clip);
			}
			return result;
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x000AB934 File Offset: 0x000A9B34
		public void StopAudioClips()
		{
			object obj = this.audioClipsLock;
			lock (obj)
			{
				this.audioClips.Clear();
			}
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x000AB97C File Offset: 0x000A9B7C
		public bool Read(float[] buffer)
		{
			if (buffer == null || buffer.Length == 0)
			{
				return false;
			}
			object obj;
			if (this.microphoneClip != null && !string.IsNullOrEmpty(this.currentDevice))
			{
				int num = buffer.Length / this.Channels;
				int num2 = Mathf.Max(1, this.microphoneClip.channels);
				int samples = this.microphoneClip.samples;
				int num3 = samples * num2;
				if (this.rawMicrophoneData == null || this.rawMicrophoneData.Length != num3)
				{
					this.rawMicrophoneData = new float[num3];
				}
				if (this.microphoneBuffer == null || this.microphoneBuffer.Length != buffer.Length)
				{
					this.microphoneBuffer = new float[buffer.Length];
				}
				int position = Microphone.GetPosition(this.currentDevice);
				int num4 = this.lastSamplePosition;
				int num5 = (position < num4) ? (samples - num4 + position) : (position - num4);
				float num6 = (float)this.microphoneClip.frequency / (float)this.outputRate * this.pitch;
				int num7 = Mathf.CeilToInt((float)num * num6) + 2;
				if (num5 < num7)
				{
					return false;
				}
				this.microphoneClip.GetData(this.rawMicrophoneData, 0);
				bool flag = false;
				obj = this.audioClipsLock;
				lock (obj)
				{
					for (int i = 0; i < this.audioClips.Count; i++)
					{
						if (!this.audioClips[i].IsPaused && this.audioClips[i].MuteMicrophone)
						{
							flag = true;
							break;
						}
					}
				}
				float num8 = (float)num4 + this.resamplePointer;
				for (int j = 0; j < buffer.Length; j += this.Channels)
				{
					float num9 = 0f;
					float num10 = 0f;
					int num11 = (int)num8 % samples;
					int num12 = (num11 + 1) % samples;
					float t = num8 - Mathf.Floor(num8);
					if (!this.muteMicrophone && !flag)
					{
						if (num2 == 1)
						{
							float a = this.rawMicrophoneData[num11];
							float b = this.rawMicrophoneData[num12];
							num10 = (num9 = Mathf.Lerp(a, b, t) * this.gain);
						}
						else
						{
							int num13 = num11 * num2;
							int num14 = num12 * num2;
							float a2 = this.rawMicrophoneData[Mathf.Clamp(num13, 0, this.rawMicrophoneData.Length - 1)];
							float a3 = this.rawMicrophoneData[Mathf.Clamp(num13 + 1, 0, this.rawMicrophoneData.Length - 1)];
							float b2 = this.rawMicrophoneData[Mathf.Clamp(num14, 0, this.rawMicrophoneData.Length - 1)];
							float b3 = this.rawMicrophoneData[Mathf.Clamp(num14 + 1, 0, this.rawMicrophoneData.Length - 1)];
							num9 = Mathf.Lerp(a2, b2, t) * this.gain;
							num10 = Mathf.Lerp(a3, b3, t) * this.gain;
						}
					}
					this.microphoneBuffer[j] = num9;
					if (this.Channels > 1 && j + 1 < buffer.Length)
					{
						this.microphoneBuffer[j + 1] = num10;
					}
					num8 += num6;
				}
				int num15 = Mathf.FloorToInt(num8) - num4;
				this.lastSamplePosition = (num4 + num15) % samples;
				this.resamplePointer = num8 - Mathf.Floor(num8);
			}
			if (!this.PostProcessClip)
			{
				foreach (Action<float[]> action in this.PostProcessors.Values)
				{
					if (action != null)
					{
						action(this.microphoneBuffer);
					}
				}
			}
			for (int k = 0; k < buffer.Length; k++)
			{
				buffer[k] = this.microphoneBuffer[k];
			}
			obj = this.audioClipsLock;
			lock (obj)
			{
				for (int l = this.audioClips.Count - 1; l >= 0; l--)
				{
					VoiceManager.Clip clip = this.audioClips[l];
					if (!clip.IsPaused)
					{
						bool flag3 = false;
						for (int m = 0; m < buffer.Length; m += this.Channels)
						{
							int num16 = (int)clip.InternalPosition;
							int num17 = clip.Samples.Length / clip.Channels;
							if (num16 >= num17)
							{
								if (!clip.Looping)
								{
									flag3 = true;
									break;
								}
								clip.InternalPosition = 0f;
							}
							else
							{
								int num18 = num16 + 1;
								float num19;
								float num21;
								if (num18 >= num17)
								{
									if (clip.Looping)
									{
										clip.InternalPosition = 0f;
										if (clip.Channels == 1)
										{
											num19 = clip.Samples[num16] * clip.Volume;
											goto IL_603;
										}
										int num20 = num16 * clip.Channels;
										num19 = clip.Samples[num20] * clip.Volume;
										num21 = clip.Samples[num20 + 1] * clip.Volume;
										goto IL_603;
									}
									else
									{
										if (clip.Channels == 1)
										{
											num21 = (num19 = clip.Samples[num16] * clip.Volume);
										}
										else
										{
											int num22 = num16 * clip.Channels;
											num19 = clip.Samples[num22] * clip.Volume;
											num21 = clip.Samples[num22 + 1] * clip.Volume;
										}
										flag3 = true;
									}
								}
								else
								{
									float t2 = clip.InternalPosition - (float)num16;
									if (clip.Channels == 1)
									{
										num21 = (num19 = Mathf.Lerp(clip.Samples[num16], clip.Samples[num18], t2) * clip.Volume);
									}
									else
									{
										int num23 = num16 * clip.Channels;
										int num24 = num18 * clip.Channels;
										float a4 = clip.Samples[num23];
										float a5 = clip.Samples[num23 + 1];
										float b4 = clip.Samples[num24];
										float b5 = clip.Samples[num24 + 1];
										num19 = Mathf.Lerp(a4, b4, t2) * clip.Volume;
										num21 = Mathf.Lerp(a5, b5, t2) * clip.Volume;
									}
									clip.InternalPosition += Mathf.Max(0.0001f, clip.Step * clip.Speed);
								}
								buffer[m] += num19;
								if (this.Channels > 1 && m + 1 < buffer.Length)
								{
									buffer[m + 1] += num21;
								}
								if (flag3)
								{
									break;
								}
							}
							IL_603:;
						}
						if (flag3 && !clip.Looping)
						{
							this.audioClips.RemoveAt(l);
						}
					}
				}
			}
			if (this.PostProcessClip)
			{
				foreach (Action<float[]> action2 in this.PostProcessors.Values)
				{
					if (action2 != null)
					{
						action2(buffer);
					}
				}
			}
			for (int n = 0; n < buffer.Length; n++)
			{
				buffer[n] = Mathf.Clamp(buffer[n], -1f, 1f);
			}
			return true;
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x000AC0B0 File Offset: 0x000AA2B0
		public void Dispose()
		{
			this.StopRecording();
			this.StopAudioClips();
			if (VoiceManager.Instance == this)
			{
				VoiceManager.Instance = null;
			}
		}

		// Token: 0x040006A6 RID: 1702
		private int samplingRate = 48000;

		// Token: 0x040006A7 RID: 1703
		private int outputRate = 48000;

		// Token: 0x040006A8 RID: 1704
		private float gain = 1f;

		// Token: 0x040006A9 RID: 1705
		private float clipVolume = 1f;

		// Token: 0x040006AA RID: 1706
		private float pitch = 1f;

		// Token: 0x040006AB RID: 1707
		private float clipSpeed = 1f;

		// Token: 0x040006AC RID: 1708
		private readonly int loopLength;

		// Token: 0x040006AD RID: 1709
		private string currentDevice;

		// Token: 0x040006AE RID: 1710
		public AudioClip microphoneClip;

		// Token: 0x040006AF RID: 1711
		private int lastSamplePosition;

		// Token: 0x040006B0 RID: 1712
		private float step;

		// Token: 0x040006B1 RID: 1713
		private string error;

		// Token: 0x040006B2 RID: 1714
		private float[] rawMicrophoneData;

		// Token: 0x040006B3 RID: 1715
		private float[] microphoneBuffer;

		// Token: 0x040006B4 RID: 1716
		private float resamplePointer;

		// Token: 0x040006B5 RID: 1717
		private readonly object audioClipsLock = new object();

		// Token: 0x040006B6 RID: 1718
		private readonly List<VoiceManager.Clip> audioClips = new List<VoiceManager.Clip>();

		// Token: 0x040006B7 RID: 1719
		private bool muteMicrophone;

		// Token: 0x040006B8 RID: 1720
		public readonly Dictionary<string, Action<float[]>> PostProcessors = new Dictionary<string, Action<float[]>>();

		// Token: 0x020002EE RID: 750
		public sealed class Clip
		{
			// Token: 0x170001D1 RID: 465
			// (get) Token: 0x06001C9B RID: 7323 RVA: 0x000D674B File Offset: 0x000D494B
			// (set) Token: 0x06001C9C RID: 7324 RVA: 0x000D6753 File Offset: 0x000D4953
			public Guid Id { get; set; }

			// Token: 0x170001D2 RID: 466
			// (get) Token: 0x06001C9D RID: 7325 RVA: 0x000D675C File Offset: 0x000D495C
			// (set) Token: 0x06001C9E RID: 7326 RVA: 0x000D6764 File Offset: 0x000D4964
			public AudioClip Source { get; set; }

			// Token: 0x170001D3 RID: 467
			// (get) Token: 0x06001C9F RID: 7327 RVA: 0x000D676D File Offset: 0x000D496D
			// (set) Token: 0x06001CA0 RID: 7328 RVA: 0x000D6775 File Offset: 0x000D4975
			public float Step { get; set; }

			// Token: 0x170001D4 RID: 468
			// (get) Token: 0x06001CA1 RID: 7329 RVA: 0x000D677E File Offset: 0x000D497E
			// (set) Token: 0x06001CA2 RID: 7330 RVA: 0x000D6786 File Offset: 0x000D4986
			public bool MuteMicrophone { get; set; }

			// Token: 0x170001D5 RID: 469
			// (get) Token: 0x06001CA3 RID: 7331 RVA: 0x000D678F File Offset: 0x000D498F
			// (set) Token: 0x06001CA4 RID: 7332 RVA: 0x000D6797 File Offset: 0x000D4997
			public float Volume { get; set; } = 1f;

			// Token: 0x170001D6 RID: 470
			// (get) Token: 0x06001CA5 RID: 7333 RVA: 0x000D67A0 File Offset: 0x000D49A0
			// (set) Token: 0x06001CA6 RID: 7334 RVA: 0x000D67A8 File Offset: 0x000D49A8
			public float Speed { get; set; } = 1f;

			// Token: 0x170001D7 RID: 471
			// (get) Token: 0x06001CA7 RID: 7335 RVA: 0x000D67B1 File Offset: 0x000D49B1
			// (set) Token: 0x06001CA8 RID: 7336 RVA: 0x000D67B9 File Offset: 0x000D49B9
			public bool IsPaused { get; set; }

			// Token: 0x170001D8 RID: 472
			// (get) Token: 0x06001CA9 RID: 7337 RVA: 0x000D67C2 File Offset: 0x000D49C2
			// (set) Token: 0x06001CAA RID: 7338 RVA: 0x000D67CA File Offset: 0x000D49CA
			public bool Looping { get; set; }

			// Token: 0x170001D9 RID: 473
			// (get) Token: 0x06001CAB RID: 7339 RVA: 0x000D67D3 File Offset: 0x000D49D3
			public float Length
			{
				get
				{
					if (this.Samples == null || this.Channels <= 0)
					{
						return 0f;
					}
					return (float)(this.Samples.Length / this.Channels) / (float)VoiceManager.Instance.OutputRate;
				}
			}

			// Token: 0x170001DA RID: 474
			// (get) Token: 0x06001CAC RID: 7340 RVA: 0x000D6808 File Offset: 0x000D4A08
			// (set) Token: 0x06001CAD RID: 7341 RVA: 0x000D683F File Offset: 0x000D4A3F
			public float CurrentTime
			{
				get
				{
					if (this.Samples == null || this.Channels <= 0)
					{
						return 0f;
					}
					return this._samplePosition / (float)(this.Samples.Length / this.Channels) * this.Length;
				}
				set
				{
					this.Seek(value);
				}
			}

			// Token: 0x170001DB RID: 475
			// (get) Token: 0x06001CAE RID: 7342 RVA: 0x000D6848 File Offset: 0x000D4A48
			// (set) Token: 0x06001CAF RID: 7343 RVA: 0x000D6850 File Offset: 0x000D4A50
			public float InternalPosition
			{
				get
				{
					return this._samplePosition;
				}
				set
				{
					this._samplePosition = value;
				}
			}

			// Token: 0x06001CB0 RID: 7344 RVA: 0x000D6859 File Offset: 0x000D4A59
			public void Pause()
			{
				this.IsPaused = true;
			}

			// Token: 0x06001CB1 RID: 7345 RVA: 0x000D6862 File Offset: 0x000D4A62
			public void Resume()
			{
				this.IsPaused = false;
			}

			// Token: 0x06001CB2 RID: 7346 RVA: 0x000D686C File Offset: 0x000D4A6C
			public void Seek(float seconds)
			{
				if (this.Samples == null || this.Channels <= 0)
				{
					return;
				}
				float value = seconds * (float)VoiceManager.Instance.OutputRate;
				int num = this.Samples.Length / this.Channels;
				this._samplePosition = Mathf.Clamp(value, 0f, (float)num);
			}

			// Token: 0x04000F48 RID: 3912
			public float[] Samples;

			// Token: 0x04000F49 RID: 3913
			public int Channels;

			// Token: 0x04000F4A RID: 3914
			private float _samplePosition;
		}
	}
}
