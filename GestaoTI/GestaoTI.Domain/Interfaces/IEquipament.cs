
using GestaoTI.Domain.Entities.Enums;

namespace GestaoTI.Domain.Interfaces
{
    public interface IEquipament
    {
        public int getId();
        public string getDescription();
        public string getInternalCode();
        public Etype getType();
        public ESector getSector();
    }
}
