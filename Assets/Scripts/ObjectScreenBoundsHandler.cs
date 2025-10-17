using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class ObjectScreenBoundsHandler : MonoBehaviour
{
    private Camera currentMainCamera;

    private void Start()
    {
        currentMainCamera = Camera.main;
    }

    private void Update()
    {
        if (!isObjectVisibleToTheCamera())
        {
            this.transform.position = MoveObjectBackToTheViewPort();
        }
    }

    private Vector3 MoveObjectBackToTheViewPort()
    {
        Vector3 cameraViewPortPosition = currentMainCamera.WorldToViewportPoint(this.transform.position);
        Vector3 moveObjectToPosition = Vector3.zero;

        //Camera view port starts from bottom left (x:0, y:0) to top right (x:1, y:1)

        if (cameraViewPortPosition.x < 0) { moveObjectToPosition.x += 1; }
        if (cameraViewPortPosition.x > 1) { moveObjectToPosition.x -= 1; }

        if (cameraViewPortPosition.y < 0) { moveObjectToPosition.y += 1; }
        if (cameraViewPortPosition.y > 1) { moveObjectToPosition.y -= 1; }

        return currentMainCamera.ViewportToWorldPoint(cameraViewPortPosition + moveObjectToPosition);
    }

    private bool isObjectVisibleToTheCamera() 
    {
        Plane[] planes = GeometryUtility.CalculateFrustumPlanes(currentMainCamera);
        return planes.All(plane => plane.GetDistanceToPoint(this.transform.position) >= 0);
    }
}
