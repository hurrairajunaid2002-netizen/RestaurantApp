namespace RestaurantApp.Models
{
    public class FoodItem
    {
        public int FoodID { get; set; }
        public string FoodName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }

    public class Order
    {
        public int OrderID { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public int FoodID { get; set; }
        public int Quantity { get; set; }
        public decimal TotalAmount { get; set; }
        
        // Joined helper attributes for display list
        public string FoodName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
    }

    public class OrderViewModel
    {
        public List<FoodItem> Menu { get; set; } = new List<FoodItem>();
        public List<Order> ActiveOrders { get; set; } = new List<Order>();
    }
}