using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerOptionsButton : MonoBehaviour
{
    public enum Type {Body, Gun};
    [SerializeField] private GameObject refrenceObj;
    [SerializeField] private Type myType;
    [SerializeField] private CharacterSelectionInfo infoObj;
    [SerializeField] private GameObject statsDisplayControl;
    [SerializeField] private AudioSource selectedSFX;
    [Header("Name Display")]
    [SerializeField] private GameObject GunNameDisplayObj;
    [SerializeField] private GameObject BodyNameDisplayObj;
    [SerializeField] private TMP_Text GunNameDisplay;
    [SerializeField] private TMP_Text BodyNameDisplay;

    [Header("Stats")]
    [SerializeField] private string myName;

    [Header("Player")]
    [SerializeField] private int health = 3;
    [SerializeField] private int defence = 2;
    [SerializeField] private int speed = 3;
    [SerializeField] private int dash = 2;

    [Header("Gun")]
    [SerializeField] private int damage = 1;
    [SerializeField] private int pierce = 1;
    [SerializeField] private int ammo = 5;
    [SerializeField] private int fireRate = 5;
    [Header("Debug")]
    [SerializeField] private StatIndicatorControl statsDisplayControlS;

    private bool isSelected = false;

    public void OnClick()
    {
        if (selectedSFX != null) selectedSFX.Play();

        if (myType == Type.Body) {BodySelect();}
        if (myType == Type.Gun) {GunSelect();}

        Debug.Log(infoObj.GetChosen()[0]);
        Debug.Log(infoObj.GetChosen()[1]);

        if (myType == Type.Body) {BodyNameDisplay.text = myName;}
        if (myType == Type.Gun) {GunNameDisplay.text = myName;}
    }

    void Start()
    {
        GunNameDisplay = GunNameDisplayObj.GetComponent<TMP_Text>();
        BodyNameDisplay = BodyNameDisplayObj.GetComponent<TMP_Text>();
        statsDisplayControlS = statsDisplayControl.GetComponent<StatIndicatorControl>();
    }

    private void Update()
    {
        GameObject[] arr = infoObj.GetChosen();

        if (myType == Type.Body)
        {
            if (arr[0] == refrenceObj) {isSelected = true;}
            else isSelected = false;
        }

        if (myType == Type.Gun)
        {
            if (arr[1] == refrenceObj) {isSelected = true;}
            else isSelected = false;
        } 

        if (isSelected) SelectedLook();
        else NotSelectedLook();
    }

    private void SelectedLook()
    {
        
    }

    private void NotSelectedLook()
    {
        
    }

    private void BodySelect()
    {
        infoObj.SetChosenCharacter(refrenceObj);
        statsDisplayControlS.UpdateBodyDisplay(health, defence, speed, dash);
    }

    private void GunSelect()
    {
        infoObj.SetChosenGun(refrenceObj);
        statsDisplayControlS.UpdateWeaponDisplay(damage, pierce, ammo, fireRate);
    }
}
