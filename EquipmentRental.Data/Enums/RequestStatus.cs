using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipmentRental.Data.Enums
{
    public enum RequestStatus
    {
        [Display(Name = "On Hold")]
        OnHold,
        [Display(Name = "Approved")]
        Approved,
        [Display(Name = "In Use")]
        InUse,
        [Display(Name = "Returned")]
        Returned
    }
}
