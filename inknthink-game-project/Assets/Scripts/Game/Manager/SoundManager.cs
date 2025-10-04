using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMOD;
using FMODUnity;

public class SoundManager : MonoBehaviour
{
    [Space()]
    [Header("SFX UI")]
    [SerializeField] GameObject confirm;
    [SerializeField] GameObject startGame;
    [SerializeField] GameObject click;
    [SerializeField] GameObject hover;
    [SerializeField] GameObject returnSFX;
    [SerializeField] GameObject selectChar;
    [SerializeField] GameObject continueSFX;

    [Space()]
    [Header("Player")]
    [SerializeField] GameObject playerJump;
    [SerializeField] GameObject playerSpawn;
    [SerializeField] GameObject playerMove;

    [Header("Pouso")]
    [SerializeField] GameObject player1FirstLand;
    [SerializeField] GameObject player2FirstLand;
    [SerializeField] GameObject playerLandDefaultLow;

    [Header("Death")]
    [SerializeField] GameObject playerDeathCrushed;

    [Space()]
    [Header("VCA")]
    [SerializeField] GameObject pauseVCA;
    List<GameObject> pauseVCAList = new List<GameObject>();

    [Space()]
    [Header("Interactables - Button")]
    [SerializeField] GameObject buttonPressed;
    [SerializeField] GameObject buttonUnpressed;
    [SerializeField] GameObject buttonPainted;

    [Space()]
    [Header("Interactables - Door")]
    [SerializeField] GameObject doorOpening;
    [SerializeField] GameObject doorClosing;
    [SerializeField] GameObject doorPainted;

    [Space()]
    [Header("Interactables - Flag")]
    [SerializeField] GameObject flagIn1;
    [SerializeField] GameObject flagIn2;
    [SerializeField] GameObject flagOut;

    [Space()]
    [Header("Interactables - Teleport")]
    [SerializeField] GameObject teleport;

    [Space()]
    [Header("Interactables - Cracked Tile")]
    [SerializeField] GameObject tileCracking;
    [SerializeField] GameObject tileRestoring;

    [Space()]
    [Header("UI - Score")]
    [SerializeField] GameObject scoreDone;
    [SerializeField] GameObject scoreP1;
    [SerializeField] GameObject scoreP2;

    [Space()]
    [Header("Environment")]
    [SerializeField] GameObject poisonDrip;
    [SerializeField] GameObject lightBlink;
    [SerializeField] GameObject ghost;

    [Space()]
    [Header("Keys")]
    [SerializeField] GameObject keyDoor;
    [SerializeField] GameObject getKey;

    public static SoundManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    #region SFX UI
    public void PlayConfirm()
    {
        GameObject audioInstance = Instantiate(this.confirm);
        Destroy(audioInstance, 2);
    }

    public void PlayStartGame()
    {
        GameObject audioInstance = Instantiate(this.startGame);
        Destroy(audioInstance, 2);
    }

    public void PlayClick()
    {
        GameObject audioInstance = Instantiate(this.click);
        Destroy(audioInstance, 2);
    }

    public void PlayHover()
    {
        GameObject audioInstance = Instantiate(this.hover);
        Destroy(audioInstance, 2);
    }

    public void PlayReturn()
    {
        GameObject audioInstance = Instantiate(this.returnSFX);
        Destroy(audioInstance, 2);
    }

    public void PlaySelectChar()
    {
        GameObject audioInstance = Instantiate(this.selectChar);
        Destroy(audioInstance, 2);
    }

    public void PlayContinueSFX()
    {
        GameObject audioInstance = Instantiate(this.continueSFX);
        Destroy(audioInstance, 2);
    }
    #endregion

    #region Player
    public void PlayPlayerJump()
    {
        GameObject audioInstance = Instantiate(this.playerJump);
        Destroy(audioInstance, 2);
    }

    public void PlayPlayerSpawn()
    {
        GameObject audioInstance = Instantiate(this.playerSpawn);
        Destroy(audioInstance, 2);
    }

    public void PlayPlayerMove()
    {
        GameObject audioInstance = Instantiate(this.playerMove);
        Destroy(audioInstance, 2);
    }

    public void PlayPlayer1FirstLand()
    {
        GameObject audioInstance = Instantiate(this.player1FirstLand);
        Destroy(audioInstance, 2);
    }

