using System;
using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;
using EasyTextEffects.Effects;
using EasyTextEffects;
using System.IO;
using Unity.VisualScripting;




public class UIHandler : MonoBehaviour
{
    private static UIHandler self = null;
    [SerializeField] Canvas menus;

    [SerializeField] static String nameOfTypingBox = "Typing";
    [SerializeField] static String nameOfWordBox = "Word";

    [SerializeField] static String nameOfResultsBox = "Score";

    [SerializeField] static String nameOfChefBox = "Chef Text";

    [SerializeField] static String nameOfHardcoreToggle = "Toggle";

    [SerializeField] static String nameOfSlider = "Slider";
    [SerializeField] static String nameCustomLevel = "customLevel";

    //[SerializeField] Toggle toggle;
    private static Transform[] elements; 
    
    private LevelHandler levelHandler;
    private InputHandler inputHandler;

    private static List<string> chefPosWords;
    private static List<string> chefNegWords; 

    private static int levelDifficulty = 0;

    private static Slider slider = null;

    private static Transform sliderTransform = null;

    private static string filePath;


   

    
    public enum ChefVals
    {
        CV_POS = 0,
        CV_NEG,
    }


    void Start()
    {
        if(self == null)
        {
            self = this;
        }
        else
        {
            Debug.LogError("DUPLICATE UIHANDLER FOUND!");
            Destroy(this);
        }

        chefPosWords = new List<string>();
        chefNegWords = new List<string>();
        
        if(elements == null)
        {
            elements = menus.GetComponentsInChildren<Transform>(true);
            if(elements == null)
            {
                Debug.LogError("UI Handler failed to get elements in the Canvas!");
            }
        }

        if(levelHandler == null)
        {
            levelHandler = GetComponent<LevelHandler>();
            if(levelHandler == null)
            {
                Debug.LogError("UIhandler failed to get LevelHandler!");
            }
        }

        if(inputHandler == null)
        {
            inputHandler = GetComponent<InputHandler>();
            if(inputHandler == null)
            {
                Debug.LogError("UIHandler failed to find the InputHandler!");
            }
        }

        filePath = Path.Combine(Application.persistentDataPath,"Levels", nameCustomLevel + ".txt");

       

        /*
        if(toggle == null)
        {
            toggle = GetToggle();
            if(toggle == null)
            {
                Debug.LogError("Failed to find refrence to Hardcore Toggle!");
            }
        }
        */
    }
    
    /*
    private static Toggle GetToggle()
    {
        if(elements == null)
        {
            Debug.LogError("Cannot look for Toggle when elements is null!");
            return null;
        }

        foreach(Transform element in elements)
        {
            //Debug.Log(element.name);
            if(string.Equals(element.name,nameOfHardcoreToggle))
                return element.GetComponent<Toggle>();
        }
        
        return null;
    }
    */



    /*
    public void ToEasyLevel()
    {
        DeactivateThenActivate(GetTransformByName("Level Easy"));
    }

    public void ToMediumLevel()
    {
        DeactivateThenActivate(GetTransformByName("Level Medium"));
    }

    public void ToHardLevel()
    {
        DeactivateThenActivate(GetTransformByName("Level Hard"));
    }
    */

    /*
    public void ToTutorial()
    {
        Transform thing;
        thing = GetTransformByName("Tutorial Menu");

        if(thing == null)
        {
            //Debug.LogError("Failed to find the Tutorial Menu!");
            return;
        }

        //Debug.Log("Found component: " + thing.name);

        DeactivateThenActivate(thing);
        
    }
    */

    public static void SliderChange()
    {
        Transform trans;
        levelDifficulty = (int) GetSlider().value;

        trans = GetSliderTextTransform();

        if(trans != null)
        {
            trans.GetComponent<TMP_Text>().text = levelDifficulty.ToString();
            
        }
        else
        {
            Debug.LogError("Failed to find the text box for Slider's Difficulty!");
        }
    }

    public static void ToggleHardcoreMode()
    {
        InputHandler.SetHardcore();
    }

    public void ReturnToLevelSelect()
    {
        DeactivateThenActivate(GetTransformByName("Level Select"));
        EndLevel(-1,-1);
    }

