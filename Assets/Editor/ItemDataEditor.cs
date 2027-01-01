#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ItemData))]
public class ItemDataEditor : Editor
{
    private SerializedProperty _modulesProp;
    private List<Type> _moduleTypes;

    private void OnEnable()
    {
        _modulesProp = serializedObject.FindProperty("_modules");

        // Находим все неабстрактные классы, унаследованные от ItemModule
        _moduleTypes = TypeCache.GetTypesDerivedFrom<ItemModule>()
            .Where(t => !t.IsAbstract && !t.IsInterface)
            .OrderBy(t => t.Name)
            .ToList();
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        // Рисуем все поля ItemData кроме _modules
        DrawPropertiesExcluding(serializedObject, "_modules", "m_Script");

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Модули предмета", EditorStyles.boldLabel);

        // Рисуем каждый добавленный модуль
        for (int i = 0; i < _modulesProp.arraySize; i++)
        {
            SerializedProperty element = _modulesProp.GetArrayElementAtIndex(i);
            string typeName = GetNiceTypeName(element.managedReferenceFullTypename);

            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.BeginHorizontal();

            EditorGUILayout.LabelField(typeName, EditorStyles.boldLabel);

            if (GUILayout.Button("Удалить", GUILayout.Width(70)))
            {
                _modulesProp.DeleteArrayElementAtIndex(i);
                serializedObject.ApplyModifiedProperties();
                GUIUtility.ExitGUI();
            }

            EditorGUILayout.EndHorizontal();

            // Рисуем поля внутри конкретного модуля
            EditorGUILayout.PropertyField(element, GUIContent.none, true);

            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(4);
        }

        EditorGUILayout.Space(6);

        // Кнопка добавления нового модуля через выпадающее меню
        if (GUILayout.Button("+ Добавить модуль", GUILayout.Height(26)))
        {
            GenericMenu menu = new GenericMenu();

            foreach (Type type in _moduleTypes)
            {
                // Запрещаем дубликат одинакового модуля (если нужно разрешить несколько — убери проверку)
                bool alreadyExists = HasModuleOfType(type);

                string label = alreadyExists ? $"{type.Name} (уже добавлен)" : type.Name;

                if (alreadyExists)
                {
                    menu.AddDisabledItem(new GUIContent(label));
                }
                else
                {
                    menu.AddItem(new GUIContent(label), false, () => AddModule(type));
                }
            }

            menu.ShowAsContext();
        }

        serializedObject.ApplyModifiedProperties();
    }

    private void AddModule(Type moduleType)
    {
        serializedObject.Update();

        int index = _modulesProp.arraySize;
        _modulesProp.InsertArrayElementAtIndex(index);

        SerializedProperty newElement = _modulesProp.GetArrayElementAtIndex(index);
        newElement.managedReferenceValue = Activator.CreateInstance(moduleType);

        serializedObject.ApplyModifiedProperties();
    }

    private bool HasModuleOfType(Type targetType)
    {
        for (int i = 0; i < _modulesProp.arraySize; i++)
        {
            SerializedProperty element = _modulesProp.GetArrayElementAtIndex(i);
            Type currentType = GetTypeFromManagedReference(element.managedReferenceFullTypename);
            if (currentType == targetType)
                return true;
        }
        return false;
    }

    private static Type GetTypeFromManagedReference(string fullTypeName)
    {
        if (string.IsNullOrEmpty(fullTypeName))
            return null;

        // В Unity managedReferenceFullTypename имеет формат "AssemblyName TypeFullName"
        string[] parts = fullTypeName.Split(' ');
        if (parts.Length != 2)
            return null;

        string assemblyName = parts[0];
        string className = parts[1];

        return AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(a => a.GetName().Name == assemblyName)
            ?.GetType(className);
    }

    private static string GetNiceTypeName(string fullTypeName)
    {
        Type type = GetTypeFromManagedReference(fullTypeName);
        return type != null ? type.Name : "Пустой модуль";
    }
}
#endif