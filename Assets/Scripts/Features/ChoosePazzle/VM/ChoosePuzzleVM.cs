using Infrastracture;

public interface IChoosePuzzleVM
{
    void ChoosePuzzle(int puzzleId);
}

public class ChoosePuzzleVM : IChoosePuzzleVM
{
    private ICreatePuzzleModel _createPuzzleModel;
    private ICreatePuzzleVM _createPuzzleVM;
    private IWindowCoordinator _windowCoordinator;
    
    public ChoosePuzzleVM(ICreatePuzzleModel createPuzzleModel, ICreatePuzzleVM createPuzzleVm, IWindowCoordinator windowCoordinator)
    {
        _createPuzzleModel = createPuzzleModel;
        _createPuzzleVM = createPuzzleVm;
        _windowCoordinator = windowCoordinator;
    }
        
    public void ChoosePuzzle(int puzzleId)
    {
        var createPuzzleWindow = _windowCoordinator.CreateCreatePuzzleWindow();
        
        var imageRef = GetPropertyImageRefById(puzzleId);
        
        var imageProvider = new ImageProvider();
        
        // вжен порядок вызовов, to discuss
        createPuzzleWindow.Init(_createPuzzleVM, imageProvider);
        _createPuzzleVM.Init(imageRef, _createPuzzleModel, imageProvider);
    }

    private static ImageRef GetPropertyImageRefById(int puzzleId)
    {
        ImageRef imageRef = new ImageRef
        {
            Url = "https://alchetron.com/cdn/lena-sderberg-a5a6cb21-6fe8-436b-afde-07e480f2e3a-resize-750.jpeg",
            Type = ImageType.Url
        };
        return imageRef;
    }
}
