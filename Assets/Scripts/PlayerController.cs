using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class PlayerController : MonoBehaviour
{
    public float speed = 0;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;
    public float growthAmount = 0.1f;
    public float maxScale = 3f;
    private Rigidbody rb;
    private int count;
private float movementX;
private float movementY;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0;
        SetCountText();
        winTextObject.SetActive(false);
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }
    void SetCountText() 
   {
        countText.text = "Count: " + count.ToString();
       if (count >= 20)
       {
           winTextObject.SetActive(true);
       }
   }
    private void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);
    }
   void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp")) 
       {
            other.gameObject.SetActive(false);
            count = count + 1;
            SetCountText();

            Vector3 newScale = transform.localScale + Vector3.one * growthAmount;
            newScale = Vector3.Min(newScale, Vector3.one * maxScale);
            transform.localScale = newScale;
       }
   
   }

}