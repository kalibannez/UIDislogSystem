using System;
using System.Collections.Generic;
using Features.CreatePuzzle.VM;
using UniRx;
using UnityEngine;

public interface ICreatePuzzleVM
{
    IReadOnlyReactiveCollection<IPieceSplitButtonVM> PieceSplitButtons { get; }
    public IReadOnlyReactiveProperty<int> Reward { get; }
    public IReadOnlyReactiveProperty<PlayPrice> Price { get; }
    void Init(ImageRef previewImage, ICreatePuzzleModel createPuzzleModel, IImageProviderLogic imageProviderLogic);
    void Close();
}

public class CreatePuzzleVM: ICreatePuzzleVM, IDisposable
{
    private ICreatePuzzleModel _createPuzzleModel;
    private readonly ReactiveCommand<int> _selectPiecesSplitVariantCommand = new();
    
    public IReadOnlyReactiveProperty<int> Reward  => _reward;
    private ReactiveProperty<int> _reward = new();
    
    public IReadOnlyReactiveProperty<PlayPrice> Price => _price;
    private ReactiveProperty<PlayPrice> _price = new();

    public IReadOnlyReactiveCollection<IPieceSplitButtonVM> PieceSplitButtons => _pieceSplitButtons;
    private ReactiveCollection<IPieceSplitButtonVM> _pieceSplitButtons { get; } = new();

    private CompositeDisposable _disposable = new();

    private IImageProviderLogic _imageProviderLogic;

    public CreatePuzzleVM()
    {
        _selectPiecesSplitVariantCommand.Subscribe(SelectPiecesSplitVariant).AddTo(_disposable);
    }
    
    public void Init(ImageRef previewImage, ICreatePuzzleModel createPuzzleModel, IImageProviderLogic imageProviderLogic)
    {
        _createPuzzleModel = createPuzzleModel;
        _imageProviderLogic = imageProviderLogic;
        
        _imageProviderLogic.StartLoading(previewImage);
        _imageProviderLogic.OnError += OnImageLoadingError;
        
        foreach (var piecesOptionsId in createPuzzleModel.GetPiecesOptionsIds())
        {
            _pieceSplitButtons.Add(new PieceSplitButtonVM(_createPuzzleModel, piecesOptionsId, _selectPiecesSplitVariantCommand));
        }
        
        SelectPiecesSplitVariant(_createPuzzleModel.SelectedPieceSplitId);
    }

    public void SelectPiecesSplitVariant(int id)
    {
        _createPuzzleModel.SetPiecesSplitVariantId(id);
        var pieceSplitVariant = _createPuzzleModel.GetPieceSplitVariant(id);
        _reward.Value = pieceSplitVariant.Reward;
        
        foreach (var pieceSplitButtonVm in PieceSplitButtons)
        {
            pieceSplitButtonVm.IsChosen.SetValueAndForceNotify(pieceSplitButtonVm.Id == id);
        }
        
        _price.Value = new PlayPrice(pieceSplitVariant.PriceType, pieceSplitVariant.PriceCount);
    }

    private void OnImageLoadingError(string errorMessage)
    {
        Debug.LogError("Image loading error:" + errorMessage);
    }

    public void Close()
    {
        _imageProviderLogic.OnError -= OnImageLoadingError;
        _imageProviderLogic.Dispose();
        foreach (var pieceSplitButtonVm in _pieceSplitButtons)
        {
            pieceSplitButtonVm.Dispose();
        } 
        _pieceSplitButtons.Clear();
    }

    public void Dispose()
    {
        _disposable.Dispose();
    }
}
