using UnityEngine;
using Game.Core;

using Game.Core.Navigation;
using Game.Pages;
using System.Collections;
namespace Game.Bootstrap
{
    public class Bootstrapper : MonoBehaviour
    {
        public static NavigationService navigationService;
        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            var _registry = GameObject.FindAnyObjectByType<NavigationRegistry>();
            Engine.Initialize(_registry);

            StartCoroutine(ChangePage());
        }

        IEnumerator ChangePage()
        {
            // yield return new WaitForSeconds(2);
            // Engine.Navigation.Push<SettingPage>();


            yield return new WaitForSeconds(2);
            Engine.Navigation.Push<SettingPage>();

            yield return new WaitForSeconds(2);
            Engine.Navigation.Push<ProfilePage>();
        }
    }
}