using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class conditionalStatements : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            //int a;
            //a = Convert.ToInt32(TextBox1.Text);
            //string val;
            // //b = Convert.ToInt32(TextBox2.Text);


            //IF  ELSE STATEMENT
            //if (a == 10)
            //{
            //    TextBox2.Text = "equal to 10";
            //}
            //else
            //{
            //    TextBox2.Text = "not equal";
            //}


            //IF ELSEIF
            //if (a == 10)
            //{
            //    TextBox2.Text = "equals to 10";
            //}
            //else if (a == 20)
            //{
            //    TextBox2.Text = "equals to 20";
            //}
            //else
            //{
            //    TextBox2.Text = "not equals";
            //}



            //SWITCH STATEMENTS
            int a;
            string val;
            a = Convert.ToInt32(TextBox1.Text);
           
            switch(a)
            {
                case 0: val = "equals to 0";
                    break;
                case 1: val = "equals to 1";
                    break;
                case 2: val = "equals to 2";
                    break;
                default:val = "default";
                    break;
            }
            TextBox2.Text = val.ToString();
        }
    }
}