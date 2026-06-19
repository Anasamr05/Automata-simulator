using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using System;
using System.Linq; // Added for Last()

public class ChoiceWindow : MonoBehaviour
{
    [SerializeField] private GameObject _buttonPrefab;
    [SerializeField] private Transform _container;

    public void Show(List<StateChoice> choices, Action<StateChoice> onSelected)
    {
        gameObject.SetActive(true);
       
        

        // Clear previous buttons
        foreach (Transform child in _container) Destroy(child.gameObject);

        foreach (var choice in choices)
        {
            var btnObj = Instantiate(_buttonPrefab, _container);
            
            // Fix: Use 'Id' (correct case from State.cs)
            string destinationName = choice.Path.Last()?.Id ?? "Next State"; 
            
            // Set readable text: e.g., "a → n3"
            btnObj.GetComponentInChildren<TextMeshProUGUI>().text = $"{choice.Symbol} \u2192 {destinationName}";
            
            btnObj.GetComponent<Button>().onClick.AddListener(() => {
                onSelected?.Invoke(choice);
                gameObject.SetActive(false);
            });
        }
    }
}