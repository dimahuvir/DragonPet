
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace DragonPet.AR
{
    public class ARSurfaceController : MonoBehaviour
    {
        [SerializeField] private ARPlaneManager planeManager;
        [SerializeField] private GameObject scanningHint;
        [SerializeField] private GameObject placementHint;

        public bool HasDetectedSurface { get; private set; }

        private void OnEnable()
        {
            if (planeManager != null)
                planeManager.trackablesChanged.AddListener(OnPlanesChanged);
        }

        private void OnDisable()
        {
            if (planeManager != null)
                planeManager.trackablesChanged.RemoveListener(OnPlanesChanged);
        }

        private void OnPlanesChanged(
            ARTrackablesChangedEventArgs<ARPlane> args)
        {
            UpdateSurfaceState();
        }

        private void UpdateSurfaceState()
        {
            if (planeManager == null)
                return;

            HasDetectedSurface = false;

            foreach (ARPlane plane in planeManager.trackables)
            {
                if (plane.trackingState == TrackingState.Tracking &&
                    plane.alignment == PlaneAlignment.HorizontalUp)
                {
                    HasDetectedSurface = true;
                    break;
                }
            }

            if (scanningHint != null)
                scanningHint.SetActive(!HasDetectedSurface);

            if (placementHint != null)
                placementHint.SetActive(HasDetectedSurface);
        }
    }
}
