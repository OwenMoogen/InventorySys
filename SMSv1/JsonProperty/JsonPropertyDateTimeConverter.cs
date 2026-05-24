using Newtonsoft.Json;
using System;
using System.Globalization;

namespace SMSv1.JsonProperty
{
    public class JsonPropertyDateTimeConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(DateTime);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            // Handle nullable
            if(reader.Value == null) { return null;  }

            // First, check if the reader value is already a DateTime
            if (reader.Value is DateTime dateTime)
            {
                // Return the DateTime with its original value (this works for cases where JSON already converts it to DateTime)
                return dateTime;
            }

            // If it's not a DateTime yet, process the value as a string
            var dateString = reader.Value.ToString();

            // Try to parse the date with microsecond precision
            if (DateTime.TryParseExact(dateString, "yyyy-MM-ddTHH:mm:ss.ffffff", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                return date;  // Successfully parsed the date with microseconds
            }

            // Return default DateTime value if parsing fails
            return DateTime.MinValue;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            writer.WriteValue(((DateTime)value).ToString("yyyy-MM-ddTHH:mm:ss.ffffff", CultureInfo.InvariantCulture));
        }
    }
}
