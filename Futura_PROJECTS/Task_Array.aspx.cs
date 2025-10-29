using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class Task_Array : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           
        }


        //SMALLEST AND LARGEST NUMBER IN AN ARRAY FIND
        protected void Button1_Click(object sender, EventArgs e)
        {
            int[] arr1 = new int[] { 2, 67, 45, 90, 560 };
            int smallest = arr1.Min();
            //int largest = arr1.Max();
            TextBox1.Text=smallest.ToString();
           
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            //int[] arr2 = new int[] { 2, 6, 89, 67, 120, 678 };
            //if(arr2 == 2 && arr2 % 2 != 0)
            //{

            //}

            int[] arr2 = new int[] { 2, 4, 6, 8, 19 ,23,25,27};
           //foreach(var item in arr2)
           for(int i=0;i<arr2.Length;i++)
            {
                if (arr2[i]==2 )
                {
                    ListBox1.Items.Add(arr2[i].ToString());
                    //TextBox2.Text = arr2[i].ToString() + " is a prime number";
                }
                else if (arr2[i] % 2 != 0)
                {
                    //TextBox2.Text = arr2[i].ToString() + " is  a prime number";
                    ListBox1.Items.Add(arr2[i].ToString());
                }
                
            }

           
            
        }
    }
}