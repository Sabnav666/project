using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class Task1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            for (int i = 1100; i <= 3000; i++)
            {
                ListBox1.Items.Add(i.ToString());

            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {

            //GREATER NUMBER AMONG 3 NUMBERS PROGRAM
            //int a, b, c;
            //a = Convert.ToInt32(TextBox1.Text);
            //b=Convert.ToInt32(TextBox2.Text);   
            //c= Convert.ToInt32(TextBox3.Text);
            //if (a > b && a > c)
            //{
            //    TextBox4.Text= a.ToString() + " is greater";
            //}
            //else if(b>a && b>c) 

            //{
            //    TextBox4.Text = b.ToString() + " is greater";
            //}
            //else if(c>a && c > b)
            //{
            //    TextBox4.Text = c.ToString() + " is greater";
            //}



            //REVERSE A NUMBER
            //int a, Reverse = 0;
            //    a = Convert.ToInt32(TextBox1.Text);
            
            //    while (a > 0)
            //    {
            //        int remainder = a % 10;
            //        Reverse = (Reverse * 10) + remainder;
            //        a = a / 10;
            //    }
            
            //TextBox4.Text = Reverse.ToString();


        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            //LEAP YEAR OR NOT
           
            int year;
          
            year= Convert.ToInt32(ListBox1.Text);
            if (year % 4==0)
            {
                TextBox6.Text = year.ToString() + " is a leap year";
            }
            else
            {
                TextBox6.Text = year.ToString() + " is not a leap year";
            }
        }
    }
}


