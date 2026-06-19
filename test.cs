using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Text;
using System.Linq;

public class DFATest : MonoBehaviour
{
    [SerializeField] private GraphView _graphView;
    [SerializeField] private TextMeshProUGUI _inputDisplay;
    [SerializeField] private ChoiceWindow _choiceWindow;
    [SerializeField] private AnasModeManager _anasMode;

    private Machine _machine;
    private State _currentState;
    private Stack<State> _stateHistory = new();
    private StringBuilder _inputString = new();

    private void Start()
    {
        _machine = BuildMachine();
        if (_machine == null) return;

        _graphView.BuildGraph(_machine);
        ResetToStart();

        Keyboard.current.onTextInput += OnTextInput;
    }

    private void OnDestroy()
    {
        if (Keyboard.current != null) Keyboard.current.onTextInput -= OnTextInput;
    }

    private void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame) HandleMove('\0'); 
        if (Keyboard.current.rKey.wasPressedThisFrame) ResetToStart();
        if (Keyboard.current.backspaceKey.wasPressedThisFrame) StepBack();
    }

    private void OnTextInput(char c)
    {
        if (!gameObject.activeInHierarchy) return;
        if (c == ' ' || char.IsControl(c)) return;
        HandleMove(c);
    }

    private void HandleMove(char inputChar)// look for a path
    {
        var validPaths = FindPathsForInput(inputChar);

        // Deduplicate paths that end up at the exact same destination state.
        // This prevents the UI from showing 5 identical options.
        var uniquePaths = validPaths
            .GroupBy(p => p.Path.Last())
            .Select(g => g.First())
            .ToList();

        Debug.Log($"Input '{inputChar}' found {validPaths.Count} raw paths, grouped to {uniquePaths.Count} unique choices.");

        if (uniquePaths.Count == 0) return;

        if (uniquePaths.Count == 1)// if found cross it
        {
            ExecutePath(uniquePaths[0]);
        }
        else// if multiple show choice window
        {
            _choiceWindow.Show(uniquePaths, (selected) => ExecutePath(selected));
        }
    }

    private List<StateChoice> FindPathsForInput(char targetChar)
    {
        var results = new List<StateChoice>();
        SearchRecursive(_currentState, targetChar, new List<State>(), new HashSet<State>(), results);
        return results;
    }

    // Replace your SearchRecursive method in test.cs with this version:
private void SearchRecursive(State current, char target, List<State> pathSoFar, HashSet<State> visitedInSearch, List<StateChoice> results)
{
    if (visitedInSearch.Contains(current)) return;
    visitedInSearch.Add(current);

    // 1. Literal character moves
    if (target != '\0' && current.Transitions.TryGetValue(target, out var charMoves))
    {
        foreach (var next in charMoves)
        {
            var finalPath = new List<State>(pathSoFar) { next };
            results.Add(new StateChoice { Path = finalPath, Symbol = target, Consumes = true });
        }
    }

    // 2. Epsilon moves
    if (current.Transitions.TryGetValue('\0', out var epsilonMoves))
    {
        foreach (var next in epsilonMoves)
        {
            if (target == '\0') 
            {
                results.Add(new StateChoice { Path = new List<State> { next }, Symbol = 'ε', Consumes = false });
            }
            else 
            {
                var nextPath = new List<State>(pathSoFar) { next };
                
                // CRITICAL: Clone the HashSet so parallel branches aren't blocked
                var branchVisited = new HashSet<State>(visitedInSearch);
                SearchRecursive(next, target, nextPath, branchVisited, results);
            }
        }
    }
}

    private void ExecutePath(StateChoice choice)
    {
        _stateHistory.Push(_currentState);
        State last = _currentState;

        foreach (var step in choice.Path)
        {
            _graphView.StepTo(last, step, choice.Symbol);
            last = step;
        }

        if (choice.Consumes) _inputString.Append(choice.Symbol);
        _currentState = choice.Path.Last();
        UpdateDisplay();
        if (_inputString.ToString().ToLower().Contains("anas"))
    {
        bool isAccept = _currentState.Type.HasFlag(StateType.Accept);
        // We pass the win/loss status and the nodes to the gun script
        _anasMode.ActivateAnasMode(isAccept, _graphView.GetAllNodeObjects());
        
        // Disable this script so you can't keep typing while shooting
        this.enabled = false; 
    }
    }

    private void ResetToStart()
    {
        _currentState = _machine.StartState;
        _stateHistory.Clear();
        _inputString.Clear();
        _graphView.ResetAllViews();
        _graphView.HighlightState(_currentState);
        UpdateDisplay();
    }

    private void StepBack()
    {
        if (_stateHistory.Count == 0) return;
        if (_inputString.Length > 0) _inputString.Remove(_inputString.Length - 1, 1);
        _currentState = _stateHistory.Pop();
        _graphView.ResetAllViews();
        _graphView.HighlightState(_currentState);
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        bool isAccept = _currentState.Type.HasFlag(StateType.Accept);
        _inputDisplay.text = $"{_inputString}  {(isAccept ? "<color=green>ACCEPTED</color>" : "...")}";
    }

    private Machine BuildMachine()
{
    string regex = AutomataData.Regex;
    var alphabet = new HashSet<char>(
        AutomataData.Alphabet.Split(',')
        .Select(s => s.Trim()[0])
    );
    var ast = RegexParser.Parse(regex);
    var machine = ThompsonConstruction.Build(ast);

    // 3. Handle Toggles
    if (AutomataData.ConvertToDFA)
    {
        // Use your SubsetConstruction script
        machine = SubsetConstruction.Convert(machine, alphabet);

        if (AutomataData.Mini)
        {
            // Use your DFAMinimizer script
            machine = DFAMinimizer.Minimize(machine, alphabet);
        }
    }

    return machine;
}
}