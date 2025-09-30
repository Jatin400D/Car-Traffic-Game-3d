using System;
using UnityEditor;
using UnityEngine;

public class WaypiontManegerWindow : EditorWindow
{
    [MenuItem("Waypoint/Waypoints Editor Tools")]
    public static void ShowWindow()
    {
        EditorWindow.GetWindow<WaypiontManegerWindow>("Waypoints Editor Tools");
    }

    private static new void GetWindow<T>(string v)
    {
        throw new NotImplementedException();
    }

    public Transform waypointOrigin;

    void OnGUI()
    {
        SerializedObject obj = new SerializedObject(this);

        EditorGUILayout.PropertyField(obj.FindProperty("waypointOrigin"));

        if(waypointOrigin == null)
        {
            EditorGUILayout.HelpBox("Please Assain a Waypoint Origin Transform. ", MessageType.Warning);
        }
        else
        {
            EditorGUILayout.BeginVertical("box");
            CreateButtons();
            EditorGUILayout.EndVertical();
        }

        obj.ApplyModifiedProperties();
    }

    void CreateButtons()
    {
        if(GUILayout.Button("Create Waypoint"))
        {
            CreateWaypoint();
        }
    }

    void CreateWaypoint()
    {
        GameObject waypointObject = new GameObject("Waypoint " + waypointOrigin.childCount, typeof(WayPoint));
        waypointObject.transform.SetParent(waypointOrigin, false);

        WayPoint waypoint = waypointObject.GetComponent<WayPoint>();

        if(waypointOrigin.childCount > 1)
        {
            waypoint.PreviousWayPoint = waypointOrigin.GetChild(waypointOrigin.childCount - 2).GetComponent<WayPoint>();
            waypoint.PreviousWayPoint.NextWayPoint = waypoint;

            waypoint.transform.position = waypoint.PreviousWayPoint.transform.position;
            waypoint.transform.forward = waypoint.PreviousWayPoint.transform.forward;
        }

        Selection.activeObject = waypoint.gameObject;
    }
}
