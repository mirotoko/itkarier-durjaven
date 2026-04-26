using EquipmentRental.Data.Entities.Abstractions;
using EquipmentRental.Data.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipmentRental.Data.Entities
{
    public class Request : BaseEntity
    {
        [Required]
        public DateOnly StartingDate { get; set; }
        [Required]
        public DateOnly Date { get; set; }
        public string Comment { get; set; }
        public RequestStatus Status { get; set; }


        [ForeignKey(nameof(User))]

        public Guid UserId { get; set; }
        public User User { get; set; }

        public List<RequestEquipment> RequestEquipment { get; set; } = new();
    }
}
