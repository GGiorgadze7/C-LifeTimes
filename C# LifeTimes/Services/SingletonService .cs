using C__LifeTimes.Interfaces;

namespace C__LifeTimes.Services
{
    public class SingletonService : ISingletonService
    {
        private readonly Guid _id;

        public SingletonService()
        {
            _id = Guid.NewGuid();
        }

        public Guid GetId()
        {
            return _id;
        }
    }
}
