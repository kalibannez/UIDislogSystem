using Features.CreatePuzzle.VM;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace Features.CreatePuzzle.View
{
    public interface IPieceSplitButtonView
    {
        void Init(IPieceSplitButtonVM pieceSplitButtonVM);
    }
    
    public class PieceSplitButtonView: MonoBehaviour, IPieceSplitButtonView
    {
        [SerializeField] 
        private Image pieceSplitImage;
        
        [SerializeField]
        private TextMeshProUGUI pieceNameText;

        private IPieceSplitButtonVM pieceSplitButtonVM;
        
        public void Init(IPieceSplitButtonVM pieceSplitButtonVM)
        {
            this.pieceSplitButtonVM = pieceSplitButtonVM;

            pieceSplitButtonVM.IsChosen.Subscribe(chosen =>
            {
                if (chosen == true)
                {
                    pieceSplitImage.color = Color.green;
                }
                else
                {
                    pieceSplitImage.color = Color.white;
                }
            }).AddTo(this);

            pieceSplitButtonVM.PiecesCount.Subscribe(count =>
            {
                pieceNameText.text = count.ToString();
            }).AddTo(this);
        }

        public void OnSelect()
        {
            pieceSplitButtonVM?.OnSelect();
        }
    }
}