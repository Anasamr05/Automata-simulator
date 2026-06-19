using UnityEngine;
using UnityEngine.UI;

using UnityEngine.SceneManagement;
using TMPro;
using System.Diagnostics;


public class InputFormController : MonoBehaviour
{
    [SerializeField] private TMP_InputField _alphabetInput;
    [SerializeField] private TMP_InputField _regexInput;
    [SerializeField] private Toggle         _dfaToggle;
    [SerializeField] private Toggle         _MinimizeToggle;

    [SerializeField] private Button         _generateButton;

    private void Start()
    {
        _generateButton.onClick.AddListener(OnGenerateClicked);

        // DFA is selected by default
        _dfaToggle.isOn = true;
    }

   private void OnGenerateClicked()
    {
        // 1. Basic empty check
        if (string.IsNullOrEmpty(_alphabetInput.text) || string.IsNullOrEmpty(_regexInput.text))
        {
            UnityEngine.Debug.Log("Please fill in all fields.");
            return;
        }

        // 2. Regex Syntax Validation
        if (!IsValidRegex(_regexInput.text))
        {
            UnityEngine.Debug.Log("Invalid Regular Expression syntax!");
            return;
        }

        // 3. Save data and proceed
        AutomataData.Alphabet = _alphabetInput.text;
        AutomataData.Regex    = _regexInput.text;
        AutomataData.ConvertToDFA = _dfaToggle.isOn;
        AutomataData.Mini = _MinimizeToggle.isOn;

        SceneManager.LoadScene("Graph");
    }

    private bool IsValidRegex(string regex)
    {
        // Simple balance check for parentheses as a basic constraint
        int balance = 0;
        foreach (char c in regex)
        {
            if (c == '(') balance++;
            else if (c == ')') balance--;
            if (balance < 0) return false;
        }
        
        // Add more logic here to check for invalid start/end chars or double operators
        return balance == 0 && !regex.StartsWith("|") && !regex.StartsWith("*");
    }

    
}