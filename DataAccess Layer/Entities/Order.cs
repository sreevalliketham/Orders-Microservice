using DataAccess_Layer.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess_Layer.Entities
{
    public class Orders
    {
        [Key] // Primary key
        public Guid Id { get; set; }  // renamed from _id to Id (common convention)

        [Required]
        public Guid OrderID { get; set; }

        [Required]
        public Guid UserID { get; set; }

        [Required]
        public DateTime OrderDate { get; set; }

        [Column(TypeName = "decimal(18,2)")] // Proper precision for SQL Server
        public decimal TotalBill { get; set; }

        // One-to-many relationship
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
       
    }
