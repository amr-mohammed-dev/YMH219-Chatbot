using System.Text.Json.Serialization;

namespace YMH219_Chatbot
{
    public class Mesaj
    {
        // Ollama API'sinin beklediği alan adları: role ve content
        [JsonPropertyName("role")]
        public string Rol { get; set; } = "";

        [JsonPropertyName("content")]
        public string Icerik { get; set; } = "";

        public Mesaj()
        {
        }

        public Mesaj(string rol, string icerik)
        {
            Rol = rol;
            Icerik = icerik;
        }
    }
}