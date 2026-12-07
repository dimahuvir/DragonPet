
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using DragonPet.Pet;
using System.Collections.Generic;

namespace DragonPet.World
{
    public class PetWorldController : MonoBehaviour
    {
        [SerializeField] private ARRaycastManager raycastManager;
        [SerializeField] private DragonController dragon;

        private static readonly List<ARRaycastHit> Hits =
            new List<ARRaycastHit>();

        private void Update()
        {
            if (dragon == null || dragon.IsSleeping)
                return;

            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);

                if (touch.phase == TouchPhase.Began &&
                    !IsPointerOverUI(touch.fingerId))
                {
                    MoveDragonTo(touch.position);
                }

                return;
            }

#if UNITY_EDITOR
            if (Input.GetMouseButtonDown(0) &&
                !IsPointerOverUI(-1))
            {
                MoveDragonTo(Input.mousePosition);
            }
#endif
        }

        private bool IsPointerOverUI(int pointerId)
        {
            return EventSystem.current != null &&
                   EventSystem.current.IsPointerOverGameObject(
                       pointerId
                   );
        }

        public void MoveDragonTo(Vector2 screenPosition)
        {
            if (raycastManager == null || dragon == null)
                return;

            if (raycastManager.Raycast(
                screenPosition,
                Hits,
                TrackableType.PlaneWithinPolygon))
            {
                dragon.SetDestination(Hits[0].pose.position);
            }
        }

        public void SetDragon(DragonController value)
        {
            dragon = value;
        }
    }
}