    public void ToTestLevel()
    {
        //Debug.Log("Level Test " + levelDifficulty.ToString());
        DeactivateThenActivate(GetTransformByName("Level Test"));
        StartLevel("Level Test " + levelDifficulty.ToString());
    }

    public void ToSunnySideEggs()
    {
        //Debug.Log("ASDASDASDASASASDASD");
        DeactivateThenActivate(GetTransformByName("Level sunnyEggs"));
        StartLevel("SunnySideEggs " + levelDifficulty.ToString());
    }

    public void ToLevel1()
    {
        DeactivateThenActivate(GetTransformByName("Level 1"));
        StartLevel("Level 1 " + levelDifficulty.ToString());
    }

    public void ToLevelCream()
    {
        DeactivateThenActivate(GetTransformByName("Level Cream"));
        StartLevel("cream " + levelDifficulty.ToString());
    }

    public void ToCustomLevel()
    {
        DeactivateThenActivate(GetTransformByName("Actual Custom Level"));
        StartLevel(nameCustomLevel);
    }

    /*
    public void ToTestLevel2()
    {
        DeactivateThenActivate(GetTransformByName("Level Test 2"));
        StartLevel("Level Test" + levelDifficulty.ToString());
    }

    public void ToTestLevel3()
    {
        DeactivateThenActivate(GetTransformByName("Level Test 3"));
        StartLevel("Level Test" + levelDifficulty.ToString());
    }
    */

    public static void SaveLevelEditor()
    {
        Transform trans;
        TMP_Text text;
        List<string> words;
        string final = "";
        int count = 0;
        string directory;

        if(filePath == null)
        {
            Debug.LogError("File Path to save to is NULL!");
            return;
        }

        //Debug.Log("File Path: " + filePath);

        trans = GetTypingTextFromCurrentUI();

        if(trans == null)
        {
            Debug.LogError("Typing box is NULL when trying to save level editor!");
            return;
        }

        text = trans.GetComponent<TMP_Text>();

        if(text == null)
        {
            Debug.LogError("Typing box text is NULL in save level!");
            return;
        }

        words = new List<string>(text.text.Split(","));

        foreach(string word in words)
        {
            if(word.Length == 0)
            {
                Debug.Log("WORD LENGTH WAS 0! SKIPPING!");
                continue;
            }
            final = final + word + ",";
            count++;
        }
        if(final.Length > 1)
            final = final.Substring(0,final.Length-1);

        if(count <= 1 || count > final.Length)
        {
            Debug.Log("Cannot save level, edge case of size!");
            Debug.Log("Count: " + count + "\nfinal: " + final +"finalLength: " + final.Length);
            AlertNoSave();
            return;
        }
         
        
        directory = Path.GetDirectoryName(filePath);
        
        if(!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }
        


        try
        {
            if(File.Exists(filePath))
            {
                //Debug.Log("File to save custom level exist! Appending to it!");

                using (StreamWriter writer = new StreamWriter(filePath,false))
                {
                    writer.Write(final);
                }
            }
            else
            {
                //Debug.Log("File does not exist to save to! Creating it!");

                using (StreamWriter writer = new StreamWriter(filePath,false))
                {
                    writer.Write(final);
                }
            }
        }
        catch(IOException e)
        {
            Debug.LogError("File Operation error!\n" + e.Message);
        }
        Debug.Log("Level Saved Successfully!");
        ShutOffAlerts();
        //Debug.Log("");
        
    }

    

