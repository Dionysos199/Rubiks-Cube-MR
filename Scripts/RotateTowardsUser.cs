using UnityEngine;

public class RotateTowardsUser : MonoBehaviour
{

    [SerializeField] private GameObject CenterEyeAnchor;
    [SerializeField] bool inrealTime = false;
    [SerializeField] bool rotationOnly;
    public void recenter()
    {
        if(!rotationOnly) 
        transform.position = CenterEyeAnchor.transform.position + CenterEyeAnchor.transform.forward * 0.6f;
       
        transform.rotation = Quaternion.LookRotation(transform.position - CenterEyeAnchor.transform.position);
    }
    private void OnEnable()
    {
        recenter();
    }
    private void Update()
    {
        if (inrealTime)
        {
            transform.rotation = Quaternion.LookRotation(transform.position - CenterEyeAnchor.transform.position);
        }
    }
}
