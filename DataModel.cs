using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CocoCola_SL
{
    public class Header
    {
        public string type { get; set; }
    }

    public class Content
    {
        // From Server
        public string orderId { get; set; }
        public int PalletCount { get; set; }
        public int ALSNo { get; set; }
        public string VehicleNumber { get; set; }
        public string VehicleType { get; set; }

        // From PLC (filled in client side before posting)
        public string OrderStatus { get; set; }
        public string OrderStatusDT { get; set; }
        public int LPalletCount { get; set; }
        public string reason { get; set; }
        public string buffer { get; set; }
    }

    public class Message
    {
        public Header header { get; set; }
        public List<Content> content { get; set; }
    }

}
