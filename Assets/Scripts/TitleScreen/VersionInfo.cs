using UnityEngine;
using TMPro;
using UnityEditor.Build.Profile;

public class VersionInfo : MonoBehaviour
{
    public bool isDemo;
    [SerializeField] TMP_Text versionText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (isDemo)
        {
            versionText.text = "Fat Butters' Jetpack Ride " + Application.version + " Demo." + "\nThanks for Playing!";
        } else
        {
            versionText.text = "Fat Butters' Jetpack Ride " + Application.version + " Beta." + "\nThanks for Playing!";
        }

    }
}


