
using UnityEngine;
using System;

namespace DragonPet.Pet
{
    [Serializable]
    public class DragonGrowthData
    {
        public int experience;
        public int level = 1;
    }

    public class DragonGrowth : MonoBehaviour
    {
        [SerializeField] private DragonGrowthData data =
            new DragonGrowthData();

        public int Level => data.level;
        public int Experience => data.experience;

        public event Action OnLevelChanged;

        public void AddExperience(int amount)
        {
            if (amount <= 0)
                return;

            data.experience += amount;

            while (data.experience >= GetRequiredExperience())
            {
                data.experience -= GetRequiredExperience();
                data.level++;

                OnLevelChanged?.Invoke();
            }
        }

        private int GetRequiredExperience()
        {
            return 100 + (data.level - 1) * 50;
        }

        public void Restore(DragonGrowthData saved)
        {
            if (saved == null)
                return;

            data = saved;
            data.level = Mathf.Max(1, data.level);
            data.experience = Mathf.Max(0, data.experience);
        }

        public DragonGrowthData GetData()
        {
            return data;
        }
    }
}
