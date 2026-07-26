using UnityEngine;
using Game.Core.Navigation;
namespace Game.Pages
{
    public class MainMenuPage : UIPage
    {

        //public override IPageTransition DefaultTransition => new SlideTransition();
        //public override PageTransition pageTransition => base.pageTransition;

        protected override void OnBackButtonClicked()
        {
            Debug.Log("Show Game Exit Popup");
            // base.OnBackButtonClicked();
        }
        public override bool CanGoBack()
        {
            return base.CanGoBack();
        }
        public override void OnCreate()
        {
            Debug.Log("Main Menu Created");
        }

        public override void OnShow()
        {
            Debug.Log("Main Menu Visible");
        }

        public override void OnPause()
        {
            Debug.Log("Main Menu Suspended");
        }

        public override void OnResume()
        {
            Debug.Log("Main Menu Resumed");
        }

        public override void OnHide()
        {
            Debug.Log("Main Menu Hidden");
        }
    }
}