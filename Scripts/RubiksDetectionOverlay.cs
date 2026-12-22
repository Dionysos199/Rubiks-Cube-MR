using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class RubiksDetectionOverlay : MonoBehaviour
{
    public GameObject markerPrefab; // Generic prefab
    public Transform markerParent; // Optional, keeps hierarchy clean

    [SerializeField] TextMeshProUGUI debugText;
    // Store active markers per class so we can reuse them
    private Dictionary<string, GameObject> activeMarkers = new Dictionary<string, GameObject>();

    [SerializeField] float minConfidence = 0.5f;

    public void OnResponse(ObjectDetectionInferenceResponse response)
    {
        // Hide old markers
        foreach (var marker in activeMarkers.Values)
        {
            marker.SetActive(false);
        }
        int nbrOfdetctions = 0;
        foreach (var pred in response.Predictions)
        {
            nbrOfdetctions++;
            //debugText.text = $"Detected {pred.Class} at ({pred.X},{pred.Y}) confidence: {pred.Confidence}";
            if (pred.Confidence < minConfidence) continue;

            debugText.text = $"Detected {pred.Class} at ({pred.X},{pred.Y}) confidence: {pred.Confidence}\n";
            // Spawn marker if it doesn’t exist yet
            if (!activeMarkers.ContainsKey(pred.Class))
            {
                var newMarker = Instantiate(markerPrefab, markerParent);
                newMarker.name = $"Marker_{pred.Class}";
                activeMarkers[pred.Class] = newMarker;
            }

            var markerObj = activeMarkers[pred.Class];
            markerObj.SetActive(true);

            // Set marker position in your scene (convert from image coords)
            markerObj.transform.localPosition = ConvertToScenePosition(pred.X, pred.Y);

            // Optionally set marker color to match detected sticker color
            var renderer = markerObj.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = GetColorFromClass(pred.Class);
            }
        }
        debugText.text  = nbrOfdetctions.ToString();
    }

    private Vector3 ConvertToScenePosition(float x, float y)
    {
        // Convert model coordinates to your Unity space
        return new Vector3(x * 0.01f, y * 0.01f, 0f);
    }

    private Color GetColorFromClass(string className)
    {
        switch (className.ToLower())
        {
            case "red": return Color.red;
            case "green": return Color.green;
            case "blue": return Color.blue;
            case "yellow": return Color.yellow;
            case "orange": return new Color(1f, 0.5f, 0f);
            case "white": return Color.white;
            default: return Color.magenta; // Unknown color
        }
    }
}
