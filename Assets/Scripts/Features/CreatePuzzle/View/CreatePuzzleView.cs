using Features.CreatePuzzle.View;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public interface ICreatePuzzleView
{
    void Init(ICreatePuzzleVM createPuzzleVm, IImageProviderView imageProviderView);
}

public class CreatePuzzleView : MonoBehaviour, ICreatePuzzleView
{
    [SerializeField]
    Image puzzleImage;
    
    [SerializeField]
    private TextMeshProUGUI rewardText;
    
    [SerializeField]
    PieceSplitButtonView pieceSplitButtonViewPrefab;
    
    [SerializeField]
    RectTransform pieceSplitButtonSelectorRect;
    
    [SerializeField]
    TextMeshProUGUI playButtonText;

    private IImageProviderView _imageProviderView;

    private ICreatePuzzleVM _createPuzzleVm;
    
    public void Init(ICreatePuzzleVM createPuzzleVm, IImageProviderView imageProviderView)
    {
        _createPuzzleVm = createPuzzleVm;
        _imageProviderView = imageProviderView;
        imageProviderView.OnSuccess += ImageLoaded;
        
        createPuzzleVm.PieceSplitButtons.ObserveAdd().Subscribe(pieceSplitButtonVM =>
        {
            var pieceSplitButtonView = Instantiate(pieceSplitButtonViewPrefab, pieceSplitButtonSelectorRect).GetComponent<IPieceSplitButtonView>();
            pieceSplitButtonView.Init(pieceSplitButtonVM.Value);
        }).AddTo(this);

        createPuzzleVm.Reward.Subscribe(reward =>
        {
            rewardText.text = "Reward: " + reward;
        }).AddTo(this);

        createPuzzleVm.Price.Subscribe(price =>
        {
            if (price.PriceType == PriceType.Free)
            {
                playButtonText.text = "Play";
            }

            if (price.PriceType == PriceType.Ad)
            {
                playButtonText.text = "Play for Ad";
            }

            if (price.PriceType == PriceType.Coins)
            {
                playButtonText.text = $"Play for {price.PriceCount} coins";
            }
        }).AddTo(this);
        
    }

    public void Close()
    {
        _createPuzzleVm.Close();
        Destroy(gameObject);
    }
    
    private void ImageLoaded(Sprite sprite)
    {
        puzzleImage.sprite = sprite;
    }
    
    private void OnDestroy()
    {
        if (_imageProviderView != null) 
        {
            _imageProviderView.OnSuccess -= ImageLoaded;
        }
    }
}
