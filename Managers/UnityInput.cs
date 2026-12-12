using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SeralythReborn.Managers
{
	// Token: 0x020000C9 RID: 201
	internal static class UnityInput
	{
		// Token: 0x06000BAB RID: 2987 RVA: 0x000AB202 File Offset: 0x000A9402
		internal static bool GetKey(Key key)
		{
			return Keyboard.current[key].isPressed;
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x000AB214 File Offset: 0x000A9414
		internal static bool GetKeyDown(Key key)
		{
			return Keyboard.current[key].wasPressedThisFrame;
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x000AB226 File Offset: 0x000A9426
		internal static bool GetKeyUp(Key key)
		{
			return Keyboard.current[key].wasReleasedThisFrame;
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x000AB238 File Offset: 0x000A9438
		internal static bool GetKey(string keyName)
		{
			return Input.GetKey(keyName);
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x000AB240 File Offset: 0x000A9440
		internal static bool GetKeyDown(string keyName)
		{
			return Input.GetKeyDown(keyName);
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x000AB248 File Offset: 0x000A9448
		internal static bool GetKeyUp(string keyName)
		{
			return Input.GetKeyUp(keyName);
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000BB1 RID: 2993 RVA: 0x000AB250 File Offset: 0x000A9450
		internal static Vector3 mousePosition
		{
			get
			{
				return Input.mousePosition;
			}
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x000AB257 File Offset: 0x000A9457
		internal static bool GetMouseButton(int button)
		{
			return Input.GetMouseButton(button);
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x000AB25F File Offset: 0x000A945F
		internal static bool GetMouseButtonDown(int button)
		{
			return Input.GetMouseButtonDown(button);
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x000AB267 File Offset: 0x000A9467
		internal static bool GetMouseButtonUp(int button)
		{
			return Input.GetMouseButtonUp(button);
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000BB5 RID: 2997 RVA: 0x000AB26F File Offset: 0x000A946F
		internal static Vector2 MouseScrollDelta
		{
			get
			{
				return Input.mouseScrollDelta;
			}
		}
	}
}
