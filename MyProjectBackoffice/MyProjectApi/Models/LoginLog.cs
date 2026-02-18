using System;
using System.Collections.Generic;

namespace MyProjectAPI.Models;

public partial class LoginLog
{
    public Guid Id { get; set; }

    public DateTime Time { get; set; }

    public Guid Status { get; set; }

    public string Motive { get; set; } = null!;

    public bool IsSuccess { get; set; }

    public Guid BackOfficeUserId { get; set; }

    public virtual BackofficeUser BackOfficeUser { get; set; } = null!;

    public virtual LogStatus StatusNavigation { get; set; } = null!;
}
