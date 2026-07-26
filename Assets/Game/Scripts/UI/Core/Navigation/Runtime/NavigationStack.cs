using System.Collections.Generic;

namespace Game.Core.Navigation
{
    internal sealed class NavigationStack
    {
        private readonly Stack<UIPage> _pages = new();

        public int Count => _pages.Count;

        public UIPage Current => _pages.Count > 0 ? _pages.Peek() : null;

        public void Push(UIPage page)
        {
            _pages.Push(page);
        }

        public UIPage Pop()
        {
            return _pages.Pop();
        }

        public void Clear()
        {
            _pages.Clear();
        }
    }
}