using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipmentRental.Data.Entities
{
    public class RequestEquipment
    {
        public int Quantity { get; set; }

        [ForeignKey(nameof(Equipment))]
        public Guid EquipmentId { get; set; }
        public Equipment? Equipment { set; get; }

        [ForeignKey(nameof(Request))]
        public Guid RequestId { get; set; }
        public Request? Request { set; get; }
    }
}
