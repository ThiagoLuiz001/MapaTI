using System;
using System.Collections.Generic;
using System.Text;
using GestaoTI.Domain.Entities.Commons;
using GestaoTI.Domain.Entities.Enums;
using GestaoTI.Domain.Interfaces;

namespace GestaoTI.Domain.Entities
{
    public class Peripheral : Dbo, IEquipament
    {

        public string Model { get; set; } = string.Empty;
        public string Mark { get; set; } = string.Empty;
        public Etype Type { get; set; }
        public ESector Sector { get; set; }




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
            throw new NotImplementedException();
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
