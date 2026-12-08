using UnityEngine;
using TMPro;
using TMPro.EditorUtilities;
using Unity.VisualScripting;
using System;
using UnityEditor.Search;
using System.IO;


public class InputHandler : MonoBehaviour
{
    private TMP_Text  text;                                     //text.text is each symbol written by the player displayed with color

    private string colorlessText;                               //colorlessText is each symbol without the color tags
    [SerializeField] bool uiUpdated = true;                     //bool indicating whether the UI has been updated and the input handler needs to reset the word
                                                                //To be called by game functionality

    [SerializeField] bool inUse = false;                        //bool indicating whether the InputHandler should be reading inputs
                                                                //To be called by game functionality - do not want to read inputes without a typing text box nor the game running!     
    private UIHandler uiHandler;                                //Refrence to the uiHandler. uiHandler is the broker between Input and Game
    [SerializeField] bool needUpdateWord = false;               //Bool indicating whether the current word is finished and the next word needs to be given

    private string currentWord = null;                          //String storing the current word to be typed

    private int currentWordIndex = 0;                           //Integer storing the current index on where the user wrote the correct characters in the word up to
                                                                //EX: it would be 2 if the word is Apple and the user wrote Aplll

    private int numGreen = 0;                                   //Number of correctly written chars
                                                                //Maye be depreciated in favor of just comparing the indexs and the number of words remaining!

    private bool wordRed = false;                               //Bool indicating whether the characters should always been drawn as red
                                                                //Used when the user has missed more than 1 character

    private int missedChars = 0;

    private float inputStartTime = 0f;

    private static bool isHardcore = false;

    public static bool isLevelEditor = false;

    public static string customLevel = "";
    

