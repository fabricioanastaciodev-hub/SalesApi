using System;
using System.Collections.Generic;
using System.Text;

namespace Sales.Application.Events
{
    public static class EventNames
    {
        public const string SaleCreated = "SaleCreated";
        public const string SaleModified = "SaleModified";
        public const string SaleCancelled = "SaleCancelled";
        public const string ItemCancelled = "ItemCancelled";
    }
}
