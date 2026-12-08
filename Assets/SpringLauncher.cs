using UnityEngine;

public class SpringLauncher : MonoBehaviour
{
    public float launchForce = 20f;

    private Rigidbody ball;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ball = other.GetComponent<Rigidbody>();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (ball == other.GetComponent<Rigidbody>())
        {
            ball = null;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && ball != null)
        {
            ball.AddForce(
                transform.forward * launchForce,
                ForceMode.Impulse
            );

            ball = null;
        }
    }
}