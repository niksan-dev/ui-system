using System.Collections;
using UnityEngine.Events;

namespace Game.Core.Navigation
{
    public interface IPageTransition
    {
        IEnumerator Play(UIPage from, UIPage to, UnityAction callback = null);
    }
}


public enum PageTransition
{
    None,
    Fade,
    SlideLeft,
    SlideRight,
    SlideUp,
    SlideDown
}