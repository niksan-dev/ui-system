using System.Collections;
using UnityEngine.Events;

namespace Game.Core.Navigation
{
    public sealed class NoTransition : IPageTransition
    {
        public IEnumerator Play(UIPage from, UIPage to, UnityAction callback = null)
        {
            yield break;
        }
    }
}