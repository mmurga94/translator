using POCVoicemeeterConfig;

VoicemeeterAPI api = new VoicemeeterAPI();

try
{
    // Iniciar sesión en la API de Voicemeeter
    api.RunVoicemeeter(VoicemeeterAPI.VOICEMEETER_BANANA);
    api.Login();

    Console.WriteLine("Conexión exitosa con Voicemeeter");

    // Ejemplo: Conectar la primera entrada virtual (índice 0) a la primera salida (bus A1)
    //bool success = api.ConnectVirtualInputToOutput(0, 0, true);
    //Console.WriteLine($"Conectar entrada virtual a salida: {(success ? "Éxito" : "Fallo")}");

    // Esperar un poco para que los cambios surtan efecto

    // También puedes activar una entrada virtual en una salida virtual (bus B1)
    api.ConnectVirtualInputToOutput(3, 3, true);
    api.ConnectVirtualInputToOutput(4, 4, true);
    Console.WriteLine("Entrada virtual conectada a salida virtual B1");

    Console.WriteLine("Presiona cualquier tecla para desconectar y salir...");
    //Console.ReadKey();
    Thread.Sleep(6000);

    // Desconectar antes de salir
    api.ConnectVirtualInputToOutput(3, 0, false);
    api.ConnectVirtualInputToOutput(4, 0, false);
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
finally
{
    // Cerrar sesión antes de salir
    api.Logout();
    Console.WriteLine("Sesión cerrada");
}