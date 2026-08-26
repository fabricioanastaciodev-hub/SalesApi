using System;
using System.Collections.Generic;
using System.Text;

namespace Sales.Application.Interfaces
{
    public interface IEventPublisher
    {
        Task PublishAsync(string eventName, object data);
    }
}
