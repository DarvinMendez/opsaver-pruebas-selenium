using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using System.Text;

Console.WriteLine("================================");
Console.WriteLine("       OPSAVER - SELENIUM");
Console.WriteLine("================================");

Console.Write("\nCorreo de prueba: ");
string correo = Console.ReadLine() ?? "";

Console.Write("Contraseña de prueba: ");
string contraseña = LeerContraseña();

string carpetaEvidencias = Path.GetFullPath(
    Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Evidencias"));

var resultados = new List<(string Id, bool Aprobada, string Detalle)>();

int medicoId = 0;

// ========================================
// LOGIN-01: CAMINO FELIZ
// ========================================

EjecutarPrueba("LOGIN-01", driver =>
{
    driver.Navigate().GoToUrl("http://localhost:5062/Account/Login");

    driver.FindElement(By.Id("email")).SendKeys(correo);
    driver.FindElement(By.Id("password")).SendKeys(contraseña);
    driver.FindElement(By.Id("loginButton")).Click();

    Thread.Sleep(1500);

    return !driver.Url.Contains("/Account/Login",
        StringComparison.OrdinalIgnoreCase);
});


// ========================================
// LOGIN-02: PRUEBA NEGATIVA
// ========================================

EjecutarPrueba("LOGIN-02", driver =>
{
    driver.Navigate().GoToUrl("http://localhost:5062/Account/Login");

    driver.FindElement(By.Id("email")).SendKeys(correo);
    driver.FindElement(By.Id("password"))
        .SendKeys("ClaveIncorrecta123!");

    driver.FindElement(By.Id("loginButton")).Click();

    Thread.Sleep(1500);

    return driver.Url.Contains("/Account/Login",
        StringComparison.OrdinalIgnoreCase);
});


// ========================================
// LOGIN-03: PRUEBA DE LÍMITES
// ========================================

EjecutarPrueba("LOGIN-03", driver =>
{
    driver.Navigate().GoToUrl("http://localhost:5062/Account/Login");

    driver.FindElement(By.Id("loginButton")).Click();

    bool correoValido = Convert.ToBoolean(
        ((IJavaScriptExecutor)driver).ExecuteScript(
            "return document.getElementById('email').checkValidity();"));

    bool contrasenaValida = Convert.ToBoolean(
        ((IJavaScriptExecutor)driver).ExecuteScript(
            "return document.getElementById('password').checkValidity();"));

    return !correoValido && !contrasenaValida;
});


// ========================================
// MEDICO-01: REGISTRO EXITOSO
// ========================================

EjecutarPrueba("MEDICO-01", driver =>
{
    IniciarSesion(driver);

    driver.Navigate().GoToUrl("http://localhost:5062/Medicos/Create");

    RegistrarMedico(
        driver,
        "Laura Patricia Gómez Castillo",
        "Pediatría",
        "laura.gomez.castillo@opsaver.test",
        "8095550102");

    Thread.Sleep(1500);

    medicoId = ObtenerIdMedico(
        driver,
        "laura.gomez.castillo@opsaver.test");

    return medicoId > 0;
});


// ========================================
// MEDICO-02: REGISTRO CON CORREO INVÁLIDO
// ========================================

EjecutarPrueba("MEDICO-02", driver =>
{
    IniciarSesion(driver);

    driver.Navigate().GoToUrl("http://localhost:5062/Medicos/Create");

    RegistrarMedico(
        driver,
        "José Manuel Pérez Santana",
        "Neurología",
        "correo-invalido",
        "8095550103");

    Thread.Sleep(1000);

    return driver.Url.Contains("/Medicos/Create") &&
           driver.PageSource.Contains(
               "correo",
               StringComparison.OrdinalIgnoreCase);
});


// ========================================
// MEDICO-03: LÍMITE DE 150 CARACTERES
// ========================================

EjecutarPrueba("MEDICO-03", driver =>
{
    IniciarSesion(driver);

    driver.Navigate().GoToUrl("http://localhost:5062/Medicos/Create");

    Thread.Sleep(1000);

    var campoNombre = driver.FindElement(By.Id("NombreCompleto"));

    string? limite = campoNombre.GetAttribute("maxlength");

    if (limite != "150")
        return false;

    string baseNombre = "María Fernanda Rodríguez Gómez Castillo ";

    string nombreLimite = string.Concat(
        Enumerable.Repeat(baseNombre, 4)
    );

    nombreLimite = nombreLimite[..150];

    campoNombre.SendKeys(nombreLimite);

    bool acepta150 = campoNombre.GetAttribute("value")?.Length == 150;

    campoNombre.SendKeys("X");

    bool bloquea151 = campoNombre.GetAttribute("value")?.Length == 150;

    return acepta150 && bloquea151;
});


// ========================================
// MEDICO-04: CONSULTA EXITOSA
// ========================================

EjecutarPrueba("MEDICO-04", driver =>
{
    IniciarSesion(driver);

    if (medicoId <= 0)
        return false;

    driver.Navigate().GoToUrl(
        $"http://localhost:5062/Medicos/Details/{medicoId}");

    Thread.Sleep(1000);

    return driver.PageSource.Contains(
        "laura.gomez.castillo@opsaver.test");
});


// ========================================
// MEDICO-05: CONSULTA DE REGISTRO INEXISTENTE
// ========================================

EjecutarPrueba("MEDICO-05", driver =>
{
    IniciarSesion(driver);

    driver.Navigate().GoToUrl(
        "http://localhost:5062/Medicos/Details/999999");

    Thread.Sleep(1000);

    var respuesta = ((IJavaScriptExecutor)driver)
        .ExecuteScript("return document.readyState;");

    return driver.Url.Contains("/Medicos/Details/999999") &&
           respuesta?.ToString() == "complete" &&
           driver.PageSource.Contains("404");
});

// ========================================
// MEDICO-06: EDICIÓN EXITOSA
// ========================================

EjecutarPrueba("MEDICO-06", driver =>
{
    IniciarSesion(driver);

    if (medicoId <= 0)
        return false;

    driver.Navigate().GoToUrl(
        $"http://localhost:5062/Medicos/Edit/{medicoId}");

    var nombre = driver.FindElement(By.Id("NombreCompleto"));
    nombre.Clear();
    nombre.SendKeys("Laura Patricia Gómez Castillo");

    var especialidad = driver.FindElement(By.Id("Especialidad"));
    especialidad.Clear();
    especialidad.SendKeys("Medicina Pediátrica");

    driver.FindElement(By.CssSelector("input[type='submit']")).Click();

    Thread.Sleep(1500);

    driver.Navigate().GoToUrl(
        $"http://localhost:5062/Medicos/Details/{medicoId}");

    Thread.Sleep(1000);

    return driver.PageSource.Contains("Medicina Pediátrica");
});


// ========================================
// MEDICO-07: EDICIÓN CON CORREO INVÁLIDO
// ========================================

EjecutarPrueba("MEDICO-07", driver =>
{
    IniciarSesion(driver);

    if (medicoId <= 0)
        return false;

    driver.Navigate().GoToUrl(
        $"http://localhost:5062/Medicos/Edit/{medicoId}");

    var email = driver.FindElement(By.Id("Correo"));
    email.Clear();
    email.SendKeys("correo-invalido");

    driver.FindElement(By.CssSelector("input[type='submit']")).Click();

    Thread.Sleep(1000);

    return driver.Url.Contains("/Medicos/Edit");
});


// ========================================
// MEDICO-08: ELIMINACIÓN EXITOSA
// ========================================

EjecutarPrueba("MEDICO-08", driver =>
{
    IniciarSesion(driver);

    if (medicoId <= 0)
        throw new Exception("No se obtuvo el ID del médico.");

    driver.Navigate().GoToUrl(
        $"http://localhost:5062/Medicos/Delete/{medicoId}");

    Thread.Sleep(1000);

    driver.FindElement(
        By.CssSelector("form input[type='submit']")).Click();

    Thread.Sleep(1500);

    driver.Navigate().GoToUrl("http://localhost:5062/Medicos");

    Thread.Sleep(1000);

    bool sigueExistiendo = driver.PageSource.Contains(
        "laura.gomez.castillo@opsaver.test");

    return !sigueExistiendo;
});

// ========================================
// MEDICO-09: CANCELACIÓN DE ELIMINACIÓN
// ========================================

EjecutarPrueba("MEDICO-09", driver =>
{
    IniciarSesion(driver);

    driver.Navigate().GoToUrl(
        "http://localhost:5062/Medicos/Create");

    Thread.Sleep(1000);

    driver.FindElement(By.Id("NombreCompleto"))
        .SendKeys("Andrés Rafael Martínez López");

    driver.FindElement(By.Id("Especialidad"))
        .SendKeys("Ortopedia");

    driver.FindElement(By.Id("Correo"))
        .SendKeys("andres.martinez.lopez@opsaver.test");

    driver.FindElement(By.Id("Telefono"))
        .SendKeys("8095550105");

    driver.FindElement(
        By.CssSelector("input[type='submit']")).Click();

    Thread.Sleep(1500);

    var enlaceEliminar = driver.FindElement(
        By.XPath("//tr[.//td[contains(., 'andres.martinez.lopez@opsaver.test')]]//a[contains(@href, '/Medicos/Delete/')]"));

    string urlEliminar = enlaceEliminar.GetAttribute("href")!;

    driver.Navigate().GoToUrl(urlEliminar);

    Thread.Sleep(1000);

    driver.FindElement(By.LinkText("Cancelar")).Click();

    Thread.Sleep(1000);

    bool sigueExistiendo = driver.PageSource.Contains(
        "andres.martinez.lopez@opsaver.test");

    return sigueExistiendo;
});

// ========================================
// MEDICO-10: CONSULTA CON ID MÍNIMO
// ========================================

EjecutarPrueba("MEDICO-10", driver =>
{
    IniciarSesion(driver);

    driver.Navigate().GoToUrl(
        "http://localhost:5062/Medicos/Details/0");

    Thread.Sleep(1000);

    return driver.PageSource.Contains("404");
});

// ========================================
// RESUMEN Y REPORTE
// ========================================

int aprobadas = resultados.Count(r => r.Aprobada);
int fallidas = resultados.Count(r => !r.Aprobada);

Console.WriteLine("\n================================");
Console.WriteLine("       RESUMEN DE PRUEBAS");
Console.WriteLine("================================");

Console.WriteLine($"Total: {resultados.Count}");
Console.WriteLine($"Aprobadas: {aprobadas}");
Console.WriteLine($"Fallidas: {fallidas}");

GenerarReporte();

Console.WriteLine("\nReporte HTML: " +
    Path.Combine(carpetaEvidencias, "ReporteSelenium.html"));

Console.WriteLine("\nPresiona ENTER para cerrar.");
Console.ReadLine();


// ========================================
// FUNCIONES AUXILIARES
// ========================================

void EjecutarPrueba(string id, Func<IWebDriver, bool> prueba)
{
    using var driver = new EdgeDriver();

    bool aprobada = false;
    string detalle = "";

    try
    {
        driver.Manage().Window.Maximize();

        aprobada = prueba(driver);

        detalle = aprobada
            ? "Comportamiento esperado."
            : "No se cumplió el comportamiento esperado.";
    }
    catch (Exception ex)
    {
        detalle = ex.Message;
    }

    try
    {
        string archivo = Path.Combine(
            carpetaEvidencias, $"{id}.png");

        driver.GetScreenshot().SaveAsFile(archivo);
    }
    catch (Exception ex)
    {
        detalle += $" No se pudo guardar la captura: {ex.Message}";
        Console.WriteLine($"ERROR CAPTURA {id}: {ex.Message}");
    }

    resultados.Add((id, aprobada, detalle));

    Console.WriteLine(
        $"{id}: {(aprobada ? "APROBADA" : "FALLIDA")}");
}


void IniciarSesion(IWebDriver driver)
{
    driver.Navigate().GoToUrl("http://localhost:5062/Account/Login");

    driver.FindElement(By.Id("email")).SendKeys(correo);
    driver.FindElement(By.Id("password")).SendKeys(contraseña);
    driver.FindElement(By.Id("loginButton")).Click();

    Thread.Sleep(1500);

    if (driver.Url.Contains("/Account/Login",
        StringComparison.OrdinalIgnoreCase))
    {
        throw new Exception("No se pudo iniciar sesión.");
    }
}


void RegistrarMedico(
    IWebDriver driver,
    string nombre,
    string especialidad,
    string email,
    string telefono)
{
    driver.FindElement(By.Id("NombreCompleto")).SendKeys(nombre);
    driver.FindElement(By.Id("Especialidad")).SendKeys(especialidad);
    driver.FindElement(By.Id("Correo")).SendKeys(email);
    driver.FindElement(By.Id("Telefono")).SendKeys(telefono);

    driver.FindElement(By.CssSelector("input[type='submit']")).Click();
}


int ObtenerIdMedico(IWebDriver driver, string email)
{
    var enlace = driver.FindElement(By.XPath(
        $"//tr[.//td[contains(.,'{email}')]]" +
        "//a[contains(@href,'/Medicos/Details/')]"));

    string href = enlace.GetAttribute("href") ?? "";

    string[] partes = href.TrimEnd('/').Split('/');

    return int.TryParse(partes.Last(), out int id) ? id : 0;
}


void GenerarReporte()
{
    var descripciones = new Dictionary<string, string>
    {
        ["LOGIN-01"] = "Verifica que el usuario pueda iniciar sesión con credenciales válidas.",
        ["LOGIN-02"] = "Verifica que el sistema rechace el inicio de sesión con una contraseña incorrecta.",
        ["LOGIN-03"] = "Verifica que el formulario impida el envío cuando los campos obligatorios están vacíos.",

        ["MEDICO-01"] = "Verifica que se pueda registrar un médico con información válida.",
        ["MEDICO-02"] = "Verifica que el sistema rechace un correo electrónico con formato inválido.",
        ["MEDICO-03"] = "Verifica el límite máximo de 150 caracteres permitido para el nombre del médico.",
        ["MEDICO-04"] = "Verifica que se pueda consultar correctamente un médico registrado.",
        ["MEDICO-05"] = "Verifica que el sistema devuelva HTTP 404 al consultar un médico inexistente.",
        ["MEDICO-06"] = "Verifica que se puedan actualizar los datos de un médico registrado.",
        ["MEDICO-07"] = "Verifica que el sistema rechace un correo electrónico inválido durante la edición.",
        ["MEDICO-08"] = "Verifica que el médico eliminado deje de aparecer en el listado.",
        ["MEDICO-09"] = "Verifica que al cancelar la eliminación, el médico permanezca en el listado.",
        ["MEDICO-10"] = "Verifica el comportamiento del sistema al consultar un médico utilizando el identificador mínimo (0)."
    };

    var html = new StringBuilder();

    html.AppendLine("<!DOCTYPE html>");
    html.AppendLine("<html lang='es'><head><meta charset='UTF-8'>");
    html.AppendLine("<title>Reporte Selenium - OPSAVER</title>");
    html.AppendLine("<style>");
    html.AppendLine("body{font-family:Arial,sans-serif;margin:30px;color:#333;}");
    html.AppendLine("h1{color:#222;}");
    html.AppendLine("table{border-collapse:collapse;width:100%;margin-top:20px;}");
    html.AppendLine("th,td{border:1px solid #ccc;padding:10px;text-align:left;}");
    html.AppendLine("th{background:#eee;}");
    html.AppendLine(".ok{color:green;font-weight:bold;}");
    html.AppendLine(".fail{color:red;font-weight:bold;}");
    html.AppendLine("</style></head><body>");

    html.AppendLine("<h1>OPSAVER - Reporte de pruebas Selenium</h1>");

    html.AppendLine($"<p><strong>Fecha:</strong> {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>");
    html.AppendLine($"<p><strong>Total de pruebas:</strong> {resultados.Count}</p>");
    html.AppendLine($"<p><strong>Aprobadas:</strong> {resultados.Count(r => r.Aprobada)}</p>");
    html.AppendLine($"<p><strong>Fallidas:</strong> {resultados.Count(r => !r.Aprobada)}</p>");

    html.AppendLine("<table>");
    html.AppendLine("<tr><th>Prueba</th><th>Resultado</th><th>Detalle</th></tr>");

    foreach (var resultado in resultados)
    {
        string clase = resultado.Aprobada ? "ok" : "fail";
        string estado = resultado.Aprobada ? "APROBADA" : "FALLIDA";

        string detalle;

        if (resultado.Aprobada &&
            descripciones.TryGetValue(resultado.Id, out string? descripcion))
        {
            detalle = descripcion;
        }
        else
        {
            detalle = resultado.Detalle;
        }

        html.AppendLine(
            $"<tr><td>{System.Net.WebUtility.HtmlEncode(resultado.Id)}</td>" +
            $"<td class='{clase}'>{estado}</td>" +
            $"<td>{System.Net.WebUtility.HtmlEncode(detalle)}</td></tr>");
    }

    html.AppendLine("</table>");
    html.AppendLine("</body></html>");

    File.WriteAllText(
        Path.Combine(carpetaEvidencias, "ReporteSelenium.html"),
        html.ToString(),
        Encoding.UTF8);
}


static string LeerContraseña()
{
    string contraseña = "";
    ConsoleKeyInfo tecla;

    do
    {
        tecla = Console.ReadKey(true);

        if (tecla.Key == ConsoleKey.Backspace &&
            contraseña.Length > 0)
        {
            contraseña = contraseña[..^1];
        }
        else if (!char.IsControl(tecla.KeyChar))
        {
            contraseña += tecla.KeyChar;
        }

    } while (tecla.Key != ConsoleKey.Enter);

    Console.WriteLine();
    return contraseña;
}
