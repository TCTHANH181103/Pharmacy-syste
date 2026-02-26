using System;
using System.Collections.Generic;

namespace DomainLayer.Entities;

public partial class ExternalLogin
{
    public int ExternalLoginId { get; set; }

    public int UserId { get; set; }

    public string Provider { get; set; } = null!;

    public string ProviderUserId { get; set; } = null!;

    public string? Email { get; set; }

    public string? DisplayName { get; set; }

    public string? AvatarUrl { get; set; }

    public virtual User User { get; set; } = null!;
}
