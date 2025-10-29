using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class while_loop : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int i = 1;
            while(i<=10)
            {
                ListBox1.Items.Add(i.ToString());
                i++;
            }

            int j = 1;
            do
            {
                ListBox2.Items.Add(j.ToString());
                j++;
            }
            while (j <= 10);
        }
    }
}