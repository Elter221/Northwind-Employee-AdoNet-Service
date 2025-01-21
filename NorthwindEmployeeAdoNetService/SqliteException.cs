using System.Runtime.Serialization;

namespace NorthwindEmployeeAdoNetService
{
    [Serializable]
    internal class SqliteException : Exception
    {
        public SqliteException()
        {
        }

        public SqliteException(string? message) : base(message)
        {
        }

        public SqliteException(string? message, Exception? innerException) : base(message, innerException)
        {
        }

        protected SqliteException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}