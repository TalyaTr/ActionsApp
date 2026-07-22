using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ActionLog
    {
        public int Id { get; set; }
        public int ActionType { get; set; }
        public string Result { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
