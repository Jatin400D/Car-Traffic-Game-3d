using UnityEngine;

public class fuelTank : MonoBehaviour
{
    [SerializeField] private float fuelAmount = 30f; 
    [SerializeField] AudioSource fuelSource;
    public AudioClip collect;

    private void OnTriggerEnter(Collider other)
    {
        carController car = other.GetComponent<carController>();
        if (car != null)
        {
            AudioSource.PlayClipAtPoint(collect, car.transform.position);   
            car.Refuel(fuelAmount);
            Destroy(gameObject); 
        }
    }

}
