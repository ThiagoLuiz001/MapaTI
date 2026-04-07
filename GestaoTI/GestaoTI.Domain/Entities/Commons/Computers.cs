

namespace GestaoTI.Domain.Entities.Commons
{
    public abstract class Computers : DboMachine
    {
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
        public string HostName { get; set; } = string.Empty;
        public string MAC { get; set; } = string.Empty;
        public int IdUser { get; set; }
        public Users? User { get; set; }
        public List<int>? IdsPerifericos { get; set; } = new List<int>();
        public List<Peripheral>? Peripherals { get; set; } = new List<Peripheral>();
        public string Observation { get; set; } = string.Empty;


    }
}
