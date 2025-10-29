using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class _3Types_Array : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            //MULTIDIMENSIONAL ARRAY

            int[,] arr1 = { { 2, 5, 8 }, { 10, 4, 24 } };
            foreach(var item in arr1)
            {
                ListBox1.Items.Add(item.ToString());
            }
        }
       
    }
}