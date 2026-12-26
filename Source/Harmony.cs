using HarmonyLib;
using KSP.UI.Screens.Editor;
using UnityEngine;


namespace ModFilter.HarmonyPatches {
	
	[KSPAddon(KSPAddon.Startup.Instantly, true)]
	public class HarmonyPatcher : MonoBehaviour {
		public static readonly string Identifier = "scien-tific.ModFilter";
		
		
		private void Awake() {
			ModFilter.Log("Applying Harmony patches.");
			
			Harmony harmony = new Harmony(Identifier);
			harmony.PatchAll();
		}
	}
	
	
	[HarmonyPatch(typeof(PartListTooltip))]
	internal static class PartListTooltipPatch {
		[HarmonyPostfix]
		[HarmonyPatch(
			nameof(PartListTooltip.Setup),
			typeof(AvailablePart),
			typeof(Callback<PartListTooltip>),
			typeof(RenderTexture)
		)]
		internal static void Setup(PartListTooltip __instance, AvailablePart availablePart) {
			string modName = ModFilter.GetModName(availablePart);
			string manufacturer = __instance.textManufacturer.text;
			__instance.textManufacturer.text = $"{manufacturer} ({modName})";
		}
	}
	
}
