using System;
using System.Collections.Generic;
using System.Text;

namespace WOLT.MODELS
{
    public class Menu {
        public Food[] Foods {  get; set; } 

        public Menu()
        {
            Foods = new Food[20];
        }
    }

    

}
