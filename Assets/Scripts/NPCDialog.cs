using UnityEngine;
using TMPro;

public class NPCDialog : MonoBehaviour
{
    public GameObject dialogPanel;
    public TextMeshProUGUI dialogText;
    public string[] lines;
    private int index;

    private void Start()
    {
        dialogPanel.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            index = 0;
            dialogPanel.SetActive(true);
            dialogText.text = lines[index];
        }
    }

    private void Update()
    {
        if (dialogPanel.activeInHierarchy && Input.GetKeyDown(KeyCode.E))
        {
            index++;
            if (index >= lines.Length)
            {
                dialogPanel.SetActive(false);
            }
            else
            {
                dialogText.text = lines[index];
            }
        }
    }
}
