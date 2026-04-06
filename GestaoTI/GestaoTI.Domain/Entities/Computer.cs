using GestaoTI.Domain.Entities.Commons;
using GestaoTI.Domain.Entities.Enums;
using GestaoTI.Domain.Interfaces;

namespace GestaoTI.Domain.Entities
{
    public class Computer : Dbo, IEquipament
    {
        public string Name { get; set; } = string.Empty;
        public string CPU { get; set; } = string.Empty;
        public string Socket { get; set; } = string.Empty;
        public string MotherBoard { get; set; } = string.Empty;
        public int Slots { get; set; }
        public string DDR { get; set; } = string.Empty;
        public string RAM { get; set; } = string.Empty;
        public int MaxStorage { get; set; }
        public int UsingStorage { get; set; }
        public string DesrciptionStorage { get; set; } = string.Empty;
        public string GPU { get; set; } = string.Empty;
        public int IdUser { get; set; }
        public Users? User { get; set; }
        public List<int> IdsPerifericos { get; set; } = new List<int>();
        public string Observation { get; set; } = string.Empty;







        public string getDescription()
        {
            return Stri;
        }

        public int getId()
        {
            return Id;
        }

        public string getInternalCode()
        {
            throw new NotImplementedException();
        }

        public ESector getSector()
        {
            throw new NotImplementedException();
        }

        public Etype getType()
        {
            return Etype.Computador;
        }
    }
}
