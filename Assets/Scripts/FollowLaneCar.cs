using UnityEngine;

public class FollowLaneCar : MonoBehaviour
{
    [SerializeField] private Transform CarTransform;
    
    [SerializeField] private float offset = 20;
   
    
    private void LateUpdate()
    {
        Vector3 Camerapos = transform.position;
        Camerapos.z = CarTransform.position.z  + offset;
        transform.position = Camerapos;

    }
}
