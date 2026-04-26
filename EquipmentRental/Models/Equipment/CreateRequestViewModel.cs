using EquipmentRental.Data.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EquipmentRental.Models
{
    public class CreateRequestViewModel
    {
        [Required(ErrorMessage = "Starting date is required")]
        public DateOnly StartingDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        public DateOnly EndDate { get; set; }

        [StringLength(255, ErrorMessage = "Comment cannot exceed 255 characters")]
        public string Comment { get; set; }

        [Required(ErrorMessage = "Please select at least one equipment item")]
        public List<RequestEquipmentItem> EquipmentItems { get; set; } = new();

        public List<Equipment> AvailableEquipment { get; set; } = new();
    }

    public class RequestEquipmentItem
    {
        public Guid EquipmentId { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }
    }
}