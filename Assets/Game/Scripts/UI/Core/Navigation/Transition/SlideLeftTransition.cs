using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using DG.Tweening;
namespace Game.Core.Navigation
{
    public sealed class SlideLeftTransition : IPageTransition
    {
        public IEnumerator Play(UIPage from, UIPage to, UnityAction callback = null)
        {
            Debug.Log("Slide Left is called");
            RectTransform fromRect = from.GetComponent<RectTransform>();
            RectTransform toRect = to.GetComponent<RectTransform>();

            float width = ((RectTransform)toRect.parent).rect.width;

            // Place incoming page to the right
            toRect.anchoredPosition = new Vector2(width, 0);

            // Current page stays at (0,0)
            fromRect.anchoredPosition = Vector2.zero;

            fromRect.DOAnchorPosX(-width, 1);
            toRect.DOAnchorPosX(0, 1).OnComplete(() =>
            {
                if (callback != null)
                {
                    callback.Invoke();
                }
            });
            yield return null;


        }
    }
}