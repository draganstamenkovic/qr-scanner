using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using ZXing;

public class QrCodeScanner : MonoBehaviour
{
    [SerializeField] private RawImage rawImage;
    private WebCamTexture _webcamTexture;

    private void Start()
    {
        _webcamTexture = new WebCamTexture(256, 256);
        rawImage.texture = _webcamTexture;
        StartCoroutine(StartQrCodeScanning());
    }

    private IEnumerator StartQrCodeScanning()
    {
        IBarcodeReader barCodeReader = new BarcodeReader();
        var qrCode = string.Empty;
        _webcamTexture.Play();
        while (string.IsNullOrEmpty(qrCode))
        {
            try
            {
                var colors = _webcamTexture.GetPixels32();
                var result = barCodeReader.Decode(colors, _webcamTexture.width, _webcamTexture.height);
                if (result != null)
                {
                    qrCode = result.Text;
                    if (!string.IsNullOrEmpty(qrCode))
                    {
                        Debug.Log("DECODED TEXT FROM QR: " + qrCode);
                        break;
                    }
                }
            }
            catch (Exception ex) { Debug.LogWarning(ex.Message); }
            // Reduced scan frequency to improve performance
            yield return new WaitForSeconds(0.1f);
        }
        _webcamTexture.Stop();
    }
}
