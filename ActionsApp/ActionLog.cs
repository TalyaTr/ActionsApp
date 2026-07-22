namespace ActionsApp
{
    public class ActionLog
    {
        public int Id { get; set; }
        public int ActionType { get; set; }
        public string Result { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
