
using UnityEngine;
using DragonPet.Pet;

namespace DragonPet.Core
{
    public class GameBootstrap : MonoBehaviour
    {
        public static GameBootstrap Instance { get; private set; }

        [Header("References")]
        [SerializeField] private DragonNeeds dragonNeeds;
        [SerializeField] private DragonGrowth dragonGrowth;
        [SerializeField] private DragonSaveSystem saveSystem;

        public DragonNeeds Needs => dragonNeeds;
        public DragonGrowth Growth => dragonGrowth;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.SystemSetting;
        }

        private void Start()
        {
            if (saveSystem != null)
                saveSystem.LoadGame();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused)
                Save();
        }

        private void OnApplicationQuit()
        {
            Save();
        }

        public void Save()
        {
            if (saveSystem != null)
                saveSystem.SaveGame();
        }
    }
}
