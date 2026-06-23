using System.IO;
using Producto;
using System.Text.Json;
using System.Diagnostics.Metrics;
using System.ComponentModel;

string json = File.ReadAllText("productos1.json");
double ValorTotalStock;

Console.WriteLine(json); //mostrando todo el archivo sin estar deserializado

List<Productos>?ListaDeProductos = JsonSerializer.Deserialize<List<Productos>>(json);
List<ProductosFiltrados>ListaFiltrada=new List<ProductosFiltrados>();


foreach (Productos item in ListaDeProductos)
{
    
    
    
    if (item.stock < 3)
    {
        item.NecesitaRepo=true;

    }


    ListaFiltrada.Add(new ProductosFiltrados
    {
        Nombre = item.Nombre,
        ValorTotalStock=item.stock*item.Precio, //precio del total del stock
        NecesitaRepo = item.NecesitaRepo
    });

}


string nuevojson = "Reporte.json"; //path 
string jsonString = JsonSerializer.Serialize(ListaFiltrada); //serializando la lista
File.WriteAllText(nuevojson,jsonString); // metodo para guardar con la url


