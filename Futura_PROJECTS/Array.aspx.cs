using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class Array : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            //int[] arr2 = new int[] { 10, 20, 30, 40, 50 };
            //int[] arr3 = { 10, 20, 30, 40, 50 };
            int[] arr4 = new int[5] { 10, 20, 30, 40, 50 };


            //for(int i = 0; i < arr4.Length; i++)
            //{
            //    ListBox1.Items.Add(arr4[i].ToString());
            //}



            foreach (var item in arr4)
            {
                ListBox1.Items.Add(item.ToString());
            }



            //ARRAY SORTING

            int[] arr1 = new int[] { 5, 3, 1, 4, 2, 6 };
            int temp = 0;
            for (int i = 0; i < arr1.Length; i++)
            {
                for (int j = i + 1; j < arr1.Length; j++)
                {
                    if (arr1[i] < arr1[j])
                        //descending if lessthan above
                    {
                        temp = arr1[i];
                        arr1[i] = arr1[j];
                        arr1[j] = temp;
                    }
                }
            }
            foreach (var item in arr1)
            {
                ListBox2.Items.Add(item.ToString());
            }
        }
    }
}