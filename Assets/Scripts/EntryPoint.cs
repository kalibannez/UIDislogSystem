using Infrastracture;
using UnityEngine;
using VContainer;

public class EntryPoint : MonoBehaviour
{
    [Inject]
    void Construct(IChoosePuzzleVM choosePuzzleVm, WindowCoordinator windowCoordinator)
    {
        var choosePuzzleWindow = windowCoordinator.CreateChoosePuzzleWindow();
        choosePuzzleWindow.Init(choosePuzzleVm);
    }
}
