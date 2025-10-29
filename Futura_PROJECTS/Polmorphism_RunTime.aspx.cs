using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Futura_PROJECTS
{
    public partial class Polmorphism_RunTime : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
         class Animal
        {
            public virtual string animalsound()
            {
                return "sound";
            }
        }
        class Dog:Animal
        {
            public override string animalsound()
            {
                return "dogsound";
            }
        }
        class Pig:Animal
        {
            public override string animalsound()
            {
                return "pigsound";
            }
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
             Animal obj1= new Animal();
            Dog obj2 = new Dog();
           Pig obj3 = new Pig();
            TextBox1.Text=obj1.animalsound();
            TextBox2.Text = obj2.animalsound();
            TextBox3.Text = obj2.animalsound();



        }
    }
}