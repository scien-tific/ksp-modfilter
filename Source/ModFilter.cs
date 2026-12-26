using System;
using System.Collections.Generic;
using RUI.Icons.Selectable;
using KSP.UI;
using KSP.UI.Screens;
using KSP.UI.Screens.Editor;
using UnityEngine;

using Category = KSP.UI.Screens.PartCategorizer.Category;
using UrlConfig = UrlDir.UrlConfig;


namespace ModFilter {
	
	[KSPAddon(KSPAddon.Startup.EditorAny, false)]
	public class ModFilter : MonoBehaviour {
		public static readonly string ConfigType     = "MODFILTER_CONFIG";
		public static readonly string ConfigIconType = "MODFILTER_ICON";
		
		public static readonly string ConfigFilterKey = "filterName";
		public static readonly string ConfigColorKey  = "color";
		public static readonly string ConfigIconKey   = "iconUrl";
		public static readonly string ConfigModKey    = "modName";
		
		public static readonly string FilterId = "modfilter";
		public static readonly string IconId   = "modfilter-icon";
		
		private bool configured = false;
		private string filterName = "";
		private Color filterColor = default;
		private Icon defaultIcon = null;
		
		private Category filter = null;
		private Dictionary<string, Icon> customIcons = new Dictionary<string, Icon>();
		private Dictionary<string, Category> subFilters = new Dictionary<string, Category>();
		
		
		private void Awake() {
			Log("Instance created.");
			
			ApplyConfig();
			ApplyCustomIcons();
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
			if (!configured) {
				Log("Filter not added due to bad config.");
				return;
			}
			
			CreateFilter();
			
			foreach (AvailablePart part in PartLoader.LoadedPartsList) {
				string modName = GetModName(part);
				if (modName == null) continue;
				
				CreateSubfilter(modName);
			}
		}
		
		
		public static string GetModName(AvailablePart part) {
			if (String.IsNullOrEmpty(part.partUrl)) return null;
			
			char[] sep = {'/'};
			string modName = part.partUrl.Split(sep, 2)[0];
			
			return String.IsNullOrEmpty(modName) ? null : modName;
		}
		
		internal static void Log(string msg, LogType kind = LogType.Log) {
			Debug.unityLogger.Log(kind, $"[ModFilter] {msg}");
		}
		
		
		private void ApplyConfig() {
			UrlConfig[] configs = GameDatabase.Instance.GetConfigs(ConfigType);
			
			if (configs.Length == 0) {
				Log($"'{ConfigType}' config node not found.", LogType.Warning);
				return;
			}
			
			// Only the first config node of the correct type is used, because apparently GetMergedConfigNodes doesn't work the way I thought it would.
			UrlConfig config = configs[0];
			ConfigNode node = config.config;
			
			configured = true;
			Log($"Applying config from {config.url}.");
			
			if (!node.TryGetValue(ConfigFilterKey, ref filterName)) {
				configured = false;
				Log($"'{ConfigFilterKey}' not specified in config.", LogType.Warning);
			}
			
			if (!node.TryGetValue(ConfigColorKey, ref filterColor)) {
				configured = false;
				Log($"'{ConfigColorKey}' not specified in config.", LogType.Warning);
			}
			
			string iconUrl = null;
			if (node.TryGetValue(ConfigIconKey, ref iconUrl)) {
				Texture2D iconTex = GameDatabase.Instance.GetTexture(iconUrl, false);
				
				if (iconTex != null) {
					defaultIcon = new Icon(IconId, null, iconTex, true);
				} else {
					configured = false;
					Log($"Failed to load icon texture from '{iconUrl}'.", LogType.Warning);
				}
			} else {
				configured = false;
				Log($"'{ConfigIconKey}' not specified in config.", LogType.Warning);
			}
		}
		
		private void ApplyCustomIcons() {
			UrlConfig[] configs = GameDatabase.Instance.GetConfigs(ConfigIconType);
			
			foreach (UrlConfig config in configs) {
				AddCustomIcon(config);
			}
		}
		
		private void AddCustomIcon(UrlConfig config) {
			ConfigNode node = config.config;
			bool success = true;
			
			Log($"Applying custom icon from '{config.url}'.");
			
			string modName = null;
			if (!node.TryGetValue(ConfigModKey, ref modName)) {
				Log($"'{ConfigModKey}' not specified.", LogType.Warning);
				success = false;
			}
			
			string iconUrl = null;
			if (!node.TryGetValue(ConfigIconKey, ref iconUrl)) {
				Log($"'{ConfigIconKey}' not specified.", LogType.Warning);
				success = false;
			}
			
			Texture2D iconTex = GameDatabase.Instance.GetTexture(iconUrl, false);
			
			if (iconTex == null) {
				Log($"Failed to load custom icon texture from '{iconUrl}'.", LogType.Warning);
				success = false;
			}
			
			// Using a bool flag here so that all warnings are logged before skipping.
			if (!success) {
				Log("Skipping custom icon due to bad config.");
				return;
			}
			
			Icon icon = new Icon(modName, null, iconTex, true);
			customIcons[modName] = icon;
		}
		
		
		private void CreateFilter() {
			filter = PartCategorizer.AddCustomFilter(FilterId, filterName, defaultIcon, filterColor);
			
			// The game confuses the custom filter as a custom category that the player can add or remove parts from, even though trying to do that just causes an ocean of nullref exceptions. Changing the displayType from CustomPartList to PartsList seems to fix that, but idrk what is going on.
			filter.displayType = EditorPartList.State.PartsList;
			
			Log($"Added filter '{FilterId}'.");
		}
		
		private void CreateSubfilter(string modName) {
			if (subFilters.ContainsKey(modName)) return;
			
			Icon icon;
			if (!customIcons.TryGetValue(modName, out icon)) {
				icon = defaultIcon;
			}
			
			Category subFilter = PartCategorizer.AddCustomSubcategoryFilter (
				filter, modName, modName, icon,
				(part) => GetModName(part) == modName
			);
			
			subFilters.Add(modName, subFilter);
			Log($"Added subfilter '{modName}'.");
		}
	}
	
}