    public void ToLevelSelect()
    {
        LevelHandler.SetCustom(false);
        DeactivateThenActivate(GetTransformByName("Level Select"));   
    }

    
    /*
        Called by InputHandler when the game ends normally.
        Recieves number of mistakes made and the time when the input manager was started for grading
        When a level is ended early, use this function but give numCharMistakes -1
        When it recieves -1 that means another UI button is trying to move the game to somewhere that is not the results screen
        Such as the level select menu
        This function then just needs to stop the game!
    */
    public void EndLevel(int numCharMistakes, float levelStartTime)
    {
        Transform element;
        string endText;
        TMP_Text text;
        //Debug.Log("Level is over!");

        
        levelHandler.SetInLevel(false);
        LevelHandler.SetCustom(false);
        
        if(numCharMistakes == -1)
        {
            //LevelHandler.SetCustom(false);
            goto skip;
        }

        //Need to then open the UI to the results screen!
        DeactivateThenActivate(GetTransformByName("Results")); 

        element = GetActiveUI();

        //Debug.Log("Element name: " + element.name);

        if(element != null)
        {
            
            endText = "You made: " + numCharMistakes + " mistakes!\nYou took " +  ((Time.time - levelStartTime)).ToString("0.##") + " seconds!"; 
            
            element = GetNamedTextFromCurrentUI("Score");

            if(element == null)
            {
                Debug.LogError("Text element is NULL!");
                return;
            }

            text = element.GetComponent<TMP_Text>();
            
            if(text == null)
            {
                Debug.LogError("TMP_Text component came back NULL!");
                return;
            }

            text.text = endText;

        }
        else
        {
            Debug.LogError("Failed to find the active UI for results!");
        }

        skip:

        levelHandler.StopLevelHandler();
        inputHandler.StopInputHandler();
    }



    /*
        Recieves a string that is the name of the screen to go to. IE "Home"
        Deactives the current level + stops the input manager. Does not change the UI menu!
        Returns nothing.
        Not currently used, end level has taken over use cases
    */
    public void StopLevel(String levelName)
    {
        Transform level;
        level = GetTransformByName(levelName);

        if(level == null)
        {
            Debug.LogError("Stop Level failed to find a level! Nothing could be stopped!");
            return;
        }

        inputHandler.StopInputHandler();
        levelHandler.StopLevelHandler();
    }

    /*
        Recieves a string that is the name of a level. Iterates through the array for the matching level.
        Tells that level to start + starts the input manager.
        Returns nothing.
    */
    public void StartLevel(String levelName)
    {
        /*
        Transform level;
        level = GetTransformByName(levelName);

        if(level == null)
        {
            Debug.LogError("Start Level failed to find a level! Nothing was started!");
            return;
        }
        */

        //Must call the stack in this order!
        inputHandler.StartInputHandler();
        levelHandler.StartLevelHandler(levelName);
    }

    public void ToLevelEditor()
    {
        DeactivateThenActivate(GetTransformByName("Custom Level"));

        //Must start the level before the input handler for custom level!
        LevelHandler.SetCustom(true);
        levelHandler.StartLevelHandler("custom");

        inputHandler.StartInputHandler();
    }

    static public void UpdateChefWord(ChefVals val)
    {
        Transform chefBox;
        TMP_Text text;
        UnityEngine.Object[] file;
        String temp = "";
        int c;
        TextEffect te;


        chefBox = GetChefTextFromCurrentUI();

        if(chefBox == null)
        {
            Debug.LogError("Failed to find the chef's box!");
            return;
        }

        text = chefBox.GetComponent<TMP_Text>();

        if(text == null)
        {
            Debug.LogError("Failed to find the chef box's TMP_Text component!");
            return;        
        }
        


        switch(val)
        {
            case ChefVals.CV_POS:

                if(chefPosWords.Count == 0)
                {
                    //Load it
                    file = Resources.LoadAll("Chef/Jeers Good",typeof(TextAsset));
                    //file[0] = Good!,Love!

                    for(c = 0;c < file[0].ToString().Length;c++)
                    {
                        
                        if(file[0].ToString()[c].CompareTo(',') != 0)
                        {
                            temp = temp + file[0].ToString()[c];
                        }
                        else
                        {
                            //Hit a csv spot
                            chefPosWords.Add(temp);
                            temp = "";
                        }
                    }
                    chefPosWords.Add(temp);
                }

                
                if(UnityEngine.Random.Range(0,10) < 6)
                {
                    c = UnityEngine.Random.Range(0,chefPosWords.Count);
                    text.text = chefPosWords[c];
                }

                te = text.GetComponent<TextEffect>();


                if(te != null)
                {
                    te.StopAllEffects();
                    te.Refresh();
                    te.StartManualEffect("green");
                    
                }
                else
                {
                    Debug.LogError("Bad Jeer TE is NULL!");
                }
                


                break;

            case ChefVals.CV_NEG:
               
                if(chefNegWords.Count == 0)
                {
                    //Load it
                    file = Resources.LoadAll("Chef/Jeers Bad",typeof(TextAsset));
                    //file[0] = Good!,Love!

                    for(c = 0;c < file[0].ToString().Length;c++)
                    {
                        
                        if(file[0].ToString()[c].CompareTo(',') != 0)
                        {
                            temp = temp + file[0].ToString()[c];
                        }
                        else
                        {
                            //Hit a csv spot
                            chefNegWords.Add(temp);
                            temp = "";
                        }
                    }
                    chefNegWords.Add(temp);
                }

                if(UnityEngine.Random.Range(0,10) < 4)
                {
                    c = UnityEngine.Random.Range(0,chefNegWords.Count);
                    text.text = chefNegWords[c];
                }

                te = text.GetComponent<TextEffect>();


                if(te != null)
                {
                    te.StopAllEffects();
                    te.Refresh();
                    te.StartManualEffect("red");
                }
                else
                {
                    Debug.LogError("Bad Jeer TE is NULL!");
                }

                break;
            
            default:

                Debug.Log("Chef has no state for this!");
                break;
        }
    }



