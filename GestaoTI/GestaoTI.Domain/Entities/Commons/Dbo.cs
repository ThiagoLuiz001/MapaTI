

namespace GestaoTI.Domain.Entities.Commons
{
    public abstract class Dbo
    {
        public int Id { get; set; }
        public DateTime Create_at { get; set; }
        public DateTime Update_at { get; set; }
        public bool Active { get; set; }

        public Dbo(int id, DateTime create, DateTime update)
        {
            Id = id;
            Create_at = create;
            Update_at = update;
        }

        public Dbo() { }
    }
}
