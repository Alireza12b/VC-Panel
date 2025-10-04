using App.Domain.Core.Products.Contracts.Repositories;
using App.Domain.Core.Products.Contracts.Services;
using App.Domain.Core.Products.DTOs;
using App.Domain.Core.Products.Entities;
using App.Domain.Core.Products.Enums;
using Framework.Utilities;
using NOWPaymentsAPI;
using NOWPaymentsAPI.Models;

namespace App.Domain.Services
{
    public class OrderService : IOrderServices
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ApiClient _nowpaymentsClient;

        public OrderService(IOrderRepository orderRepository, ApiClient nowpaymentsClient)
        {
            _orderRepository = orderRepository;
            _nowpaymentsClient = nowpaymentsClient;
        }

        public async Task<TaskResult<OrderDTO>> CreateOrder(OrderDTO order, CancellationToken cancellationToken)
        {
            var result = new TaskResult<OrderDTO>()
            {
                Data = order
            };
            string orderId;
            TaskResult<OrderDTO> orderExistResult;
            do
            {
                orderId = OrderUtils.OrderIdGenerate();
                orderExistResult = await _orderRepository.IsOrderExists(orderId, cancellationToken);
            } while (orderExistResult.IsSuccess);

            switch (order.Gateway)
            {
                case PaymentGateway.Nowpayments:
                    {
                        var response = await _nowpaymentsClient.PostInvoice(new InvoiceRequest()
                        {
                            SuccessUrl = $"https://dash.vision-cheat.com/en/panel/order/success?orderId={orderId}",
                            CancelUrl = $"https://dash.vision-cheat.com/en/panel/order/failed?orderId={orderId}",
                            PriceAmount = decimal.Parse(order.PayAmount.ToString()),
                            IpnCallbackUrl = "https://api.vision-cheat.com/v1/order/verify",
                            IsFeePaidByUser = true,
                            IsFixedRate = true,
                            OrderDescription = order.Type == PaymentType.BuyProduct ? order.Subscription!.Cheat.Title : "Wallet topup",
                            OrderId = orderId,
                            PriceCurrency = "usd"
                        }, cancellationToken);
                        if(response == null)
                        {
                            result.IsSuccess = false;
                            result.Message = "There was a problem in selected payment gateway.";
                            return result;
                        }
                        order.PaymentUrl = response.InvoiceUrl;
                    }
                    break;
                default:
                    {
                        result.IsSuccess = false;
                        result.Message = "The gateway you selected is not exist or disable. Contact to site administrator!";
                        return result;
                    }
            }
            var dbOrder = new Order()
            {
                CreateDate = DateTime.UtcNow,
                UpdateDate = DateTime.UtcNow,
                PayAmount = order.PayAmount,
                Customer = order.Customer,
                Gateway = order.Gateway,
                IsVerified = false,
                OrderId = order.OrderId,
                PaymentId = order.PaymentId,
                PaymentUrl = order.PaymentUrl,
                Status = PaymentStatus.Pending,
                Type = order.Type,
            };
            return await _orderRepository.CreateOrder(dbOrder, cancellationToken);
        }

        public async Task<TaskResult<PaginatedOrderDTO>> GetAllOrders(int page = 0, int count = 0, CancellationToken cancellationToken = default)
        {
            return await _orderRepository.GetAllOrders(page, count, cancellationToken);
        }

        public async Task<TaskResult<OrderDTO>> GetOrderById(int id, CancellationToken cancellationToken)
        {
            return await _orderRepository.GetOrderById(id, cancellationToken);
        }

        public Task<TaskResult<OrderDTO>> UpdateOrder(OrderDTO order, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
