using System;
using System.Collections.Generic;
using System.Text;

namespace SmeMs.Domain.Entities
{
    public abstract class BaseEntity
    {
        public Guid Id { get;protected set; }= Guid.NewGuid();
        public DateTime CrearedAt { get; protected set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; protected set;} 
    }
}
