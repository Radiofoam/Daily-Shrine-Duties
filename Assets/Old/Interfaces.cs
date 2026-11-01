using UnityEngine;

public interface IGrabber
{
    bool OnGrab(GameObject selectedObject);
}
public interface IDraggable
{
    bool OnDrag(GameObject selectedObject);
}
public interface IRightClick
{
    bool OnRightClick();
}


