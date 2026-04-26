using EquipmentRental.Data.Entities.Abstractions;
using EquipmentRental.Data.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipmentRental.Data.Entities
{
    public class Equipment : BaseEntity
    {
        [MaxLength(64)]
        public string Name { get; set; }

        [MaxLength(255)]
        public string Description { get; set; }

        public int Quantity { get; set; }

        public string? ImagePath { get; set; }

        public EquipmentStatus Status { get; set; }

        public List<RequestEquipment> RequestEquipment { get; set; } = new();
    }
}
