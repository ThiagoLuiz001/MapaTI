using GestaoTI.Domain.Entities.Enums;

namespace GestaoTI.Domain.Entities.Commons
{
    public abstract class Computers
    {


        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string CPU { get; set; } = string.Empty;
        public string Socket { get; set; } = string.Empty;
        public int Slots { get; set; }
        public string DDR { get; set; } = string.Empty;
        public string RAM { get; set; } = string.Empty;
        public int MaxStorage { get; set; }
        public int UsingStorage { get; set; }
        public string DesrciptionStorage { get; set; } = string.Empty;
        public string GPU { get; set; } = string.Empty;
        public string OperatinalSystem { get; set; } = string.Empty;
        public string SystemVersion { get; set; } = string.Empty;
        public string IP { get; set; } = string.Empty;
        public string MachineName { get; set; } = string.Empty;

        public int IdUser { get; set; }
        public Users? User { get; set; }
        public List<int> IdsPerifericos { get; set; } = new List<int>();
        public string Observation { get; set; } = string.Empty;
        public ESector Located { get; set; }

        public DateTime Create_at { get; set; }

        public DateTime Update_at { get; set; }
        public bool Active { get; set; }
        public EStatusEquip Status { get;set;}
    }
}
