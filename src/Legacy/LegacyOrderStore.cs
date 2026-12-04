using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using log4net;
using Newtonsoft.Json;

namespace DepsTest.Legacy
{
    public class Order
    {
        public int Id { get; set; }

        public string Customer { get; set; }

        public decimal Total { get; set; }
    }

    public class LegacyOrdersContext : DbContext
    {
        public LegacyOrdersContext()
            : base("name=LegacyOrders")
        {
        }

        public DbSet<Order> Orders { get; set; }
    }

    public class LegacyOrderStore
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(LegacyOrderStore));

        public string ExportOrdersAsJson()
        {
            using (var db = new LegacyOrdersContext())
            {
                List<Order> orders = db.Orders.OrderBy(o => o.Id).ToList();
                Log.InfoFormat("Exporting {0} orders", orders.Count);
                return JsonConvert.SerializeObject(orders);
            }
        }
    }
}
