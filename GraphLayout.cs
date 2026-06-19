using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public static class GraphLayout
{
    private static float xSpacing = 3.0f;
    private static float ySpacing = 2.0f;

    public static Dictionary<State, Vector3> Calculate(State startState)
    {
        var positions = new Dictionary<State, Vector3>();
        var queue = new Queue<State>();
        var visited = new HashSet<State>();
        var columns = GetColumns(startState);

        if (startState == null) return positions;

        queue.Enqueue(startState);
        visited.Add(startState);

        var columnCounts = new Dictionary<int, int>();

        while (queue.Count > 0)
        {
            State current = queue.Dequeue();
            int col = columns[current];

            // Center the states vertically within their column
            int row = columnCounts.GetValueOrDefault(col, 0);
            positions[current] = new Vector3(col * xSpacing, -row * ySpacing, 0);
            columnCounts[col] = row + 1;

            // FIX: Nested loop to iterate through the List<State> for each symbol
            foreach (var targetList in current.Transitions.Values)
            {
                foreach (State next in targetList)
                {
                    if (next != null && visited.Add(next))
                    {
                        queue.Enqueue(next);
                    }
                }
            }
        }

        // Center all columns relative to the Y-axis for a cleaner look
        float maxRow = columnCounts.Values.DefaultIfEmpty(0).Max();
        foreach (var state in positions.Keys.ToList())
        {
            int col = columns[state];
            float offset = (columnCounts[col] - 1) * ySpacing / 2f;
            positions[state] += new Vector3(0, offset, 0);
        }

        return positions;
    }

    public static Dictionary<State, int> GetColumns(State startState)
    {
        var columns = new Dictionary<State, int>();
        var queue = new Queue<State>();
        var visited = new HashSet<State>();

        if (startState == null) return columns;

        queue.Enqueue(startState);
        visited.Add(startState);
        columns[startState] = 0;

        while (queue.Count > 0)
        {
            State current = queue.Dequeue();
            int currentCol = columns[current];

            // FIX: Nested loop to handle the transition lists
            foreach (var targetList in current.Transitions.Values)
            {
                foreach (State next in targetList)
                {
                    if (next != null && visited.Add(next))
                    {
                        columns[next] = currentCol + 1;
                        queue.Enqueue(next);
                    }
                }
            }
        }
        return columns;
    }
}