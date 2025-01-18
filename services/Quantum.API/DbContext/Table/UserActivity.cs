using System;
using System.Collections.Generic;

namespace Quantum.API.DbContext.Table;

public partial class UserActivity
{
    public int? ActivityId { get; set; }

    public int UserId { get; set; }

    public string ActivityName { get; set; } = null!;

    public DateTime BookedAt { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? DeletedBy { get; set; }

    public DateTime? DeletedAt { get; set; }

    public bool IsDeleted { get; set; }
}
