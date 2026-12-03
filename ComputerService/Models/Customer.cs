using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ComputerService.Models
{
    public class Customer
    {

        [Key]
        public int Id { get; set;}

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }

        public ICollection<Device> Devices { get; set; } = new List<Device>();
    }
}
