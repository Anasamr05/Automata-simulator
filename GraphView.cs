using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GraphView : MonoBehaviour
{
    [Header("State Prefabs")]
    [SerializeField] private StateView _normalPrefab;
    [SerializeField] private StateView _acceptPrefab;
    [SerializeField] private StateView _trapPrefab;

    [Header("Transition Prefab")]
    [SerializeField] private TransitionView _transitionPrefab;

    [Header("Settings")]
    [SerializeField] private float _stepDelay = 0.5f;
    [SerializeField] private float _cameraPadding = 1.5f;

    private Dictionary<State, StateView> _stateViews = new();
    private Dictionary<(State from, State to, char symbol), TransitionView> _transitionViews = new();
    private Dictionary<State, int> _columns = new();

    // --- NEW METHOD FOR ANAS MODE ---
    /// <summary>
    /// Returns all physical state GameObjects currently in the graph so they can be shot.
    /// </summary>
    public List<GameObject> GetAllNodeObjects()
{
    // Returns the GameObjects from your existing _stateViews dictionary
    return _stateViews.Values.Select(view => view.gameObject).ToList();
}
    // --------------------------------

    public void BuildGraph(Machine machine)
    {
        ClearGraph();
        Debug.Log("Building graph for machine...");

        var positions = GraphLayout.Calculate(machine.StartState);
        _columns = GraphLayout.GetColumns(machine.StartState);
        
        FitCamera(positions);
        SpawnStates(positions);
        SpawnTransitions(positions);
    }

    private void SpawnStates(Dictionary<State, Vector3> positions)
    {
        foreach (var (state, position) in positions)
        {
            StateView prefab = SelectStatePrefab(state.Type);
            StateView view = Instantiate(prefab, position, Quaternion.identity, transform);
            
            view.Initialize(state.Id);
            _stateViews[state] = view;
        }
    }

    private void SpawnTransitions(Dictionary<State, Vector3> positions)
    {
        var edgeSymbols = new Dictionary<(State from, State to), List<char>>();

        foreach (var (state, _) in positions)
        {
            foreach (var (symbol, targets) in state.Transitions)
            {
                foreach (var target in targets)// for nfa
                {
                    var key = (state, target);
                    if (!edgeSymbols.ContainsKey(key))
                        edgeSymbols[key] = new List<char>();
                    
                    if (!edgeSymbols[key].Contains(symbol))
                        edgeSymbols[key].Add(symbol);
                }
            }
        }

        foreach (var ((from, to), symbols) in edgeSymbols)// for nfa
        {
            Vector3 fromPos = positions[from];
            Vector3 toPos = positions[to];
            
            string label = string.Join(",", symbols.Select(s => s == State.Epsilon ? "ε" : s.ToString()));
            
            TransitionView view = Instantiate(_transitionPrefab, Vector3.zero, Quaternion.identity, transform);
            view.Setup(fromPos, toPos, label, ClassifyEdge(from, to));

            foreach (char s in symbols)
            {
                _transitionViews[(from, to, s)] = view;
            }
        }
    }

    public void StepTo(State from, State to, char symbol)
    {
        StopAllCoroutines();
        ResetAllViews();
        
        if (_stateViews.TryGetValue(from, out var fromView)) fromView.LightOn();

        if (_transitionViews.TryGetValue((from, to, symbol), out var arrow))
        {
            StartCoroutine(AnimateStep(from, to, arrow));
        }
    }

    private IEnumerator AnimateStep(State from, State to, TransitionView arrow)
    {
        arrow.LightOn();
        
        // Safety check for AudioSource
        if(TryGetComponent<AudioSource>(out var audio)) audio.Play();
        
        yield return new WaitForSeconds(_stepDelay);
        arrow.LightOff();

        if (_stateViews.TryGetValue(from, out var fromView)) fromView.LightOff();
        if (_stateViews.TryGetValue(to, out var toView)) toView.LightOn();
    }

    public void HighlightState(State state)
    {
        if (_stateViews.TryGetValue(state, out var view))
            view.LightOn();
    }

    public void ResetAllViews()
    {
        foreach (var view in _stateViews.Values) 
            if(view != null) view.LightOff();
            
        foreach (var view in _transitionViews.Values) 
            if(view != null) view.LightOff();
    }

    private EdgeType ClassifyEdge(State from, State to)// define the type of transition
    {
        if (from == to) return EdgeType.SelfLoop;
        int fromCol = _columns.GetValueOrDefault(from, 0);
        int toCol = _columns.GetValueOrDefault(to, 0);

        if (fromCol == toCol) return EdgeType.SameLevel;
        if (fromCol < toCol) return EdgeType.Forward;
        return EdgeType.Back;
    }

    private void FitCamera(Dictionary<State, Vector3> positions)
    {
        if (positions.Count == 0) return;
        float minX = positions.Values.Min(p => p.x);
        float maxX = positions.Values.Max(p => p.x);
        float minY = positions.Values.Min(p => p.y);
        float maxY = positions.Values.Max(p => p.y);

        Vector3 center = new Vector3((minX + maxX) / 2f, (minY + maxY) / 2f, -10f);
        Camera.main.transform.position = center;
        Camera.main.orthographicSize = Mathf.Max((maxX - minX) / 2f, (maxY - minY) / 2f) + _cameraPadding;
    }

    private StateView SelectStatePrefab(StateType type)// assign the prefabs per type of state
    {
        if ((type & StateType.Trap) != 0) return _trapPrefab;
        if ((type & StateType.Accept) != 0) return _acceptPrefab;
        return _normalPrefab;
    }

    private void ClearGraph()
    {
        foreach (Transform child in transform) Destroy(child.gameObject);
        _stateViews.Clear();
        _transitionViews.Clear();
        _columns.Clear();
    }
    
}