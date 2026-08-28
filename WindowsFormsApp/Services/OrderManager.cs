using MarvelBoots.AppConstants;
using MarvelBoots.AppModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp;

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
            Order cart = GetCart();

            if (cart == null)
            {
                cart = CreateCart(GetCartOwner());
            }

            return cart;
        }

        private static User GetCartOwner()
        {
            return UserSession.User;
        }

        public static Order CreateCart(User user)
        {
            Order order = new Order();
            order.User = user;
            order.Status = Constant.Cart;
            order.Date = DateTime.Now; // STUD Временная дата. При подтверждении заказа обновить дату: по заданию дата фиксируется в момент подтверждения.
            Program.context.Order.Add(order);
            Program.context.SaveChanges();
            return order;
        }

        public static Order GetCart()
        {
            var cartOwner = GetCartOwner();
            if (cartOwner == null)
            {
                return null;
            }

            return Program.context.Order
                .FirstOrDefault(o => o.Status == Constant.Cart &&
                                     o.UserId == cartOwner.IdUser &&
                                     o.IdOrder > Constant.LastOrderInClosedPeriod);
        }
    }
}