    //This script speaks to the UIHandler and ask how the game should be handled
    //THIS SCRIPT SHOULD NOT BE SPEAKING TO THE LEVEL HANDLER!

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(uiHandler == null)
        {
            uiHandler = GetComponent<UIHandler>();

            if(uiHandler == null)
            {
                Debug.LogError("Input handler failed to get UIHandler!");
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        Transform trans;
        UnityEngine.Object[]  temp = null;
        TextAsset asset;
        string path = "";

        trans = UIHandler.GetTypingTextFromCurrentUI();
        //Debug.Log(isLevelEditor);

        if(isLevelEditor == true)
        {
            //Debug.Log("Starting Level Editor!");

            if(uiUpdated == true)
            {
                text = LookForText(trans);

                if(text == null)
                {
                    Debug.LogError("Text is NULL!");
                }

                //Legally, this should be done by the Level Handler, but shit was wonky when I wrote this! - ME
                //text.text = UIHandler.GetAllWordsInLevel();
                path = UIHandler.GetFilePathCustomLevel();

                if(File.Exists(path))
                {
                    text.text = File.ReadAllText(path);
                    colorlessText = text.text;
                }
                else
                {
                    text.text = "";
                    colorlessText = "";
                }
                

                uiUpdated = false;
            }


            foreach (char c in Input.inputString)
            {
                if(c == '\r')
                {
                    //DO NOT ALLOW THE ENTER INPUT TO BE ACCEPTED!
                    //IT BREAKS MANY THINGS NO MATTER HOW MANY TIMES I FIX IT!
                }
                else if (c == '\b') // has backspace/delete been pressed?
                {                        
                    
                    if(colorlessText.Length != 0)
                    {
                        colorlessText = colorlessText.Substring(0, colorlessText.Length - 1);
                    }
                    text.text = colorlessText;

                }
                else
                {
                    colorlessText +=  c;
                    text.text += c;
                    //Debug.Log("\nColorless: " + colorlessText);
                    //Debug.Log("Text.text: " + text.text + "\n");
                }
            }
        }
        else if(trans != null && inUse == true)
        {
            //Inside a normal level!
            //Debug.Log("Green: " + numGreen);
            //Debug.Log("Word Length: " + currentWord);

            //Debug.Log("Playing a normal level!");

            if(uiUpdated == true)
            {
                text = LookForText(trans);

                if(text == null)
                {
                    Debug.LogError("Text is NULL!");
                }

                uiUpdated = false;
            }

            if(text != null)
            {
                if(needUpdateWord == true)
                {
                    //Debug.Log("Need Update Word");
                    //Code that updates the InputHandler with the next word to write + resets everything to default values.
                    uiHandler.UpdateNextWord();
                    currentWord = uiHandler.GetWordToWrite();
                    

                    
                    //Chef text changes to a positve statement!
                    //Tell UI to update his text to a positive one
                    //UI.updateChef(enum pos)
                   

                    //Ending the level check!
                    if(currentWord == null)
                    {
                        //Debug.Log("Current Word is NULL!");
                        uiUpdated = false;
                        inUse = false;
                        needUpdateWord = false;

                        uiHandler.EndLevel(missedChars,inputStartTime);
                        //Send data on missed words etc here!
                        
                        //Reseting the stats recorded! done by parent!
                        
                    }
                    
                    needUpdateWord = false;
                    currentWordIndex = 0;
                    numGreen = 0;
                    colorlessText = "";
                    text.text = "";

                    /*
                    if(currentWord == null)
                    {
                        Debug.Log("Current word is null!");
                    }
                    else
                    {
                        Debug.Log("\n" + currentWord +"\n");
                    }
                    */

                }
                

                foreach (char c in Input.inputString)
                {
                    if(c == '\r')
                    {
                        //DO NOT ALLOW THE ENTER INPUT TO BE ACCEPTED!
                        //IT BREAKS MANY THINGS NO MATTER HOW MANY TIMES I FIX IT!
                    }
                    else if (c == '\b') // has backspace/delete been pressed?
                    {                        
                        
                        if(colorlessText.Length != 0)
                        {
                            colorlessText = colorlessText.Substring(0, colorlessText.Length - 1);
                            RemakeWord();
                        }

                        wordRed = false;

                    }
                    else
                    {
                        if(ValidateText(c) == true)
                        {
                            numGreen++;
                            currentWordIndex++;
                            ColorChar(c,'g');

                            UIHandler.UpdateChefWord(UIHandler.ChefVals.CV_POS);
                        }
                        else
                        {
                            missedChars++;
                            ColorChar(c,'r');

                            //Tell UI to make Chef say something negative/You'll get it next time!
                            //UI.updateChef(enum pos)
                            UIHandler.UpdateChefWord(UIHandler.ChefVals.CV_NEG);

                            if(isHardcore == true)
                            {
                                uiUpdated = false;
                                inUse = false;
                                needUpdateWord = false;

                                uiHandler.EndLevel(missedChars,inputStartTime);
                            }
                            
                           



                        }
                        colorlessText +=  c;
                        //Debug.Log("\nColorless: " + colorlessText);
                        //Debug.Log("Text.text: " + text.text + "\n");
                        
                        
                    }
                }
            }

            if(currentWord != null && numGreen != 0 && numGreen == currentWord.Length)
            {
                //Code thate checks for the win condition/The current word is finished!
                //Debug.Log("\nWord should change!");
                //Debug.Log("Colorless word: " + colorlessText);
                //Debug.Log("Text.text: " + text.text);
                needUpdateWord = true;
            }

        }
        else if(trans == null && inUse == true)
        {
            Debug.LogError("I am meant to be in use but the Typing Box is null?");
        }
    }

    /*
        Given a transform of a UI element, returns the typing box for the user to type in.
        Or null if not found.
    */
    private TMP_Text LookForText(Transform ui)
    {
        TMP_Text text = null;
        //Debug.Log(ui.name);

        text = ui.GetComponent<TMP_Text>();

        if(text == null)
        {
            Debug.Log("Did not find the typing element!");
        }

        return text;
    }

    public void SetUpdateUI(bool val)
    {
        uiUpdated = val;
    }

    public bool GetUpdateUI()
    {
        return uiUpdated;
    }

    public void SetInUse(bool val)
    {
        inUse = val;
    }

    public bool GetInUse(bool val)
    {
        return inUse;
    }

    public void SetNeedsNewWord(bool val)
    {
        needUpdateWord = val;
    }

    public bool GetNeedsNewWord()
    {
        return needUpdateWord;
    }

    public void StopInputHandler()
    {
        inUse = false;
        needUpdateWord = false;
        uiUpdated = false;  

        isLevelEditor = false;

        missedChars = 0;
        inputStartTime = 0;

        text.text = "";
        colorlessText = "";

    }

    public void StartInputHandler()
    {
        inUse = true;

        //Debug.Log(UIHandler.IsCustom());
        if(UIHandler.IsCustom() == false)
        {
            //Debug.Log("AA");
            needUpdateWord = true;
            uiUpdated = true;  

            missedChars = 0;
            inputStartTime = Time.time;
            isLevelEditor = false; 
        }
        else
        {
            isLevelEditor = true;
            uiUpdated = true;  
        }
 

        

    }

    /*
        Checks if the inputted char is the same as the current char in the current word
        Returns false if the index is out of bounds, the user gave an illegal character, or 
        The char is not the same as the current char: a != p
    */
    private bool ValidateText(char word)
    {
        char[] ogWordArray;


        if(currentWord == null)
        {
            Debug.LogError("Validate Text: CurrentWord is null!");
            return false;
        }

        if(currentWordIndex < 0 || currentWordIndex >= currentWord.Length)
        {
            Debug.LogError("InputHandler Validate Text given an out of bounds index!");
            return false;
        }

        if(word == '/' || word == '>' || word == '<' || word == '\\' || word == '\'' || word == '\"' || word == '\t' || word == '\n' || word == '\r')
        {
            Debug.LogError($"User gave an illegal character! The char is: {(int)word}");
            return false;
        }
        
        ogWordArray = currentWord.ToCharArray();

        if(word == ogWordArray[currentWordIndex])
        {
            return true;
        }
        return false;
    }

    /*
        Changes the color of the character to the color sent by validate letter and adds the char to the display text
        return nothing but adds the colored phrase to the visible text
    */
    private void ColorChar(char let, char color)
    {
        if(wordRed == true)
        {
            text.text += "<color=red>" + let + "</color>"; 
            return;
        }

        if(color == 'g')
        {
            text.text += "<color=green>" + let + "</color>";
            return;
        }
        else
        {
            //Default to red
            text.text += "<color=red>" + let + "</color>";
            wordRed = true;
        }

              
    }

    /*
        Remakes the visible word using the colorlessWord as refrence
        text.text = colorlessWord but with color
    */
    private void RemakeWord()
    {
        char[] words = colorlessText.ToCharArray();
        text.text = "";
        currentWordIndex = 0;
        wordRed = false;
        numGreen = 0;
        
        foreach(char c in words)
        {
            if(ValidateText(c) == true)
            {
                ColorChar(c,'g');
                currentWordIndex++;
                numGreen++;
            }
            else
            {
                ColorChar(c,'r');
            }

        }

    }

    public static void SetHardcore()
    {
        if(isHardcore)
        {
            //Debug.Log("Hardcore: false");
            isHardcore = false;
        }
        else
        {
            //Debug.Log("Hardcore: true");
            isHardcore = true;
        }
    }
}
