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
    //TODO may switch to map<layer,map<animation,locked>> or List<SAnimationData>
    private EAnimation[] currentAnimations;
    private bool[] layerLocked;
    private Dictionary<int, Dictionary<bool, float>> layerLockedList = new Dictionary<int, Dictionary<bool, float>>();
    private Action<int> DefaultAnimation;

    //private Dictionary<int,Dictionary<EAnimation,bool>> currenAnim;

    public void InitAnimatorManager(EAnimation startingAnimation, Animator animator, Action<int> defaultAnimation)
    {
        //Animator = animator;
        //layerLocked = new bool[Animator.layerCount];
        //currentAnimations = new EAnimation[Animator.layerCount];
        DefaultAnimation = defaultAnimation;
        //Array.Fill(currentAnimations, startingAnimation);
        InitAnimatorManager(startingAnimation, animator);


    }
    public void InitAnimatorManager(EAnimation startingAnimation, Animator animator)
    {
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
    public void Play(EAnimation animation,int layer,bool lockLayer=false,bool bypassLock=false,float crossfade=0.2f,float speed=1)
    {
        AnimatorStateInfo animStateInfo = Animator.GetCurrentAnimatorStateInfo(layer);
        float NTime = animStateInfo.normalizedTime;
        layerLocked[layer] = (NTime > 1.0f) ? false : layerLocked[layer];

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

        if (currentAnimations[layer] == animation)
        {
            return;
        }
        //Animator.SetFloat("Speed", speed);
        currentAnimations[layer] = animation;
        //this.Animator.CrossFade(Enum.GetName(typeof(EAnimation), animation), crossfade,layer);
        Animator.Play(Enum.GetName(typeof(EAnimation), animation),layer);
    }
    void AddLayerLockedList(Dictionary<int, Dictionary<bool,float>> dictionary, int key, bool keyLock,float duration)
    {
        if (!dictionary.ContainsKey(key))
            dictionary.Add(key, new Dictionary<bool,float>());

        dictionary[key].Add(keyLock,duration);
    }
}