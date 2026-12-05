using C__LifeTimes.Interfaces;

namespace C__LifeTimes.Services
{
    public class DemoService
    {
        private readonly ISingletonService _singleton;
        private readonly IScopedService _scoped;
        private readonly ITransientService _transient;

        public DemoService(ISingletonService singleton,
                           IScopedService scoped,
                           ITransientService transient)
        {
            _singleton = singleton;
            _scoped = scoped;
            _transient = transient;
        }

        public object GetIds()
        {
            return new
            {
                Singleton = _singleton.GetId(),
                Scoped = _scoped.GetId(),
                Transient = _transient.GetId()
            };
        }
    }
}
