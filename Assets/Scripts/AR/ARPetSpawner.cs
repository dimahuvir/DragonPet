
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace DragonPet.AR
{
    public class ARPetSpawner : MonoBehaviour
    {
        [Header("AR References")]
        [SerializeField] private ARRaycastManager raycastManager;
        [SerializeField] private ARPlaneManager planeManager;
        [SerializeField] private Camera arCamera;

        [Header("Dragon")]
        [SerializeField] private GameObject dragonPrefab;

        [Header("Settings")]
        [SerializeField] private float placementOffset = 0f;

        private static readonly List<ARRaycastHit> Hits =
            new List<ARRaycastHit>();

        private GameObject spawnedDragon;
        private bool placementMode = true;

        public GameObject SpawnedDragon => spawnedDragon;

        private void Awake()
        {
            if (arCamera == null)
                arCamera = Camera.main;
        }

        private void Update()
        {
            if (!placementMode || spawnedDragon != null)
                return;

            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);

                if (touch.phase == TouchPhase.Began &&
                    !IsPointerOverUI(touch.fingerId))
                {
                    TryPlaceDragon(touch.position);
                }

                return;
            }

#if UNITY_EDITOR
            if (Input.GetMouseButtonDown(0) &&
                !IsPointerOverUI(-1))
            {
                TryPlaceDragon(Input.mousePosition);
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

        public void TryPlaceDragon(Vector2 screenPosition)
        {
            if (raycastManager == null ||
                dragonPrefab == null ||
                arCamera == null)
                return;

            if (!raycastManager.Raycast(
                screenPosition,
                Hits,
                TrackableType.PlaneWithinPolygon))
                return;

            Pose pose = Hits[0].pose;

            Vector3 position =
                pose.position + Vector3.up * placementOffset;

            Vector3 forward = Vector3.ProjectOnPlane(
                arCamera.transform.forward,
                Vector3.up
            ).normalized;

            if (forward.sqrMagnitude < 0.001f)
                forward = Vector3.forward;

            if (spawnedDragon == null)
            {
                spawnedDragon = Instantiate(
                    dragonPrefab,
                    position,
                    Quaternion.LookRotation(forward)
                );

                placementMode = false;
                HidePlaneVisuals();
            }
        }

        public void EnablePlacementMode()
        {
            placementMode = true;

            if (planeManager != null)
                planeManager.enabled = true;

            RestorePlaneVisuals();
        }

        private void HidePlaneVisuals()
        {
            if (planeManager == null)
                return;

            foreach (ARPlane plane in planeManager.trackables)
            {
                foreach (Renderer renderer in
                         plane.GetComponentsInChildren<Renderer>())
                {
                    renderer.enabled = false;
                }

                foreach (LineRenderer line in
                         plane.GetComponentsInChildren<LineRenderer>())
                {
                    line.enabled = false;
                }
            }
        }

        private void RestorePlaneVisuals()
        {
            if (planeManager == null)
                return;

            foreach (ARPlane plane in planeManager.trackables)
            {
                foreach (Renderer renderer in
                         plane.GetComponentsInChildren<Renderer>())
                {
                    renderer.enabled = true;
                }

                foreach (LineRenderer line in
                         plane.GetComponentsInChildren<LineRenderer>())
                {
                    line.enabled = true;
                }
            }
        }

        public void RemoveDragon()
        {
            if (spawnedDragon != null)
                Destroy(spawnedDragon);

            spawnedDragon = null;
            EnablePlacementMode();
        }
    }
}
