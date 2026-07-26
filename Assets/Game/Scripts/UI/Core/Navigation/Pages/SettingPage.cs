using UnityEngine;
using Game.Core.Navigation;
namespace Game.Pages
{
    public class SettingPage : UIPage
    {
        //public override IPageTransition DefaultTransition => new FadeTransition();

        protected override void OnBackButtonClicked()
        {
            Debug.Log("Back to previous");
            base.OnBackButtonClicked();
        }
        public override void OnCreate()
        {
            Debug.Log("Setting Page Created");
        }

        public override void OnShow()
        {
            Debug.Log("Setting Page Visible");
        }

        public override void OnPause()
        {
            Debug.Log("Setting Page Suspended");
        }

        public override void OnResume()
        {
            Debug.Log("Setting Page Resumed");
        }

        public override void OnHide()
        {
            Debug.Log("Setting Page Hidden");
        }
    }
}