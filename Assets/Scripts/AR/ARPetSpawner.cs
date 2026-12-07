
using System.Collections.Generic;
using UnityEngine;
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
        [SerializeField] private bool allowReposition = true;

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

                if (touch.phase == TouchPhase.Began)
                    TryPlaceDragon(touch.position);

                return;
            }

#if UNITY_EDITOR
            if (Input.GetMouseButtonDown(0))
                TryPlaceDragon(Input.mousePosition);
#endif
        }

        public void TryPlaceDragon(Vector2 screenPosition)
        {
            if (raycastManager == null || dragonPrefab == null)
                return;

            if (!raycastManager.Raycast(
                screenPosition,
                Hits,
                TrackableType.PlaneWithinPolygon))
                return;

            Pose pose = Hits[0].pose;

            if (spawnedDragon == null)
            {
                Vector3 position = pose.position +
                    Vector3.up * placementOffset;

                spawnedDragon = Instantiate(
                    dragonPrefab,
                    position,
                    Quaternion.LookRotation(
                        Vector3.ProjectOnPlane(
                            arCamera.transform.forward,
                            Vector3.up
                        ).normalized
                    )
                );

                placementMode = false;
            }
            else if (allowReposition)
            {
                spawnedDragon.transform.position = pose.position;
            }

            DisablePlaneDetection();
        }

        public void EnablePlacementMode()
        {
            placementMode = true;

            if (planeManager != null)
                planeManager.enabled = true;
        }

        public void DisablePlaneDetection()
        {
            if (planeManager == null)
                return;

            foreach (ARPlane plane in planeManager.trackables)
            {
                plane.gameObject.SetActive(false);
            }

            planeManager.enabled = false;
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
