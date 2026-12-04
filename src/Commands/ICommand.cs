namespace Paint_App.Commands
{
    /// <summary>
    /// Операция, изменяющая документ, которую можно отменить и повторить.
    /// </summary>
    public interface ICommand
    {
        /// <summary>Название операции для строки состояния.</summary>
        string Name { get; }

        void Execute();

        void Undo();
    }
}
