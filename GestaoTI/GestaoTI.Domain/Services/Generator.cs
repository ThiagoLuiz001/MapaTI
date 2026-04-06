using GestaoTI.Domain.Entities.Enums;
using System.Text;

namespace GestaoTI.Domain.Services
{
    public static class Generator
    {
        public static string GenarateInternalCode(int id, Etype type)
        {
            StringBuilder str = new StringBuilder();
            switch(type)
            {
                case Etype.Computador:
                    str.Append("COMP");
                    break;
                case Etype.Notebook:
                    str.Append("NOTE");
                    break;
                case Etype.Servidor:
                    str.Append("SERV");
                    break ;
                case Etype.Impressora:
                    str.Append("IMP");
                    break;
                case Etype.Roteador:
                    str.Append("ROUT");
                    break;
                case Etype.Switch:
                    str.Append("SWT");
                    break;
                case Etype.Estabilizador:
                    str.Append("ESTAB");
                    break;
                case Etype.Nobreak:
                    str.Append("NBRK");
                    break;
                case Etype.Monitor:
                    str.Append("TELA");
                    break;
                case Etype.Periférico:
                    str.Append("PERIF");
                    break;
            }
            str.Append(id.ToString("D5"));
            return str.ToString();
        }
    }
}