    public void PlayPlayer2FirstLand()
    {
        GameObject audioInstance = Instantiate(this.player2FirstLand);
        Destroy(audioInstance, 2);
    }

    public void PlayPlayerLandDefaultLow()
    {
        GameObject audioInstance = Instantiate(this.playerLandDefaultLow);
        Destroy(audioInstance, 2);
    }

    public void PlayPlayerDeathCrushed()
    {
        GameObject audioInstance = Instantiate(this.playerDeathCrushed);
        Destroy(audioInstance, 2);
    }
    #endregion

    #region VCA
    public void StartPauseVCA()
    {
        GameObject audioInstance = Instantiate(this.pauseVCA);
        this.pauseVCAList.Add(audioInstance);
    }

    public void RemovePauseVCA()
    {
        foreach (GameObject audioInstance in this.pauseVCAList)
        {
            Destroy(audioInstance);
        }

        this.pauseVCAList = new List<GameObject>();
    }
    #endregion

    #region Interactables - Button
    public void PlayButtonPressed()
    {
        GameObject audioInstance = Instantiate(this.buttonPressed);
        Destroy(audioInstance, 2);
    }

    public void PlayButtonUnpressed()
    {
        GameObject audioInstance = Instantiate(this.buttonUnpressed);
        Destroy(audioInstance, 2);
    }

    public void PlayButtonPainted()
    {
        GameObject audioInstance = Instantiate(this.buttonPainted);
        Destroy(audioInstance, 2);
    }
    #endregion

    #region Interactables - Door
    public GameObject PlayDoorOpening()
    {
        GameObject audioInstance = Instantiate(this.doorOpening);
        return audioInstance;
    }

    public GameObject PlayDoorClosing()
    {
        GameObject audioInstance = Instantiate(this.doorClosing);
        return audioInstance;
    }

    public GameObject PlayDoorPainted()
    {
        GameObject audioInstance = Instantiate(this.doorPainted);
        return audioInstance;
    }
    #endregion

    #region Interactables - Flag
    public void PlayFlagIn1()
    {
        GameObject audioInstance = Instantiate(this.flagIn1);
        Destroy(audioInstance, 2);
    }

    public void PlayFlagIn2()
    {
        GameObject audioInstance = Instantiate(this.flagIn2);
        Destroy(audioInstance, 2);
    }

    public void PlayFlagOut()
    {
        GameObject audioInstance = Instantiate(this.flagOut);
        Destroy(audioInstance, 2);
    }
    #endregion

    #region Interactables - Teleport
    public void PlayTeleport()
    {
        GameObject audioInstance = Instantiate(this.teleport);
        Destroy(audioInstance, 3);
    }
    #endregion

    #region Interactables - Cracked Time
    public void PlayTileCracking()
    {
        GameObject audioInstance = Instantiate(this.tileCracking);
        Destroy(audioInstance, 5);
    }

    public void PlayTileRestoring()
    {
        GameObject audioInstance = Instantiate(this.tileRestoring);
        Destroy(audioInstance, 5);
    }
    #endregion

    #region UI - Score
    public void PlayScoreDone()
    {
        GameObject audioInstance = Instantiate(this.scoreDone);
        Destroy(audioInstance, 2);
    }

    public void PlayScoreP1()
    {
        GameObject audioInstance = Instantiate(this.scoreP1);
        Destroy(audioInstance, 0.2f);
    }

    public void PlayScoreP2()
    {
        GameObject audioInstance = Instantiate(this.scoreP2);
        Destroy(audioInstance, 0.2f);
    }
    #endregion

    #region Environment
    public void PlayPoisonDrip()
    {
        GameObject audioInstance = Instantiate(this.poisonDrip);
        Destroy(audioInstance, 5);
    }

    public void PlayLightBlink()
    {
        GameObject audioInstance = Instantiate(this.lightBlink);
        Destroy(audioInstance, 10);
    }

    public void PlayGhost()
    {
        GameObject audioInstance = Instantiate(this.ghost);
        Destroy(audioInstance, 10);
    }
    #endregion

    #region Keys
    public void PlayKeyDoor()
    {
        GameObject audioInstance = Instantiate(this.keyDoor);
        Destroy(audioInstance, 15);
    }

    public void PlayGetKey()
    {
        GameObject audioInstance = Instantiate(this.getKey);
        Destroy(audioInstance, 3);
    }
    #endregion
}
