using UnityEngine;

[RequireComponent(typeof(TargetJoint2D))]
public class Draggable2D : MonoBehaviour
{
    private TargetJoint2D joint;
    private Camera cam;

    private void Awake()
    {
        joint = GetComponent<TargetJoint2D>();
        cam = Camera.main;
    }
    private void OnMouseDown()
    {
        Vector2 mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
        joint.anchor = transform.InverseTransformPoint(mousePos);
        joint.target = mousePos;
        joint.enabled = true;
    }

    private void OnMouseDrag()
    {
        joint.target = cam.ScreenToWorldPoint(Input.mousePosition);
    }

    private void OnMouseUp()
    {
        joint.enabled = false;
    }
}