using GestaoTI.Domain.Entities.Commons;
using GestaoTI.Domain.Entities.Enums;
using GestaoTI.Domain.Interfaces;
using GestaoTI.Domain.Services;

namespace GestaoTI.Domain.Entities
{
    public class Peripheral : DboMachine, IEquipament
    {

        public string Model { get; set; } = string.Empty;
        public string Mark { get; set; } = string.Empty;
        public Etype Type { get; set; }
        public ESector Sector { get; set; }


        public void SetInternalCode()=> InternalCode =Generator.GenarateInternalCode(Id, Type);

        public string getDescription()
        {
            return Model;
        }

        public int getId()
        {
            return Id;
        }

        public string getInternalCode()
        {
            return InternalCode;
        }

        public ESector getSector()
        {
            return Sector;
        }

        public Etype getType()
        {
            return Type;
        }
    }
}
