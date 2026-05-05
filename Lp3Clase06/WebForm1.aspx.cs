using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Lp3Clase06
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void CustomValidator1_ServerValidate(object source, ServerValidateEventArgs args)
        {
            int edad;
            args.IsValid = int.TryParse(args.Value, out edad);
        }

        protected void CustomValidator2_ServerValidate(object source, ServerValidateEventArgs args)
        {
            string mail = args.Value;
            args.IsValid = mail.EndsWith("gmail.com");
        }

        protected void CustomValidator3_ServerValidate(object source, ServerValidateEventArgs args)
        {

        }
        public bool tieneMayusculas(char texto)
        {
            return char.IsUpper(texto);
        }
        public bool tieneMinusculas (char texto)
        {
            return char.IsLower(texto);
        }
        public bool tieneNumero(char texto)
        {
            return char.IsDigit(texto);
        }
        protected void CustomValidator4_ServerValidate(object source, ServerValidateEventArgs args)
        {
            bool mayuscula = false;
            bool minuscula = false;
            bool numero = false;
            string texto = args.Value;

            foreach (char c in texto) {
                mayuscula = mayuscula == true ? true: tieneMayusculas(c);
                minuscula = minuscula == true ? true : tieneMinusculas(c);
                numero = numero == true ? true : tieneNumero(c);
            }
            args.IsValid = mayuscula && minuscula && numero && texto.Length >= 8;

        }
    }
}