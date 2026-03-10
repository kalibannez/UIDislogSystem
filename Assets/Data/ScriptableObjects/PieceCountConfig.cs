using System;
using UnityEngine;
using UnityEngine.Serialization;

public enum PriceType
{
    Free,
    Coins,
    Ad
}

[Serializable]
public struct PieceCountStaticData
{
    public int Id;
    public int Count;
    public int Reward;
    public PriceType priceType;
    public int PriceCount;
}

[CreateAssetMenu(fileName = "PieceCountConfig", menuName = "ScriptableObjects/Data/PieceCountConfig")]
public class PieceCountConfig : ScriptableObject
{
    public PieceCountStaticData[] PieceCount;
}
