
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DragonPet.Pet;

namespace DragonPet.UI
{
    public class PetUIController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private DragonNeeds needs;
        [SerializeField] private DragonGrowth growth;
        [SerializeField] private DragonInteraction interaction;

        [Header("Need Bars")]
        [SerializeField] private Slider hungerBar;
        [SerializeField] private Slider thirstBar;
        [SerializeField] private Slider cleanlinessBar;
        [SerializeField] private Slider energyBar;
        [SerializeField] private Slider happinessBar;

        [Header("Labels")]
        [SerializeField] private TMP_Text levelText;

        private void OnEnable()
        {
            if (needs != null)
                needs.OnNeedsChanged += RefreshUI;

            if (growth != null)
                growth.OnLevelChanged += RefreshUI;

            RefreshUI();
        }

        private void OnDisable()
        {
            if (needs != null)
                needs.OnNeedsChanged -= RefreshUI;

            if (growth != null)
                growth.OnLevelChanged -= RefreshUI;
        }

        private void Update()
        {
            RefreshUI();
        }

        public void RefreshUI()
        {
            if (needs != null)
            {
                DragonNeedsData data = needs.Data;

                SetBar(hungerBar, data.hunger);
                SetBar(thirstBar, data.thirst);
                SetBar(cleanlinessBar, data.cleanliness);
                SetBar(energyBar, data.energy);
                SetBar(happinessBar, data.happiness);
            }

            if (growth != null && levelText != null)
                levelText.text = "Level " + growth.Level;
        }

        private void SetBar(Slider slider, float value)
        {
            if (slider != null)
                slider.value = value / 100f;
        }

        public void OnFeedButton()
        {
            interaction?.Feed();
            growth?.AddExperience(5);
            RefreshUI();
        }

        public void OnWaterButton()
        {
            interaction?.GiveWater();
            growth?.AddExperience(5);
            RefreshUI();
        }

        public void OnWashButton()
        {
            interaction?.Wash();
            growth?.AddExperience(5);
            RefreshUI();
        }

        public void OnPlayButton()
        {
            interaction?.Play();
            growth?.AddExperience(10);
            RefreshUI();
        }

        public void OnSleepButton()
        {
            interaction?.Sleep();
        }

        public void OnWakeButton()
        {
            interaction?.WakeUp();
        }

        public void OnPetButton()
        {
            interaction?.Pet();
            growth?.AddExperience(2);
        }
    }
}
