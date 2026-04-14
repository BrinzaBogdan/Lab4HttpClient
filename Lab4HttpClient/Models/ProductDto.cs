using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4HttpClient.Models;

public class ProductDto //produsul primit de la api
{
    public long Id { get; set; }
    public string Title { get; set; } = "";
    public decimal Price { get; set; }
    public long CategoryId { get; set; }
}
