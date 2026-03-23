using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;
// File Created: 26/01/27
// Author: Filipe Botelho
// This file will manage the animations of ever entitie in the game
//
public enum EAnimation
{ 
    Idle1,Idle2,
    MoveForward, MoveBackward, MoveLeft, MoveRight,
    Extra0, Extra1, Extra2, Extra0_Reverse, Extra1_Reverse,
    //attack states
    Resting,Charging,Attacking,Cooling,Switching,
    Death,
    //player animations
    Dash, Stealth, ShieldEquip, ShieldImpact, ShieldUnEquip,
    MAX,
    NONE
}

public class AnimatorManager : MonoBehaviour
{
    private Animator Animator;
    private EAnimation[] currentAnimations;
    private bool[] layerLocked;
    List<float> layerLockTimerList = new List<float>();
    private Action<int> DefaultAnimation;
    float lockTimer = 0;
    public void Update()
    {
        for (int i = 0; i < layerLockTimerList.Count; i++)
        {
            layerLockTimerList[i] -= Time.deltaTime;
        }
        
    }
    public void InitAnimatorManager(EAnimation startingAnimation, Animator animator, Action<int> defaultAnimation)
    {
        DefaultAnimation = defaultAnimation;
        InitAnimatorManager(startingAnimation, animator);
    }
   
    public void InitAnimatorManager(EAnimation startingAnimation, Animator animator)
    {
        layerLockTimerList.Add(0);
        layerLockTimerList.Add(0);
        Animator = animator;
        layerLocked = new bool[Animator.layerCount];
        currentAnimations = new EAnimation[Animator.layerCount];
        Array.Fill(currentAnimations, startingAnimation);

    }
    public void OverrideAnimatorController(AnimatorOverrideController animatorOverride)
    {
        if (animatorOverride!=null)
            Animator.runtimeAnimatorController = animatorOverride;
    }
    public EAnimation GetCurrentAnimation(int layer)
    { 
        return currentAnimations[layer];
    }
    public void SetLockedLayer(int layer, bool lockLayer)
    {
        layerLocked[layer]= lockLayer;
    }
    public void Play(EAnimation animation, int layer, bool lockLayer = false, bool bypassLock = false, float crossfade = 0.2f, float speed = 1, float lockDuration = -1)
    {

        if (layerLockTimerList[layer] <= 0)
        {
            layerLocked[layer] = false;
            
        }
        else
        {
            layerLocked[layer] = true;
        }

        if (Animator == null || (layer+1)>Animator.layerCount)
        {
            return;//TODO error
        }
        if (animation == EAnimation.NONE)
        {
            DefaultAnimation(layer);
            return;
        }
        if (layerLocked[layer] && !bypassLock)
        {
            return;
        }
        layerLocked[layer] = lockLayer;
        if (lockLayer)
        {
            if (lockDuration < 0)
            {
                AnimatorClipInfo[] clipInfo = Animator.GetCurrentAnimatorClipInfo(0);
                if(clipInfo.Length>0)
                    lockDuration = clipInfo[0].clip.length;
            }
            layerLockTimerList[layer] = lockDuration;
            Animator.Play(Enum.GetName(typeof(EAnimation), animation), layer, 0);//reset animation
        }
        
        //if (currentAnimations[layer] == animation)
        //{
        //    return;
        //}
        //Animator.SetFloat("Speed", speed);
        currentAnimations[layer] = animation;
        //this.Animator.CrossFade(Enum.GetName(typeof(EAnimation), animation), crossfade,layer);
        
        Animator.Play(Enum.GetName(typeof(EAnimation), animation),layer);

    }
}