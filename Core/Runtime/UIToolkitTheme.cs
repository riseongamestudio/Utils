using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace RiseOn.Utils {
    /// <summary>Applies light/dark styling to built-in controls in a pack-owned runtime view.</summary>
    public static class UIToolkitTheme {
        private static readonly ConditionalWeakTable<VisualElement, PopupTheme> popupThemes = new();

        public static void Apply(VisualElement root, bool dark) {
            if (root == null) throw new ArgumentNullException(nameof(root));
            ApplyControls(root, dark);
            popupThemes.GetValue(root, element => new PopupTheme(element)).Apply(dark);
        }

        private static void ApplyControls(VisualElement root, bool dark) {
            if (!root.ClassListContains("riseon-controls")) {
                var sheet = Resources.Load<StyleSheet>("RiseOnControlsTheme");
                if (sheet == null) throw new InvalidOperationException("RiseOn's built-in control stylesheet is missing.");
                root.styleSheets.Add(sheet);
                root.AddToClassList("riseon-controls");
            }
            root.EnableInClassList("riseon-controls-dark", dark);
            root.EnableInClassList("riseon-controls-light", !dark);
        }

        private sealed class PopupTheme {
            private readonly VisualElement root;
            private VisualElement popup;
            private bool dark;

            internal PopupTheme(VisualElement root) {
                this.root = root;
                root.RegisterCallback<FocusOutEvent>(OnFocusOut);
                root.RegisterCallback<DetachFromPanelEvent>(OnDetach);
            }

            internal void Apply(bool value) {
                dark = value;
                if (popup != null) ApplyControls(popup, dark);
            }

            private void OnFocusOut(FocusOutEvent evt) {
                // The nearest themed view owns the menu; sibling views share no palette.
                for (var element = evt.target as VisualElement; element != null; element = element.parent) {
                    if (!popupThemes.TryGetValue(element, out var owner)) continue;
                    if (owner != this) return;
                    break;
                }
                var menu = evt.relatedTarget as VisualElement;
                while (menu != null && !menu.ClassListContains("unity-base-dropdown")) menu = menu.parent;
                if (menu == null) return;
                ReleasePopup();
                popup = menu;
                popup.RegisterCallback<DetachFromPanelEvent>(OnPopupDetach);
                ApplyControls(popup, dark);
            }

            private void OnDetach(DetachFromPanelEvent evt) {
                if (evt.target == root) ReleasePopup();
            }

            private void OnPopupDetach(DetachFromPanelEvent evt) {
                if (evt.target == popup) ReleasePopup();
            }

            private void ReleasePopup() {
                if (popup == null) return;
                popup.UnregisterCallback<DetachFromPanelEvent>(OnPopupDetach);
                popup.styleSheets.Remove(Resources.Load<StyleSheet>("RiseOnControlsTheme"));
                popup.RemoveFromClassList("riseon-controls");
                popup.RemoveFromClassList("riseon-controls-dark");
                popup.RemoveFromClassList("riseon-controls-light");
                popup = null;
            }
        }
    }
}