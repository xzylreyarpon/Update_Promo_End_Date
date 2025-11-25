using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KCC.Update_Promo_End_Date.Core.Model
{
    public class UpedModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Qty { get; set; }
        public int Price { get; set; }
        public string PromoDisplayId { get; set; }
        public string PromoId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime NewEndDate { get; set; }
        public string TicketNo { get; set; }
        public string ProcessedBy { get; set; }
    }
}
