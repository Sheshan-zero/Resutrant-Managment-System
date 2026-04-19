namespace RestaurantManagementSystem.Models
{
    public enum MenuItemStatus
    {
        Available,
        OutOfStock
    }

    public enum OrderStatus
    {
        Pending,
        Preparing,
        Served,
        Completed,
        Cancelled
    }

    public enum TableStatus
    {
        Available,
        Occupied,
        Reserved
    }

    public enum ReservationStatus
    {
        Pending,
        Confirmed,
        Completed,
        Cancelled
    }
}
