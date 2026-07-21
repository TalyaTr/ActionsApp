using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public static class ActionValidator
    {
        private static readonly string[] NumericOps =
                { "Add", "Subtract", "Multiply", "Divide" };

        private static readonly string[] StringOps =
            { "ChainWords" };

        public static string Validate(ActionsRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.ActionType))
                return "Action type is required.";

            if (string.IsNullOrWhiteSpace(request.FirstField))
                return "First field is required.";

            if (string.IsNullOrWhiteSpace(request.SecondField))
                return "Second field is required.";

            // Numeric operations
            if (NumericOps.Contains(request.ActionType))
            {
                if (!int.TryParse(request.FirstField, out _))
                    return "First field must be a number.";

                if (!int.TryParse(request.SecondField, out _))
                    return "Second field must be a number.";

                if (request.ActionType == "Divide" &&
                    int.Parse(request.SecondField) == 0)
                    return "Cannot divide by zero.";
            }

            // String operations
            if (StringOps.Contains(request.ActionType))
            {
                if (int.TryParse(request.FirstField, out _))
                    return "First field must be text.";

                if (int.TryParse(request.SecondField, out _))
                    return "Second field must be text.";
            }

            return null; // valid
        }
    }
}
