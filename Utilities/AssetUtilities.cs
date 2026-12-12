using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Reflection;
using SeralythReborn.Managers;
using UnityEngine;

namespace SeralythReborn.Utilities
{
	// Token: 0x02000030 RID: 48
	public class AssetUtilities
	{
		// Token: 0x06000184 RID: 388 RVA: 0x0000E6AC File Offset: 0x0000C8AC
		private static void LoadAssetBundle()
		{
			Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("SeralythReborn.Resources.Client.seralythreborn");
			if (manifestResourceStream != null)
			{
				AssetUtilities.assetBundle = AssetBundle.LoadFromStream(manifestResourceStream);
				return;
			}
			LogManager.LogError("Failed to load assetbundle");
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000E6E2 File Offset: 0x0000C8E2
		public static T LoadObject<T>(string assetName) where T : Object
		{
			if (AssetUtilities.assetBundle == null)
			{
				AssetUtilities.LoadAssetBundle();
			}
			return Object.Instantiate<T>(AssetUtilities.assetBundle.LoadAsset<T>(assetName));
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0000E706 File Offset: 0x0000C906
		public static T LoadAsset<T>(string assetName) where T : Object
		{
			if (AssetUtilities.assetBundle == null)
			{
				AssetUtilities.LoadAssetBundle();
			}
			return AssetUtilities.assetBundle.LoadAsset(assetName) as T;
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0000E730 File Offset: 0x0000C930
		public static void LoadSoundFromFile(string fileName, Action<AudioClip> onLoaded)
		{
			AssetUtilities.<>c__DisplayClass5_0 CS$<>8__locals1 = new AssetUtilities.<>c__DisplayClass5_0();
			CS$<>8__locals1.fileName = fileName;
			CS$<>8__locals1.onLoaded = onLoaded;
			CoroutineManager.instance.StartCoroutine(CS$<>8__locals1.<LoadSoundFromFile>g__Load|0());
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0000E764 File Offset: 0x0000C964
		public static void LoadSoundFromURL(string resourcePath, string fileName, Action<AudioClip> action = null)
		{
			AssetUtilities.<>c__DisplayClass6_0 CS$<>8__locals1 = new AssetUtilities.<>c__DisplayClass6_0();
			CS$<>8__locals1.fileName = fileName;
			CS$<>8__locals1.resourcePath = resourcePath;
			CS$<>8__locals1.action = action;
			CoroutineManager.instance.StartCoroutine(CS$<>8__locals1.<LoadSoundFromURL>g__Load|0());
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0000E7A0 File Offset: 0x0000C9A0
		public static Texture2D LoadTextureFromResource(string resourcePath)
		{
			Texture2D result;
			if (AssetUtilities.textureResourceDictionary.TryGetValue(resourcePath, out result))
			{
				return result;
			}
			Texture2D texture2D = new Texture2D(2, 2);
			Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourcePath);
			if (manifestResourceStream != null)
			{
				byte[] array = new byte[manifestResourceStream.Length];
				manifestResourceStream.Read(array, 0, (int)manifestResourceStream.Length);
				texture2D.LoadImage(array);
			}
			else
			{
				LogManager.LogError("Failed to load texture from resource: " + resourcePath);
			}
			AssetUtilities.textureResourceDictionary[resourcePath] = texture2D;
			return texture2D;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000E81C File Offset: 0x0000CA1C
		public static Texture2D LoadTextureFromURL(string resourcePath, string fileName)
		{
			Texture2D result;
			if (AssetUtilities.textureUrlDictionary.TryGetValue(resourcePath, out result))
			{
				return result;
			}
			string text = "SeralythReborn/" + fileName;
			string directoryName = Path.GetDirectoryName(text);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			if (!File.Exists(text))
			{
				LogManager.Log("Downloading " + fileName);
				new WebClient().DownloadFile(resourcePath, text);
			}
			Texture2D texture2D = AssetUtilities.LoadTextureFromFile(fileName);
			AssetUtilities.textureUrlDictionary[resourcePath] = texture2D;
			return texture2D;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x0000E894 File Offset: 0x0000CA94
		public static Texture2D LoadTextureFromFile(string fileName)
		{
			Texture2D result;
			if (AssetUtilities.textureFileDirectory.TryGetValue(fileName, out result))
			{
				return result;
			}
			string path = "SeralythReborn/" + fileName;
			string directoryName = Path.GetDirectoryName(path);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			Texture2D texture2D = new Texture2D(2, 2);
			byte[] data = File.ReadAllBytes(path);
			texture2D.LoadImage(data);
			AssetUtilities.textureFileDirectory[fileName] = texture2D;
			return texture2D;
		}

		// Token: 0x040000EA RID: 234
		private static AssetBundle assetBundle;

		// Token: 0x040000EB RID: 235
		public static readonly Dictionary<string, AudioClip> audioFilePool = new Dictionary<string, AudioClip>();

		// Token: 0x040000EC RID: 236
		public static readonly Dictionary<string, Texture2D> textureResourceDictionary = new Dictionary<string, Texture2D>();

		// Token: 0x040000ED RID: 237
		public static readonly Dictionary<string, Texture2D> textureUrlDictionary = new Dictionary<string, Texture2D>();

		// Token: 0x040000EE RID: 238
		public static readonly Dictionary<string, Texture2D> textureFileDirectory = new Dictionary<string, Texture2D>();
	}
}
