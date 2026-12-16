namespace New_ShouhinKanri.Models.Admin
{
    public class UserListModel
    {
        public string? UserId { get; set; }

        public string? UserName { get; set; }

        public int Role { get; set; }

        public DateTime? CreatedDateTime { get; set; }
    }
}
