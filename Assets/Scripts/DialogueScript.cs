using System.Collections;
using UnityEngine;
using TMPro;

public class DialogScript : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textComponent;
    [SerializeField] private string[] lines;
    [SerializeField] private float textSpeed;
    
    
    
    private int index;

    void Start()
    {
        textComponent.text = string.Empty;
        StartDialogue();
    }
    
    
    void StartDialogue()
    {
        index = 0;
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        foreach (char c in lines[index])
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    private void NextLine()
    {
        if (index < lines.Length - 1)
        {
            index++;
            textComponent.text = string.Empty;
            StartCoroutine(TypeLine());
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    public void SkipLine()
    {
        Debug.Log("1st If");
        if (textComponent.text == lines[index])
        {
            Debug.Log("2nd If");
            NextLine();
        }
        else
        {
            Debug.Log("Else");
            StopAllCoroutines();
            textComponent.text = lines[index];
        }
    }
}
