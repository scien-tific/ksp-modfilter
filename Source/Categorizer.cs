using System;
using System.Collections.Generic;
using RUI.Icons.Selectable;
using KSP.UI.Screens;
using UnityEngine;

using Category = KSP.UI.Screens.PartCategorizer.Category;


namespace Categorizer {
	
	[KSPAddon(KSPAddon.Startup.EditorAny, false)]
	public class Categorizer : MonoBehaviour {
		public static readonly string IconUrl = "Categorizer/icon";
		public static readonly string IconId  = "categorizer-icon";
		
		public static readonly string FilterId    = "categorizer";
		public static readonly string FilterName  = "Categorizer";
		public static readonly Color  FilterColor = new Color(0.25f, 1f, 0.75f);
		
		private Icon icon = null;
		private Category filter = null;
		private Dictionary<string, Category> subFilters = new Dictionary<string, Category>();
		
		
		private void Awake() {
			Log("Instance created.");
			SetIcon();
		}
		
		private void OnEnable() {
			GameEvents.onGUIEditorToolbarReady.Add(ToolbarReady);
		}
		
		private void OnDisable() {
			GameEvents.onGUIEditorToolbarReady.Remove(ToolbarReady);
		}
		
		private void OnDestroy() {
			Log("Instance destroyed.");
		}
		
		
		private void ToolbarReady() {
			CreateFilter();
			
			foreach (AvailablePart part in PartLoader.LoadedPartsList) {
				string modName = GetModName(part);
				if (modName == null) continue;
				
				CreateSubfilter(modName);
			}
		}
		
		
		internal static void Log(string msg, LogType kind = LogType.Log) {
			Debug.unityLogger.Log(kind, $"[Categorizer] {msg}");
		}
		
		
		private void SetIcon() {
			Texture2D tex = GameDatabase.Instance.GetTexture(IconUrl, false);
			
			if (tex != null) {
				icon = new Icon(IconId, null, tex, true);
			} else {
				Log("Category icon is null.", LogType.Warning);
			}
		}
		
		private void CreateFilter() {
			filter = PartCategorizer.AddCustomFilter(FilterId, FilterName, icon, FilterColor);
			
			// The game confuses the custom filter as a custom category that the player can add or remove parts from, even though trying to do that just causes an ocean of nullref exceptions. Changing the displayType from CustomPartList to PartsList seems to fix that, but idrk what is going on.
			filter.displayType = EditorPartList.State.PartsList;
			
			Log($"Added filter '{FilterId}'.");
		}
		
		private void CreateSubfilter(string modName) {
			if (subFilters.ContainsKey(modName)) return;
			
			Category subFilter = PartCategorizer.AddCustomSubcategoryFilter (
				filter, modName, modName, icon,
				(part) => GetModName(part) == modName
			);
			
			subFilters.Add(modName, subFilter);
			Log($"Added subfilter '{modName}'.");
		}
		
		
		private static string GetModName(AvailablePart part) {
			if (String.IsNullOrEmpty(part.partUrl)) return null;
			
			char[] sep = {'/'};
			return part.partUrl.Split(sep, 2)[0];
		}
	}
	
}
