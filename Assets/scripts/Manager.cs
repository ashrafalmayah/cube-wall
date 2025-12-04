using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Manager : MonoBehaviour
{
    private Transform LastLevelPartTransform;
    public enum ControlType {
        touch,
        keyboard,
        mouse
    }
    public ControlType controlType;
    [Header("Variables")]
    float Score;
    public bool Playing = false;
    public float ObsticlesSpeed = 10;
    public float ObsticlesSpeedAcc = 5;
    public int ObsticlesLevelNum =0;
    public int ObsticlesNum =0;
    public int LevelNum = 1;
    public int LevelsNum = 1;
    public bool Endless = false;
    public int ProgressLevel = 1;
    public int MaxLevels = 100;
    public int ShopIndex = 0;
    private string SceneName;
    [Header("Objects")]
    [SerializeField]private Transform Floor;
    internal enum Level {
        Level_1,
        Level_2,
        Level_3,
        Level_4,
        Level_5,
    } 
    [SerializeField]private Transform BackGround;
    [SerializeField]private Level LevelPartsList;
    [SerializeField]private Transform SpawnedFloor;
    [SerializeField]private Transform SpawnedLevelPart;
    [SerializeField]private Transform SpawnedBackGround;
    [SerializeField]private List<Transform> EasyLevelParts;
    [SerializeField]private List<Transform> NormalLevelParts;
    [SerializeField]private List<Transform> HardLevelParts;
    [SerializeField]private List<Material> FloorMaterials;
    [SerializeField]private List<Material> LevelPartsMaterials;
    [SerializeField]private List<Material> BackGroundMaterials;
    [SerializeField]private Transform FinishLine;
    [SerializeField]private GameObject PlayerSpawner;
    [SerializeField]private GameObject Spawner;
    [SerializeField]private GameObject Destroyer;
    [SerializeField]private GameObject Camera;
    [SerializeField]private GameObject CameraPlayPoint;
    [SerializeField]private GameObject CameraPreviewPoint;
    [SerializeField]private PlayerController playerController;
    [SerializeField]private AudioSource Collect_Coin_Sound;
    [SerializeField]private GameObject ButtonsHolder;
    [SerializeField]private GameObject LevelButton;
    [SerializeField]private GameObject EndlessLevelButton;
    [SerializeField]private GameObject ShopHolder;
    [SerializeField]private GameObject[] ShopObjects;
    [SerializeField]private Transform CurrentSkin;
    [SerializeField]private Transform EquipedSkin;
    [SerializeField]private string SkinName;
    [SerializeField]private int SkinPrice;
    [SerializeField]private GameObject BuyButton;
    [SerializeField]private GameObject EquipButton;
    //private obsticles obsticles;
    [SerializeField]private Image ProgressUi;
    [SerializeField]private Text ScoreUI;
    [SerializeField]private Text Playing_LivesUI;
    [SerializeField]private Text Playing_MoneyUI;
    [SerializeField]private Text Playing_ComboUI;
    [SerializeField]private Text MoneyUI;
    [SerializeField]private Text HighScoreUI;
    [SerializeField]private Text LevelUI;
    [SerializeField]private Text PriceUI;
    [Header("Canvases")]
    [SerializeField]private Camera cam;
    [SerializeField]private GameObject MainMenuCanvas;
    [SerializeField]private GameObject PlayingCanvas;
    [SerializeField]private GameObject PauseCanvas;
    [SerializeField]private GameObject WinCanvas;
    [SerializeField]private GameObject GameOverCanvas;
    [SerializeField]private GameObject SettingsCanvas;
    [SerializeField]private GameObject LevelsCanvas;
    [SerializeField]private GameObject ShopCanvas;
    [SerializeField]private Button[] LevelButtons;
    
    

    private void Awake() {
        ManagePlayerPrefs();
        SetLevel();
        SetUi();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //obsticles = GameObject.FindGameObjectWithTag("Obsticle").GetComponent<obsticles>();
        CameraAnimation();
        if(Playing){
            Playing_LivesUI.text = playerController.Lives.ToString() + "X";
            Playing_MoneyUI.text = playerController.Money.ToString();
            if(playerController.GetCombo()>=4){
                Playing_ComboUI.gameObject.SetActive(true);
                Playing_ComboUI.text = playerController.GetCombo().ToString() + "X";}
                else Playing_ComboUI.gameObject.SetActive(false);
            if (Endless)ScoreUI.text = (Score += 0.2f).ToString("0");
            ObsticlesSpeed += 0.001f * ObsticlesSpeedAcc;
            if(Vector3.Distance(SpawnedFloor.Find("endPoint").position,Spawner.transform.position)<1f){
            if(Endless)SpawnLevelPart();
            else if(ObsticlesNum < ObsticlesLevelNum){                
                SpawnLevelPart();
            }
            else SpawnFinishLine();
            ManageMaterials();}
            ProgressUi.fillAmount = Mathf.Lerp(ProgressUi.fillAmount,(float)ObsticlesNum/ObsticlesLevelNum,Time.deltaTime);
        }

    }

    public void LoadLevel(){
        ManagePlayerPrefs();
        SceneManager.LoadScene("MainScene");
    }

    private void SetLevel(){
        EquipedSkin = ShopObjects[ShopIndex].transform;
        Instantiate(EquipedSkin,PlayerSpawner.transform.position,Quaternion.identity);
        LastLevelPartTransform = Instantiate(Floor,Vector3.zero,Quaternion.identity);
        SpawnedFloor = LastLevelPartTransform;
        SpawnedBackGround = Instantiate(BackGround,Vector3.zero,Quaternion.identity);
        ManageMaterials();
        SpawnLevelPart();
        ManageMaterials();
        MainMenuCanvas.SetActive(true);
    }

    private void SetUi(){
        MoneyUI.text = PlayerPrefs.GetFloat("Money").ToString();
        if(Endless){
            HighScoreUI.gameObject.SetActive(true);ScoreUI.gameObject.SetActive(true);ProgressUi.gameObject.transform.parent.gameObject.SetActive(false);
            Debug.Log(PlayerPrefs.GetFloat("HighScore"));
            HighScoreUI.text = "High Score\n" + PlayerPrefs.GetFloat("HighScore").ToString("0");
            LevelUI.text = "Endless";
        }else{ LevelUI.text = "Level "+LevelNum;
            HighScoreUI.gameObject.SetActive(false);ScoreUI.gameObject.SetActive(false);ProgressUi.gameObject.transform.parent.gameObject.SetActive(true);}
            playerController = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
    }
    public void ChooseLevel(){
        string CurrentButton = EventSystem.current.currentSelectedGameObject.name;
        Debug.Log(CurrentButton);
        for (int i = 0; i < LevelButtons.Length; i++)
        {
            if(CurrentButton == i.ToString()){
            LevelNum = i;
            PlayerPrefs.SetInt("LevelNum",LevelNum);
            Endless = false;}
            else if(CurrentButton == "Endless") Endless = true;
            if(Endless)PlayerPrefs.SetInt("Endless",1);else PlayerPrefs.SetInt("Endless",0);
        }
        LoadLevel();
    }
    
    private void ManageLevelsMenu(){
        ButtonsHolder.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,MaxLevels*200/3+MaxLevels*3+300);
        int YOffset = -110,ButtonIndex = 0;
        Instantiate(EndlessLevelButton,ButtonsHolder.transform.position + new Vector3(0,YOffset,0),Quaternion.identity,ButtonsHolder.transform).name = "Endless";
        YOffset += -200;
        for(int i = 0;i<=MaxLevels/3;i++){
            int XOffset = -200;
            for (int j = 0; j < 3; j++)
            {
                if(ButtonIndex != MaxLevels){
                GameObject Button = Instantiate(LevelButton,ButtonsHolder.transform.position + new Vector3(XOffset,YOffset,0),Quaternion.identity,ButtonsHolder.transform);
                XOffset+=200;ButtonIndex++;
                Button.name = ButtonIndex.ToString();
                Button.GetComponentInChildren<Text>().text = ButtonIndex.ToString();
                }
            }
            YOffset += -200;
        }
        LevelButtons = ButtonsHolder.GetComponentsInChildren<Button>();
        for (int i = 0; i < LevelButtons.Length; i++)
        {
            if(i>ProgressLevel)
            LevelButtons[i].interactable = false;
        }
    }

    private void ManagePlayerPrefs(){
        PlayerPrefs.SetString("Blue","Blue");
        Score = PlayerPrefs.GetFloat("Score");
        if(Score>PlayerPrefs.GetFloat("HighScore")){
                PlayerPrefs.SetFloat("HighScore",Score);Debug.Log("HighSet");}
        LevelNum = PlayerPrefs.GetInt("LevelNum",1);
        if(Endless) {ObsticlesSpeedAcc = 5;LevelsNum = 1;}
        else
        {
            if(LevelNum<10){LevelsNum = 1;ObsticlesLevelNum = Mathf.Clamp(ObsticlesLevelNum = LevelNum + 3,7,20);ObsticlesSpeedAcc=5*LevelNum*0.3f;}
        else if(LevelNum<20){LevelsNum = 2;ObsticlesLevelNum = Mathf.Clamp(ObsticlesLevelNum = LevelNum + 2,20,40);ObsticlesSpeedAcc=5*LevelNum*0.06f;}
        else if(LevelNum<30){LevelsNum = 3;ObsticlesLevelNum = 40;ObsticlesSpeedAcc=5*LevelNum*0.06f;}
        else if(LevelNum<40){LevelsNum = 4;ObsticlesLevelNum = 40;ObsticlesSpeedAcc=5*LevelNum*0.06f;}
        else if(LevelNum<50){LevelsNum = 5;ObsticlesLevelNum = 40;ObsticlesSpeedAcc=5*LevelNum*0.06f;}
        PlayerPrefs.SetInt("LevelsNum",LevelsNum);
        }
        ProgressLevel = PlayerPrefs.GetInt("ProgressLevel",1);
        ShopIndex = PlayerPrefs.GetInt("EquipedSkin");
        if(PlayerPrefs.GetInt("Endless")==1)Endless=true;else Endless=false;
    }

    private void SpawnLevelPart(){
        SpawnLevelPart(Spawner.transform.position+new Vector3(-0.5f,0,20));
    }
    private Transform SpawnLevelPart(Vector3 spawnPosition){
        ObsticlesNum++;
        Transform lastPartTransform = PlayerSpawner.transform;
        LastLevelPartTransform = Instantiate(Floor,new Vector3(0,0,20),Quaternion.identity);
        SpawnedFloor = LastLevelPartTransform;
        if(LevelsNum==1)
        lastPartTransform = Instantiate(EasyLevelParts[Random.Range(1,EasyLevelParts.Count)],spawnPosition,Quaternion.identity);
        else if(LevelsNum==2)
        lastPartTransform = Instantiate(NormalLevelParts[Random.Range(1,NormalLevelParts.Count)],spawnPosition,Quaternion.identity);
        else
        lastPartTransform = Instantiate(HardLevelParts[Random.Range(1,HardLevelParts.Count)],spawnPosition,Quaternion.identity);
        SpawnedLevelPart = lastPartTransform;
        SpawnedLevelPart.parent = SpawnedFloor;
        return lastPartTransform;
    }
    private void SpawnFinishLine(){
        LastLevelPartTransform = Instantiate(FinishLine,Spawner.transform.position,Quaternion.identity).transform;
    }
    private void ManageMaterials(){
        SpawnedFloor.gameObject.GetComponentInChildren<Renderer>().material = FloorMaterials[LevelsNum-1];
        if(SpawnedLevelPart!=null)SpawnedLevelPart.gameObject.GetComponent<Renderer>().material = LevelPartsMaterials[LevelsNum-1];
        for(int i = 0;i<SpawnedBackGround.gameObject.GetComponentsInChildren<Renderer>().Length;i++)
        SpawnedBackGround.gameObject.GetComponentsInChildren<Renderer>()[i].material = BackGroundMaterials[LevelsNum-1];
    }
    public void playButton(){
        Score = 0;
        playerController.Money = 0;
        Playing = true;
        MainMenuCanvas.SetActive(false);
        PlayingCanvas.SetActive(true);
    }
    public void Pause(){
        Playing = false;
        PlayingCanvas.SetActive(false);
        PauseCanvas.SetActive(true);
    }
    public void Resume(){
        Playing = true;
        PlayingCanvas.SetActive(true);
        PauseCanvas.SetActive(false);
    }
    public void Win(){
        Playing = false;
        PlayingCanvas.SetActive(false);
        WinCanvas.SetActive(true);
        if(LevelNum >= PlayerPrefs.GetInt("ProgressLevel")){
            ProgressLevel++;
            PlayerPrefs.SetInt("ProgressLevel",ProgressLevel);}
        LevelNum++;
        PlayerPrefs.SetInt("LevelNum",LevelNum);
        PlayerPrefs.SetFloat("Money",PlayerPrefs.GetFloat("Money")+playerController.Money);
    }
    public void GameOver(){
        Playing = false;
        GameOverCanvas.SetActive(true);
        PlayerPrefs.SetFloat("Score",Score);
        PlayerPrefs.SetFloat("Money",PlayerPrefs.GetFloat("Money")+playerController.Money);
    }
    public void Restart(){
        SceneManager.LoadScene("MainScene");
    }
    public void MainMenu(){
        SceneManager.LoadScene("MainScene");
    }
    public void Settings(){
        SettingsCanvas.SetActive(true);
        MainMenuCanvas.SetActive(false);
    }
    public void LevelsMenu(){
        LevelsCanvas.SetActive(true);
        MainMenuCanvas.SetActive(false);
        ManageLevelsMenu();
    }

    private void SpawnSkin(){
        CurrentSkin = Instantiate(ShopObjects[ShopIndex],ShopHolder.transform.position,new Quaternion(0,0,0,0),ShopHolder.transform).transform;
        CurrentSkin.gameObject.AddComponent<Shop>();
    }

    public void ShopMenu(){
        ShopCanvas.SetActive(true);
        MainMenuCanvas.SetActive(false);
        ShopIndex = PlayerPrefs.GetInt("EquipedSkin",0);
        SpawnSkin();
        GetShopInfo();
    }

    private void GetShopInfo(){
        SkinName = ShopObjects[ShopIndex].GetComponent<PlayerController>().SkinName;
        SkinPrice = CurrentSkin.GetComponent<PlayerController>().SkinPrice;
        PriceUI.gameObject.SetActive(false);
        if(PlayerPrefs.GetString(SkinName) == SkinName){
            BuyButton.SetActive(false);
            if(EquipedSkin == ShopObjects[ShopIndex].transform)
            EquipButton.SetActive(false);
            else EquipButton.SetActive(true);
        }else{
            PriceUI.gameObject.SetActive(true);
            PriceUI.text = SkinPrice.ToString();
            BuyButton.SetActive(true);
            EquipButton.SetActive(false);
        }
    }

    public void ShopNext(){
        Destroy(CurrentSkin.gameObject);
        if(ShopIndex<ShopObjects.Length-1)ShopIndex++;else ShopIndex = 0;
        PlayerPrefs.SetInt("Pointer",ShopIndex);
        SpawnSkin();
        GetShopInfo();
    }
    public void ShopPrevious(){
        Destroy(CurrentSkin.gameObject);
        if(ShopIndex>0)ShopIndex--;else ShopIndex = ShopObjects.Length-1;
        PlayerPrefs.SetInt("Pointer",ShopIndex);
        SpawnSkin();
        GetShopInfo();
    }
    public void Buy(){
        if(PlayerPrefs.GetFloat("Money")>SkinPrice){
            PlayerPrefs.SetFloat("Money",PlayerPrefs.GetFloat("Money")-SkinPrice);
            PlayerPrefs.SetString(SkinName,SkinName);
        }
        GetShopInfo();
        MoneyUI.text = PlayerPrefs.GetFloat("Money").ToString();
    }
    public void Equip(){
        GetShopInfo();
        EquipButton.SetActive(false);
        BuyButton.SetActive(false);
        EquipedSkin = ShopObjects[ShopIndex].transform;
        PlayerPrefs.SetInt("EquipedSkin",ShopIndex);
    }
    private void CameraAnimation(){
        if(Playing){
        Camera.transform.position = Vector3.Lerp(Camera.transform.position,CameraPlayPoint.transform.position,5f * Time.deltaTime);
        Camera.transform.rotation = Quaternion.Lerp(Camera.transform.rotation,CameraPlayPoint.transform.rotation,5f * Time.deltaTime);
        }
    }
    public void PlayCoinSound(){
        Collect_Coin_Sound.PlayOneShot(Collect_Coin_Sound.clip);
    }
    
}
