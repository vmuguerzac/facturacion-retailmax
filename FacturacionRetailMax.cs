public class FacturacionRetailmax
{
    public static void Main(String[] args)
    {
        Console.WriteLine("================================");
        Console.WriteLine("      RetailMax - App Scan       ");
        Console.WriteLine("================================");
        string codigo, nombre;
        int cantidad, numProductos;
        double precioUnitario, subtotalProducto, totalProducto, totalBruto;
        double montoDescuento, montoIGV, totalFinal;
        // Estructra Repetitiva 
        do
        {
            Console.WriteLine("Codigo del producto (0 para finalizar)");
            codigo = Console.ReadLine();
            // Condicional
            if(codigo != 0)
            {
                Console.WriteLine("Nombre del Producto");
                nombre = Console.ReadLine();

                Console.WriteLine("Ingrese cantidad requerida");
                cantidad = int.Parse(Console.ReadLine());

                Console.WriteLine("Precio Unitario");
                precioUnitario = double.Parse(Console.ReadLine());

                // Llamada a funcion
                subtotalProducto = CalcularSubtotal(cantidad, precioUnitario);
                totalBruto += subtotalProducto;
                numProductos++; 

                Console.WriteLine("Subtotal S/ " + subtotalProducto.ToString("F2"));
            }
        }while(codigo != 0);

        // Calculos finales
        montoDescuento = CalcularDescuento(totalBruto);
        montoIGV = CalcularIGV(totalBruto - montoDescuento);
        totalFinal = (totalBruto - montoDescuento) + montoIGV;
        // Mostrar Resultados
        // MostrarTicket(numProductos, totalBruto, montoDescuento, montoIGV, totalFinal);

    }

    public static double CalcularSubtotal(int _cantidad, double _precioUnitario)
    {
        double subtotal;
        subtotal = _cantidad * _precioUnitario;
        return subtotal;
    }

    public static double CalcularDescuento(double _montoTotal)
    {
        double descuento;
        if(_montoTotal > 300)
        {
            descuento = _montoTotal * 0.10;

        }else if(_montoTotal > 150)
        {
            descuento = _montoTotal * 0.05;
        }
        else
        {
            descuento = 0;
        }
        return descuento;
    }
    public static double CalcularIGV(double _monto)
    {
        double igv;
        igv = _monto * 0.18;
        return igv;
    }
}