
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManagerScript : MonoBehaviour
{
    [SerializeField] TMP_Text nightLabel;
    [SerializeField] TMP_Text dialogueText;
    [SerializeField] TMP_Text nameText;
    [SerializeField] GameObject barScreen;

    [SerializeField] GameObject drinkStationScreen;

    [SerializeField] DrinkStation drinkStation;

    [SerializeField] GameObject endScreen;

    [SerializeField] List<Patron> patrons;
    public List<Patron> Patrons => patrons; //read only patrons list for notebook

    [SerializeField] int nightCount = 3;

    [SerializeField] string titleSceneName;

    [SerializeField] GameObject PatronVisual;

    [SerializeField] Image patronImage;

    [SerializeField] GameObject dialogueBox;

    [SerializeField] GameObject drinkStationButton;

    [SerializeField] Image endingImage;
    [SerializeField] Sprite goodEndingSprite;
    [SerializeField] Sprite badEndingSprite;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clickSound;
    [SerializeField] private AudioClip textSound;

    //[SerializeField] GameObject barButton;

    NightDialogue tonight;
    List<DialogueLine> currentLines; //the lines of dialogue that must be shown right now! retrieve from the patron
    int currentLineIndex;

    [SerializeField] List<GameObject> replyButtons; 
    [SerializeField] List<TMP_Text> replyTexts;

    int currentPatronIndex = 0;

    Exchange currentExchange;

    int currentExchangeIndex;

    List<Reply> shownReplies;

    int currentNight = 1;//maybe will use

    int ending = 0;

    bool linesFinished;

    bool perfectDrink;

    //[SerializeField] string titleSceneName;

    //[SerializeField] string gameSceneName;

    enum Phase { NightStart, WaitingForPatron, TakingOrder, MakingDrink, Talking, ChoosingResponse, Reacting, PatronLeaving, NightEnd }
    Phase phase;
    //bool drinkCorrect;
    //bool responseCorrect;

    Patron currentPatron;

    public void showBarScreen()
    {
        drinkStationScreen.SetActive(false);
        endScreen.SetActive(false);
        barScreen.SetActive(true);
    }

    public void showDrinkStationScreen()
    {
        audioSource.PlayOneShot(clickSound);
        barScreen.SetActive(false);
        endScreen.SetActive(false);
        dialogueBox.SetActive(false);
        drinkStationScreen.SetActive(true);
    }
    public void showEndScreen()
    {
        barScreen.SetActive(false);
        drinkStationScreen.SetActive(false);
        dialogueBox.SetActive(false);
        endScreen.SetActive(true);
    }

    public void sceneChangeTitleScene()
    {
        audioSource.PlayOneShot(clickSound);

        SceneManager.LoadScene(titleSceneName);
    }

    public void startPatronInteraction()
    {
        if (phase != Phase.WaitingForPatron) return;

        drinkStationButton.SetActive(false);
        phase = Phase.TakingOrder;

        currentPatron = patrons[currentPatronIndex];  
        Debug.Log(currentPatron.data.patronName + " walks in!");         

        

        patronImage.sprite = currentPatron.data.portrait;
        patronImage.color = currentPatron.data.placeholderColor;

        tonight = currentPatron.data.nights[currentNight - 1];

        currentLines = tonight.greeting;
        ShowLines(currentLines);

        PatronVisual.SetActive(true);
        showBarScreen();
        
        Debug.Log("They tell you their order");
    }

    public void goToDrinkStation()
    {
        if (phase != Phase.TakingOrder) return;

        audioSource.PlayOneShot(clickSound);

        drinkStationButton.SetActive(false);
        PatronVisual.SetActive(false);
        showDrinkStationScreen();
        drinkStation.Begin(tonight.order);
        phase = Phase.MakingDrink;
        Debug.Log("You're at the drink station. Serve up!");
     
    }

    public void ServeCorrect()
    {
        /*if (phase != Phase.MakingDrink) return;  // ignore clicks at the wrong time
        PatronVisual.SetActive(true);
        showBarScreen();
        phase = Phase.Talking;
        Debug.Log("Right drink! Patron starts talking.");
        //drinkCorrect = true;*/
        perfectDrink = true;
        //barButton.SetActive(true);
    }

    public void ServeIncorrect()
    {
        /*if (phase != Phase.MakingDrink) return;  // ignore clicks at the wrong time
        PatronVisual.SetActive(true);
        showBarScreen();
        phase = Phase.PatronLeaving;
        Debug.Log("Wrong drink! Patron leaves forever");
        //drinkCorrect = false;
        currentPatron.happyCustomer = false;
        PatronLeaves();*/
        perfectDrink = false;
        //barButton.SetActive(true);

    }

    /*public void ServeDrink()
    {
        if (phase != Phase.MakingDrink) return;
        PatronVisual.SetActive(true);
        showBarScreen();
        //phase = Phase.Talking;

        if (perfectDrink)
        {
            //phase = Phase.Talking;
            Debug.Log("Right drink! Patron starts talking.");
            //currentLines = tonight.exchanges[0].lines;
            currentExchangeIndex = 0;
            StartExchange();
        } else
        {
            //phase = Phase.PatronLeaving;
            Debug.Log("Wrong drink! Patron leaves forever");
            phase = Phase.Reacting;
            currentLines = tonight.incorrectDrink;
            currentPatron.happyCustomer = false;
            ShowLines(currentLines);
        }
        //ShowLines(currentLines);
        dialogueBox.SetActive(true);

    }*/

    public void ServeDrink(bool drinkWasCorrect)
    {
        if (phase != Phase.MakingDrink) return;
        PatronVisual.SetActive(true);
        showBarScreen();

        if (drinkWasCorrect)
        {
            currentExchangeIndex = 0;
            StartExchange();
        }
        else
        {
            phase = Phase.Reacting;
            currentPatron.happyCustomer = false;
            ShowLines(tonight.incorrectDrink);
        }
    }

    public void StartExchange()
    {
        if (currentExchangeIndex >= tonight.exchanges.Count)
        {
            currentPatron.nightsCompleted++;
            LeaveBar();
        } else
        {
            currentExchange = tonight.exchanges[currentExchangeIndex];
            phase = Phase.Talking;
            ShowLines(currentExchange.lines);
        }
    }

    public void ChooseResponse(int buttonIndex)
    {
       
        if (phase != Phase.ChoosingResponse) return;

      
        Reply chosen = shownReplies[buttonIndex];

     
        foreach (GameObject button in replyButtons)
        {
            button.SetActive(false);
        }

        if (!chosen.isCorrect)
        {
            currentPatron.happyCustomer = false;
        }


        phase = Phase.Reacting;
        ShowLines(chosen.reaction);
    }


    public void RespondCorrect()
    {
        if (phase != Phase.Talking) return; 
        phase = Phase.PatronLeaving;
        Debug.Log("Correct response! Patron opens up before leaving for the night. They will come back tomorrow!");
        //responseCorrect = true;
        PatronLeaves();

    }

    public void RespondIncorrect()
    {
        if (phase != Phase.Talking) return; 
        phase = Phase.PatronLeaving;
        Debug.Log("Incorrect response! Patron leaves forever.");
        //responseCorrect = false;
        currentPatron.happyCustomer = false;
        PatronLeaves();

    }

    private void PatronLeaves()
    {
        if (phase != Phase.PatronLeaving) return;
        PatronVisual.SetActive(false);
        dialogueBox.SetActive(false);


        currentPatronIndex = findNextPatron(currentPatronIndex+1);
        if (currentPatronIndex == -1) //if there's no more customers left to be served tonight
        {
            phase = Phase.NightEnd;
            EndNight();
        }
        else //if there is another customer
        {
            phase = Phase.WaitingForPatron;
            startPatronInteraction();
        }
        
        
    }

    public int findNextPatron(int givenIndex)
    {
        int nextPatronIndex = givenIndex;

        while (nextPatronIndex < patrons.Count && !patrons[nextPatronIndex].happyCustomer)
        {
            nextPatronIndex++;
        }
        if (nextPatronIndex >= patrons.Count) //if you hit the end of the list and havent hit a happy customer
        {
            return -1; //no next patron
        }
        else
        {
            return nextPatronIndex;
        }
    }

    public int checkForLoss()
    {
        int result = 0;

        foreach(Patron p in patrons)
        {
            if (p.happyCustomer == false)
            {
                result = 1;
            }
        }

        return result;
    }

    public void endGame()
    {
        showEndScreen();
        if (checkForLoss() == 0)
        {
            //good end
            endingImage.sprite = goodEndingSprite;
            Debug.Log("you got the good ending!");
        } else 
        {
            //bad end
            endingImage.sprite = badEndingSprite;
            Debug.Log("you got the bad ending!");
        }
        //there is room to add more endings in the future
    }

    public void EndNight()
    {
        if (phase != Phase.NightEnd) return;
        if (findNextPatron(0) == -1 || currentNight >= nightCount)
        {
            endGame();
        } else
        {
            currentNight++;
            phase = Phase.NightStart;
            StartNight();
        }
        
    }

    public void StartNight()
    {
        Debug.Log("Night " + currentNight);
        if (phase != Phase.NightStart) return;
        //do start stuff
        currentPatronIndex = findNextPatron(0);
        //if (currentPatronIndex != -1)
        //{
            phase = Phase.WaitingForPatron;
        nightLabel.SetText("Night " + currentNight);
        startPatronInteraction();
        //} else
        //{
            //Debug.Log("Game over.");
            //END end
        //}

    }

    void Start()
    {
        currentNight = 1;
        foreach (Patron p in patrons){
            p.happyCustomer = true;
            p.nightsCompleted = 0;
        }
        phase = Phase.NightStart;
        StartNight();
    }

    void ShowLines(List<DialogueLine> lines)
    {
      
        if (lines == null || lines.Count == 0)
        {
            linesFinished = true;
            OnLinesFinished();
            return;
        }
        linesFinished = false;
        currentLines = lines;
        currentLineIndex = 0;
        SetLine(currentLines[currentLineIndex]);
        dialogueBox.SetActive(true);
        CheckIfLastLine();
        //dialogueText.SetText(currentLines[currentLineIndex]);
    }

    void SetLine(DialogueLine line)
    {
        
        //nameText.SetText(line.speaker);
        dialogueText.SetText(line.text);
    }

    public void AdvanceDialogue()   
    {
     
        if (linesFinished) return;

        currentLineIndex++;
        if (currentLineIndex < currentLines.Count)
        {
            SetLine(currentLines[currentLineIndex]);
            CheckIfLastLine();
        } else
        {
            //dialogueBox.SetActive(false);
            linesFinished = true;
            OnLinesFinished();
        }
    }

    public void playClickSound()
    {
        audioSource.PlayOneShot(textSound);
    }

    void LeaveBar()
    {
        phase = Phase.PatronLeaving;
        PatronLeaves();
    }

    void CheckIfLastLine()
    {
        bool isLastLine = currentLineIndex == currentLines.Count - 1;
        bool finishesImmediately = phase == Phase.TakingOrder || phase == Phase.Talking;

        if (isLastLine && finishesImmediately)
        {
            linesFinished = true;
            OnLinesFinished();
        }
    }

    void OnLinesFinished()
    {
        //what happens next depends on what the patron was saying
        switch (phase)
        {
            case Phase.TakingOrder:
       
                drinkStationButton.SetActive(true);
                break;

            case Phase.Talking:
    
                phase = Phase.ChoosingResponse;
                shownReplies = new List<Reply>(currentExchange.replies);
                if (Random.Range(0, 2) == 1)
                {
                    shownReplies.Reverse();
                }
                for (int i = 0; i < replyButtons.Count; i++)
                {
                    if (i < shownReplies.Count)       
                    {
                        replyTexts[i].SetText(shownReplies[i].text);
                        replyButtons[i].SetActive(true);
                    }
                    else                               
                    {
                        replyButtons[i].SetActive(false);
                    }
                }
                
                break;

            case Phase.Reacting:

                if (currentPatron.happyCustomer == false)
                {
                    LeaveBar();
                } else
                {
                    currentExchangeIndex++;
                    StartExchange();
                }
                break;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
