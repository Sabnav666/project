using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class functions : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
       

        //FUNCTION WITH RETURN AND WITHOUT PARAMETERS
        public int func()
        {
            int a = 7, b;
            b = a * a;
            return b;
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            TextBox1.Text = func().ToString();
        }
    }
}