
using UnityEngine;

namespace DragonPet.Pet
{
    public class DragonInteraction : MonoBehaviour
    {
        [SerializeField] private DragonNeeds needs;
        [SerializeField] private DragonController controller;

        public void Feed()
        {
            needs?.Feed();
            controller?.WakeUp();
            controller?.PlayAnimation("Eat");
        }

        public void GiveWater()
        {
            needs?.Drink();
            controller?.WakeUp();
            controller?.PlayAnimation("Drink");
        }

        public void Wash()
        {
            needs?.Wash();
            controller?.WakeUp();
            controller?.PlayAnimation("Wash");
        }

        public void Play()
        {
            needs?.Play();
            controller?.WakeUp();
            controller?.PlayAnimation("Play");
        }

        public void Sleep()
        {
            controller?.Sleep();
        }

        public void WakeUp()
        {
            controller?.WakeUp();
        }

        public void Pet()
        {
            if (controller == null)
                return;

            controller.WakeUp();
            controller.PlayAnimation("IsHappy");
        }
    }
}
