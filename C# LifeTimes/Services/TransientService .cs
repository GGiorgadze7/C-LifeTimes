using C__LifeTimes.Interfaces;

namespace C__LifeTimes.Services
{
    public class TransientService : ITransientService
    {
        private readonly Guid _id;

        public TransientService()
        {
            _id = Guid.NewGuid();
        }

        public Guid GetId()
        {
            return _id;
        }
    }
}
