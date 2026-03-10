using UnityEngine;

public interface IChoosePuzzleView
{
    public void Init(IChoosePuzzleVM choosePuzzleVM);
}

public class ChoosePuzzleView : MonoBehaviour, IChoosePuzzleView
{
    private IChoosePuzzleVM _choosePuzzleVM;
    
    public void Init(IChoosePuzzleVM choosePuzzleVM)
    {
        _choosePuzzleVM = choosePuzzleVM;
    }

    public void OnChoosePuzzleButtonClicked()
    {
        _choosePuzzleVM.ChoosePuzzle(777);
    }
}
