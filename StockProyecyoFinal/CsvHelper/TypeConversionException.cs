
namespace CsvHelper
{
    [Serializable]
    internal class TypeConversionException : Exception
    {
        public TypeConversionException()
        {
        }

        public TypeConversionException(string? message) : base(message)
        {
        }

        public TypeConversionException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}