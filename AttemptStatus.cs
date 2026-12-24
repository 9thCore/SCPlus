namespace SCPlus
{
    internal record struct AttemptStatus(AttemptStatus.Grade State, string Message)
    {
        public static AttemptStatus Success => new(Grade.Success, null);
        public static AttemptStatus Info(string message) => new(Grade.Info, message);
        public static AttemptStatus Error(string message) => new(Grade.Error, message);

        public readonly bool IsSuccess => State == Grade.Success;
        public readonly bool IsInfo => State == Grade.Info;
        public readonly bool IsError => State == Grade.Error;

        public enum Grade
        {
            Success,
            Info,
            Error
        }
    }
}
