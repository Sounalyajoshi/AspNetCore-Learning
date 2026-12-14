
using Singleton.Interfaces;

namespace Singleton.Services
{
    public class TeaService:ITea
    {

        private Guid _Tea;

        public TeaService()
        {
            _Tea = Guid.NewGuid();
        }

         public Guid getTea()
        {
            return _Tea;
        }
    }
}
