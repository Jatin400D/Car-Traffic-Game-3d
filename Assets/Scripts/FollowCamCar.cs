using UnityEngine;

public class FollowCamCar : MonoBehaviour
{
    [SerializeField] private Transform CarTransform;
    [SerializeField] private Transform LookPoint;
    private Vector3 velocity = Vector3.zero;

    private void FixedUpdate()
    {
        {
            transform.LookAt(CarTransform);
            transform.position = Vector3.SmoothDamp(transform.position, LookPoint.position, ref velocity, 5f * Time.deltaTime);
        }
    }

}
