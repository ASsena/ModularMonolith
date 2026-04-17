using EGeek.Order.PurchaseOrders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EGeek.Order.Database
{
    internal interface IPurchaseOrderRepository
    {
        public Task Save(PurchaseOrder oreder);
        public Task<List<PurchaseOrder>> GetAll();
        public Task<PurchaseOrder?> GetById(PurchaseOrder oreder);
        public Task Commit();

    }
}
