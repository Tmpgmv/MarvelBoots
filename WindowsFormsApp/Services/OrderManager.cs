using MarvelBoots.AppConstants;
using MarvelBoots.AppModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp;

namespace MarvelBoots.Services
{
    internal class OrderManager
    {
        internal static void CreateOrUpdateOrderProduct(Product product, double size, int amount)
        {
            // STUD Консолидировать заказ: при совпадении товара
            // и размера не создавать новую запись в таблице, а добавить к существующей.

            Order cart = GetCart();

            OrderProduct existing = cart.OrderProduct.
                Where(op => op.Product.IdProduct == product.IdProduct &&
                      op.Size == size).FirstOrDefault();

            if (existing != null)
            {
                // STUD Нашли - обновляем.
                existing.Amount += amount;
            }
            else
            {
                // STUD Товара в корзине нет - просто создаем запись.
                OrderProduct orderProduct = new OrderProduct();
                orderProduct.Order = cart;
                orderProduct.Product = product;
                orderProduct.Size = size;
                orderProduct.Amount = amount;
                orderProduct.OrderProductPrice = product.GetPrice();
                Program.context.OrderProduct.Add(orderProduct);
            }

            Program.context.SaveChanges();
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

        public static bool CartExists()
        {
            // STUD У текущего пользователя информационной системы
            // есть доступ к корзине?
            Order cart = GetCart();

            bool cartExists = cart != null;

            return cartExists;
        }

        public static bool CanDelete(Order order)
        {
            // STUD Заказ в закрытом периоде удалить нельзя.

            if (order.IdOrder <= Constant.LastOrderInClosedPeriod)
            {
                return false;
            }

            // STUD Менеджер и администратор могут удалить любой заказ.
            // А авторизованный пользователь увидит только свой
            // заказ в статусе корзина - тоже может его удалить.

            return true;
        }

        public static bool CanEdit(Order order)
        {
            // STUD Администратор может редактировать любой заказ
            // (кроме попадающих в закрытый период).
            // Т.е. может ли данный пользователь вносить - вносить изменения в таблицу Order.

            // STUD Редактирует заказы только администратор.
            // Редактировать заказ а закрытом периде нельзя.

            return UserSession.User.IsAdmin() && order.IdOrder > Constant.LastOrderInClosedPeriod;
        }

        public static bool CanEditAndConfirmCart(Order order)
        {

            // Принцип: если может редактировать, может и подтвердить заказ.

            // Администратор может все.
            // Авторизованный пользователь и менеджер: может манимулировать
            // только заказом, который он сам создал.

            bool can = false;

            // Только корзины (отсекли подтвержденные заказы).
            // Администратор перед редактированием должен перевести
            // заказ в статус "Корзина".
            if (CartExists())
            {
                if (UserSession.User.IsAdmin())
                {
                    can = true;
                }
                else
                {
                    // Только заказы, которые сам создал.                    
                    Order cart = GetCart();
                    can = cart.IdOrder == order.IdOrder;
                }
            }

            return can;
        }

        internal static void DeleteOrder(Order order)
        {
            // STUD Запросить подтверждение.
            DialogResult confirmed = MessageBox.Show("Удалить безвозвратно?",
                "Удалить безвозвратно?", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

            if (confirmed != DialogResult.OK)
            {
                return;
            }

            // STUD Удалить заказ.
            Program.context.Order.Remove(order);
            Program.context.SaveChanges();

            // STUD Сообщить пользователю.
            MessageBox.Show($"Заказ {order.IdOrder} удален.",
                $"Заказ {order.IdOrder} удален.",
                MessageBoxButtons.OK,
                MessageBoxIcon.Exclamation);
        }

        internal static void DeleteOrderProduct(OrderProduct orderProduct)
        {
            // STUD Запросить подтверждение.
            DialogResult confirmed = MessageBox.Show("Удалить безвозвратно?",
                "Удалить безвозвратно?", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

            if (confirmed != DialogResult.OK)
            {
                return;
            }


            // STUD Уведомить пользователя.
            MessageBox.Show($"Товар {orderProduct.Product.IdProduct} удален из заказа.",
                $"Товар {orderProduct.Product.IdProduct} удален из заказа.",
                MessageBoxButtons.OK,
                MessageBoxIcon.Exclamation);

            // STUD Удалить, сохранить изменения.
            Program.context.OrderProduct.Remove(orderProduct);
            Program.context.SaveChanges();
        }

        internal static void UpdateOrder(Order order, DateTime now, string confirmed)
        {
            throw new NotImplementedException();
        }
    }
}
