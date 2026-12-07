
using System;
using System.IO;
using UnityEngine;

namespace DragonPet.Pet
{
    [Serializable]
    public class DragonSaveData
    {
        public DragonNeedsData needs;
        public DragonGrowthData growth;
        public string dragonName = "Blue";
        public string lastSaved;
    }

    public class DragonSaveSystem : MonoBehaviour
    {
        [SerializeField] private DragonNeeds needs;
        [SerializeField] private DragonGrowth growth;

        private string SavePath =>
            Path.Combine(
                Application.persistentDataPath,
                "dragon_pet_save.json"
            );

        public void SaveGame()
        {
            if (needs == null || growth == null)
                return;

            DragonSaveData save = new DragonSaveData
            {
                needs = needs.Data,
                growth = growth.GetData(),
                lastSaved = DateTime.UtcNow.ToString("O")
            };

            try
            {
                string json = JsonUtility.ToJson(save, true);
                string tempPath = SavePath + ".tmp";

                File.WriteAllText(tempPath, json);

                if (File.Exists(SavePath))
                    File.Delete(SavePath);

                File.Move(tempPath, SavePath);
            }
            catch (Exception exception)
            {
                Debug.LogError(
                    "Dragon save failed: " + exception.Message
                );
            }
        }

        public void LoadGame()
        {
            if (!File.Exists(SavePath))
                return;

            try
            {
                string json = File.ReadAllText(SavePath);

                DragonSaveData save =
                    JsonUtility.FromJson<DragonSaveData>(json);

                if (save == null)
                    return;

                needs?.Restore(save.needs);
                growth?.Restore(save.growth);
            }
            catch (Exception exception)
            {
                Debug.LogError(
                    "Dragon load failed: " + exception.Message
                );
            }
        }
    }
}
