using MarvelBoots.AppModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarvelBoots.Services
{
    internal class OrderManager
    {
        internal static void CreateOrUpdateOrderProduct(Product product, double size, int amount)
        {
            throw new NotImplementedException();
        }

        internal static Order GetOrCreateCart()
        {
            throw new NotImplementedException();
        }

        private static User GetCartOwner()
        {
            return UserSession.User;
        }
    }
}
