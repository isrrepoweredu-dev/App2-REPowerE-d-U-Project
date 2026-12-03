using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;



public class DialogueManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText; // Changed to TMP
    public Button nextButton;
    public TextMeshProUGUI nextButtonText; // Changed to TMP
    public GameObject panel;
    public TextMeshProUGUI modelManipulationText;
    public TextMeshProUGUI imageUIText;

    public Material solarDefaultMat;
    public Material batteryDefaultMat;
    public Material chargerDefaultMat;
    public Material carDefaultMat;
    public Material heatpumpDefaultMat;
    public Material thermostatDefaultMat;
    public Material meterDefaultMat;
    public Material switchboardDefaultMat;
    public Material materialight;

    [Header("Typewriter Effect")]
    public float typingSpeed = 0.05f; // Time between characters

    [Header("Dialogue Content")]
    [TextArea(3, 10)]
    public string[] dialogues_EN;

    [TextArea(3, 10)]
    public string[] dialogues_PT;

    [TextArea(3, 10)]
    public string[] dialogues_ES;

    [TextArea(3, 10)]
    public string[] dialogues_DE;

    [TextArea(3, 10)]
    public string[] dialogues_SK;
    public string[] dialogues; // Set this in the Inspector



    private int currentDialogueIndex = 0;
    private bool isTyping = false;
    private Coroutine typingCoroutine;
    private GameObject solar;
    private GameObject battery;
    private GameObject cone;
    private GameObject charger;
    private GameObject soltovarrows;
    private GameObject tesla;
    private GameObject heatpump;
    private GameObject thermostat;
    private GameObject water;
   
    void Start()
    {
        // Initialize the dialogue system
        if (nextButton != null)
        {
            //LANGUAGE
            switch (LanguageSwap.Current)
            {
                case "PT": nextButtonText.text = "Seguinte"; break;
                case "ES": nextButtonText.text = "Siguiente"; break;
                case "DE": nextButtonText.text = "Weiter"; break;
                case "SK": nextButtonText.text = "Ďalej"; break;
                default: nextButtonText.text = "Next"; break;
            }


            nextButton.onClick.AddListener(NextDialogue);
        }

        if (modelManipulationText != null)
        {
            switch (LanguageSwap.Current)
            {
                case "PT": modelManipulationText.text = "Manipulação da Casa"; break;
                case "ES": modelManipulationText.text = "Manipulación de la casa"; break;
                case "DE": modelManipulationText.text = "Steuerung umschalten"; break;
                case "SK": modelManipulationText.text = "Manipulácia s modelom"; break;
                default: modelManipulationText.text = "House Manipulation Toggle"; break;
            }
        }

        if (imageUIText != null)
        {
            switch (LanguageSwap.Current)
            {
                case "PT": imageUIText.text = "Exemplo de uma casa energeticamente eficiente"; break;
                case "ES": imageUIText.text = "Otro ejemplo de vivienda energéticamente eficiente."; break;
                case "DE": imageUIText.text = "Ein weiteres Beispiel für ein energieeffizientes Haus"; break;
                case "SK": imageUIText.text = "Ďalší príklad energeticky efektívneho domu"; break;
                default: imageUIText.text = "Another instance of an energy efficient home"; break;
            }
        }


        ApplyLanguage();
        // Start with the first dialogue
        StartDialogue();
    }

    private void ApplyLanguage()
    {
        switch (LanguageSwap.Current)
        {
            case "PT": dialogues = dialogues_PT; break;
            case "ES": dialogues = dialogues_ES; break;
            case "DE": dialogues = dialogues_DE; break;
            case "SK": dialogues = dialogues_SK; break;
            default: dialogues = dialogues_EN; break;
        }
    }

    private void HighlightHeatpump(string tag)
    {
        GameObject heatpump = GameObject.FindWithTag(tag);
        if (heatpump == null)
        {
            Debug.LogWarning("No object with tag 'heatpump' found in the scene.");
            return;
        }

        Renderer renderer = heatpump.GetComponent<Renderer>();
        if (renderer == null)
        {
            Debug.LogWarning("Heatpump object does not have a Renderer component.");
            return;
        }

        if (materialight != null)
        {
            renderer.material = materialight;
            Debug.Log("Heatpump highlighted with new material.");
        }
        else
        {
            Debug.LogWarning("Highlight material not assigned in inspector.");
        }
    }

    private void UnlightHeatpump(string tag, Material materialt)
    {
        GameObject heatpump = GameObject.FindWithTag(tag);
        if (heatpump == null)
        {
            Debug.LogWarning("No object with tag 'heatpump' found in the scene.");
            return;
        }

        Renderer renderer = heatpump.GetComponent<Renderer>();
        if (renderer == null)
        {
            Debug.LogWarning("Heatpump object does not have a Renderer component.");
            return;
        }

        if (materialight != null)
        {
            renderer.material = materialt;
            Debug.Log("Heatpump highlighted with new material.");
        }
        else
        {
            Debug.LogWarning("Highlight material not assigned in inspector.");
        }
    }
    public void StartDialogue()
    {
        dialoguePanel.SetActive(true);
        currentDialogueIndex = 0;
        ShowDialogue(currentDialogueIndex);
    }

    private void FindSeasonObjectsInHierarchy(GameObject parent)
    {
        // Search through all children (even inactive ones)
        foreach (Transform child in parent.transform)
        {
            if (child.CompareTag("panels"))
            {
                solar = child.gameObject;
            }

            if (child.CompareTag("battery"))
            {
                battery = child.gameObject;
            }

            if (child.CompareTag("cone"))
            {
                cone = child.gameObject;
            }

            if (child.CompareTag("charger"))
            {
                charger = child.gameObject;
            }

            //soltov
            if (child.CompareTag("soltov"))
            {
                soltovarrows = child.gameObject;
            }

            if (child.CompareTag("tesla"))
            {
                tesla = child.gameObject;
            }

            if (child.CompareTag("heatpump"))
            {
                heatpump = child.gameObject;
            }

            if (child.CompareTag("stat"))
            {
                thermostat = child.gameObject;
            }

            if (child.CompareTag("waterh"))
            {
                water = child.gameObject;
            }

            // Recursively search deeper children
            if (child.childCount > 0)
            {
                FindSeasonObjectsInHierarchy(child.gameObject);
            }
        }
    }
    private void ShowDialogue(int index)
    {
        if (dialogues == null || index < 0 || index >= dialogues.Length)
        {
            Debug.LogError("Invalid dialogue index");
            return;
        }

        if (index == 4)
        {
            GameObject arObject = GameObject.FindGameObjectWithTag("spawned"); // Replace with your AR object tag

            FindSeasonObjectsInHierarchy(arObject);
            solar.SetActive(true);

        }

        if (index == 5)
        {
            GameObject arObject = GameObject.FindGameObjectWithTag("spawned"); // Replace with your AR object tag

            FindSeasonObjectsInHierarchy(arObject);
            soltovarrows.SetActive(true);

        }

        if (index == 6)
        {
            GameObject arObject = GameObject.FindGameObjectWithTag("spawned"); // Replace with your AR object tag

            FindSeasonObjectsInHierarchy(arObject);
            battery.SetActive(true);

        }

        if (index == 8)
        {
            GameObject arObject = GameObject.FindGameObjectWithTag("spawned"); // Replace with your AR object tag

            FindSeasonObjectsInHierarchy(arObject);
            cone.SetActive(true);

        }

        if (index == 10)
        {
            GameObject arObject = GameObject.FindGameObjectWithTag("spawned"); // Replace with your AR object tag

            FindSeasonObjectsInHierarchy(arObject);
            charger.SetActive(true);

        }

        if (index == 12)
        {
            GameObject arObject = GameObject.FindGameObjectWithTag("spawned"); // Replace with your AR object tag

            FindSeasonObjectsInHierarchy(arObject);
            tesla.SetActive(true);

        }

        if (index == 14)
        {
            GameObject arObject = GameObject.FindGameObjectWithTag("spawned"); // Replace with your AR object tag

            FindSeasonObjectsInHierarchy(arObject);
            heatpump.SetActive(true);

        }

        if (index == 16)
        {
            GameObject arObject = GameObject.FindGameObjectWithTag("spawned"); // Replace with your AR object tag

            FindSeasonObjectsInHierarchy(arObject);
            water.SetActive(true);

        }


        if (index == 18)
        {
            GameObject arObject = GameObject.FindGameObjectWithTag("spawned"); // Replace with your AR object tag

            FindSeasonObjectsInHierarchy(arObject);
            thermostat.SetActive(true);

        }

        if (index == 20)
        {
            //lightup everything!

            HighlightHeatpump("pv1");
            HighlightHeatpump("pv2");
            HighlightHeatpump("pv3");
            HighlightHeatpump("pv4");
            HighlightHeatpump("pv5");
            HighlightHeatpump("pv6");
            HighlightHeatpump("pv7");
            HighlightHeatpump("pv8");
            HighlightHeatpump("pv9");
            HighlightHeatpump("pv10");
            HighlightHeatpump("pv11");
            HighlightHeatpump("pv12");
            HighlightHeatpump("car1");
            HighlightHeatpump("charg1");
            HighlightHeatpump("powerwall1");
            HighlightHeatpump("bat2");
            HighlightHeatpump("heat1");
            HighlightHeatpump("swit1");
            HighlightHeatpump("swit2");
            HighlightHeatpump("smart1");
            HighlightHeatpump("wat1");
            HighlightHeatpump("wat2");
            HighlightHeatpump("wat3");
            HighlightHeatpump("wat4");
        }

        if (index == 23)
        {
            panel.SetActive(true);
        }

            // Disable next button while typing
        if (nextButton != null)
        {
            //nextButton.interactable = false;
        }

        // Start the typewriter effect
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        typingCoroutine = StartCoroutine(TypeText(dialogues[index]));
    }

    private IEnumerator TypeText(string text)
    {
        isTyping = true;
        dialogueText.text = "";

        // Parse rich text tags properly
        string visibleText = "";
        string richTextTag = "";
        bool insideTag = false;

        foreach (char letter in text.ToCharArray())
        {
            if (letter == '<')
            {
                insideTag = true;
                richTextTag += letter;
                continue;
            }
            else if (letter == '>')
            {
                insideTag = false;
                richTextTag += letter;
                visibleText += richTextTag;
                richTextTag = "";
                dialogueText.text = visibleText;
                yield return new WaitForSeconds(typingSpeed);
                continue;
            }

            if (insideTag)
            {
                richTextTag += letter;
            }
            else
            {
                visibleText += letter;
                dialogueText.text = visibleText;
                yield return new WaitForSeconds(typingSpeed);
            }
        }

        isTyping = false;

        // Enable next button after typing is complete
        if (nextButton != null)
        {
            nextButton.interactable = true;
        }

        // Call any functionality specific to this dialogue
        OnDialogueDisplayed(currentDialogueIndex);
    }

    public void NextDialogue()
    {
        // If still typing, complete the text immediately
        if (isTyping)
        {
            CompleteText();
            return;
        }

        currentDialogueIndex++;

        // Check if we've reached the end of dialogues
        if (currentDialogueIndex >= dialogues.Length)
        {
            EndDialogue();
            return;
        }

        // Show the next dialogue
        ShowDialogue(currentDialogueIndex);
    }

    private void CompleteText()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        dialogueText.text = dialogues[currentDialogueIndex];
        isTyping = false;

        // Enable next button
        if (nextButton != null)
        {
            nextButton.interactable = true;
        }

        // Call any functionality specific to this dialogue
        OnDialogueDisplayed(currentDialogueIndex);
    }

    private void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        OnDialogueEnd();
    }

    // Override this method to add functionality when a dialogue is displayed
    protected virtual void OnDialogueDisplayed(int dialogueIndex)
    {
        switch (dialogueIndex)
        {
            case 0:
                // Add functionality for dialogue 1 here
                Debug.Log("Dialogue 1 displayed");
                break;

            case 1:
                // Add functionality for dialogue 2 here
                Debug.Log("Dialogue 2 displayed");
                break;

            case 2:
                // Add functionality for dialogue 3 here
                Debug.Log("Dialogue 3 displayed");
                break;

            case 3:
                // Add functionality for dialogue 4 here
                Debug.Log("Dialogue 4 displayed");
                break;
        }
    }

    // Override this method to add functionality when the dialogue ends
    protected virtual void OnDialogueEnd()
    {
        Debug.Log("Dialogue ended");
        // Add any final functionality here
    }

    // Optional: Skip dialogue with keyboard
    void Update()
    {
        // Allow skipping with spacebar or enter
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            NextDialogue();
        }
    }
}


