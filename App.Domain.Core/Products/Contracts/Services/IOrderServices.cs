using App.Domain.Core.Products.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Core.Products.Contracts.Services
{
    public interface IOrderServices
    {
        Task<TaskResult<OrderDTO>> CreateOrder(OrderDTO order, CancellationToken cancellationToken);
        Task<TaskResult<OrderDTO>> GetOrderById(int id, CancellationToken cancellationToken);
        Task<TaskResult<PaginatedOrderDTO>> GetAllOrders(int page = 0, int count = 0, CancellationToken cancellationToken = default);
        Task<TaskResult<OrderDTO>> UpdateOrder(OrderDTO order, CancellationToken cancellationToken);
    }
}
