using Infrastracture;
using UnityEngine;
using VContainer;
using VContainer.Unity;

public class Binders : LifetimeScope
{
    [SerializeField]
    private PieceCountConfig pieceCountConfig;
    
    [SerializeField]
    private WindowCoordinator windowCoordinator;
    
    
    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterInstance(pieceCountConfig);

        builder.Register<ChoosePuzzleVM>(Lifetime.Transient).As<IChoosePuzzleVM>();
        
        builder.Register<CreatePuzzleModel>(Lifetime.Singleton).As<ICreatePuzzleModel>();
        builder.Register<CreatePuzzleVM>(Lifetime.Transient).As<ICreatePuzzleVM>();
        
        builder.RegisterInstance(windowCoordinator).As<IWindowCoordinator>();
    }
}
