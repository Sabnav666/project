using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class Array_Task : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }



      //PROGRAM FOR MERGE AND SORTING ARRAY
        protected void Button1_Click(object sender, EventArgs e)
        {
            int temp = 0;
            int[] array1 = new int[] { 10, 70, 50, 20, 30 };
            int[] array2 = new int[] { 2, 5, 1, 9, 4 };
            int[] result= array1.Concat(array2).ToArray();

             for(int i = 0; i < result.Length; i++)
            {
                for (int j = i + 1; j < result.Length; j++)
                {
                    if (result[i] < result[j])
                    {
                        temp = result[i];
                        result[i] = result[j];
                        result[j]= temp;

                    }
                }
            }



            foreach(int item in result)
            {
                ListBox1.Items.Add(item.ToString());
            }
        }





        //PROGRAM  FOR COPY ELEMNTS IN ONE ARRAY INTO ANOTHER ARRAY
        protected void Button2_Click(object sender, EventArgs e)
        {
            string[] arr1 = new string[] { "sabna,aysha,sameeha,shamna" };
            string[] arr2 = new string[4] ;
            //string[] result = arr1.CopyTo(arr2[4]);
            for(int i = 0; i < arr1.Length; i++)
            {
                arr2[i] = arr1[i];
            }

            foreach(string item in arr2)
            {
                ListBox2.Items.Add(item);
            }
        }
    }
}