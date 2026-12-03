using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ComputerService.Models
{
    public class RepairTask
    {
        [Key]
        public int RepairTaskId { get; set; }


        [Required]
        [ForeignKey(nameof(RepairOrderId))]
        public int RepairOrderId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Description { get; set; }

        [Required]
        [Precision(10, 2)]
        public decimal Price { get; set; }

        public RepairOrder RepairOrder { get; set; }
    }
}
