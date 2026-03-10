using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public interface ICreatePuzzleModel
{
    public int SelectedPieceSplitId { get; }
    public IReadOnlyList<int> GetPiecesOptionsIds();
    public PieceCountData GetPieceSplitVariant(int pieceId);
    void SetPiecesSplitVariantId(int id);
}

public struct PieceCountData
{
    public readonly int Id;
    public readonly int Count;
    public readonly bool Available;
    public readonly int Reward;
    public PriceType PriceType;
    public int PriceCount;

    public PieceCountData(int id, int count, bool available, int reward, PriceType priceType, int priceCount)
    {
        Id = id;
        Count = count;
        Available = available;
        Reward = reward;
        PriceType = priceType;
        PriceCount = priceCount;
    }
}

public class CreatePuzzleModel: ICreatePuzzleModel
{
    public int SelectedPieceSplitId { get; private set; }
    
    private PieceCountConfig _config;

    private List<PieceCountData> pieceCountOptions = new();
    
    public CreatePuzzleModel(PieceCountConfig config)
    {
        _config = config;
        SelectedPieceSplitId = GetStartPieceSplitVariantFromUserService();
        
        foreach (var cur in _config.PieceCount)
        {
            pieceCountOptions.Add(new PieceCountData(cur.Id, cur.Count, CheckPieceSplitAvailableInUserService(cur.Count), cur.Reward, cur.priceType, cur.PriceCount));
        }
    }

    public IReadOnlyList<int> GetPiecesOptionsIds()
    {
        return pieceCountOptions.Select(item => item.Id).ToList();
    }

    // здесь лучше TryGetPieceSplitVariant или exception, to discuss
    public PieceCountData GetPieceSplitVariant(int pieceId)
    {
        var index = pieceCountOptions.FindIndex(idx => idx.Id == pieceId);
        if (index < 0) {
            throw new ArgumentOutOfRangeException(nameof(pieceId), pieceId, "Unknown piece split variant id.");
        }
        return pieceCountOptions[index];
    }
    
    public void SetPiecesSplitVariantId(int id)
    {
        SelectedPieceSplitId = id;
    }

    private int GetStartPieceSplitVariantFromUserService()
    {
        return 2;
    }

    private bool CheckPieceSplitAvailableInUserService(int count) => true;

}
