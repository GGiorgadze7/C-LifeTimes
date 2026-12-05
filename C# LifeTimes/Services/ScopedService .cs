using C__LifeTimes.Interfaces;

namespace C__LifeTimes.Services
{
    public class ScopedService : IScopedService
    {
        private readonly Guid _id;

        public ScopedService()
        {
            _id = Guid.NewGuid();
        }

        public Guid GetId()
        {
            return _id;
        }


    }
}
