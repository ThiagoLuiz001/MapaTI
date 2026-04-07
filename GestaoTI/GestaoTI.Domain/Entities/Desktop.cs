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


        public void SetInternalCode() => InternalCode = Generator.GenarateInternalCode(Id, Type);

        public string getDescription()=> HostName;
        

        public int getId()=> Id;
        

        public string getInternalCode() => InternalCode;
        

        public ESector getSector()=> Located;
        

        public Etype getType() =>Type;
        
    }
}
