using App.Domain.Core.Products.Contracts.Repositories;
using App.Domain.Core.Products.DTOs;
using App.Domain.Core.Products.Entities;
using App.Infra.Data.SqlSer.EF.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace App.Infra.Data.Repos.EF
{
    public class OrderRepository : IOrderRepository
    {
        private readonly VCDBContext _dbContext;

        public OrderRepository(VCDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<TaskResult<OrderDTO>> CreateOrder(Order order, CancellationToken cancellationToken)
        {
            var result = new TaskResult<OrderDTO>();
            try
            {
                await _dbContext.Orders.AddAsync(order, cancellationToken);
                await _dbContext.SaveChangesAsync();
                result.IsSuccess = true;
                result.Message = "Order successfully created.";
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
                result.IsSuccess = false;
            }
            return result;
        }

        public async Task<TaskResult<PaginatedOrderDTO>> GetAllOrders(int page = 0, int count = 0, CancellationToken cancellationToken = default)
        {
            var result = new TaskResult<PaginatedOrderDTO>()
            {
                IsSuccess = true,
                Message = "Operation was successfull."
            };
            var orders = new List<Order>();
            if (page == 0 && count == 0)
            {
                orders = await _dbContext.Orders
                            .AsNoTracking()
                            .Include(x => x.Customer)
                            .Include(x => x.Subscription).ThenInclude(x => x.SubscriptionOptions)
                            .ToListAsync(cancellationToken: cancellationToken);
            }
            else
            {
                orders = await _dbContext.Orders.AsNoTracking()
                            .Include(x => x.Customer)
                            .Include(x => x.Subscription).ThenInclude(x => x.SubscriptionOptions)
                            .Skip((page - 1) * count)
                            .Take(count)
                            .ToListAsync(cancellationToken: cancellationToken);
            }

            if (orders.Count < 1)
            {
                result.IsSuccess = false;
                result.Message = "Currently there is no order.";
                return result;
            }

            result.Data = new PaginatedOrderDTO()
            {
                Items = orders.Select(MapToDTO),
                PageIndex = page,
                PageSize = count
            };
            return result;
        }

        public async Task<TaskResult<OrderDTO>> GetOrderById(int id, CancellationToken cancellationToken)
        {
            var result = new TaskResult<OrderDTO>()
            {
                IsSuccess = true,
                Message = "Operation was successfull."
            };
            var data = await _dbContext.Orders
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
            if (data == null)
            {
                result.IsSuccess = false;
                result.Message = "There is no order with this id.";
                return result;
            };
            result.Data = MapToDTO(data);
            return result;
        }

        public Task<TaskResult<OrderDTO>> UpdateOrder(Order order, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public async Task<TaskResult<OrderDTO>> IsOrderExists(string orderId, CancellationToken cancellationToken)
        {
            var order = await _dbContext.Orders.FirstOrDefaultAsync(cancellationToken);
            var result = new TaskResult<OrderDTO>()
            {
                IsSuccess = true,
                Message = "Order is exists."
            };
            if (order == null)
            {
                result.IsSuccess = false;
                result.Message = "Order doesn't exists.";
            }
            return result;
        }

        private static Order MapToEntity(OrderDTO dto)
        {
            return new Order
            {
                Id = dto.Id,
                CreateDate = dto.CreateDate,
                UpdateDate = dto.UpdateDate,
                PayAmount = dto.PayAmount,
                Customer = dto.Customer,
                Subscription = dto.Subscription,
                Gateway = dto.Gateway,
                IsVerified = dto.IsVerified,
                OrderId = dto.OrderId,
                PaymentId = dto.PaymentId,
                PaymentUrl = dto.PaymentUrl,
                Status = dto.Status,
                Type = dto.Type
            };
        }

        private static OrderDTO MapToDTO(Order entity)
        {
            return new OrderDTO
            {
                Id = entity.Id,
                CreateDate = entity.CreateDate,
                UpdateDate = entity.UpdateDate,
                PayAmount = entity.PayAmount,
                Customer = entity.Customer,
                Subscription = entity.Subscription,
                Gateway = entity.Gateway,
                IsVerified = entity.IsVerified,
                OrderId = entity.OrderId,
                PaymentId = entity.PaymentId,
                PaymentUrl = entity.PaymentUrl,
                Status = entity.Status,
                Type = entity.Type
            };
        }

    }
}
