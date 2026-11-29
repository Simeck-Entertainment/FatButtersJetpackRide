using UnityEngine;
using System.Collections.Generic;
using System;
using Unity.VisualScripting;

public class TitleScreenDecorationManager : MonoBehaviour
{
    //Randomizes the  decorations for the title menu
    //Trying something different with capitalizing and pluralizing array names. Readability experiment.
    [SerializeField] GameObject Bubba;
    [SerializeField] GameObject[] ENVS;
    [System.NonSerialized] GameObject env;
    [SerializeField] Material[] SKYBOXES;
    [System.NonSerialized] Material skybox;
    [SerializeField] Light envLight;
    [SerializeField] Color[] skyboxColors;
    [SerializeField] Camera cam;
    [SerializeField] GameObject[] PLATFORMS;
    [System.NonSerialized] GameObject platform;
    [SerializeField] RuntimeAnimatorController[] ANIMS;
    [SerializeField] List<RuntimeAnimatorController> ToyEnabledAnims;
    [System.NonSerialized] RuntimeAnimatorController anim;
    [SerializeField] GameObject toy;
    private CollectibleData collectibleData => SaveManager.Instance.collectibleData;
    [SerializeField] GameObject[] skinObjs;
    public static int TodayInt() => GetDayInt(DateTime.Today);
    public static DateTime Today = DateTime.Today;
    [SerializeField] bool DateIntOverride;
    [SerializeField] int OverrideInt;

    private void Start()
    {

        //Help RNJesus along a little bit.
        UnityEngine.Random.InitState(System.DateTime.Now.Millisecond);

        //Skybox needs to be handled seperately because we're also driving a light.
        skybox = Helper.getRandomItemFromArray(SKYBOXES); //old code. Remove when this works.
        int skyboxNumber = UnityEngine.Random.Range(0, skyboxColors.Length);
        skybox = SKYBOXES[skyboxNumber];
        envLight.color = skyboxColors[skyboxNumber];

        env = Helper.getRandomItemFromArray(ENVS);

        platform = Helper.getRandomItemFromArray(PLATFORMS);
        anim = Helper.getRandomItemFromArray(ANIMS);

        //Ensure that the toy is only visible for the play with toy animation.
        if (toy != null)
        {
            toy.SetActive(ToyEnabledAnims.Contains(anim));
        }

        //Assign the correct skin.
        ApplyCorrectSkin();

        //Randomize the puppy
        Bubba.GetComponent<Animator>().runtimeAnimatorController = anim;
        Bubba.GetComponent<Animator>().Play("Base Layer.Entry", 0);

        //Randomize the ENV
        ShowRandomENV();
        ShowRandomPlatform();

        //Randomize the Skybox
        RenderSettings.skybox = skybox;
    }

    private void ApplyCorrectSkin()
    {
        // One line does two things. 
        // Checks for the date override toggle
        // Applies the correct day int based on that toggle.
        // This is so we can apply holiday skins as necessary.
        int Today = DateIntOverride ? OverrideInt : TodayInt();
        switch (Today)
        {
            case >= 32 and <= 46: //Feb 1 - 15
                skinObjs[5].SetActive(true);
                break;
            case >= 70 and <= 77: //Mar 10 - 17
                skinObjs[25].SetActive(true);
                break;
            case 112: //Apr 21
                skinObjs[11].SetActive(true);
                break;
            case >= 183 and <= 187: //Jul 1 - 5
                skinObjs[22].SetActive(true);
                break;
            case >= 237 and <= 240: //Aug 24 - 27
                skinObjs[15].SetActive(true);
                break;
            case >= 317 and <= 335: //Nov 12 - 30
                skinObjs[13].SetActive(true);
                break;
            case >= 348 and <= 361: //Dec 13 - 26
                skinObjs[9].SetActive(true);
                break;
            default:
                skinObjs[collectibleData.CurrentSkin].SetActive(true);
                break;

        }

        
    }




    private void ShowRandomENV()
    {
        foreach (GameObject e in ENVS)
        {
            e.SetActive(false);
        }
        env.SetActive(true);
    }

    private void ShowRandomPlatform()
    {
        foreach (GameObject p in PLATFORMS)
        {
            p.SetActive(false);
        }
        platform.SetActive(true);
    }

    static int GetDayInt(DateTime date)
    {
        int day = date.DayOfYear;
        if (!DateTime.IsLeapYear(date.Year) && date.Month > 2)
        {
            day++;
        }

    return day;
    }



}
