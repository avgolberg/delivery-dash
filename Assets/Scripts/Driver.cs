using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Driver : MonoBehaviour
{
    [SerializeField] float currentSpeed = 5f;
    [SerializeField] float rotateSpeed = 150f;
    [SerializeField] float boostSpeed = 7f;
    [SerializeField] float regularSpeed = 5f;

    [SerializeField] TMP_Text boostText;

    float move, rotate, moveAmount, rotateAmount;

    void Start()
    {
        boostText.gameObject.SetActive(false);
    }
    void Update()
    {
        move = 0;
        rotate = 0;

        if (Keyboard.current.wKey.isPressed)
        {
            move = 1f;
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            move = -1f;
        }

        if (Keyboard.current.dKey.isPressed)
        {
            rotate = -1f;
        }
        else if (Keyboard.current.aKey.isPressed)
        {
            rotate = 1f;
        }
        
        moveAmount = move * currentSpeed * Time.deltaTime;
        rotateAmount = rotate * rotateSpeed * Time.deltaTime;
        transform.Translate(0, moveAmount, 0);
        transform.Rotate(0, 0, rotateAmount);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Boost"))
        {
            currentSpeed = boostSpeed;
            boostText.gameObject.SetActive(true);
            Destroy(collision.gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.collider.CompareTag("WorldCollision"))
        {
            currentSpeed = regularSpeed;
            boostText.gameObject.SetActive(false);
        }
    }
}
