using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Core.Navigation
{
    public class NavigationRegistry : MonoBehaviour
    {
        [Serializable]
        public class PageEntry
        {
            public UIPage Prefab;
        }

        [SerializeField]
        internal PageTransition pageTransition = PageTransition.None;

        [SerializeField]
        private List<PageEntry> pages = new();

        private Dictionary<Type, UIPage> cache;

        private void Awake()
        {
            cache = new Dictionary<Type, UIPage>();

            foreach (var page in pages)
            {
                cache[page.Prefab.GetType()] = page.Prefab;
            }
        }

        public UIPage GetPage(Type type)
        {
            return cache[type];
        }
    }
}