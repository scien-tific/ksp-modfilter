using System;
using System.Collections.Generic;
using System.Diagnostics;
using KSP.UI.Screens;
using RUI.Icons.Selectable;
using UnityEngine;

using Category = KSP.UI.Screens.PartCategorizer.Category;
using UrlConfig = UrlDir.UrlConfig;


namespace ModFilter {
	
	[KSPAddon(KSPAddon.Startup.EditorAny, false)]
	public class ModFilter : MonoBehaviour {
		public static readonly string FilterId  = "modfilter";
		public static readonly string ConfigUrl = "ModFilter/modfilter";
		
		private bool configured = false;
		private FilterConfig filterConfig;
		private Category filter = null;
		private Dictionary<string, Category> subFilters = new Dictionary<string, Category>();
		private Dictionary<string, Icon> customIcons = new Dictionary<string, Icon>();
		
		
		private void Awake() {
			Log("Instance created.");
			
			Stopwatch watch = new Stopwatch();
			watch.Start();
			
			ApplyConfig();
			ApplyCustomIcons();
			
			watch.Stop();
			Log($"Configs applied in {watch.ElapsedMilliseconds} ms.");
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
			
			Stopwatch watch = new Stopwatch();
			watch.Start();
			
			CreateFilter();
			
			foreach (AvailablePart part in PartLoader.LoadedPartsList) {
				string modName = GetModName(part);
				if (modName == null) continue;
				
				CreateSubfilter(modName);
			}
			
			watch.Stop();
			Log($"Filters created in {watch.ElapsedMilliseconds} ms.");
		}
		
		
		public static string GetModName(AvailablePart part) {
			if (String.IsNullOrEmpty(part.partUrl)) return null;
			
			char[] sep = {'/'};
			string modName = part.partUrl.Split(sep, 2)[0];
			
			return String.IsNullOrEmpty(modName) ? null : modName;
		}
		
		internal static void Log(string msg) {
			UnityEngine.Debug.Log($"[ModFilter] {msg}");
		}
		
		internal static void Warn(string msg) {
			UnityEngine.Debug.LogWarning($"[ModFilter] {msg}");
		}
		
		
		private void ApplyConfig() {
			string url = $"{ConfigUrl}/{FilterConfig.NodeType}";
			ConfigNode node = GameDatabase.Instance.GetConfigNode(url);
			
			if (node == null) {
				Warn($"'{FilterConfig.NodeType}' config node not found in {ConfigUrl}.");
				return;
			}
			
			Log($"Applying config from {url}.");
			configured = FilterConfig.TryFrom(node, out filterConfig);
		}
		
		private void ApplyCustomIcons() {
			UrlConfig[] configs = GameDatabase.Instance.GetConfigs(IconConfig.NodeType);
			
			foreach (UrlConfig config in configs) {
				AddCustomIcon(config);
			}
		}
		
		private void AddCustomIcon(UrlConfig config) {
			ConfigNode node = config.config;
			Log($"Applying custom icon from {config.url}.");
			
			if (IconConfig.TryFrom(node, out IconConfig iconConfig)) {
				customIcons[iconConfig.modName] = iconConfig.icon;
			} else {
				Log("Skipping custom icon due to bad config.");
			}
		}
		
		
		private void CreateFilter() {
			filter = PartCategorizer.AddCustomFilter (
				FilterId,
				filterConfig.name,
				filterConfig.icon,
				filterConfig.color
			);
			
			// The game confuses the custom filter as a custom category that the player can add or remove parts from, even though trying to do that just causes an ocean of nullref exceptions. Changing the displayType from CustomPartList to PartsList seems to fix that, but idrk what is going on.
			filter.displayType = EditorPartList.State.PartsList;
			
			Log($"Added filter '{FilterId}'.");
		}
		
		private void CreateSubfilter(string modName) {
			if (subFilters.ContainsKey(modName)) return;
			
			Icon icon;
			if (!customIcons.TryGetValue(modName, out icon)) {
				icon = filterConfig.icon;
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
