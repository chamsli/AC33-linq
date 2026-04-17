// // List<int> numeros = new List<int> { 1000, 555, 1, 9, 45, 72, 7641, 966 };
// // var mayor50 = from num in numeros
// //               where num > 50
// //               orderby num ascending
// //               select num;
// // foreach (var item in mayor50)
// // {
// //     Console.WriteLine(item);
// // }

// // List<string> palabras = new List<string> { "casa", "perro", "automóvil", "helicópteroDeCombate",
// // "computadora" };

// // var letraE = from palabra in palabras
// //              where palabra.Contains('e')
// //              select palabra;
// // foreach (var item in letraE)
// // {
// //     Console.WriteLine(item);
// // }


// // var ordenadas = from palabra in palabras
// //                 orderby palabra.Length ascending
// //                 select palabra;
// // foreach (var item in ordenadas)
// // {
// //     Console.WriteLine(item);
// // }


// // List<producto> productos = new List<producto> { new producto { Precio = 100, nombre = "Producto 1" }, new producto { Precio = 20, nombre = "Producto 2" }, new producto { Precio = 1, nombre = "Producto 3" }, new producto { Precio = 9, nombre = "Producto 4" }, new producto { Precio = 45, nombre = "Producto 5" }, new producto { Precio = 12, nombre = "Producto 6" }, new producto { Precio = 900, nombre = "Producto 7" }, new producto { Precio = 70, nombre = "Producto 8" } };

// // var baratos = from producto in productos
// //               where producto.Precio < 100
// //               orderby producto.Precio ascending
// //               select producto;


// // foreach (var item in baratos)
// // {
// //     Console.WriteLine(item);
// // }


// // List<int> num2 = new List<int> { 1, 2, 7, 9, 10, 225, 4, 6, 12, 99 };
// // var pares = from num in num2
// //             where num % 2 == 0
// //             orderby num descending
// //             select num;
// // foreach (var item in pares)
// // {
// //     Console.WriteLine(item);
// // }

// // internal class producto
// // {
// //     public int Precio { get; set; }
// //     public string nombre { get; set; }

// //     public override string ToString()
// //     {
// //         return $"{nombre} : {Precio}";
// //     }
// // }


// List<empleado> empleados = new List<empleado> { new empleado { Experiencia = 2, nombre = "Juan" }, new empleado { Experiencia = 3, nombre = "Liz" }, new empleado { Experiencia = 10, nombre = " Sara" }, new empleado { Experiencia = 12, nombre = "Pedro" }, new empleado { Experiencia = 6, nombre = "Maria" } };

// var Experiencias = from empleado in empleados
//                    where empleado.Experiencia > 5
//                    orderby empleado.Experiencia ascending
//                    select empleado;


// foreach (var item in Experiencias)
// {
//     Console.WriteLine(item);
// }


// List<estudiante> estudiantes = new List<estudiante> { new estudiante { Notas = 2, nombre = "Juan" }, new estudiante { Notas = 9, nombre = "Liz" }, new estudiante { Notas = 10, nombre = " Sara" }, new estudiante { Notas = 8, nombre = "Pedro" }, new estudiante { Notas = 6, nombre = "Maria" } };

// var alumno = from estudiante in estudiantes
//             where estudiante.Notas >= 8
//             orderby estudiante.Notas ascending
//             select estudiante;


// foreach (var item in alumno)
// {
//     Console.WriteLine(item);
// }

// internal class empleado
// {
//     public string nombre { get; set; }
//     public int Experiencia { get; set; }

// }

// internal class estudiante
// {
//     public string nombre { get; set; }
//     public int Notas { get; set; }

// }


List<Empleado> empleados = new List<Empleado>
{
new Empleado ("Laura", 28, "Marketing"),
new Empleado ("Carlos", 35, "Ventas"),
new Empleado ("Sofía", 23, "Marketing"),
new Empleado ("Javier", 42, "Finanzas"),
new Empleado ("Marta", 31, "Ventas")
};


var empleadosJovenes = from Empleado in empleados
                       where Empleado.Edad < 20
                       select Empleado.Edad;
foreach (var item in empleadosJovenes)
{
    System.Console.WriteLine(item);
}


var promedioEdad = from Empleado in empleados
                   select Empleado.Edad;
double promedio = promedioEdad.Average();
System.Console.WriteLine($"El promedio de edad es: {promedio}");


var empleadosPorDepartamento = from Empleado in empleados
                               orderby Empleado.Departamento ascending
                               select Empleado;
foreach (var item in empleadosPorDepartamento)
{
    System.Console.WriteLine(item.Nombre + " - " + item.Departamento);
}

var maxEdad = from Empleado in empleados
              select Empleado.Edad;
double max = maxEdad.Max();
System.Console.WriteLine($"La edad máxima es: {max}");


var empleado30 = (from Empleado in empleados
                  where Empleado.Edad > 30
                  select Empleado).First();
System.Console.WriteLine($"El primer empleado con edad mayor a 30 es: {empleado30.Nombre} - {empleado30.Edad} años - {empleado30.Departamento}");

var empleado2primeros = (from Empleado in empleados
                         select Empleado).Take(2);
foreach (var item in empleado2primeros)
{
    System.Console.WriteLine(item.Nombre + " - " + item.Edad + " años - " + item.Departamento);
}


public class Empleado
{
    public string Nombre { get; set; }
    public int Edad { get; set; }
    public string Departamento { get; set; }
    public Empleado(string nombre, int edad, string
    departamento)
    {
        Nombre = nombre;
        Edad = edad;
        Departamento = departamento;
    }
}


