using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Game.Core.Navigation
{
    public sealed class SlideUpTransition : IPageTransition
    {
        public IEnumerator Play(UIPage from, UIPage to, UnityAction callback = null)
        {
            Debug.Log("Slide Up Transition " + from + "   to  " + to);
            yield return null;
        }
    }
}