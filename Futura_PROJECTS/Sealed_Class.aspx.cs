using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class Sealed_Class : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        sealed class Sealedclass
        {
            public int add(int a, int b)
            {
                return a + b;
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Sealedclass obj1=new Sealedclass();
            int total = obj1.add(6, 4);
            TextBox1.Text = "total = " + total.ToString();
        }
           
       
        }
    }
