using UnityEngine;
using System.Collections.Generic;
namespace Game.Core.Navigation
{
    public sealed class NavigationService : INavigationService
    {
        private readonly NavigationStack _stack;
        private readonly IPageFactory _factory;

        private readonly TransitionService _transition;

        public UIPage CurrentPage => _stack.Current;

        private readonly Queue<System.Action> _navigationQueue = new();

        private bool _hasPendingNavigation = false;
        private bool _isTransitioning;

        public NavigationService(IPageFactory factory, TransitionService transition)
        {
            _factory = factory;
            _transition = transition;
            _stack = new NavigationStack();
        }


        public void Push<T>() where T : UIPage
        {
            if (TryQueue(() => Push<T>()))
                return;

            PushInternal<T>();
        }
        public void PushInternal<T>() where T : UIPage
        {

            UIPage current = _stack.Current;

            if (current != null)
                current.Pause();

            UIPage next = _factory.Create<T>();

            _stack.Push(next);

            next.Show();
            _isTransitioning = true;
            if (current != null)
            {
                current.StartCoroutine(_transition.Current.Play(current, next, () =>
                {
                    OnTransitionCompleted();
                }));
            }
            else
            {
                OnTransitionCompleted();
            }
        }

        public void Pop()
        {
            if (TryQueue(() => Pop()))
                return;

            PopInternal();
        }

        public void PopInternal()
        {
            if (_stack.Count <= 1)
                return;

            UIPage current = _stack.Pop();

            _stack.Current.Resume();
            _isTransitioning = true;
            if (current != null && _stack.Current != null)
            {
                current.StartCoroutine(_transition.Current.Play(current, _stack.Current, () =>
                {
                    _isTransitioning = false;
                    current.Hide();
                    current.DestroyPage();
                    Object.Destroy(current.gameObject);
                }));
            }
            else
            {
                OnTransitionCompleted();
            }
        }

        public void Replace<T>() where T : UIPage
        {
            if (TryQueue(() => Replace<T>()))
                return;

            ReplaceInternal<T>();
        }

        public void ReplaceInternal<T>() where T : UIPage
        {
            if (_stack.Count > 0)
            {
                UIPage current = _stack.Pop();

                current.Hide();
                current.DestroyPage();

                Object.Destroy(current.gameObject);
            }

            Push<T>();
        }

        public void ClearAndPush<T>() where T : UIPage
        {
            if (TryQueue(() => ClearAndPush<T>()))
                return;

            ClearAndPushInternal<T>();
        }

        public void ClearAndPushInternal<T>() where T : UIPage
        {
            while (_stack.Count > 0)
            {
                UIPage page = _stack.Pop();

                page.Hide();
                page.DestroyPage();

                Object.Destroy(page.gameObject);
            }

            Push<T>();
        }

        private void OnTransitionCompleted()
        {
            _isTransitioning = false;

            ProcessQueue();
        }

        private bool TryQueue(System.Action action)
        {
            if (_isTransitioning)
            {
                if (_navigationQueue.Count == 0)
                    _navigationQueue.Enqueue(action);

                return true;
            }

            return false;
        }

        private void ProcessQueue()
        {
            if (_isTransitioning)
                return;

            if (_navigationQueue.Count == 0)
                return;

            var request = _navigationQueue.Dequeue();

            request.Invoke();
        }

        public bool CanGoBack()
        {
            return _stack.Count > 1;
        }

        public void Back()
        {
            if (CanGoBack())
            {
                Pop();
            }
        }
    }
}