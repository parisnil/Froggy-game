using TMPro;
using UnityEngine;

public class ItemCollector : MonoBehaviour
{

    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private AudioSource collectSound;  
    private int points = 0; 
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "frukt")
        {
            Destroy(collision.gameObject);
            points++;
            Debug.Log(points);
            text.text = "Points: " + points;
            collectSound.Play();

        }
    }
}
