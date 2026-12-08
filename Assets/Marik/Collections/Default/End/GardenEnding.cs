using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class GardenEnding : MonoBehaviour
{
    [SerializeField] GameObject endingMessage;
    [SerializeField] GameObject endingMessageReal;
    [SerializeField] float scrollSpeed;
    [SerializeField] AudioClip endMusic;


    private CinemachinePositionComposer cameraControl;

    void Start()
    {
        try {FindAnyObjectByType<MusicPlayer>().NextTrackStartNow(endMusic);} catch{};
        endingMessageReal = Instantiate(endingMessage, FindAnyObjectByType<Canvas>().transform);
        endingMessageReal.transform.localPosition = new Vector3(1000,0,0);

        cameraControl = FindAnyObjectByType<CinemachinePositionComposer>().GetComponent<CinemachinePositionComposer>();
        //cameraControl.Composition.HardLimits.Size = new Vector2(25,25);
        //cameraControl.Composition.ScreenPosition.y = .3f;
        cameraControl.CameraDistance = 20;
        Destroy(FindAnyObjectByType<HealthBar>().gameObject);
        try {Destroy(FindAnyObjectByType<ShellingsAmmoCount>().gameObject);} catch{}
        FindAnyObjectByType<PlayerGunBase>().currAmmo = -10;
    }
    void FixedUpdate()
    {
        if (endingMessageReal.transform.localPosition.x > 0) endingMessageReal.transform.localPosition = endingMessageReal.transform.localPosition + new Vector3(-scrollSpeed, 0, 0);
        else {endingMessageReal.transform.localPosition = new Vector3(0, endingMessageReal.transform.localPosition.y, 0);}

        if (cameraControl.Composition.ScreenPosition.y <= .4f) cameraControl.Composition.ScreenPosition.y += .007f;
    }
}
