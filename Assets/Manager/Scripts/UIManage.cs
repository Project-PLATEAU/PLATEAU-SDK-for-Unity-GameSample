using PLATEAU.CityInfo;
using PLATEAU.Util.Async;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using UnityEngine.UI;
using TMPro;

namespace PLATEAU.Samples
{
    public class UIManage : MonoBehaviour
    {
        public struct BuildingInfo
        {
            public Label heightLabel;
            public Label capacityLabel;
        }

        public Dictionary<string, BuildingInfo> BuildingInfoDict = new Dictionary<string, BuildingInfo>();

        [SerializeField, Tooltip("ゴールの建物の色")] private Color selectedColor;
        [SerializeField, Tooltip("初期化中UI")] private UIDocument initializingUi;
        [SerializeField, Tooltip("ベースUI")] public UIDocument baseUi;
        [SerializeField] private AudioClip startAudioClip;

        private AudioSource startSound;

        [SerializeField] public Camera MapCamera;

        private GameManage GameManageScript;
        private TimeManage TimeManageScript;
        private ActionManager actionManager;

        public Label timeLabel;
        public Label rescuingNumLabel;
        public Label rescuedNumLabel;
        private Label Shelter1HeightLabel;
        private Label Shelter1CapacityLabel;
        private Label Shelter2HeightLabel;
        private Label Shelter2CapacityLabel;
        private Label Shelter3HeightLabel;
        private Label Shelter3CapacityLabel;
        private Label MissionLabel;
        private Label StartText;

        public void InitializeUI()
        {
            actionManager = GameObject.Find("PlayerArmature").GetComponent<ActionManager>();
            GameManageScript = GameObject.Find("GameManager").GetComponent<GameManage>();
            TimeManageScript = GameObject.Find("TimeManager").GetComponent<TimeManage>();

            startSound = gameObject.AddComponent<AudioSource>();
            startSound.clip = startAudioClip;
            startSound.loop = false;

            GameManageScript.SelectGoal();
            StartCoroutine(WatiForInitialise());
        }

        IEnumerator WatiForInitialise()
        {
            initializingUi.gameObject.SetActive(true);
            yield return new WaitForSeconds(3.0f);
            initializingUi.gameObject.SetActive(false);
            baseUi.gameObject.SetActive(true);

            // UIラベルの取得
            timeLabel = baseUi.rootVisualElement.Q<Label>("Time");
            rescuedNumLabel = baseUi.rootVisualElement.Q<Label>("Rescued_Count");
            rescuingNumLabel = baseUi.rootVisualElement.Q<Label>("Rescuing_Count");
            Shelter1HeightLabel = baseUi.rootVisualElement.Q<Label>("Shelter1_Height");
            Shelter1CapacityLabel = baseUi.rootVisualElement.Q<Label>("Shelter1_Capacity");
            Shelter2HeightLabel = baseUi.rootVisualElement.Q<Label>("Shelter2_Height");
            Shelter2CapacityLabel = baseUi.rootVisualElement.Q<Label>("Shelter2_Capacity");
            Shelter3HeightLabel = baseUi.rootVisualElement.Q<Label>("Shelter3_Height");
            Shelter3CapacityLabel = baseUi.rootVisualElement.Q<Label>("Shelter3_Capacity");
            MissionLabel = baseUi.rootVisualElement.Q<Label>("Mission_Text");
            StartText = baseUi.rootVisualElement.Q<Label>("StartText");

            // 時間以外のUIを非表示にする
            rescuedNumLabel.style.display = DisplayStyle.None;
            rescuingNumLabel.style.display = DisplayStyle.None;
            Shelter1HeightLabel.style.display = DisplayStyle.None;
            Shelter1CapacityLabel.style.display = DisplayStyle.None;
            Shelter2HeightLabel.style.display = DisplayStyle.None;
            Shelter2CapacityLabel.style.display = DisplayStyle.None;
            Shelter3HeightLabel.style.display = DisplayStyle.None;
            Shelter3CapacityLabel.style.display = DisplayStyle.None;
            MissionLabel.style.display = DisplayStyle.None;
            StartText.style.display = DisplayStyle.None;

            actionManager.ChangeNormal();
            startSound.Play();

            EditMissionText();

            yield return new WaitForSeconds(2.0f);
            StartText.text = "";
        }

        public void DisplayAnswer(string hintBuildingName, string hintBuildingHeight, string hintBuildingCapacity, string hintBuildingEvacuee)
        {
            // UI表示は現在無効化中
        }

        public void DeleteAnswer(string deleteBuildingName)
        {
            // UI表示は現在無効化中
        }

        public void TouchedCityObject(Transform buildingTrans)
        {
            // UI表示は現在無効化中
        }

        public void DisplayRescuedNum()
        {
            // UI表示は現在無効化中
        }

        public void DisplayRescuingNum()
        {
            // UI表示は現在無効化中
        }

        public void EditMissionText()
        {
            // UI表示は現在無効化中
        }

        public void HideGameUI()
        {
            MapCamera.enabled = false;
            baseUi.gameObject.SetActive(false);
        }
    }
}
