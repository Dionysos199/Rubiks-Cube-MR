using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RubiksTracker : MonoBehaviour
{
    [Header("Materials order: R,G,B,Y,O,W")]
    public Material[] cubeMaterials;

    [Header("Prefabs for 9 cells (row-major: top-left → bottom-right)")]
    public GameObject[] cellPrefabs;

    private Dictionary<Vector2Int, CellState> board = new();

    [Header("Each parent should have 9 children (row-major order)")]
    public GameObject[] parentSets;

    private int currentSetIndex = 0;

    // Store all saved faces
    private Dictionary<string, Dictionary<Vector2Int, CellState>> savedFaces = new();

    private void Awake()
    {
        LoadCellPrefabsFromParent(0); // load first parent by default
    }

    public void NextParentSet()
    {
        currentSetIndex = (currentSetIndex + 1) % parentSets.Length;
        LoadCellPrefabsFromParent(currentSetIndex);
    }

    private void LoadCellPrefabsFromParent(int index)
    {
        if (index < 0 || index >= parentSets.Length)
        {
            Debug.LogError("Invalid parent index");
            return;
        }

        Transform parent = parentSets[index].transform;
        if (parent.childCount < 9)
        {
            Debug.LogError("Parent " + parent.name + " does not have 9 children!");
            return;
        }

        cellPrefabs = new GameObject[9];
        for (int i = 0; i < 9; i++)
        {
            cellPrefabs[i] = parent.GetChild(i).gameObject;
        }

        InitBoard(); // rebuild board with new prefabs
    }

    private void InitBoard()
    {
        board.Clear();
        int idx = 0;
        for (int y = 1; y >= -1; y--)   // row-major: top to bottom
        {
            for (int x = -1; x <= 1; x++)
            {
                board[new Vector2Int(x, y)] = new CellState
                {
                    gridPos = new Vector2Int(x, y),
                    label = null,
                    confidence = 0f,
                    prefab = cellPrefabs[idx]
                };
                idx++;
            }
        }
    }

    public void ProcessPredictions(List<ObjectDetectionPrediction> predictions)
    {
        if (predictions == null || predictions.Count == 0) return;

        // Extract x and y values
        var xVals = predictions.Select(p => p.X).ToList();
        var yVals = predictions.Select(p => p.Y).ToList();

        // Cluster into 3 bins (left/mid/right, top/mid/bottom)
        var xBins = Get3Bins(xVals);
        var yBins = Get3Bins(yVals);

        foreach (var pred in predictions)
        {
            int gx = ClosestBin(pred.X, xBins) - 1; // map 0..2 -> -1..1
            int gy = 1 - ClosestBin(pred.Y, yBins); // flip Y so top=1, bottom=-1

            Vector2Int gridPos = new Vector2Int(gx, gy);
            UpdateCell(gridPos, pred.Class, pred.Confidence);
        }
    }

    public void ResetCells()
    {
        foreach (var kvp in board)
        {
            CellState cellState = kvp.Value;
            cellState.confidence = 0f;
            cellState.label = null;

            var renderer = cellState.prefab.GetComponentInChildren<Renderer>();
            if (renderer != null && cubeMaterials.Length > 5)
            {
                renderer.material = cubeMaterials[5]; // default to White
            }

            board[kvp.Key] = cellState; // save back
        }
    }

    private void UpdateCell(Vector2Int pos, string label, float confidence)
    {
        if (!board.ContainsKey(pos)) return;

        var cell = board[pos];

        // Only update if confidence is higher
      
            cell.label = label;
            cell.confidence = confidence;

            // Apply material
            int matIndex = ClassToMaterialIndex(label);
            if (matIndex >= 0 && matIndex < cubeMaterials.Length)
            {
                var renderer = cell.prefab.GetComponentInChildren<Renderer>();
                if (renderer != null)
                {
                    renderer.material = cubeMaterials[matIndex];
                }
            }

        board[pos] = cell; // save back
    }

    // --- Helpers ---
    private int ClassToMaterialIndex(string cls)
    {
        switch (cls.ToLower())
        {
            case "r": return 0;
            case "g": return 1;
            case "b": return 2;
            case "y": return 3;
            case "o": return 4;
            case "w": return 5;
            default: return -1;
        }
    }

    private List<float> Get3Bins(List<float> values)
    {
        if (values == null || values.Count == 0)
            return new List<float> { 0, 0.5f, 1f };

        values.Sort();
        return new List<float>
        {
            values.First(),
            values[values.Count / 2],
            values.Last()
        };
    }

    private int ClosestBin(float value, List<float> bins)
    {
        int bestIdx = 0;
        float bestDist = Mathf.Abs(value - bins[0]);

        for (int i = 1; i < bins.Count; i++)
        {
            float dist = Mathf.Abs(value - bins[i]);
            if (dist < bestDist)
            {
                bestDist = dist;
                bestIdx = i;
            }
        }

        return bestIdx; // returns 0,1,2
    }

    public void SaveCurrentFace()
    {
        // Find the label of the center (0,0) cell
        if (!board.ContainsKey(new Vector2Int(0, 0)) || string.IsNullOrEmpty(board[new Vector2Int(0, 0)].label))
        {
            Debug.LogWarning("Cannot save face: center (0,0) has no label yet.");
            return;
        }

        string centerLabel = board[new Vector2Int(0, 0)].label;

        // Deep copy current board into a new dictionary
        var faceCopy = new Dictionary<Vector2Int, CellState>();
        foreach (var kvp in board)
        {
            var original = kvp.Value;
            faceCopy[kvp.Key] = new CellState
            {
                gridPos = original.gridPos,
                label = original.label,
                confidence = original.confidence,
                prefab = original.prefab
            };
        }

        savedFaces[centerLabel] = faceCopy;
        Debug.Log($"Saved face with center {centerLabel}");
    }
}

public class CellState
{
    public Vector2Int gridPos;
    public string label;
    public float confidence;
    public GameObject prefab;
}
