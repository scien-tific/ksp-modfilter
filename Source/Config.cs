using RUI.Icons.Selectable;
using UnityEngine;


namespace ModFilter {
	
	public struct FilterConfig {
		public static readonly string NodeType = "MODFILTER_CONFIG";
		public static readonly string IconId   = "modfilter-icon";
		
		public static readonly string FilterKey = "filterName";
		public static readonly string ColorKey  = "color";
		public static readonly string IconKey   = "iconUrl";
		
		public string name;
		public Color color;
		public Icon icon;
		
		
		public static bool TryFrom(ConfigNode node, out FilterConfig config) {
			bool success = true;
			config = default;
			
			if (!node.TryGetValue(FilterKey, ref config.name)) {
				success = false;
				ModFilter.Warn($"'{FilterKey}' not specified.");
			}
			
			if (!node.TryGetValue(ColorKey, ref config.color)) {
				success = false;
				ModFilter.Warn($"'{ColorKey}' not specified.");
			}
			
			string iconUrl = null;
			if (node.TryGetValue(IconKey, ref iconUrl)) {
				Texture2D iconTex = GameDatabase.Instance.GetTexture(iconUrl, false);
				
				if (iconTex != null) {
					config.icon = new Icon(IconId, null, iconTex, true);
				} else {
					success = false;
					ModFilter.Warn($"Failed to load icon texture from {iconUrl}.");
				}
			} else {
				success = false;
				ModFilter.Warn($"'{IconKey}' not specified.");
			}
			
			return success;
		}
	}
	
	
	public struct IconConfig {
		public static readonly string NodeType = "MODFILTER_ICON";
		public static readonly string ModKey   = "modName";
		public static readonly string IconKey  = "iconUrl";
		
		public string modName;
		public Icon icon;
		
		
		public static bool TryFrom(ConfigNode node, out IconConfig config) {
			bool success = true;
			config = default;
			
			if (!node.TryGetValue(ModKey, ref config.modName)) {
				success = false;
				ModFilter.Warn($"'{ModKey}' not specified.");
			}
			
			string iconUrl = null;
			if (node.TryGetValue(IconKey, ref iconUrl)) {
				Texture2D iconTex = GameDatabase.Instance.GetTexture(iconUrl, false);
				
				if (iconTex != null) {
					config.icon = new Icon(config.modName, null, iconTex, true);
				} else {
					success = false;
					ModFilter.Warn($"Failed to load custom icon texture from {iconUrl}.");
				}
			} else {
				success = false;
				ModFilter.Warn($"'{IconKey}' not specified.");
			}
			
			return success;
		}
	}
	
}
