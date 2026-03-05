using System;
using System.Collections.Generic;

namespace MyProjectAPI.Models;

public partial class BackofficeUser
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Mobilenumber { get; set; } = null!;

    public string Email { get; set; } = null!;

    public Guid RoleId { get; set; }

    public Guid DepartmentId { get; set; }

    public string Password { get; set; } = null!;

    public bool? IsActive { get; set; }

    public virtual ICollection<AssignedComplaint> AssignedComplaints { get; set; } = new List<AssignedComplaint>();

    public virtual Department Department { get; set; } = null!;

    public virtual ICollection<LoginLog> LoginLogs { get; set; } = new List<LoginLog>();

    public virtual ICollection<Message> Messages { get; set; } = new List<Message>();

    public virtual Role Role { get; set; } = null!;
}
