using GestaoTI.Domain.Entities.Commons;
using GestaoTI.Domain.Entities.Enums;
using GestaoTI.Domain.Interfaces;

namespace GestaoTI.Domain.Entities
{
    public class Equipament : Dbo
    {
        public string Description { get;private set; } = string.Empty;
        public Etype Type { get; set; }
        public int IdReference { get; private set; }
        public string InternalCode { get; private set; } = string.Empty;
        public ESector Sector { get; set; }

        /// <summary>
        /// Busca pelo banco de dados
        /// </summary>
        /// <param name="id"></param>
        /// <param name="create"></param>
        /// <param name="update"></param>
        /// <param name="description"></param>
        /// <param name="type"></param>
        /// <param name="idReference"></param>
        /// <param name="internalCode"></param>
        /// <param name="sector"></param>
        public Equipament(int id, DateTime create, DateTime update, string description, Etype type, int idReference, string internalCode, ESector sector) : base(id,create,update)
        {
            Description = description;
            Type = type;
            IdReference = idReference;
            InternalCode = internalCode;
            Sector = sector;
        }

        /// <summary>
        /// Implementação de Novo Equipamento
        /// </summary>
        /// <param name="equipament"></param>
        public Equipament(IEquipament equipament)
        {
            IdReference = equipament.getId();
            Description = equipament.getDescription();
            InternalCode = equipament.getInternalCode();
            Type = equipament.getType();
            Sector = equipament.getSector();
            Create_at = DateTime.Now;
            Update_at = DateTime.Now;    

        }
         public void UpdateDescription(string description)
        {
            Description = description;
            Update_at = DateTime.Now;
        }
    }
}
