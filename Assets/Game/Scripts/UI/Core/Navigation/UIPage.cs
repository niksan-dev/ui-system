using UnityEngine;
using UnityEngine.UI;
namespace Game.Core.Navigation
{
    public abstract class UIPage : MonoBehaviour
    {

        //public virtual IPageTransition DefaultTransition => new FadeTransition();
        public UIPageState State { get; internal set; }

        [Header("Navigation")]
        [SerializeField] private Button backButton;

        void Awake()
        {
            if (backButton != null)
            {
                backButton.onClick.AddListener(OnBackButtonClicked);
            }
        }

        protected virtual void OnBackButtonClicked()
        {
            Engine.Navigation.Back();
        }

        internal void Create()
        {
            State = UIPageState.Created;
            OnCreate();
        }

        internal void Show()
        {
            State = UIPageState.Visible;
            gameObject.SetActive(true);
            OnShow();
        }

        internal void Hide()
        {
            State = UIPageState.Hidden;
            gameObject.SetActive(false);
            OnHide();
        }

        internal void Pause()
        {
            State = UIPageState.Suspended;
            OnPause();
        }

        internal void Resume()
        {
            State = UIPageState.Visible;
            OnResume();
        }

        internal void DestroyPage()
        {
            State = UIPageState.Destroyed;
            backButton.onClick.RemoveListener(OnBackButtonClicked);
            OnDestroyPage();
        }

        public virtual void OnCreate() { }
        public virtual void OnShow() { }
        public virtual void OnHide() { }
        public virtual void OnPause() { }
        public virtual void OnResume() { }
        public virtual void OnDestroyPage() { }

        public virtual bool CanGoBack() => true;
    }
}