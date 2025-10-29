using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class loop : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //ADDDING ITEMS INTO DROPDOWN LIST
            int i, j, k;
            for (i = 1; i <= 31; i++)
            {
                DropDownList1.Items.Add(i.ToString());
            }
            for (j = 1; j <= 12; j++)
            {
                DropDownList2.Items.Add(j.ToString());
            }
            for (k = 1980; k < 2022; k++)
            {
                DropDownList3.Items.Add(k.ToString());
            }


            //ADDDING ITEMS INTO LIST BOX
            int l;

            for (l = 1; l < 10; l++)
            {
                ListBox1.Items.Add(l.ToString());
            }

        }






        protected void Button1_Click(object sender, EventArgs e)
        {
            TextBox1.Text = DropDownList1.Text + "/" + DropDownList2.Text + "/" + DropDownList3.Text;

          


        }
    }
    
}