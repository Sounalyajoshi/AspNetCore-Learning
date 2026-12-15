
using Scoped.Interfaces;

namespace Scoped.Services
{
    public class ShoppingService:IShopping
    {
        public Guid _Shopping { get; set; }

       public ShoppingService()
        {
            _Shopping = Guid.NewGuid();
        }
    }
}
