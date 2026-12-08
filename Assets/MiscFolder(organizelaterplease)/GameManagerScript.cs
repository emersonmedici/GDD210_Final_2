
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManagerScript : MonoBehaviour
{
    [SerializeField] TMP_Text dialogueText;
    [SerializeField] TMP_Text nameText;
    [SerializeField] GameObject barScreen;

    [SerializeField] GameObject drinkStationScreen;

    [SerializeField] GameObject endScreen;

    [SerializeField] List<Patron> patrons;

    [SerializeField] int nightCount = 3;

    [SerializeField] string titleSceneName;

    [SerializeField] GameObject PatronVisual;

    [SerializeField] Image patronImage;

    [SerializeField] GameObject dialogueBox;

    [SerializeField] GameObject drinkStationButton;

    [SerializeField] GameObject barButton;

    NightDialogue tonight;
    List<DialogueLine> currentLines; //the lines of dialogue that must be shown right now! retrieve from the patron
    int currentLineIndex;

    [SerializeField] List<GameObject> replyButtons;  // drag both buttons in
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
        SceneManager.LoadScene(titleSceneName);
    }

    public void startPatronInteraction()
    {
        if (phase != Phase.WaitingForPatron) return;

        drinkStationButton.SetActive(false);
        phase = Phase.TakingOrder;

        currentPatron = patrons[currentPatronIndex];   // grab the patron from the list
        Debug.Log(currentPatron.data.patronName + " walks in!");         // read a field

        //ShowLines(new List<string> { "Welcome to the bar.", "I'll have something strong.", "It's been a long death." });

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
        drinkStationButton.SetActive(false);
        PatronVisual.SetActive(false);
        showDrinkStationScreen();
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
        barButton.SetActive(true);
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
        barButton.SetActive(true);

    }

    public void ServeDrink()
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

    }

    public void StartExchange()
    {
        if (currentExchangeIndex >= tonight.exchanges.Count)
        {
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
        // 1. Ignore clicks unless we're actually waiting for a reply
        if (phase != Phase.ChoosingResponse) return;

        // 2. Work out which reply the clicked button was showing
        Reply chosen = shownReplies[buttonIndex];

        // 3. The choice is made, so remove the buttons
        foreach (GameObject button in replyButtons)
        {
            button.SetActive(false);
        }

        // 4. A wrong reply means this patron won't come back
        if (!chosen.isCorrect)
        {
            currentPatron.happyCustomer = false;
        }

        // 5. Show the patron's reaction to this specific reply
        phase = Phase.Reacting;
        ShowLines(chosen.reaction);
    }


    public void RespondCorrect()
    {
        if (phase != Phase.Talking) return;  // ignore clicks at the wrong time
        phase = Phase.PatronLeaving;
        Debug.Log("Correct response! Patron opens up before leaving for the night. They will come back tomorrow!");
        //responseCorrect = true;
        PatronLeaves();

    }

    public void RespondIncorrect()
    {
        if (phase != Phase.Talking) return;  // ignore clicks at the wrong time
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
            Debug.Log("you got the good ending!");
        } else 
        {
            //bad end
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
            startPatronInteraction();
        //} else
        //{
            //Debug.Log("Game over.");
            //END end
        //}

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentNight = 1;
        foreach (Patron p in patrons){
            p.happyCustomer = true;
        }
        phase = Phase.NightStart;
        StartNight();
    }

    void ShowLines(List<DialogueLine> lines)
    {
        // store the lines, set the index to 0, show the box, put line 0 in the text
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
        // put line.speaker in the name text, line.text in the dialogue text
        //nameText.SetText(line.speaker);
        dialogueText.SetText(line.text);
    }

    public void AdvanceDialogue()   // public: the DialogueBox button calls this
    {
        // move to the next line
        // if there is one: show it
        // if not: hide the box, then call OnLinesFinished()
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
        // switch on phase: what happens next depends on what the patron was saying
        switch (phase)
        {
            case Phase.TakingOrder:
                // the order is done: show the drink station button
                drinkStationButton.SetActive(true);
                break;

            case Phase.Talking:
                // the conversation is done: show the two response buttons
                phase = Phase.ChoosingResponse;
                shownReplies = new List<Reply>(currentExchange.replies);
                if (Random.Range(0, 2) == 1)
                {
                    shownReplies.Reverse();
                }
                for (int i = 0; i < replyButtons.Count; i++)
                {
                    if (i < shownReplies.Count)        // is there a reply for this button?
                    {
                        replyTexts[i].SetText(shownReplies[i].text);
                        replyButtons[i].SetActive(true);
                    }
                    else                               // no reply for this button, so hide it
                    {
                        replyButtons[i].SetActive(false);
                    }
                }
                
                break;

            case Phase.Reacting:
                // their reaction is done: the patron leaves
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
