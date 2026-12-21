using UnityEngine;

public class Spinner : MonoBehaviour
{
    private void Update()
    {
        transform.Rotate(30f * Time.deltaTime, 60f * Time.deltaTime, 0f);
    }
}
