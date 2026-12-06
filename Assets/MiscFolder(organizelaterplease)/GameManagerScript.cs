
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManagerScript : MonoBehaviour
{
    [SerializeField] TMP_Text dialogueText;   
    [SerializeField] GameObject barScreen;

    [SerializeField] GameObject drinkStationScreen;

    [SerializeField] List<Patron> patrons;

    int currentPatronIndex = 0;

    int currentNight = 1;//maybe will use

    enum Phase { NightStart, WaitingForPatron, TakingOrder, MakingDrink, Talking, PatronLeaving, NightEnd }
    Phase phase;
    //bool drinkCorrect;
    //bool responseCorrect;

    Patron currentPatron;

    public void showBarScreen()
    {
        drinkStationScreen.SetActive(false);
        barScreen.SetActive(true);
    }

    public void showDrinkStationScreen()
    {
        barScreen.SetActive(false);
        drinkStationScreen.SetActive(true);
    }

    public void startPatronInteraction()
    {
        if (phase != Phase.WaitingForPatron) return;

        currentPatron = patrons[currentPatronIndex];   // grab the patron from the list
        Debug.Log(currentPatron.name + " walks in!");         // read a field
        //currentPatron.willReturn = true;

        showBarScreen();
        phase = Phase.TakingOrder;
        Debug.Log("They tell you their order");
    }

    public void goToDrinkStation()
    {
        if (phase != Phase.TakingOrder) return;
        showDrinkStationScreen();
        phase = Phase.MakingDrink;
        Debug.Log("You're at the drink station. Serve up!");
     
    }

    public void ServeCorrect()
    {
        if (phase != Phase.MakingDrink) return;  // ignore clicks at the wrong time
        showBarScreen();
        phase = Phase.Talking;
        Debug.Log("Right drink! Patron starts talking.");
        //drinkCorrect = true;
    }

    public void ServeIncorrect()
    {
        if (phase != Phase.MakingDrink) return;  // ignore clicks at the wrong time
        showBarScreen();
        phase = Phase.PatronLeaving;
        Debug.Log("Wrong drink! Patron leaves forever");
        //drinkCorrect = false;
        currentPatron.willReturn = false;
        PatronLeaves();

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
        currentPatron.willReturn = false;
        PatronLeaves();

    }

    private void PatronLeaves()
    {
        if (phase != Phase.PatronLeaving) return;
        currentPatronIndex = findNextPatron(currentPatronIndex+1);
        if (currentPatronIndex == -1)
        {
            //Debug.Log(currentPatronIndex);
            phase = Phase.NightEnd;
            EndNight();
        }
        else
        {
                //Debug.Log(currentPatronIndex);
            phase = Phase.WaitingForPatron;
            startPatronInteraction();
        }
        
        
    }

    public int findNextPatron(int givenIndex)
    {
        int nextPatronIndex = givenIndex;
        while (nextPatronIndex < patrons.Count && !patrons[nextPatronIndex].willReturn)
        {
            nextPatronIndex++;
        }
        if (nextPatronIndex >= patrons.Count)
        {
            return -1;
        }
        else
        {
            return nextPatronIndex;
        }
    }

    public void EndNight()
    {
        if (phase != Phase.NightEnd) return;

        if (currentNight < 3)
        {
            currentNight++;
            phase = Phase.NightStart;
            StartNight();
        }
        else
        {
            Debug.Log("Game over.");
            //END end
        }
    }

    public void StartNight()
    {
        Debug.Log("Night " + currentNight);
        if (phase != Phase.NightStart) return;
        //do start stuff
        currentPatronIndex = findNextPatron(0);
        if (currentPatronIndex != -1)
        {
            phase = Phase.WaitingForPatron;
            startPatronInteraction();
        } else
        {
            Debug.Log("Game over.");
            //END end
        }

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (Patron p in patrons){
            p.willReturn = true;
        }
        phase = Phase.NightStart;
        StartNight();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
