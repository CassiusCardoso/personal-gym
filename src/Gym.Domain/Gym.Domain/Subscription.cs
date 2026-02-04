using System;
using System.Collections.Generic;
using System.Text;

namespace Gym.Domain
{
    public class Subscription
    {
        public Guid Id { get; private set; }
        public Guid ClientId { get; private set; }
        public decimal Valor { get; private set; }
        public DateTime DueDate { get; private set; }

        public string PaymentStatus { get; private set; }
        public string PaymentType { get; private set; }
        public decimal? Discount { get; private set; }

        public Subscription(Guid id, Guid clientId, decimal valor, DateTime dueDate, string paymentStatus, string paymentType, decimal? discount)
        {
            Id = id;
            ClientId = clientId;
            Valor = valor;
            DueDate = dueDate;
            PaymentStatus = paymentStatus;
            PaymentType = paymentType;
            Discount = discount;

            if (ClientId.Equals(Guid.Empty))
            {
                throw new ArgumentException("ClientId cannot be empty.");
            }
            if(discount.HasValue)
            {
                valor -= discount.Value;

            }
            else
            {
                valor = valor;
                if(valor < 159.90M)
                {
                    throw new ArgumentException("Subscription value cannot be less than 159.90.");

                }

            }
        }
    }
}
