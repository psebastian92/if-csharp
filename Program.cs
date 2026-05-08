/*Consigna: Realizar un programa que, según la edad de la persona,
indique si puede obtener el registro de conducir por su cuenta, con permiso
de sus padres, o no lo puede obtener.
if (edad > 18)
{
    lo que sucede solo si se cumple la 1er condición lógica.
}
else if(edad > 16)
{
    lo que sucede solo si se cumple la 2da condición lógica.
}
else
{
    lo que sucede si no se cumple ninguna de las condiciones anteriores.
}
*/


Console.WriteLine("Ingresá tu edad");
int edad = int.Parse(Console.ReadLine());

if(edad >= 18)
{
    Console.WriteLine("Podés sacar el registro crack.");
}
else if(edad >=16 && edad < 18)
{
    Console.WriteLine("Podés sacar el registro solo con el permiso de tus padres.");
}
else
{
    Console.WriteLine("Ya querés manejar nene?"); 
}
