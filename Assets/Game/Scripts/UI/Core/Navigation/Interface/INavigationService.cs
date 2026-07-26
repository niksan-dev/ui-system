using UnityEngine;
namespace Game.Core.Navigation
{
    public interface INavigationService
    {
        UIPage CurrentPage { get; }

        void Push<T>() where T : UIPage;

        void Pop();

        void Replace<T>() where T : UIPage;

        void ClearAndPush<T>() where T : UIPage;

        bool CanGoBack();

        void Back();
    }
}