using GestaoTI.Domain.Entities.Commons;
using GestaoTI.Domain.Entities.Enums;

namespace GestaoTI.Domain.Entities
{
    public class Users : Dbo
    {
        public string Name { get; set; } = string.Empty;
        public ESector Sector { get; set; }
        public string UserFunction { get; set; } = string.Empty;

    }
}
