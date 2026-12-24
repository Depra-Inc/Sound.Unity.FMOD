// SPDX-License-Identifier: Apache-2.0
// © 2024-2026 Depra <n.melnikov@depra.org>

using System;
using System.Collections.Generic;
using FMOD;
using FMODUnity;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace Depra.Sound.FMOD.Editor
{
	[CustomPropertyDrawer(typeof(FMODBusPathAttribute))]
	internal sealed class FMODBusPathDrawer : PropertyDrawer
	{
		public override float GetPropertyHeight(SerializedProperty property, GUIContent label) =>
			EditorGUIUtility.singleLineHeight;

		public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
		{
			label = EditorGUI.BeginProperty(position, label, property);
			var rect = EditorGUI.PrefixLabel(position, label);
			var path = string.IsNullOrEmpty(property.stringValue) ? "None" : property.stringValue;
			if (EditorGUI.DropdownButton(rect, new GUIContent(path), FocusType.Keyboard))
			{
				new BusDropdown(LoadBusPaths(), selected => Apply(property, selected)).Show(rect);
			}

			EditorGUI.EndProperty();
		}

		private static void Apply(SerializedProperty property, string path)
		{
			property.serializedObject.Update();
			property.stringValue = path;
			property.serializedObject.ApplyModifiedProperties();
		}

		private static IEnumerable<string> LoadBusPaths()
		{
			var paths = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
			var wereLoaded = EditorUtils.PreviewBanksLoaded;
			EditorUtils.LoadPreviewBanks();
			EditorUtils.CheckResult(EditorUtils.System.flushCommands());
			EditorUtils.CheckResult(EditorUtils.System.getBankList(out var banks));
			foreach (var bank in banks)
			{
				if (bank.getBusList(out var buses) != RESULT.OK)
				{
					continue;
				}

				foreach (var bus in buses)
				{
					if (bus.getPath(out var path) == RESULT.OK)
					{
						paths.Add(path);
					}
				}
			}

			if (!wereLoaded)
			{
				EditorUtils.UnloadPreviewBanks();
			}

			return paths;
		}

		private sealed class BusDropdown : AdvancedDropdown
		{
			private readonly IEnumerable<string> _paths;
			private readonly Action<string> _selected;

			public BusDropdown(IEnumerable<string> paths, Action<string> selected) : base(new AdvancedDropdownState())
			{
				_paths = paths;
				_selected = selected;
				minimumSize = new Vector2(300f, 400f);
			}

			protected override AdvancedDropdownItem BuildRoot()
			{
				var root = new AdvancedDropdownItem("FMOD Buses");
				foreach (var path in _paths)
				{
					root.AddChild(new AdvancedDropdownItem(path));
				}

				return root;
			}

			protected override void ItemSelected(AdvancedDropdownItem item) => _selected(item.name);
		}
	}
}
