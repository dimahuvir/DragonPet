
using System;
using UnityEngine;

namespace DragonPet.Pet
{
    [Serializable]
    public class DragonNeedsData
    {
        [Range(0, 100)] public float hunger = 100;
        [Range(0, 100)] public float thirst = 100;
        [Range(0, 100)] public float cleanliness = 100;
        [Range(0, 100)] public float energy = 100;
        [Range(0, 100)] public float happiness = 100;
    }

    public class DragonNeeds : MonoBehaviour
    {
        [Header("Current needs")]
        [SerializeField] private DragonNeedsData data =
            new DragonNeedsData();

        [Header("Decay per minute")]
        [SerializeField] private float hungerDecay = 1.0f;
        [SerializeField] private float thirstDecay = 1.5f;
        [SerializeField] private float cleanlinessDecay = 0.5f;
        [SerializeField] private float energyDecay = 0.6f;
        [SerializeField] private float happinessDecay = 0.3f;

        public DragonNeedsData Data => data;

        public event Action OnNeedsChanged;

        private float saveTimer;

        private void Update()
        {
            if (Time.timeScale <= 0)
                return;

            float delta = Time.deltaTime / 60f;

            data.hunger = Mathf.Clamp(
                data.hunger - hungerDecay * delta, 0, 100);

            data.thirst = Mathf.Clamp(
                data.thirst - thirstDecay * delta, 0, 100);

            data.cleanliness = Mathf.Clamp(
                data.cleanliness - cleanlinessDecay * delta, 0, 100);

            data.energy = Mathf.Clamp(
                data.energy - energyDecay * delta, 0, 100);

            data.happiness = Mathf.Clamp(
                data.happiness - happinessDecay * delta, 0, 100);

            saveTimer += Time.deltaTime;

            if (saveTimer >= 10f)
            {
                saveTimer = 0;
                OnNeedsChanged?.Invoke();
            }
        }

        public void Feed(float amount = 25f)
        {
            data.hunger = Mathf.Clamp(
                data.hunger + amount, 0, 100);

            data.happiness = Mathf.Clamp(
                data.happiness + 5f, 0, 100);

            Notify();
        }

        public void Drink(float amount = 30f)
        {
            data.thirst = Mathf.Clamp(
                data.thirst + amount, 0, 100);

            Notify();
        }

        public void Wash(float amount = 40f)
        {
            data.cleanliness = Mathf.Clamp(
                data.cleanliness + amount, 0, 100);

            data.happiness = Mathf.Clamp(
                data.happiness + 8f, 0, 100);

            Notify();
        }

        public void Play(float amount = 15f)
        {
            data.happiness = Mathf.Clamp(
                data.happiness + amount, 0, 100);

            data.energy = Mathf.Clamp(
                data.energy - 5f, 0, 100);

            Notify();
        }

        public void Sleep(float amount = 30f)
        {
            data.energy = Mathf.Clamp(
                data.energy + amount, 0, 100);

            Notify();
        }

        public void Restore(DragonNeedsData saved)
        {
            if (saved == null)
                return;

            data = saved;
            ClampAll();
            Notify();
        }

        private void ClampAll()
        {
            data.hunger = Mathf.Clamp(data.hunger, 0, 100);
            data.thirst = Mathf.Clamp(data.thirst, 0, 100);
            data.cleanliness = Mathf.Clamp(data.cleanliness, 0, 100);
            data.energy = Mathf.Clamp(data.energy, 0, 100);
            data.happiness = Mathf.Clamp(data.happiness, 0, 100);
        }

        private void Notify()
        {
            OnNeedsChanged?.Invoke();
        }
    }
}
