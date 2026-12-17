using System;
using System.Collections.Generic;

namespace New_ShouhinKanri.Models;

public partial class MUser
{
    public string? UserId { get; set; } = string.Empty;

    public string? UserName { get; set; }

    public string? Password { get; set; }

    public int? Role { get; set; }

    public int? CreatedUserId { get; set; }

    public DateTime? CreatedDateTime { get; set; }

    public DateTime? ModifiedDateTime { get; set; }

    public DateTime? DeleteDateTime { get; set; }
}
