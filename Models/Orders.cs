using System.ComponentModel.DataAnnotations;

namespace WebApiCoreLecture.Models
{
    public class Orders
    {
        [Key]
        public int Id { get; set; }
        public string OrdersName { get; set; }
        public string OrderStatus { get; set; } = "Pending";
        public string OrdersStatusDescription { get; set; } = string.Empty; 
    }
}
