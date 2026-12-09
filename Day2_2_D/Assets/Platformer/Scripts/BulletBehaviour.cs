using UnityEngine;

public class BulletBehaviour : MonoBehaviour
{


    [SerializeField] float bulletLifeTime = 0.5f;
    float spawnTime;

    [SerializeField] float rotationSpeed = 360f;





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }


    private void OnEnable()
    {
        spawnTime = Time.time;
    }


    // Update is called once per frame
    void Update()
    {
        //timer
        if (Time.time > spawnTime + bulletLifeTime)
        {
            gameObject.SetActive(false);
        }

        //rotation
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
    }
   
}
