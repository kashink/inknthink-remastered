using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.UI;
using Steamworks;

public class SelectCharacter : MonoBehaviour
{
    [Header("INPUTS")] [SerializeField] private Sprite[] possibleSprites;
    [SerializeField] private string[] names;
    [SerializeField] private float femaleIndex = 0;
    [SerializeField] private int currentIndex;
    [SerializeField] private JoystickIndex joystickIndex;

    [Header("SELECTION")] [SerializeField] private float delayToChangeSelection = 1;
    [SerializeField] private SpriteRenderer previewSprite;
    [SerializeField] private float selectionSensibility = 1;

    [Header("TEXTS")]
    [SerializeField] private Text characterName;
    [SerializeField] private Text characterSelection;
    [SerializeField] private Text characterCancelSelection;

    [Header("ARROWS")] [SerializeField] private Animator leftArrow;
    [SerializeField] private Animator rightArrow;

    private Sprite selectedSprite;
    private float currentDelayToChangeSelection = 0;
    private bool canChangeSelection = true;

    void Start()
    {
        ResetConfig();
    }

    public void ResetConfig()
    {
        this.characterSelection.gameObject.SetActive(true);
        this.characterCancelSelection.gameObject.SetActive(false);

        if (this.possibleSprites.ElementAtOrDefault(this.currentIndex) == null) this.currentIndex = 0;
        this.previewSprite.sprite = this.possibleSprites[currentIndex];
        this.characterName.text = this.names[currentIndex];
        ResetFemale();
        CharacterSelectionManager.Instance.SetCharacterSelection(this.joystickIndex, null);
    }

    void Update()
    {
        if (this.selectedSprite == null)
        {
            if (this.canChangeSelection)
            {
                float xInput = Input.GetAxisRaw(ControllerUtils.GetButtomName(this.joystickIndex, PlayerAction.Horizontal));
                xInput = xInput >= this.selectionSensibility || xInput <= (this.selectionSensibility * -1) ? xInput : 0;
                if (xInput == 0) xInput = Input.GetAxisRaw(ControllerUtils.GetButtomName(this.joystickIndex, PlayerAction.HorizontalDPad));

                if (xInput != 0)
                {
                    this.canChangeSelection = false;
                    SoundManager.Instance.PlayHover();

                    if (xInput < 0)
                    {
                        this.currentIndex--;
                        this.leftArrow.SetBool("clicked", true);
                        if (this.possibleSprites.ElementAtOrDefault(this.currentIndex) == null) this.currentIndex = this.possibleSprites.Count() - 1;
                    }
                    else
                    {
                        this.currentIndex++;
                        this.rightArrow.SetBool("clicked", true);
                        if (this.possibleSprites.ElementAtOrDefault(this.currentIndex) == null) this.currentIndex = 0;
                    }

                    this.previewSprite.sprite = this.possibleSprites[currentIndex];
                    this.characterName.text = this.names[currentIndex];
                }
            }
            else
            {
                HandleChangeSelectionDelay();
            }

            if (Input.GetButtonDown(ControllerUtils.GetButtomName(this.joystickIndex, PlayerAction.Jump)))
            {
                SoundManager.Instance.PlaySelectChar();
                this.characterCancelSelection.gameObject.SetActive(true);
                this.characterSelection.gameObject.SetActive(false);
                this.leftArrow.gameObject.SetActive(false);
                this.rightArrow.gameObject.SetActive(false);
                this.characterName.fontSize = 24;
                this.selectedSprite = this.possibleSprites[currentIndex];

                switch (this.joystickIndex)
                {
                    case JoystickIndex.Joystick1:
                        SavedData.p1Female = this.currentIndex == this.femaleIndex;
                        break;
                    case JoystickIndex.Joystick2:
                        SavedData.p2Female = this.currentIndex == this.femaleIndex;
                        break;
                }

                CharacterSelectionManager.Instance.SetCharacterSelection(this.joystickIndex, this.selectedSprite);
            }
        } else
        {
            if (Input.GetButtonDown(ControllerUtils.GetButtomName(this.joystickIndex, PlayerAction.Cancel)))
            {
                SoundManager.Instance.PlayReturn();
                this.characterCancelSelection.gameObject.SetActive(false);
                this.characterSelection.gameObject.SetActive(true);
                this.leftArrow.gameObject.SetActive(true);
                this.rightArrow.gameObject.SetActive(true);
                this.characterName.fontSize = 20;
                this.selectedSprite = null;

                ResetFemale();

                CharacterSelectionManager.Instance.SetCharacterSelection(this.joystickIndex, null);
            }
        }
    }

    private void ResetFemale()
    {
        switch (this.joystickIndex)
        {
            case JoystickIndex.Joystick1:
                SavedData.p1Female = false;
                break;
            case JoystickIndex.Joystick2:
                SavedData.p2Female = true;
                break;
        }
    }

    void HandleChangeSelectionDelay()
    {
        this.currentDelayToChangeSelection += 1 * Time.deltaTime;

        if (this.currentDelayToChangeSelection >= this.delayToChangeSelection)
        {
            this.currentDelayToChangeSelection = 0;
            this.leftArrow.SetBool("clicked", false);
            this.rightArrow.SetBool("clicked", false);
            this.canChangeSelection = true;
        }
    }
}
