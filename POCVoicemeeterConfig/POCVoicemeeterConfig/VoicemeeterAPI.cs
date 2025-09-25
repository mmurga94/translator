using System.Runtime.InteropServices;

namespace POCVoicemeeterConfig;
internal class VoicemeeterAPI
{
    // Importación de las funciones de la DLL de Voicemeeter
    [DllImport("VoicemeeterRemote64.dll")]
    private static extern int VBVMR_Login();

    [DllImport("VoicemeeterRemote64.dll")]
    private static extern int VBVMR_Logout();

    [DllImport("VoicemeeterRemote64.dll")]
    private static extern int VBVMR_RunVoicemeeter(int voicemeeterId);

    [DllImport("VoicemeeterRemote64.dll")]
    private static extern int VBVMR_SetParameterFloat(string parameterName, float value);

    [DllImport("VoicemeeterRemote64.dll")]
    private static extern int VBVMR_GetParameterFloat(string parameterName, ref float value);

    [DllImport("VoicemeeterRemote64.dll")]
    private static extern int VBVMR_IsParametersDirty();

    // Constantes para los tipos de Voicemeeter
    public const int VOICEMEETER_STANDARD = 1;
    public const int VOICEMEETER_BANANA = 2;
    public const int VOICEMEETER_POTATO = 3;

    // Códigos de retorno
    private const int VM_OK = 0;
    private const int VM_ERROR = -1;
    private const int VM_NOT_INITIALIZED = -2;

    // Iniciar Voicemeeter si no está en ejecución
    public bool RunVoicemeeter(int type)
    {
        int result = VBVMR_RunVoicemeeter(type);
        Thread.Sleep(1000);
        return result == VM_OK;
    }

    // Iniciar sesión en la API de Voicemeeter
    public bool Login()
    {
        int result = VBVMR_Login();

        // Esperar a que Voicemeeter se inicie completamente
        if (result == VM_OK)
        {
            Thread.Sleep(1000);
            return true;
        }

        if (result == 1)
        {
            Thread.Sleep(10000);
            return true;
        }

        return false;
    }

    // Cerrar sesión en la API de Voicemeeter
    public bool Logout()
    {
        int result = VBVMR_Logout();
        return result == VM_OK;
    }

    // Establecer un parámetro float en Voicemeeter
    public bool SetParameterFloat(string paramName, float value)
    {
        int result = VBVMR_SetParameterFloat(paramName, value);
        return result == VM_OK;
    }

    // Obtener un parámetro float de Voicemeeter
    public bool GetParameterFloat(string paramName, ref float value)
    {
        int result = VBVMR_GetParameterFloat(paramName, ref value);
        return result == VM_OK;
    }

    // Comprobar si los parámetros han cambiado
    public bool AreParametersDirty()
    {
        int result = VBVMR_IsParametersDirty();
        return result == 1;
    }

    // Conectar una entrada virtual a una salida
    public bool ConnectVirtualInputToOutput(int inputIndex, int outputBusIndex, bool connect)
    {
        // Formato del parámetro: Strip[i].A1 (donde i es el índice de la entrada, A1 es el bus de salida A1)
        // Para Voicemeeter Banana/Potato: A1-A5, B1-B3 dependiendo de la versión

        string paramName = $"Strip[{inputIndex}].{GetBusName(outputBusIndex)}";
        float value = connect ? 1.0f : 0.0f;

        return SetParameterFloat(paramName, value);
    }

    // Obtenga el nombre del bus según el índice
    private string GetBusName(int busIndex)
    {
        // Los primeros buses son "A" (hardware), los siguientes son "B" (virtuales)
        if (busIndex < 3) // A1, A2, A3
            return $"A{busIndex + 1}";
        else // B1, B2, ...
            return $"B{busIndex - 2}";
    }
}
