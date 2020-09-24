using DSoft.Data;

namespace Core.Entities
{
    public class UsersInGroups : IEntity, IAuditable
    {
        public int UserId { get; set; }
        public int GroupId { get; set; }
    }
}
