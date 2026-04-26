using EquipmentRental.Data.Entities.Abstractions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipmentRental.Data.Enums
{
    public enum EquipmentStatus
    {
        [Display(Name = "New")]
        New,
        [Display(Name = "Used")]
        Used,
        [Display(Name = "For Repair")]
        ForRepair
    }
}
