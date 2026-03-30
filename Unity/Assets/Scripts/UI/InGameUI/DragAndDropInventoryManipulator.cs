using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

// File Created: 28/09/2025
// Author: Fï¿½lix Turgeon
// Handles dragging and dropping items to and from the equipment slots
// adpted from: https://docs.unity3d.com/6000.2/Documentation/Manual/UIE-create-drag-and-drop-ui.html
//
//Ver. 0.01 30/09/2025: Fï¿½lix Turgeon
//+Fixed issue where dragged item can go behind other elements
//+Fixed issue where equipped and dragged items could be moved just a teeny tiny bit at a time without having their position reset
//
//Ver. 0.02 05/10/2025: Fï¿½lix Turgeon
//+added check to prevent dragging and dropping an item to and from the same slot
//
//Ver. 0.03 15/02/2026: Félix Turgeon
//+updated search logic to work with ability slots in inventory
//
//Ver. 0.04 15/02/2026: Filipe Botelho
//+added logic to handle other UI elemesnt with an Inventory
//
//Ver. 0.05 30/03/2026: Patrick McLaren
//+added logic to handle dropping items when dragged out of inventory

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
        BringToFrontContainer.style.display = DisplayStyle.Flex;
        BringToFrontContainer.Clear();
        BringToFrontContainer.Add(target);
        BringToFrontContainer.style.width = ParentInventorySlot.resolvedStyle.width;
        BringToFrontContainer.style.height = ParentInventorySlot.resolvedStyle.height;
        targetStartPosition = target.transform.position+RootSpaceOfSlot(ParentInventorySlot);
        target.transform.position = targetStartPosition;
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
               targetStartPosition.x + pointerDelta.x,
               targetStartPosition.y + pointerDelta.y) ;

            //Debug.Log("MousePos:" + evt.position + "| item starting pos: " + targetStartPosition + "| item current pos: " + target.transform.position + "| container pos:" + RootSpaceOfSlot(BringToFrontContainer) + "| original container pos:" + RootSpaceOfSlot(ParentInventorySlot) + "| worldBound: " + target.worldBound);
        }
    }

    private void PointerUpHandler(PointerUpEvent evt)
    {
        if (enabled && target.HasPointerCapture(evt.pointerId))
        {
            target.ReleasePointer(evt.pointerId);
            BringToFrontContainer.style.display = DisplayStyle.None;


        }
    }

    private void PointerCaptureOutHandler(PointerCaptureOutEvent evt)
    {
        if (enabled)
        {
            //checking if overlapping with inventory slots
            List<VisualElement> Slots = root.Q("LeftSide").Q("InventoryGrid").Children().ToList();
            List<VisualElement> overlappingSlots = Slots.FindAll(x => OverlapsTarget(x));
            VisualElement closestOverlappingSlot = FindClosestSlot(overlappingSlots);

            List<VisualElement> activeSlots = controller.ActiveContainer.Q("InventoryGrid").Children().ToList();
            List<VisualElement> activeOverlappingSlots = activeSlots.FindAll(x => OverlapsTarget(x));
            VisualElement closestActiveOverlappingSlot = FindClosestSlot(activeOverlappingSlots);

            if (closestOverlappingSlot != null && closestOverlappingSlot != ParentInventorySlot)
            {
                controller.SwapItemSlots(ParentInventorySlot, closestOverlappingSlot, isParentAbilitySlot);
            }
            else if (closestActiveOverlappingSlot != null && closestActiveOverlappingSlot != ParentInventorySlot)
            {
                controller.SwapItemSlots(ParentInventorySlot, closestActiveOverlappingSlot, false,true);
            }
            else
            {
                //check if overlapping with equipment slots
                //VisualElement abilitySlotsContainer = root.Q("PlayerWeapons");
                UQueryBuilder<VisualElement> abilitySlots = root.Query<VisualElement>(className: "WeaponSlot");
                UQueryBuilder<VisualElement> overlappingAbilitySlots = abilitySlots.Where(OverlapsTarget);
                VisualElement overlappingAbilitySlot = FindClosestSlot(overlappingAbilitySlots.ToList());

                UQueryBuilder<VisualElement> activeItemSlots = root.Query<VisualElement>(className: "ItemSlot");
                UQueryBuilder<VisualElement> activeAverlappingItemSlots = activeItemSlots.Where(OverlapsTarget);
                VisualElement overlappingActiveItemSlot = FindClosestSlot(activeAverlappingItemSlots.ToList());

                if (overlappingAbilitySlot != null && overlappingAbilitySlot != ParentInventorySlot)
                {
                    controller.EquipDraggedItem(ParentInventorySlot, overlappingAbilitySlot, isParentAbilitySlot);
                }
                else if (overlappingActiveItemSlot != null && overlappingActiveItemSlot != ParentInventorySlot)
                {
                    controller.EquipDraggedItem(ParentInventorySlot, overlappingActiveItemSlot, isParentAbilitySlot);
                }
                else if (overlappingAbilitySlot == null || overlappingActiveItemSlot == null)
                {
                    controller.TossSelectedItem();
                }
                else
                {
                    ParentInventorySlot.Add(target);
                    target.transform.position = targetStartPosition;
                }
            }
            enabled = false;
            target.transform.position = new Vector2(0, 0);
        }
    }

    private bool OverlapsTarget(VisualElement slot)
    {
        return target.worldBound.Overlaps(slot.worldBound);
    }

    private VisualElement FindClosestSlot(List<VisualElement> slots)
    {
        float bestDistanceSq = float.MaxValue;
        VisualElement closest = null;
        foreach (VisualElement slot in slots)
        {
            Vector3 displacement =RootSpaceOfSlot(slot) - target.transform.position;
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
        return slot.worldBound.position;
    }
}