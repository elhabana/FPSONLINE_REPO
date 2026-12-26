using System;
using UnityEngine;

public class ScopeManager : MonoBehaviour
{
    public GameObject scopeOverlay;
    public GameObject crosshair;


    public float scopeFOV;
    private float defaultFOV;

    private Camera cam;



    private void Start()
    {
        cam = GetComponent<Camera>();
        defaultFOV = cam.fieldOfView;
    }

    public void SetScopeState(bool _isScoped)
    {
        cam.fieldOfView = _isScoped ? scopeFOV : defaultFOV;
        scopeOverlay.SetActive(_isScoped);
        crosshair.SetActive(!_isScoped);
    }
}
