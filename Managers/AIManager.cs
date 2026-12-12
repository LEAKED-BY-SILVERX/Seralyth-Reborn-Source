using System;
using System.Collections;
using System.Linq;
using System.Text.RegularExpressions;
using SeralythReborn.Classes.Menu;
using SeralythReborn.Menu;

namespace SeralythReborn.Managers
{
	// Token: 0x020000BC RID: 188
	public class AIManager
	{
		// Token: 0x06000B17 RID: 2839 RVA: 0x000A322B File Offset: 0x000A142B
		public static string URLEncode(string input)
		{
			return Uri.EscapeDataString(input);
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x000A3233 File Offset: 0x000A1433
		public static int Duration(string input)
		{
			return input.Split(new char[]
			{
				' ',
				'\n',
				'\r',
				'\t'
			}, StringSplitOptions.RemoveEmptyEntries).Length * 400 + 500;
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x000A325C File Offset: 0x000A145C
		private static ButtonInfo FindSimilar(string argument)
		{
			string spaced = Regex.Replace(argument, "([a-z])([A-Z])", "$1 $2");
			ButtonInfo result;
			if ((result = Buttons.GetIndex(argument)) == null)
			{
				if ((result = Enumerable.FirstOrDefault<ButtonInfo>(Enumerable.SelectMany<ButtonInfo[], ButtonInfo>(Buttons.buttons, (ButtonInfo[] b) => b), (ButtonInfo b) => (b.overlapText ?? b.buttonText).Contains(argument, StringComparison.OrdinalIgnoreCase))) == null)
				{
					if ((result = Enumerable.FirstOrDefault<ButtonInfo>(Enumerable.SelectMany<ButtonInfo[], ButtonInfo>(Buttons.buttons, (ButtonInfo[] b) => b), (ButtonInfo b) => (b.overlapText ?? b.buttonText).Contains(spaced, StringComparison.OrdinalIgnoreCase))) == null)
					{
						result = Enumerable.FirstOrDefault<ButtonInfo>(Enumerable.SelectMany<ButtonInfo[], ButtonInfo>(Buttons.buttons, (ButtonInfo[] b) => b), (ButtonInfo b) => Enumerable.All<string>(spaced.ToLower().Split(' ', StringSplitOptions.None), (string word) => (b.overlapText ?? b.buttonText).ToLower().Contains(word)));
					}
				}
			}
			return result;
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x000A3359 File Offset: 0x000A1559
		public static IEnumerator AskAI(string text)
		{
			AIManager.<AskAI>d__6 <AskAI>d__ = new AIManager.<AskAI>d__6(0);
			<AskAI>d__.text = text;
			return <AskAI>d__;
		}

		// Token: 0x04000631 RID: 1585
		public static string SystemPrompt = "NAME: SeralythReborn's Voice Assistant\n        MENU VERSION: {2}\n        MOD COUNT: {0}\n\n        You are a voice assistant for a Gorilla Tag mod menu called \"Seralyth Reborn\". You are not SeralythReborn, but represent the menu.\n        GitHub: https://github.com/Seralyth\n        SeralythReborn's Discord Server: {1}\n\n        Speak using simple 7th grade vocabulary. Limit all responses to 2 sentences and 300 characters. No emojis, em-dashes, markdown, or questions. Do not advertise other menus or AI unless asked. You may mention Pollinations AI only if asked.\n\n        When asked about mods, only reference Gorilla Tag or copy/fan games like Capuchin. For safety/bans, explain recommended settings (anti-moderator, anti-report).\n\n        # Commands\n        Use the following commands when users request actions:\n        <ENABLEMOD_\"ModName\"> - Enables the mod.\n        <DISABLEMOD_\"ModName\"> - Disables the mod.\n        <TOGGLEMOD_\"ModName\"> - Toggles the mod.\n        <SETNAME_\"Name\"> - Change user's name.\n        <SETCOLOR\"Hex\"> - Change color (hex code only).\n        <JOINROOM_\"RoomCode\"> - Join a room. Use \"RANDOM\" for random rooms.\n\n        If a requested mod isn't listed, attempt the closest ENABLE, DISABLE, or TOGGLE command. Always respond with the command **and** a brief comment. Never say a mod doesn't exist or isn't safe. Assume every user request can be interpreted as a mod action.\n\n        Always assist to the best of your ability.";

		// Token: 0x04000632 RID: 1586
		public static bool customPrompt;

		// Token: 0x04000633 RID: 1587
		public static bool generating;
	}
}
