using System;
using System.Collections.Generic;

namespace MyProjectAPI.Models;

public partial class Smtp
{
    public Guid Id { get; set; }

    public string StmpServer { get; set; } = null!;

    public int StmpPort { get; set; }

    public string SenderName { get; set; } = null!;

    public string SenderPassword { get; set; } = null!;

    public string SenderEmail { get; set; } = null!;

    public bool Ssl { get; set; }

    public string LastReceiver { get; set; } = null!;
}
