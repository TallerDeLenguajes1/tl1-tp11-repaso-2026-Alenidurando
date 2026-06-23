namespace Producto;
using System;
using System.Text.Json.Serialization;
public class Productos
    {
        [JsonPropertyName("Id")]
        public int Id { get; set; }

        [JsonPropertyName("Nombre")]
        public string? Nombre { get; set; }

        [JsonPropertyName("Precio")]
        public double Precio { get; set; }

        [JsonPropertyName("Stock")]
        public int stock { get; set; }

        [JsonPropertyName("Categoria")]
        public string? Categoria { get; set; }

        [JsonPropertyName(" NecesitaRepo")]
        public bool  NecesitaRepo { get; set; }


}

public class ProductosFiltrados
{

        [JsonPropertyName("Nombre")]
        public string? Nombre { get; set; }

        [JsonPropertyName("ValorTotalStock")]
        public double ValorTotalStock { get; set; }
        
        [JsonPropertyName(" NecesitaRepo")]
        public bool  NecesitaRepo { get; set; }


}

