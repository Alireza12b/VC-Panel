using App.Domain.Core.Products.DTOs;
using App.Domain.Core.Products.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Core.Products.Contracts.Repositories
{
    public interface IOrderRepository
    {
        Task<TaskResult<OrderDTO>> CreateOrder(Order order, CancellationToken cancellationToken);
        Task<TaskResult<OrderDTO>> GetOrderById(int id, CancellationToken cancellationToken);
        Task<TaskResult<PaginatedOrderDTO>> GetAllOrders(int page = 0, int count = 0, CancellationToken cancellationToken = default);
        Task<TaskResult<OrderDTO>> UpdateOrder(Order order, CancellationToken cancellationToken);
        Task<TaskResult<OrderDTO>> IsOrderExists(string orderId, CancellationToken cancellationToken);
    }
}