    /*
        Returns the next word or null
    */
    public string GetWordToWrite()
    {
        return levelHandler.GetWordToWrite();
    }

    /*
        Prompts the Level Handler for the next word then sets the text of the Word Text to that word
    */

    public void UpdateNextWord()
    {
        Transform wordBox = GetWordTextFromCurrentUI();
        String word = null;
        TMP_Text temp = null;

        if(wordBox == null)
        {
            Debug.LogError("There is no word text box!");
            return;
        }

        levelHandler.UpdateWord();
        word = levelHandler.GetAndUpdateWordToWrite();

        if(word == null)
        {
            //Debug.LogError("There is no word to write! Defaulting to NULL!");
            word = "NULL!";
        }

        temp = wordBox.GetComponent<TMP_Text>();

        if(temp == null)
        {
            Debug.LogError("Failed to get wordBox's TMP_Text component!");
            return;
        }

        temp.text = word;
        
    }

    /*
        Iterates through the elment list to find the Results Text in the current active UI elements
        Returns the result's transform or NULL
    */
    public static Transform GetResultsTextFromCurrentUI()
    {
        Transform currentActive = GetActiveUI();
        
        
        foreach(Transform element in currentActive)
        {
            
            if(string.Equals(element.name,nameOfResultsBox))
            {
                return element;
            }

        }

        return null;
    }


    /*
        Recieves the name of a transform
        Returns the named transform or NULL
    */
    public static Transform GetNamedTextFromCurrentUI(string name)
    {
        Transform currentActive = GetActiveUI();

        foreach(Transform element in currentActive)
        {
            
            if(string.Equals(element.name,name))
            {
                return element;
            }
        }

        return null;
    }

    /*
        Returns the current active UI's chef jeer box.
        Returns NULL in all other cases
    */
    public static Transform GetChefTextFromCurrentUI()
    {
        Transform currentActive = GetActiveUI();

        foreach(Transform element in currentActive)
        {
            if(string.Equals(element.name,nameOfChefBox))
            {
                return element;
            }
        }
        return null;    
    }

    /*
        Returns the current active UI's text that displays the current word to be typed
        Returns a transform of the active text UI or null
    */

    public static Transform GetWordTextFromCurrentUI()
    {
        Transform currentActive = GetActiveUI();

        foreach(Transform element in currentActive)
        {
            
            if(string.Equals(element.name,nameOfWordBox))
            {
                return element;
            }
        }

        return null;
    }

    /*
        Returns the current active UI's text that can be written to by the player
        Returns a transform of the active text UI or null
    */
    public static Transform GetTypingTextFromCurrentUI()
    {
        Transform currentActive = GetActiveUI();
        
        
        foreach(Transform element in currentActive)
        {
            
            if(string.Equals(element.name,nameOfTypingBox))
            {
                return element;
            }


        }

        return null;
    }
    
    /*
        Returns the current active UI as a transform or null
    */
    public static Transform GetActiveUI()
    {
        foreach(Transform element in elements)
        {
            if(element.gameObject.activeInHierarchy == true)
            {
                if(!string.Equals("Background - Main",element.gameObject.name) && !string.Equals("Canvas",element.gameObject.name))
                {
                    return element;
                } 
            }
        }

        return null;
    }


