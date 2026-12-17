using System;
using Blob = System.Reflection.Metadata.Blob;

namespace DefaultNamespace;

public class Map
{
    public string Name { get; set; }
    public string Method { get; set; }
    public int Width  { get; set; }
    public int Height { get; set; }
    public DateTime CreationDate { get; set; }
    public Blob MapBlob { get; set; }
    public string Origin { get; set; }
    public double Resolution { get; set; }
    
}