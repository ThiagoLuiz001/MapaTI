
using GestaoTI.Domain.Entities.Enums;

namespace GestaoTI.Domain.Entities.Commons
{
    public abstract class DboMachine
    {
        public int Id { get; set; }
        public DateTime Create_at { get; set; }
        public DateTime Update_at { get; set; }
        public EOwner Owner { get; set; }
        public string? Supplier { get; set; } 
        public DateTime? Purhased_in { get; set;} = DateTime.MinValue;
        public DateTime? Guarantee { get; set; } = DateTime.MinValue;
        public EConnectivity Connectivity { get; set; }
        public EStatusEquip Status { get; set; }
        public ESector Located { get; set; }
        public string InternalCode { get; set; } = string.Empty;
        public bool Active { get; set; }
    }
}
