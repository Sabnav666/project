using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class Array_OddorEven : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

      
        protected void Button1_Click(object sender, EventArgs e)
        {
            int[] arr1 = new int[] { 1, 4, 6, 9, 7, 22, 44, 67, 89, 100 };
            for(int i = 0; i < arr1.Length-1; i++)
            {
                int var = arr1[i];
                if(var % 2 == 0)
                {
                    ListBox1.Items.Add(arr1[i].ToString());

                }
                else
                {
                    ListBox2.Items.Add( arr1[i].ToString());
                }
            }
           

        }
    }
}