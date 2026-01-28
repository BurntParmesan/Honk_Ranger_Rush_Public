using System;
using System.Collections.Generic;
using UnityEngine;
// File Created: 26/01/27
// Author: Filipe Botelho
// This file will manage the animations of ever entitie in the game
//
public enum EAnimation
{ 
    Idle1,Idle2,
    MoveForward, MoveBackward, MoveLeft, MoveRight,
    //SwingAttack, RangedAttack, BiteAttack, KickAttack, JabAttack, SpeacialAttack,
    MeleeAttack1, MeleeAttack2, MeleeAttack3, SpeacialMeleeAttack1, SpeacialMeleeAttack2,
    RangedAttack1, RangedAttack2, RangedAttack3,SpeacialRangedAttack1,SpeacialRangerAttack2,
    //player animations
    SwitchWeapon,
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
    private Action<int> DefaultAnimation;

    private Dictionary<int,Dictionary<EAnimation,bool>> currenAnim;

    protected void InitAnimatorManager(EAnimation startingAnimation, Animator animator, Action<int> defaultAnimation)
    {
        Animator = animator;
        layerLocked = new bool[Animator.layerCount];
        currentAnimations = new EAnimation[Animator.layerCount];
        DefaultAnimation = defaultAnimation;
        Array.Fill(currentAnimations, startingAnimation);
    }
    public EAnimation GetCurrentAnimation(int layer)
    { 
        return currentAnimations[layer];
    }
    public void SetLockedLayer(int layer, bool lockLayer)
    {
        layerLocked[layer]= lockLayer;
    }
    public void Play(EAnimation animation,int layer,bool lockLayer=false,bool bypassLock=false,float crossfade=0.2f)
    {
        if (Animator == null)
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

        currentAnimations[layer] = animation;
        this.Animator.CrossFade(Enum.GetName(typeof(EAnimation), animation), crossfade,layer);
    }
}