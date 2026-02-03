using UnityEngine;

public class LightTrigger : MonoBehaviour
{
    public GameObject lighting;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lighting.GetComponent<Light>().enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("MainCamera"))
        {
            lighting.GetComponent<Light>().enabled = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("MainCamera"))
        {
            lighting.GetComponent<Light>().enabled = false;
        }
    }
}
