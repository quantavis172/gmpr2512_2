using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] InputAction moveAction, jumpAction, fireAction;

    [SerializeField] float movementSpeed = 3.0f, jumpForce = 30.0f, velocityClamp = 3.0f;

    [SerializeField] bool grounded;

    //Player projectile
    [SerializeField] float bulletSpeed = 5, fireRate = 0.2f, timeStamp;
    [SerializeField] int ammo = 50;
    [SerializeField] List<GameObject> bullets;
    [SerializeField] GameObject weaponLocation, bullet;








    Vector2 moveDirection;

    Rigidbody2D rbody;


    Vector2 startPosition;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rbody = GetComponent<Rigidbody2D>();

        startPosition = transform.position;


        //bullets
        for (int i = 0; i < ammo; i++)
        {
            bullets.Add(Instantiate(bullet, Vector3.zero, Quaternion.identity));
            bullets[i].SetActive(false);
        }




    }

    // Update is called once per frame
    void Update()
    {
        moveDirection = moveAction.ReadValue<Vector2>();

        if (moveDirection.x > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        if (moveDirection.x < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }

        if (jumpAction.WasPressedThisFrame() && grounded)
        {
            rbody.AddForce(new Vector2(0, jumpForce));
            grounded = false;
        }





    }

    private void FixedUpdate()
    {
        rbody.AddForce(new Vector2(moveDirection.x * movementSpeed, 0), ForceMode2D.Force);

        if (rbody.linearVelocityX > velocityClamp)
        {
            rbody.linearVelocityX = velocityClamp;
        }
        if (rbody.linearVelocityX < -velocityClamp)
        {
            rbody.linearVelocityX = -velocityClamp;
        }
    }

    private void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();

        fireAction.Enable();

        fireAction.performed += FireButtonPressed;
    }

    private void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
        fireAction.Disable();

        fireAction.performed -= FireButtonPressed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.contacts[0].point.y < transform.position.y - 0.49f)
        {
            grounded = true;
        }
    }

    public void ResetPlayer()
    {

        transform.position = startPosition;


    }
    void FireButtonPressed(InputAction.CallbackContext context)
    {
        if (Time.time > timeStamp + fireRate)
        {
            timeStamp = Time.time;

            bool found = false;

            for (int i = 0; i < bullets.Count && !found; i++)
            {
                if (bullets[i].activeSelf == false)
                {
                    found = true;

                    bullets[i].transform.position = weaponLocation.transform.position;
                    bullets[i].transform.rotation = weaponLocation.transform.rotation;

                    bullets[i].SetActive(true);

                    float direction = transform.localScale.x;

                    bullets[i].GetComponent<Rigidbody2D>().linearVelocity = Vector2.right * direction * bulletSpeed;




                }
              

            }
        }
    }







}