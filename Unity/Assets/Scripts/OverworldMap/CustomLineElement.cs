using System;
using UnityEngine;
using UnityEngine.UIElements;

public class CustomLineElement : VisualElement
{
    float lineWidth;
    Color lineColor;
    Vector2 startPOS;
    Vector2 endPOS;

    public CustomLineElement(float width, Color color, Vector2 startPosition, Vector2 endPosition)
    {
        RegisterCallback<GeometryChangedEvent>(RedrawLine);
        lineWidth = width;
        lineColor = color;
        startPOS = startPosition;
        endPOS = endPosition;
        style.position = Position.Absolute;
        style.left = 0;
        style.top = 0;
        style.width = new StyleLength(new Length(100, LengthUnit.Percent));
        style.height = new StyleLength(new Length(100, LengthUnit.Percent));
        pickingMode = PickingMode.Ignore;
        generateVisualContent += OnDrawLine;
       
    }

    void RedrawLine(GeometryChangedEvent evt)
    {
        MarkDirtyRepaint();
    }
    private void OnDrawLine(MeshGenerationContext mgc)
    {
        var painter = mgc.painter2D;
        painter.strokeColor = lineColor;
        painter.lineWidth = lineWidth;
        painter.lineCap = LineCap.Round;
        painter.BeginPath();
        painter.MoveTo(startPOS);
        painter.LineTo(endPOS);
        painter.Stroke();
    }
    public void UpdateLine(Vector2 startPoint, Vector2 endPoint)
    {
        startPOS = startPoint;
        endPOS = endPoint;
        MarkDirtyRepaint();
    }
}
