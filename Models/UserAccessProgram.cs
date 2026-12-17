using System;
using System.Collections.Generic;

namespace New_ShouhinKanri.Models;

public partial class UserAccessProgram
{
    public int Id { get; set; }

    public string? UserId { get; set; }

    public int? FormId { get; set; }
}
