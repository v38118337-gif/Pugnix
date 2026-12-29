using System.Collections;
using UnityEngine;

namespace STRIKON
{
    /// <summary>
    /// Minimal camera lifecycle wrapper. No frames are uploaded or persisted.
    /// </summary>
    public sealed class CameraPreviewController : MonoBehaviour
    {
        private WebCamTexture webcam;

        public WebCamTexture Texture => webcam;
        public bool IsRunning => webcam != null && webcam.isPlaying;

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

            webcam = new WebCamTexture(devices[0].name, 1280, 720, 30);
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
