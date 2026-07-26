using UnityEngine;
namespace Game.Core.Navigation
{
    public sealed class TransitionService
    {
        public IPageTransition Current { get; set; }

        public TransitionService()
        {
            Current = new NoTransition();
        }

        public void Set(PageTransition transition = PageTransition.None)
        {
            switch (transition)
            {
                case PageTransition.Fade:
                    Current = new FadeTransition();
                    break;

                case PageTransition.SlideLeft:
                    Current = new SlideLeftTransition();
                    break;

                default:
                    Current = new NoTransition();
                    break;
            }
        }
    }
}