using System;
using System.Collections.Generic;

namespace Infrastructure.Services
{
    public sealed class AllServices
    {
        private readonly Dictionary<Type, IService> _services = new Dictionary<Type, IService>();

        public void RegisterSingle<TService>(TService implementation) where TService : IService =>
            _services.Add(typeof(TService), implementation);

        public TService Single<TService>() where TService : IService =>
            (TService)_services[typeof(TService)];
    }
}
