using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Game.Core.Navigation
{
    public sealed class SlideDownTransition : IPageTransition
    {
        public IEnumerator Play(UIPage from, UIPage to, UnityAction callback)
        {
            Debug.Log("Slide Down Transition " + from + "   to  " + to);
            yield return null;
        }
    }
}