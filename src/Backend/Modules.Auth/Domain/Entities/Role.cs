using System;

namespace Kripton.Erp.Modules.Auth.Domain.Entities
{
    public class Role
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public virtual System.Collections.Generic.List<User> Users { get; set; } = new System.Collections.Generic.List<User>();
    }
}

