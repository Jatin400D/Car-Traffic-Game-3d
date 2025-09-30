using UnityEngine;
using UnityEditor;
[InitializeOnLoad()]
public class WayPointeditor 
{
    [DrawGizmo(GizmoType.NonSelected | GizmoType.Selected | GizmoType.Pickable)]
   public static void OnDrawSceneGizmos(WayPoint wayPoint,GizmoType gizmoType)
    {
        if((gizmoType & GizmoType.Selected) != 0)
        {
            Gizmos.color = Color.red;

        }

        else
        {
            Gizmos.color = Color.blue * 0.5f;
        }


        Gizmos.DrawSphere(wayPoint.transform.position, -1f);

        Gizmos.color = Color.white;
        Gizmos.DrawLine(wayPoint.transform.position +(wayPoint.transform.right *wayPoint.WaypointWidth / 2f), wayPoint.transform.position - (wayPoint.transform.right* wayPoint.WaypointWidth/2f));



        if (wayPoint.PreviousWayPoint != null)
        {
            Gizmos.color = Color.blue;
            Vector3 offset = wayPoint.transform.right * wayPoint.WaypointWidth / 2f;
            Vector3 OffseTo = wayPoint.PreviousWayPoint.transform.right * wayPoint.PreviousWayPoint.WaypointWidth / 2f;
            Gizmos.DrawLine(wayPoint.transform.position + offset, wayPoint.PreviousWayPoint.transform.position + OffseTo);
        }
        if (wayPoint.NextWayPoint != null)
        {
            Gizmos.color = Color.green;
            Vector3 offset = wayPoint.transform.right * -wayPoint.WaypointWidth / 2f;
            Vector3 OffseTo = wayPoint.PreviousWayPoint.transform.right * -wayPoint.PreviousWayPoint.WaypointWidth / 2f;
            Gizmos.DrawLine(wayPoint.transform.position + offset, wayPoint.PreviousWayPoint.transform.position + OffseTo);
        }
    }
}
