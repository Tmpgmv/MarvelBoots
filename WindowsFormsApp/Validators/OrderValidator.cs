using MarvelBoots.AppModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarvelBoots.Validators
{
    internal class OrderValidator
    {
        internal static void NotEmpty(Order order)
        {
            bool orderProductsExist = order.OrderProduct.Count() > 0;

            if (!orderProductsExist)
            {
                throw new ValidationException("Нельзя подтвердить заказ без товарных позиций.");
            }
        }
    }
}
