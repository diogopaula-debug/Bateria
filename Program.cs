int Hora = 0;
double consumPorHora = 5;

Console.Write("Digite a carga inicial da bateria (0 a 100): ");
double bateria = double.Parse(Console.ReadLine());

while(bateria > 0)
{
   Hora = Hora + 1;
   bateria = bateria - consumPorHora;
   if(bateria < 0)
    {
        bateria = 0;
    }
    Console.WriteLine($"Hora: {Hora} - Carga: {bateria}%");
    if(bateria <= 20 && bateria > 0)
    {
        Console.WriteLine(">> ALERTA: Carga Baixa! Modo economia ativado");
    } 
}
Console.WriteLine("STATUS: Bateria 0%. Dispositivo desligado");