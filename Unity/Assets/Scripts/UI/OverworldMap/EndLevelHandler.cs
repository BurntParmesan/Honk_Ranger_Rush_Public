using UnityEngine;
using HonkSceneTools;
using PrimordialInterfaces;
using static PrimordialInterfaces.IInteractable;

// File Created: 25/10/06
// Author: Filipe Botelho
// This file will Handle the logic for triggering the end of level and overworld map display
//
//TODO handle what happends to the player here (despawn,imune to dmg etc.) using gm

// Ver 0.0.2: 07/10/2025: Daniel Azevedo
// +Disabled the player instead of destroying it
// -Removed what i just did lol ^ but added comments

// Ver 0.0.3: 07/10/2025: Filipe Botelho
// + added a check if the node was a boss level to load a new map

// Ver 0.0.4: 07/10/2025: Felix Turgeon
// + Added call to disable player controls,to prevent input events firing to non-existent player

// Ver 0.0.5: 24/10/2025: Michael Vogl
// + Replaced old scene management interface with HonkScenes

// Ver 0.0.6: 27/01/2026: Michael Vogl
// + updated load scene call to trigger save after load

// Ver 0.0.7: 05/02/2026: Filipe Botelho
// + added ProgressionManager.Instance.IncrementProgression()

// Ver 0.0.8: 13/02/2026: Felix Turgeon
// +fixed bug where player could end level multiple times

// Ver 0.0.9: 02/27/2025: Daniel Azevedo
// + Added tutorial support

// Ver 0.1.0: 03/18/2026: Filipe Botelho
// + fix to destroy player on end level

// Ver 0.1.1: 03/29/2026: Filipe Botelho
// + final boss logic

// Ver 0.1.2: 03/30/2026: Felix Turgeon
// + Fixed bug where tutorial counted towards level progress
public class EndLevelHandler : MonoBehaviour, IInteractable
{
    IInteractable.STitleAndBodyTextForUI titleAndBody = new IInteractable.STitleAndBodyTextForUI();
    private void OnTriggerEnter(Collider other)
    {
       
    }
    void Start()
    {
        SetTitleAndBodyText();

    }
    void TriggerEndLevel()
    {
        Destroy(FindFirstObjectByType<PlayerObject>().gameObject);
        ProgressionManager.Instance.IncrementProgression();

        if (GameManager.Instance.inTutorial)
        {
            GameManager.Instance.inTutorial = false;
            GameManager.Instance.playCameraAnimation = true;
            GameManager.Instance.LoadScene(HonkScenes.Game, true, false, false, true);
            //Reset progression before going to game
            ProgressionManager.Instance.ResetProgression();
            GameManager.Instance.ResetPlayerInstance();
            TutorialManager.Instance.RemoveUI();
        }
        else if(GameManager.Instance.currentBiome != EBiome.StJohn)
        {
            ScorekeeperManager.AddToScoreHandler("levelsBeat", 1);

            if (OverworldMapManager.Instance.currentNodeType != ENodeType.Boss)
            {
                OverworldMapManager.Instance.ShowMap();
                GameManager.Instance.PlayerInstance.shouldRespawn = true;
            }
            else
            {
                //load new map when boss is defeated
                GameManager.Instance.LoadScene(HonkScenes.Game, true, false, false, true);
            }
        }
        else
        {
            //used for final boss
            OverworldMapManager.Instance.ShowMap();
            GameManager.Instance.PlayerInstance.shouldRespawn = true;
        }

        this.gameObject.SetActive(false);
    }

    public void SetTitleAndBodyText(STitleAndBodyTextForUI titleAndBody = new STitleAndBodyTextForUI())
    {
        this.titleAndBody.title = (titleAndBody.title == default || titleAndBody.title == null)? "Exit Level" : titleAndBody.title;
        this.titleAndBody.body = (titleAndBody.body == default || titleAndBody.body == null) ? "Exit this level and move to the next." : titleAndBody.body;
    }

    public IInteractable.STitleAndBodyTextForUI GetTitleAndBodyText()
    {
        return this.titleAndBody;
    }

    public void Interact(GameObject interactor = null)
    {
        TriggerEndLevel();
    }

    public bool DisplayInteractBind()
    {
        return true;
    }
}