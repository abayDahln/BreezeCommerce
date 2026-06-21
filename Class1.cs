using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BreezeCommerce
{
    public class Class1
    {
        public static int userID;
        public static string email;
        public static string fullname;
        public static char role;
        public static List<Cart> cart = new List<Cart>();

    }

    public class Cart
    {
        public int productId { get; set; }
        public int qty { get; set; }
        public string name { get; set; }
        public int price { get; set; }
        public int subtotal { get; set; }
    }
}
