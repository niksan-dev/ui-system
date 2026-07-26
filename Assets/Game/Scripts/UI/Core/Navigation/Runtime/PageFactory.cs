using UnityEngine;

namespace Game.Core.Navigation
{
    public sealed class PageFactory : IPageFactory
    {
        private readonly NavigationRegistry _registry;
        private readonly Transform _pageRoot;

        public PageFactory(NavigationRegistry registry, Transform pageRoot)
        {
            _registry = registry;
            _pageRoot = pageRoot;
        }

        public T Create<T>() where T : UIPage
        {
            UIPage prefab = _registry.GetPage(typeof(T));

            if (prefab == null)
            {
                throw new System.Exception(
                    $"Page '{typeof(T).Name}' is not registered.");
            }

            return Object.Instantiate(prefab, _pageRoot) as T;
        }
    }
}