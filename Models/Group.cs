
namespace ORMApp.Models
{
    internal class Group
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? RoomId { get; set; }
        public Room Room { get; set; }
    }
}
