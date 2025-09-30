using UnityEngine;

public class EndlLessCity : MonoBehaviour
{
    [SerializeField] private Transform CarTransform;
    [SerializeField] private Transform CityTransform;
    [SerializeField] private float HalfLength;



    private void Update()
    {
        if(CarTransform.position.z > transform.position.z + HalfLength + 10f)
        {
            transform.position = new Vector3(0, 0, CityTransform.position.z + HalfLength * 2);
        }
    }


}
