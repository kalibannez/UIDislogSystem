using System;
using UniRx;

namespace Features.CreatePuzzle.VM
{
    public interface IPieceSplitButtonVM: IDisposable
    {
        IReadOnlyReactiveProperty<bool> IsAvailable { get; }
        ReactiveProperty<bool> IsChosen { get; }
        IReadOnlyReactiveProperty<int> PiecesCount { get; }
        void OnSelect();
        public int Id { get; }
    } 
    
    public class PieceSplitButtonVM: IPieceSplitButtonVM
    {
        public int Id { get; }
        public IReadOnlyReactiveProperty<bool> IsAvailable => _isAvailable;
        private ReactiveProperty<bool> _isAvailable = new();

        public ReactiveProperty<bool> IsChosen { get; } = new();

        public IReadOnlyReactiveProperty<int> PiecesCount => _piecesCount;
        private ReactiveProperty<int> _piecesCount = new();

        private readonly IReactiveCommand<int> _onSelectCommand;
        public PieceSplitButtonVM(ICreatePuzzleModel createPuzzleModel, int id, IReactiveCommand<int> onSelectCommand)
        {
            Id = id;
            _onSelectCommand = onSelectCommand;
            _isAvailable.Value = createPuzzleModel.GetPieceSplitVariant(id).Available;
            _piecesCount.Value = createPuzzleModel.GetPieceSplitVariant(id).Count;
        }

        public void OnSelect()
        {
            _onSelectCommand.Execute(Id);
        }

        public void SetChosen(bool choosen)
        {
            IsChosen.SetValueAndForceNotify(choosen);
        }

        public void Dispose()
        {
            _isAvailable?.Dispose();
            _piecesCount?.Dispose();
            IsChosen?.Dispose();
        }
    }
}
