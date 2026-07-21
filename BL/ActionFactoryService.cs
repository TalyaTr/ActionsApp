using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BL.Shared.Enums;

namespace BL
{
    public interface IActionStrategy
    {
        object Execute(string firstField, string secondField);
    }
    public class AddAction : IActionStrategy
    {
        public object Execute(string firstField, string secondField)
        {
            return int.Parse(firstField) + int.Parse(secondField);
        }
    }
    public class SubtractAction : IActionStrategy
    {
        public object Execute(string firstField, string secondField)
        {
            return int.Parse(firstField) - int.Parse(secondField);
        }
    }
    public class MultiplyAction : IActionStrategy
    {
        public object Execute(string firstField, string secondField)
        {
            return int.Parse(firstField) * int.Parse(secondField);
        }
    }
    public class DivideAction : IActionStrategy
    {
        public object Execute(string firstField, string secondField)
        {
            int b = int.Parse(secondField);
            if (b == 0) throw new Exception("Cannot divide by zero");
            return double.Parse(firstField) / b;
        }
    }
    public class ChainWordsAction : IActionStrategy
    {
        public object Execute(string firstField, string secondField)
        {
            return $"{firstField} {secondField}";
        }
    }
    public static class ActionFactoryService
    {
        public static async Task<IActionStrategy> GetAction(string actionType)
        {
            return actionType switch
            {
                nameof(ActionType.Add) => new AddAction(),
                nameof(ActionType.Subtract) => new SubtractAction(),
                nameof(ActionType.Multiply) => new MultiplyAction(),
                nameof(ActionType.Divide) => new DivideAction(),
                nameof(ActionType.ChainWords) => new ChainWordsAction(),
                _ => throw new Exception("Unknown action type")
            };
        }
    }
}
