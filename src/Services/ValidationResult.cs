using System.Collections.Generic;

namespace Paint_App.Services
{
    /// <summary>Ошибка проверки: имя параметра и текст сообщения.</summary>
    public class ValidationError
    {
        public ValidationError(string parameter, string message)
        {
            Parameter = parameter;
            Message = message;
        }

        /// <summary>Имя параметра (поля ввода), к которому относится ошибка.</summary>
        public string Parameter { get; private set; }

        public string Message { get; private set; }

        public override string ToString()
        {
            return Message;
        }
    }

    /// <summary>Результат проверки: признак успеха и список ошибок.</summary>
    public class ValidationResult
    {
        private readonly List<ValidationError> errors = new List<ValidationError>();

        public IList<ValidationError> Errors
        {
            get { return errors; }
        }

        public bool IsValid
        {
            get { return errors.Count == 0; }
        }

        public void Add(string parameter, string message)
        {
            errors.Add(new ValidationError(parameter, message));
        }

        /// <summary>Первое сообщение об ошибке или пустая строка.</summary>
        public string FirstMessage
        {
            get { return errors.Count > 0 ? errors[0].Message : string.Empty; }
        }
    }
}
