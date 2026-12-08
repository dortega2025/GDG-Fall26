using System.Collections.Generic;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ShellingsAmmoCount : MonoBehaviour
{
    [Header("Sprites")]
    [SerializeField] private Sprite shellLoaded;
    [SerializeField] private Sprite shellSpent;
    [SerializeField] public PlayerGunBase refrenceScript;
    [SerializeField] private Vector2 size;

    [Header("Numbers")]
    [SerializeField] private int maxAmmo; 
    [SerializeField] private int currAmmo; 

    [Header("Offsets")]
    [SerializeField] private float edgeOffSet; 
    [SerializeField] private float distFromEach; 

    [Header("Other")]
    [SerializeField] private List<Image> rends;
    [SerializeField] public bool doAutoUpdate;

    void Start()
    {
        RectTransform rectTran = GetComponent<RectTransform>();
        maxAmmo = refrenceScript.maxAmmo;
        currAmmo = maxAmmo;
        rectTran.position = FindAnyObjectByType<PlayerGunBase>().UiSpawnLoc;

        float locX = edgeOffSet;
        for(int i = 0; i < maxAmmo; i++)
        {
            GameObject obj = new GameObject("Ammo Obj", typeof(Image));
            RectTransform shell = obj.GetComponent<RectTransform>();
            shell.transform.SetParent(gameObject.transform);
            shell.transform.localPosition = new Vector3(0,0,0);

            shell.transform.localPosition += new Vector3(locX, 0, 0);
            shell.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.y);
            shell.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);

            rends.Add(obj.GetComponent<Image>());
            rends[i].sprite = shellLoaded;
            locX += distFromEach;
        }
    }

    private void FixedUpdate()
    {
        if (doAutoUpdate)
        {
            if (currAmmo != refrenceScript.currAmmo)
            {
                ExpendBullet();
                currAmmo = refrenceScript.currAmmo;
                if (currAmmo == maxAmmo)
                {
                    RefillBullets();
                }
            }
        }
    }

    public void ExpendBullet()
    {
        currAmmo--;
        for(int i = rends.Count - 1; i >= 0; i--)
        {
            if (rends[i].sprite == shellLoaded)
            {
                rends[i].sprite = shellSpent;
                return;
            }
        }
    }

    public void RefillBullets()
    {
        currAmmo = maxAmmo;
        for(int i = rends.Count - 1; i >= 0; i--)
        {
            rends[i].sprite = shellLoaded;
        }
    }
}
