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
            Add,
            [Display(Name = "-")]
            Subtract,
            [Display(Name = "*")]
            Multiply,
            [Display(Name = "/")]
            Divide,
            ChainWords,
        }
    }
}
