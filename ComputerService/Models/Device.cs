using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ComputerService.Models
{
    public class Device
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Brand { get; set; }

        [Required]
        [MaxLength(50)]
        public string Model { get; set; }


        [MaxLength(50)]
        public string? SerialNumber { get; set; }

        [Required]
        [ForeignKey(nameof(CustomerId))]
        public int CustomerId { get; set; }

        
        public Customer Customer { get; set; }

        public ICollection<RepairOrder> RepairOrders { get; set; } = new List<RepairOrder>();
    }
}
