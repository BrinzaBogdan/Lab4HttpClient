using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4HttpClient.Models;

public class CategoryDto //categoria primita de la api
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
    public long ItemsCount { get; set; }
}
