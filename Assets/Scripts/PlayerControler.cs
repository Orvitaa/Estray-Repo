using Unity.VisualScripting;
using UnityEngine;

public class PlayerControler : MonoBehaviour
{
    [Header("Stats")]

    public bool canMove = true;
    public float spd;
    public float runningSpd;
    private float baseSpd;
    public float stamina = 100;
    private float cooldown = 1;
    private float timer;
    private bool isRunning;
    private bool canRun = true;

    [Header("Objects")]
    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        baseSpd = spd;
    }

    private void Update()
    {
        //Movimiento
        float xSpd = Input.GetAxisRaw("Horizontal");
        float ySpd = Input.GetAxisRaw("Vertical");

        if (!canMove)
        {
            xSpd = 0;
            ySpd = 0;
        }

        rb.linearVelocity = new Vector2(xSpd * spd, ySpd * spd);

        //Correr

        if(Input.GetKey(KeyCode.LeftShift) && stamina > 0 && canRun && canMove)
        {
            isRunning = true;
            spd = runningSpd;
            stamina -= 30 * Time.deltaTime;
            timer = 0;
        }
        else
        {
            isRunning = false;
            spd = baseSpd;
            if (stamina < 100)
            {
                timer += Time.deltaTime;
                if (timer >= cooldown)
                {
                    stamina += 10 * Time.deltaTime;
                    canRun = true;
                } else
                {
                    canRun = false;
                }
            }
        }

        if (isRunning && stamina <= 0)
        {
            stamina = 0;
            canRun = false;
            isRunning = false;
            spd = baseSpd;
        }
    }
}
