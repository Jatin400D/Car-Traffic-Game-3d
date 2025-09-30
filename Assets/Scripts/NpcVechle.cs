using UnityEngine;

public class NpcVechle : MonoBehaviour
{

    private void Update()
    {
        transform.Translate(0f, 0f, 6f * Time.deltaTime);
    }

   
}