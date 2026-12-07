using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Box
{
    public Vector3 corner1, corner2, corner3, corner4;
    private float x1, x2, y1, y2;
    public Box(Vector3 c1, Vector3 c2, Vector3 c3, Vector3 c4)
    {
        corner1 = c1;
        corner2 = c2;
        corner3 = c3;
        corner4 = c4;
        x1 = c1.x;
        x2 = c2.x;
        y1 = c1.y;
        y2 = c3.y;
    }
    public bool Collides(Vector3 point1, Vector3 point2)
    {
        //y = mx + c, then check against outer bounds
        if ((point2.x - point1.x) == 0)
        {
            if (point1.y >= y1 && point1.y <= y2)
            {
                return true;
            } else
            {
                return false;
            }
        }
        float m = (point2.y - point1.y) / (point2.x - point1.x);
        float c = point1.y - m * point1.x;
        if ((x1 * m + c >= y1 && x1 * m + c <= y2) || (x2 * m + c >= y1 && x2 * m + c <= y2))
        {
            return true;
        }
        if (((y1 - c)/m >= x1 && (y1 - c) / m <= x2) || ((y2 - c) / m >= x1 && (y2 - c) / m <= x2))
        {
            return true;
        }
        return false;
    }
}