    /*
        Deactivates all other UI then activates the transform UI + children    
    */
    public static void DeactivateThenActivate(Transform thing)
    {
        if(thing == null)
        {
            Debug.LogError("Deactivate then Activate: Given a null UI!");
            return;
        }

        DeactivateAllOtherUI(thing);
        ActivateUI(thing);
    }

    /*
        Iterates through the element array and activates the transform + all children
    */
    public static void ActivateUI(Transform thing)
    {

        if(thing == null)
        {
            Debug.LogError("Given a null transform!");
            return;
        }

        foreach (Transform child in thing.GetComponentsInChildren<Transform>(true))
        {
            if(child.name != "- no" && child.name != "- no2")
            {
                child.gameObject.SetActive(true);
            }
            
        }
    }


    /*
        Deactivates a UI element by name
    */
    public static void DisableUIByName(String name)
    {
        if(name == null)
        {
            Debug.LogError("Given a null transform!");
            return;
        }

        if(string.Equals(name,"Background - Main"))
        {
            Debug.LogError("Cannot disable the Background - Main UI element!");
            return ;
        }
        
        foreach(Transform element in elements)
        {
          
            if(string.Equals(element.name,name))
            {
                 element.gameObject.SetActive(false);
                 return;
            }
            
        }
        Debug.LogError("Failed to find UI to disable!");

    }

    /*
        Iterates through the element array and sets active false everything but the given component and the Background - Main. 
        Does not enable any inactive UI!
        Searches by NAME of the transform!
    */
    public static void DeactivateAllOtherUI(Transform thing)
    {
        if(thing == null)
        {
            Debug.LogError("Given a null transform!");
            return;
        }

        foreach(Transform element in elements)
        {
           //Debug.Log("\n"+ element.name + "\n" + thing.name);
           if (element == thing || element.IsChildOf(thing.transform) || string.Equals(element.name,"Background - Main") || string.Equals(element.name,"Canvas"))
           {
                continue;
           }
           
           element.gameObject.SetActive(false);
        }
            
    }

    /*
        Iterates through the element array looking for the named canvas.
        Returns the canvas or null
    */
    public static Transform GetTransformByName(string name)
    {
        if(name == null)
        {
            Debug.LogError("GetCanvasByName given a null name!");
            return null;
        }

        foreach(Transform element in elements)
        {
            //Debug.Log(element.name);
            if(string.Equals(element.name,name))
            {              
                return element;
            }
               
        }
            

        return null;
    }

    public static Transform GetSliderTextTransform()
    {
        if(sliderTransform != null)
        {
            return sliderTransform;
        }

        foreach(Transform element in elements)
        {
            if(string.Equals(element.name,"Slider Text"))
            {
                sliderTransform = element;
                return element;
            }
        }

        return null;
    }

    public static Slider GetSlider()
    {
        if(slider != null)
        {
            return slider;
        }

        foreach(Transform element in elements)
        {
            if(string.Equals(element.name,nameOfSlider))
            {
                slider = element.GetComponent<Slider>();
                return slider;
            }
        }

        return null;
    }

    public static bool IsCustom()
    {
        return LevelHandler.GetCustom();
    }

    public static string GetCustomLevelName()
    {
        return nameCustomLevel;
    }

    public static void ShutOffAlerts()
    {
        Transform trans = null;
        trans = GetTransformByName("- no2");

        if(trans != null)
        {
            trans.gameObject.SetActive(false);
        }

        trans = GetTransformByName("- no");

        if(trans != null)
        {
            trans.gameObject.SetActive(false);
        }
    }

    public static void AlertNoSave()
    {
        Transform trans = null;
        trans = GetTransformByName("- no2");

        if(trans != null)
        {
            //self.ReturnToLevelSelect();
            trans.gameObject.SetActive(true);
        }
        else
        {
            Debug.LogError("Failed to find - no2");
        }
    }

    public static void AlertNoCustomLevel()
    {
        Transform trans = null;
        trans = GetTransformByName("- no");

        if(trans != null)
        {
            self.ReturnToLevelSelect();
            trans.gameObject.SetActive(true);
        }
        else
        {
            Debug.LogError("Failed to find the AlertNoCustomLevel transform!");
        }
    }

    public static string GetFilePathCustomLevel()
    {
        return filePath;
    }

}
