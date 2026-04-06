using GestaoTI.Domain.Entities.Commons;
using GestaoTI.Domain.Entities.Enums;
using GestaoTI.Domain.Interfaces;
using GestaoTI.Domain.Services;

namespace GestaoTI.Domain.Entities
{
    public class Desktop : Computers, IEquipament
    {
        


        public string Motherboard { get; set; } = string.Empty;
        public Etype Type { get; set; }


        public string getDescription()
        {
            return MachineName;
        }

        public int getId()
        {
            return Id;
        }

        public string getInternalCode()
        {
            return Generator.GenarateInternalCode(Id,Type);
        }

        public ESector getSector()
        {
            return Located;
        }

        public Etype getType()
        {
            return Type;
        }
    }
}
