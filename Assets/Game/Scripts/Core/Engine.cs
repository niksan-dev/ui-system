using Game.Core.Events;
using Game.Core.Navigation;
using Game.Core.Services;
using UnityEngine;

using Game.Pages;
namespace Game.Core
{
    public static class Engine
    {
        public static GameServiceManager Services { get; private set; }

        public static NavigationService Navigation;
        public static void Initialize(NavigationRegistry _registry)
        {
            Services = new GameServiceManager();

            Services.Register(new EventBusService());
            Services.Register(new SceneService());
            Services.Register(new AudioService());

            // IPageFactory pageFactory = new PageFactory();

            // Navigation = new NavigationService(pageFactory);

            Services.Initialize();
            Services.Start();

            InitNavigation(_registry);
        }

        static void InitNavigation(NavigationRegistry _registry)
        {
            var navigationRoot = GameObject.Find("NavigationRoot").transform;

            var factory = new PageFactory(_registry, navigationRoot);

            var transitionService = new TransitionService();
            transitionService.Set(_registry.pageTransition);
            Navigation = new NavigationService(factory, transitionService);
            Navigation.Push<MainMenuPage>();
            // Navigation.Push<SettingPage>();
            //navigationService.Push<>();

            Navigation.Pop();
        }
    }
}