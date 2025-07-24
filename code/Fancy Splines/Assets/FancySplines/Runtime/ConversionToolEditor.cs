using UnityEditor;
using UnityEngine;


[CustomEditor(typeof(ConversionTool)), CanEditMultipleObjects]
public class ConversionToolEditor : Editor
{
    public enum FindWithEnum // How to find GameObjects that hold the import-data
    {
        List,
        Script
    };
    public enum CurveTypeEnum
    {
        CentripetalCatmullRom,
        CatmullRom,
        Bezier
    };
    
    private string k_ListConstructionMessage;
    static GUIContent s_HelpLabelContent;
    static GUIContent s_HelpLabelSplineTypeContent;
    static GUIContent s_HelpLabelListContent;
    public SerializedProperty data;
    public CurveTypeEnum curveType;
    public FindWithEnum findWithEnum;
    static GUIStyle s_HelpLabelStyle;
    public ConversionDataFinder dataFinder;
    private ConversionTool _target;
    const string k_ComponentMessage = @"Please select how you want to find the GameObjects that hold Conversion-Data.
You can either edit a script to implement your own logic of how to find the conversion data,
Or you can enter a List of Object-IDS / -Names as well as the Curve Data.

Find with:";
    private const string k_SplineTypeSelectionMessage =
        "Please select the type of Spline, that your data currently represents";

    
    void OnEnable ()
    {
        _target = (ConversionTool) target;
        data = serializedObject.FindProperty ("dataString");
        s_HelpLabelContent = EditorGUIUtility.TrTextContent(k_ComponentMessage);
        s_HelpLabelSplineTypeContent = EditorGUIUtility.TrTextContent(k_SplineTypeSelectionMessage);
    }
     
    public override void OnInspectorGUI()
    {
        if (s_HelpLabelStyle == null)
        {
            s_HelpLabelStyle = new GUIStyle(EditorStyles.helpBox);
            s_HelpLabelStyle.padding = new RectOffset(10, 10, 10, 10);
        }
        serializedObject.Update ();
        EditorGUILayout.BeginHorizontal(s_HelpLabelStyle);
        EditorGUILayout.BeginVertical();
        EditorGUILayout.LabelField(s_HelpLabelSplineTypeContent, new GUIStyle(EditorStyles.label){richText = true, wordWrap = true});
        EditorGUILayout.EndVertical();
        EditorGUILayout.EndHorizontal();
        curveType = (CurveTypeEnum)EditorGUILayout.EnumPopup(curveType);
        _target.setCurveType(curveType);
        EditorGUILayout.BeginHorizontal(s_HelpLabelStyle);
        EditorGUILayout.BeginVertical();
        EditorGUILayout.LabelField(s_HelpLabelContent, new GUIStyle(EditorStyles.label){richText = true, wordWrap = true});
        EditorGUILayout.EndVertical();
        EditorGUILayout.EndHorizontal();
        findWithEnum = (FindWithEnum)EditorGUILayout.EnumPopup(findWithEnum);
        switch (findWithEnum)
        {
            case FindWithEnum.List:
                k_ListConstructionMessage = @"Please enter the data in the following Format:

                [<ObjectID> or <ObjectName>]
                (v1.x, v1.y, v1.y)
                (v2.x, v2.y, v2.z)
                ...
                [<Object2ID> or <Object2Name>]
                ...";
                s_HelpLabelListContent =  EditorGUIUtility.TrTextContent(k_ListConstructionMessage);
                EditorGUILayout.BeginHorizontal(s_HelpLabelStyle);
                EditorGUILayout.BeginVertical();
                EditorGUILayout.LabelField(s_HelpLabelListContent, new GUIStyle(EditorStyles.label){richText = true, wordWrap = true});
                EditorGUILayout.EndVertical();
                EditorGUILayout.EndHorizontal();
                data.stringValue = EditorGUILayout.TextArea( data.stringValue, GUILayout.MaxHeight(200) );
                break;
            case FindWithEnum.Script:
                k_ListConstructionMessage = @"Please edit the script:";
                s_HelpLabelListContent =  EditorGUIUtility.TrTextContent(k_ListConstructionMessage);
                EditorGUILayout.BeginHorizontal(s_HelpLabelStyle);
                EditorGUILayout.BeginVertical();
                EditorGUILayout.LabelField(s_HelpLabelListContent, new GUIStyle(EditorStyles.label){richText = true, wordWrap = true});
                AssetDatabase.Refresh();
                var path = "Assets/FancySplines/Scripts/Core/ConversionDataFinder.cs";
                var file = AssetDatabase.LoadMainAssetAtPath(path);
                EditorGUILayout.ObjectField(file, typeof(UnityEngine.Object), false);
                EditorGUILayout.EndVertical();
                EditorGUILayout.EndHorizontal();
                break;
        }
        EditorGUILayout.BeginHorizontal(s_HelpLabelStyle);
        EditorGUILayout.BeginVertical();
        if (GUILayout.Button("Convert Data"))
        {
            _target.Convert();
        }
        EditorGUILayout.EndVertical();
        EditorGUILayout.EndHorizontal();
        serializedObject.ApplyModifiedProperties ();
        
    }

   
    
}