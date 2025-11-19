using System;

public class MaquinaVirtual
{
    public string nombre;
    public string version;
    public string sistemaOperativo;
    public int estado; // 0 = down, 1 = up

    public MaquinaVirtual() { }

    public MaquinaVirtual(string nombre, string version, string sistemaOperativo)
    {
        this.nombre = nombre;
        this.version = version;
        this.sistemaOperativo = sistemaOperativo;
        this.estado = 0; // inicia apagada
    }

    public virtual void Levantar()
    {
        estado = 1;
        Console.WriteLine($"{nombre} se ha levantado.");
    }

    public virtual void Bajar()
    {
        estado = 0;
        Console.WriteLine($"{nombre} se ha bajado.");
    }
}

public class MaquinaProceso : MaquinaVirtual
{
    public string datosOrigen;
    public string datosFin;

    public MaquinaProceso() { }

    public MaquinaProceso(string nombre, string version, string sistemaOperativo, string datosOrigen, string datosFin)
        : base(nombre, version, sistemaOperativo)
    {
        this.datosOrigen = datosOrigen;
        this.datosFin = datosFin;
    }

    public override void Levantar()
    {
        bool accesoOrigen = (datosOrigen ?? "") != "";
        bool accesoFin = (datosFin ?? "") != "";

        if (accesoOrigen && accesoFin)
        {
            estado = 1;
            Console.WriteLine($"[OK] {nombre} levantada correctamente.");
            Console.WriteLine($"Acceso a datos de origen: {datosOrigen}");
            Console.WriteLine($"Acceso a datos de fin: {datosFin}");
        }
        else
        {
            Console.WriteLine($"[ERROR] {nombre} NO se pudo levantar por falta de acceso.");
        }
    }
}

public class MaquinaAplicacion : MaquinaVirtual
{
    public string lenguajeProgramacion;
    public string versionLenguaje;
    public string baseDatos;

    public MaquinaAplicacion() { }

    public MaquinaAplicacion(string nombre, string version, string sistemaOperativo, string lenguajeProgramacion, string versionLenguaje, string baseDatos)
        : base(nombre, version, sistemaOperativo)
    {
        this.lenguajeProgramacion = lenguajeProgramacion;
        this.versionLenguaje = versionLenguaje;
        this.baseDatos = baseDatos;
    }

    public override void Levantar()
    {
        bool lenguajeOk = (lenguajeProgramacion ?? "") != "";
        bool versionOk = (versionLenguaje ?? "") != "";
        bool baseOk = (baseDatos ?? "") != "";

        if (lenguajeOk && versionOk && baseOk)
        {
            estado = 1;
            Console.WriteLine($"[OK] {nombre} levantada correctamente.");
            Console.WriteLine($"Lenguaje instalado: {lenguajeProgramacion} v{versionLenguaje}");
            Console.WriteLine($"Acceso a base de datos: {baseDatos}");
        }
        else
        {
            Console.WriteLine($"[ERROR] {nombre} no se pudo levantar por configuración incompleta.");
        }
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        MaquinaVirtual[] maquinas = new MaquinaVirtual[4];

        maquinas[0] = new MaquinaProceso(
            "Proc-01", "1.0", "Linux",
            "origen_A", "fin_A"
        );

        maquinas[1] = new MaquinaProceso(
            "Proc-02", "1.0", "Linux",
            "origen_B", "fin_B"
        );

        maquinas[2] = new MaquinaAplicacion(
            "App-01", "2.0", "Windows",
            "C#", "8.0", "dbserver01"
        );

        maquinas[3] = new MaquinaAplicacion(
            "App-02", "2.1", "Windows",
            "Java", "17", "dbserver02"
        );

        foreach (var m in maquinas)
        {
            m.Levantar();
            Console.WriteLine();
        }

        foreach (var m in maquinas)
        {
            m.Bajar();
        }
    }
}
