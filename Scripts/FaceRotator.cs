using UnityEngine;
using System.Collections;

public class FaceRotator : MonoBehaviour
{
    public float rotationDuration = 0.5f; // seconds per rotation
    private int pressCount = 0;
    private bool isRotating = false;

    public void OnButtonPressed()
    {
        if (isRotating) return;

        pressCount++;

        if (pressCount <= 3) // first 3 presses: Y axis
        {
            StartCoroutine(Rotate(Vector3.up, -90f));
        }
        else if (pressCount == 4) // 4th press: X axis 90
        {
            StartCoroutine(Rotate(Vector3.forward, 90f));
        }
        else if (pressCount == 5) // 5th press: X axis 180
        {
            StartCoroutine(Rotate(Vector3.right, 180f));
        }
    }

    private IEnumerator Rotate(Vector3 axis, float angle)
    {
        isRotating = true;

        Quaternion startRot = transform.rotation;
        Quaternion endRot = transform.rotation * Quaternion.AngleAxis(angle, axis);

        float elapsed = 0f;
        while (elapsed < rotationDuration)
        {
            transform.rotation = Quaternion.Slerp(startRot, endRot, elapsed / rotationDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.rotation = endRot; // snap to final
        isRotating = false;
    }
}
