using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ComputerService.Models
{
    public class RepairOrder
    {
        [Key]
        public int RepairOrderId { get; set; }

        [Required]
        [ForeignKey(nameof(DeviceId))]
        public int DeviceId { get; set; }

        [Required]
        [MaxLength(300)]
        public string ReportedProblem { get; set; }

        [Required]
        public DateTime CreatedOn { get; set; }

        public bool IsCompleted { get; set; }

        public Device Device { get; set; }

        public ICollection<RepairTask> RepairTasks { get; set; } = new List<RepairTask>();
       
    }
}
