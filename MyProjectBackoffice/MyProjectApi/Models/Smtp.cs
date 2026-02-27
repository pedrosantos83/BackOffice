using System;
using System.Collections.Generic;

namespace MyProjectAPI.Models;

public partial class Smtp
{
    public Guid Id { get; set; }

    public string SmtpServer { get; set; } = null!;

    public int SmtpPort { get; set; }

    public string SenderName { get; set; } = null!;

    public string SenderPassword { get; set; } = null!;

    public string SenderEmail { get; set; } = null!;

    public bool EnableSsL { get; set; }

    public string LastReceiver { get; set; } = null!;

    public string? Token { get; set; }

    public bool? IsActive { get; set; }
}
