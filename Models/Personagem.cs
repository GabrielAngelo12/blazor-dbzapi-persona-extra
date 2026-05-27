using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace BlazorDbzApiPersonaExtra.Models
{
    public class Personagem
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Nome { get; set; }

        [JsonPropertyName("race")]
        public string Raça { get; set; }

        [JsonPropertyName("image")]
        public string Imagem { get; set; }
    }
}