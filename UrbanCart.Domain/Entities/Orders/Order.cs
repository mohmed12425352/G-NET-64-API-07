using UrbanCart.Domain.Common;

namespace UrbanCart.Domain.Entities.Orders
{
    public class Order : BaseEntity<Guid>
    {
        private Order() { }

        public Order(
            string buyerEmail,
            ICollection<OrderItem> items,
            OrderAddress shipToAddress,
            DeliveryMethod deliveryMethod,
            decimal subTotal)
        {
            BuyerEmail = buyerEmail;
            Items = items;
            ShipToAddress = shipToAddress;
            DeliveryMethod = deliveryMethod;
            DeliveryMethodId = deliveryMethod.Id;
            SubTotal = subTotal;
        }

        public string BuyerEmail { get; private set; } = default!;
        public DateTimeOffset OrderDate { get; private set; } = DateTimeOffset.UtcNow;
        public ICollection<OrderItem> Items { get; private set; } = [];
        public OrderAddress ShipToAddress { get; private set; } = default!;
        public DeliveryMethod DeliveryMethod { get; private set; } = default!;
        public int DeliveryMethodId { get; private set; }
        public OrderStatus Status { get; private set; } = OrderStatus.Pending;
        public decimal SubTotal { get; private set; }
        public string PaymentIntentId { get; private set; } = string.Empty;

        public decimal GetTotal() => SubTotal + (DeliveryMethod?.Cost ?? 0m);

        public void MarkPaymentReceived() => Status = OrderStatus.PaymentReceived;
        public void MarkPaymentFailed() => Status = OrderStatus.PaymentFailed;
    }

}
