using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Shared
{
    public class Enums
    {
        public enum ActionType
        {
            [Display(Name = "+")]
            Add = 1,
            [Display(Name = "-")]
            Subtract = 2,
            [Display(Name = "*")]
            Multiply = 3,
            [Display(Name = "/")]
            Divide = 4,
            ChainWords = 5,
        }
    }
}
