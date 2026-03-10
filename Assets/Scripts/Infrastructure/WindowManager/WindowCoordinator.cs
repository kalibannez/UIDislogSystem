using UnityEngine;

namespace Infrastracture
{
    public interface IWindowCoordinator
    {
        public IChoosePuzzleView CreateChoosePuzzleWindow();
        public ICreatePuzzleView CreateCreatePuzzleWindow();
    }
    
    public class WindowCoordinator: MonoBehaviour, IWindowCoordinator
    {
        [SerializeField] 
        private GameObject _choosePuzzlePrefab;
        
        [SerializeField]
        private GameObject _createPuzzleWindowPrefab;
        
        [SerializeField]
        private RectTransform _windowsRootTransform;
        
        public IChoosePuzzleView CreateChoosePuzzleWindow()
        {
            var choosePuzzleGO = Instantiate(_choosePuzzlePrefab).GetComponent<RectTransform>();
            choosePuzzleGO.SetParent(_windowsRootTransform, false);
            
            return choosePuzzleGO.GetComponent<IChoosePuzzleView>();
        }
        
        public ICreatePuzzleView CreateCreatePuzzleWindow()
        {
            var createPuzzleGO = Instantiate(_createPuzzleWindowPrefab).GetComponent<RectTransform>();
            createPuzzleGO.SetParent(_windowsRootTransform, false);
            
            return createPuzzleGO.GetComponent<ICreatePuzzleView>();
        }
    }
}