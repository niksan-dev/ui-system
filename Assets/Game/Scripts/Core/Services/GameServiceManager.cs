using System;
using System.Collections.Generic;

namespace Game.Core.Services
{
    public class GameServiceManager
    {
        private readonly List<IGameService> _services = new();

        public void Register(IGameService service)
        {
            _services.Add(service);
        }

        public void Initialize()
        {
            foreach (var service in _services)
                service.Initialize();
        }

        public void Start()
        {
            foreach (var service in _services)
                service.Start();
        }

        public void Shutdown()
        {
            for (int i = _services.Count - 1; i >= 0; i--)
                _services[i].Shutdown();
        }
    }
}