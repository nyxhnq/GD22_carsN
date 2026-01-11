using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float speed = 10f;
    [SerializeField] float turnSpeed = 50f;
    float horizontalInput; // инпут по горизонтали
    float verticalInput; // инпут по вертикали
    Boolean isBoosting = false;
    float boostTimer;
    float timeDuration = 3f;
    float forwardInput;
    [SerializeField] float forwardspeed = 50f;

    // Update is called once per frame
    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
        forwardInput = Input.GetAxis("Fire3");
        if (Input.GetKeyDown(KeyCode.LeftShift) & !isBoosting) 
        {
            isBoosting = true;
            boostTimer = timeDuration;
        }
        if (isBoosting == true)
        {
            boostTimer -= Time.deltaTime;
            if (boostTimer <= 0f)
            {
                isBoosting = false;

            }
        }    
        float currentSpeed = isBoosting ? forwardspeed : speed;

        // двигаем машинку вперед
        transform.Translate(Vector3.forward * Time.deltaTime * currentSpeed * verticalInput);
        //transform.Translate(Vector3.forward * Time.deltaTime * speed * verticalInput);

        // поворачиваем машинку влево и вправо
        // transform.Translate(Vector3.right * Time.deltaTime * turnSpeed);
        transform.Rotate(Vector3.up, horizontalInput * turnSpeed * Time.deltaTime);

        // Vector3.right - это (1, 0, 0)
        // Vector3.left - это (-1, 0, 0)
        // Vector3.up - это (0, 1, 0)
        // Vector3.down - это (0, -1, 0)
        // Vector3.forward - это (0, 0, 1)
        // Vector3.back - это (0, 0, -1)
    }
}
