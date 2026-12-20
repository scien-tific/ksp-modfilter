using RUI.Icons.Selectable;
using UnityEngine;


namespace Categorizer {
	
	[KSPAddon(KSPAddon.Startup.EditorAny, false)]
	public class Categorizer : MonoBehaviour {
		public static readonly string IconUrl = "Categorizer/icon";
		public static readonly string IconName = "categorizer-icon";
		
		private Icon icon = null;
		
		
		private void Awake() {
			Log("Instance created.");
			LoadIcon();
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
		
		
		internal static void Log(string msg, LogType kind = LogType.Log) {
			Debug.unityLogger.Log(kind, $"[Categorizer] {msg}");
		}
		
		
		private void LoadIcon() {
			Texture2D tex = GameDatabase.Instance.GetTexture(IconUrl, false);
			
			if (tex != null) {
				icon = new Icon(IconName, null, tex, true);
			} else {
				Log("Category icon is null.", LogType.Warning);
			}
		}
		
		private void ToolbarReady() {
			Log("Toolbar ready.");
		}
	}
	
}
