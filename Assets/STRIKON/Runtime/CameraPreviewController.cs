using System.Collections;
using UnityEngine;

namespace STRIKON
{
    /// <summary>
    /// Camera lifecycle wrapper. Prefers the front-facing camera for boxing
    /// self-training. Frames remain local and are never persisted here.
    /// </summary>
    public sealed class CameraPreviewController : MonoBehaviour
    {
        private WebCamTexture webcam;
        private bool selectedCameraIsFrontFacing;

        public WebCamTexture Texture => webcam;
        public bool IsRunning => webcam != null && webcam.isPlaying;
        public bool IsFrontFacing => selectedCameraIsFrontFacing;

        public IEnumerator StartCamera()
        {
            if (IsRunning) yield break;

            if (!Application.HasUserAuthorization(UserAuthorization.WebCam))
                yield return Application.RequestUserAuthorization(UserAuthorization.WebCam);

            if (!Application.HasUserAuthorization(UserAuthorization.WebCam))
                yield break;

            WebCamDevice[] devices = WebCamTexture.devices;
            if (devices == null || devices.Length == 0)
                yield break;

            int selectedIndex = 0;
            for (int i = 0; i < devices.Length; i++)
            {
                if (devices[i].isFrontFacing)
                {
                    selectedIndex = i;
                    break;
                }
            }

            selectedCameraIsFrontFacing = devices[selectedIndex].isFrontFacing;
            webcam = new WebCamTexture(devices[selectedIndex].name, 1280, 720, 30);
            webcam.Play();

            float timeout = 5f;
            while (webcam.width <= 16 && timeout > 0f)
            {
                timeout -= Time.unscaledDeltaTime;
                yield return null;
            }

            if (webcam.width <= 16)
                StopCamera();
        }

        public void StopCamera()
        {
            if (webcam == null) return;
            if (webcam.isPlaying) webcam.Stop();
            Destroy(webcam);
            webcam = null;
        }

        private void OnDestroy() => StopCamera();
    }
}
