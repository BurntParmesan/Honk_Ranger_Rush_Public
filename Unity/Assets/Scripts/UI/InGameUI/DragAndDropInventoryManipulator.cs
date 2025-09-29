using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

// File Created: 28/09/2025
// Author: Félix Turgeon
// Handles dragging and dropping items to and from the equipment slots
// adpted from: https://docs.unity3d.com/6000.2/Documentation/Manual/UIE-create-drag-and-drop-ui.html
// Known issues:
// -Dragged element can go behind other items.
// -Dragging an equipped item just a little bit doesn't return it to it's original position
public class DragAndDropInventoryManipulator : PointerManipulator
{
    public DragAndDropInventoryManipulator(VisualElement target, GameUIController controller,bool isParentAbilitySlot)
    {
        this.target = target;
        root = target.panel.visualTree;
        ParentInventorySlot = target.parent;
        this.controller = controller;
        this.isParentAbilitySlot = isParentAbilitySlot;
        BringToFrontContainer = root.Q("DraggedElementContainer").Q("InventorySlot").Q("Background");
    }

    protected override void RegisterCallbacksOnTarget()
    {
        // Register the four callbacks on target.
        target.RegisterCallback<PointerDownEvent>(PointerDownHandler);
        target.RegisterCallback<PointerMoveEvent>(PointerMoveHandler);
        target.RegisterCallback<PointerUpEvent>(PointerUpHandler);
        target.RegisterCallback<PointerCaptureOutEvent>(PointerCaptureOutHandler);
    }

    protected override void UnregisterCallbacksFromTarget()
    {
        // Un-register the four callbacks from target.
        target.UnregisterCallback<PointerDownEvent>(PointerDownHandler);
        target.UnregisterCallback<PointerMoveEvent>(PointerMoveHandler);
        target.UnregisterCallback<PointerUpEvent>(PointerUpHandler);
        target.UnregisterCallback<PointerCaptureOutEvent>(PointerCaptureOutHandler);
    }

    private Vector2 targetStartPosition { get; set; }

    private Vector3 pointerStartPosition { get; set; }

    private bool enabled { get; set; }

    private VisualElement root { get; }
    private VisualElement ParentInventorySlot { get; }

    private GameUIController controller { get; }
    private bool isParentAbilitySlot { get; }
    private VisualElement BringToFrontContainer {get; }


    private void PointerDownHandler(PointerDownEvent evt)
    {
        BringToFrontContainer.Add(target);

        targetStartPosition = target.transform.position;
        pointerStartPosition = evt.position;
        target.CapturePointer(evt.pointerId);
        enabled = true;
    }

    private void PointerMoveHandler(PointerMoveEvent evt)
    {
        if (enabled && target.HasPointerCapture(evt.pointerId))
        {
            Vector3 pointerDelta = evt.position - pointerStartPosition;
            target.transform.position = new Vector2(
               targetStartPosition.x + pointerDelta.x - RootSpaceOfSlot(ParentInventorySlot).x,
               targetStartPosition.y + pointerDelta.y - RootSpaceOfSlot(ParentInventorySlot).y) ;
        }
    }

    private void PointerUpHandler(PointerUpEvent evt)
    {
        if (enabled && target.HasPointerCapture(evt.pointerId))
        {
            target.ReleasePointer(evt.pointerId);
            BringToFrontContainer.Remove(target);
            ParentInventorySlot.Add(target);

        }
    }

    private void PointerCaptureOutHandler(PointerCaptureOutEvent evt)
    {
        if (enabled)
        {
            //checking if overlapping with inventory slots
            VisualElement slotsContainer = root.Q("InventoryContainer").Q("InventoryGrid");
            UQueryBuilder<VisualElement> allSlots =  slotsContainer.Query<VisualElement>("InventorySlot");
            UQueryBuilder<VisualElement> overlappingSlots = allSlots.Where(OverlapsTarget);
            VisualElement closestOverlappingSlot = FindClosestSlot(overlappingSlots);



            if(closestOverlappingSlot != null)
            {
                controller.SwapItemSlots(ParentInventorySlot,closestOverlappingSlot,isParentAbilitySlot);
            }
            else
            {
                //check if overlapping with equipment slots
                VisualElement abilitySlotsContainer = root.Q("MainAbilityPanel");
                UQueryBuilder<VisualElement> abilitySlots = abilitySlotsContainer.Query<VisualElement>(className: "AbilitySlot");
                UQueryBuilder<VisualElement> overlappingAbilitySlots = abilitySlots.Where(OverlapsTarget);
                VisualElement overlappingAbilitySlot = FindClosestSlot(overlappingAbilitySlots);

                if (overlappingAbilitySlot != null)
                {
                    controller.EquipDraggedItem(ParentInventorySlot, overlappingAbilitySlot, isParentAbilitySlot);
                }
                else
                {
                    target.transform.position = targetStartPosition;

                }
            }
            enabled = false;
        }
    }

    private bool OverlapsTarget(VisualElement slot)
    {
        return target.worldBound.Overlaps(slot.worldBound);
    }

    private VisualElement FindClosestSlot(UQueryBuilder<VisualElement> slots)
    {
        List<VisualElement> slotsList = slots.ToList();
        float bestDistanceSq = float.MaxValue;
        VisualElement closest = null;
        foreach (VisualElement slot in slotsList)
        {
            Vector3 displacement = RootSpaceOfSlot(slot) - target.transform.position;
            float distanceSq = displacement.sqrMagnitude;
            if (distanceSq < bestDistanceSq)
            {
                bestDistanceSq = distanceSq;
                closest = slot;
            }
        }
        return closest;
    }

    private Vector3 RootSpaceOfSlot(VisualElement slot)
    {
        Vector2 slotWorldSpace = slot.parent.LocalToWorld(slot.layout.position);
        return ParentInventorySlot.WorldToLocal(slotWorldSpace);
    }
}