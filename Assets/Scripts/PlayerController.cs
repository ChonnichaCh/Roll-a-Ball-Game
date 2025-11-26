using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerControler : MonoBehaviour
{
    public float speed = 0;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;
    public GameObject pickUpText;

    private Rigidbody rb;
    private int countItem1;
    private int countItem2;
    private int allItem1;
    private int allItem2;
    private float movementX;
    private float movementY;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        countItem1 = 0;
        countItem2 = 0;
        allItem1 = GameObject.FindGameObjectsWithTag("Item1").Length;
        allItem2 = GameObject.FindGameObjectsWithTag("Item2").Length;

        setCountText();
        winTextObject.SetActive(false);
        pickUpText.SetActive(false);
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();

        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void setCountText()
    {
        //countText.text = "Count: "+ count.ToString();
        countText.text = "Items1: " + countItem1 + " / " + allItem1 + " Item2: " + countItem2 + " / " + allItem2;
        if (countItem1 >= allItem1 && countItem2 >= allItem2)
        {
            winTextObject.SetActive(true);
        }
    }

    private void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Item1"))
        {
            //other.gameObject.SetActive(false);
            countItem1++;
            Destroy(other.gameObject);
            setCountText();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Item2"))
        {
            pickUpText.SetActive(true);
        }

        if (collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(gameObject);
            winTextObject.gameObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Item2"))
        {
            if (Keyboard.current.eKey.isPressed)
            {
                //collision.gameObject.SetActive(false);
                countItem2++;
                Destroy(collision.gameObject);
                pickUpText.SetActive(false);
                setCountText();
            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Item2"))
        {
            pickUpText.SetActive(false);
        }
    }

    // Update is called once per frame
    //void Update()
    //{

    //}
}
