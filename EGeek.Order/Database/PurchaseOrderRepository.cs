using EGeek.Order.PurchaseOrders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EGeek.Order.Database
{
    internal class PurchaseOrderRepository(OrderDbContext context) : IPurchaseOrderRepository
    {
        public async Task Save(PurchaseOrder order)
        {
            await context.AddAsync(order);
        }

        public async Task<List<PurchaseOrder>> GetAll()
        {
            return await context.Orders.ToListAsync(); 
        }

        public async Task<PurchaseOrder?> GetById(PurchaseOrder oreder)
        {
            return await context.Orders.FindAsync(oreder.Id);
        }

        public async Task Commit()
        {
            await context.SaveChangesAsync();
        }
    }
}
