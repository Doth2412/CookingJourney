using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace CookingJourney.Editor
{
    /// <summary>Fills private [SerializeField] values from editor code.</summary>
    public static class SerializedFields
    {
        public static T Set<T>(this T target, string field, Action<SerializedProperty> assign) where T : UnityEngine.Object
        {
            var serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(field)
                ?? throw new ArgumentException($"{typeof(T).Name} has no serialized field '{field}'.");
            assign(property);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return target;
        }

        public static T Set<T>(this T target, string field, UnityEngine.Object value) where T : UnityEngine.Object =>
            target.Set(field, property => property.objectReferenceValue = value);

        public static T Set<T>(this T target, string field, string value) where T : UnityEngine.Object =>
            target.Set(field, property => property.stringValue = value);

        public static T Set<T>(this T target, string field, bool value) where T : UnityEngine.Object =>
            target.Set(field, property => property.boolValue = value);

        public static T SetArray<T, TItem>(this T target, string field, IReadOnlyList<TItem> items,
            Action<SerializedProperty, TItem> assign) where T : UnityEngine.Object =>
            target.Set(field, property =>
            {
                property.arraySize = items.Count;
                for (int i = 0; i < items.Count; i++) assign(property.GetArrayElementAtIndex(i), items[i]);
            });

        public static T SetArray<T>(this T target, string field, IReadOnlyList<UnityEngine.Object> items) where T : UnityEngine.Object =>
            target.SetArray(field, items, (element, item) => element.objectReferenceValue = item);
    }
}
