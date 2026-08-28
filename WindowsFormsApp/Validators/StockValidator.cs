using MarvelBoots.AppModels;
using MarvelBoots.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp;

namespace MarvelBoots.Validators
{
    internal class StockValidator
    {
        internal static void NonNegative(int productId, double size, int amount)
        {
            // STUD Узнаем остаток товара на складе.
            ProductSize productSize = Program.context.ProductSize.Where(ps => ps.ProductId == productId && ps.Size == size).First();
            int stock = productSize.Stock;


            // STUD Получаем корзину.
            Order cart = OrderManager.GetCart();

            // STUD Суммируем, сколько этого товара/размера уже в корзине.
            int cartAmount = cart.OrderProduct
                .Where(op => op.ProductId == productId && op.Size == size)
                .Sum(op => op.Amount);

            // STUD Определяем, сколько этого товара/размера покупатель желает купить.
            int toBeOrdered = cartAmount + amount;

            // STUD Сверяем с остатком.
            int leftover = productSize.Stock - toBeOrdered;

            // STUD Если перебор, сообщаем, сколько пользователь хочет, а сколько реально есть. 

            if (leftover < 0)
            {
                throw new ValidationException($"Вы заказываете {toBeOrdered} с учетом товара в корзине. Это больше, чем есть на складе. Товарный запас {productSize.Stock} шт.");
            }
        }

        internal static void NonNegative(Order order)
        {
            throw new NotImplementedException();
        }
    }
}
