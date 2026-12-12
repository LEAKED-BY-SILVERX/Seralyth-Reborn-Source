using System;
using System.IO;
using System.Linq;
using UnityEngine;

namespace SeralythReborn.Utilities
{
	// Token: 0x02000032 RID: 50
	public class FileUtilities
	{
		// Token: 0x06000196 RID: 406 RVA: 0x0000EBA9 File Offset: 0x0000CDA9
		public static string GetFileExtension(string fileName)
		{
			if (string.IsNullOrEmpty(fileName))
			{
				return string.Empty;
			}
			return Path.GetExtension(fileName.Split('?', StringSplitOptions.None)[0]).TrimStart('.').ToLowerInvariant();
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0000EBD5 File Offset: 0x0000CDD5
		public static string RemoveLastDirectory(string directory)
		{
			if (!string.IsNullOrEmpty(directory) && directory.LastIndexOf('/') > 0)
			{
				return directory.Substring(0, directory.LastIndexOf('/'));
			}
			return string.Empty;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0000EC00 File Offset: 0x0000CE00
		public static string RemoveFileExtension(string file)
		{
			if (string.IsNullOrEmpty(file))
			{
				return string.Empty;
			}
			int num = 0;
			string text = "";
			string[] array = file.Split(".", StringSplitOptions.None);
			foreach (string str in array)
			{
				num++;
				if (num != array.Length)
				{
					if (num > 1)
					{
						text += ".";
					}
					text += str;
				}
			}
			return text;
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0000EC70 File Offset: 0x0000CE70
		public static string GetFullPath(Transform transform)
		{
			if (transform == null)
			{
				return string.Empty;
			}
			string text = "";
			while (transform.parent != null)
			{
				transform = transform.parent;
				text = ((text == "") ? transform.name : (transform.name + "/" + text));
			}
			return text;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0000ECD2 File Offset: 0x0000CED2
		public static string GetGamePath()
		{
			return AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar.ToString();
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0000ECF4 File Offset: 0x0000CEF4
		public static string SanitizeFileName(string input)
		{
			if (string.IsNullOrWhiteSpace(input))
			{
				return "file";
			}
			input = input.Trim();
			input = Enumerable.Aggregate<char, string>(Path.GetInvalidFileNameChars(), input, (string current, char c) => current.Replace(c, '_'));
			input = input.Replace("../", "").Replace("..\\", "").Replace("./", "").Replace(".\\", "");
			input = input.Replace(":", "").Replace("\\", "").Replace("/", "");
			if (input.Length > 64)
			{
				input = input.Substring(0, 64);
			}
			if (string.IsNullOrWhiteSpace(input))
			{
				input = "file";
			}
			return input;
		}
	}
}
