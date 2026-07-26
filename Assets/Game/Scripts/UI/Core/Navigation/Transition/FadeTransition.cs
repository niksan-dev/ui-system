using System.Collections;
using UnityEngine;
using UnityEngine.Events;
namespace Game.Core.Navigation
{
    public sealed class FadeTransition : IPageTransition
    {
        public IEnumerator Play(UIPage from, UIPage to, UnityAction callback = null)
        {
            // Fade animation will be added here.
            Debug.Log("Fade Transition " + from + "   to  " + to);
            yield return null;
        }
    }
}