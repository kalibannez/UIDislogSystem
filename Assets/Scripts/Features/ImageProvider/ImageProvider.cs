using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public enum ImageType
{
    Url,
    Resources,
    Addressables
}

public struct ImageRef
{
    public ImageType Type;
    public string Url;
}

public interface IImageProviderView
{
    event Action<Sprite> OnSuccess;
}

public interface IImageProviderLogic: IDisposable
{
    void StartLoading(ImageRef imageRef);
    void CancelLoading();
    event Action<string> OnError;
}

public class ImageProvider: IImageProviderView, IImageProviderLogic
{
    private CancellationTokenSource _cts;
    
    public event Action<Sprite> OnSuccess;
    public event Action<string> OnError;
    
    // должна быть реализация загрузчиков из разных типов размещения картинки, для упрощения разместим всё здесь
    public void StartLoading(ImageRef imageRef)
    {
        _cts?.Cancel();

        _cts = new CancellationTokenSource();
        LoadTexture(imageRef, _cts.Token);
    }

    public void CancelLoading()
    {
        _cts?.Cancel();
        _cts = null;
    }

    private async void LoadTexture(ImageRef imageRef, CancellationToken cancellationToken)
    {
        try
        {
            using var request = UnityWebRequestTexture.GetTexture(imageRef.Url);

            await request.SendWebRequest().WithCancellation(cancellationToken);

            if (request.result != UnityWebRequest.Result.Success && !cancellationToken.IsCancellationRequested)
            {
                OnError?.Invoke(request.error);
            }

            Texture2D texture2D = DownloadHandlerTexture.GetContent(request);
            var sprite = Sprite.Create(texture2D, new Rect(0, 0, texture2D.width, texture2D.height),
                new Vector2(0.5f, 0.5f));
            
            await UniTask.Delay(1000);
            
            if (!cancellationToken.IsCancellationRequested)
            {
                OnSuccess?.Invoke(sprite);
            }
        }
        catch (Exception e)
        {
            if (!cancellationToken.IsCancellationRequested) {
                OnError?.Invoke(e.ToString());
            }
        }
    }

    public void Dispose()
    {
        _cts?.Cancel();
        _cts?.Dispose();
    }
}
