using System.Net;
using System.Net.Sockets;
using System.Text;


TcpListener server = new TcpListener(IPAddress.Loopback, 5000);

server.Start();
Console.WriteLine("Server läuft, wartet auf Verbindung...");


void FtpServerStarten()
{
    TcpListener ftp = new TcpListener(IPAddress.Loopback, 5001);

    ftp.Start();
    Console.WriteLine("Server läuft, wartet auf Verbindung...");
    while (true)
    {
        try
        {
            TcpClient client = ftp.AcceptTcpClient();
            Console.WriteLine("Verbindung erhalten!");





            NetworkStream stream = client.GetStream();
            byte[] nachricht = Encoding.UTF8.GetBytes("Willkommen bei FTP!");
            stream.Write(nachricht, 0, nachricht.Length);

            byte[] buffer = new byte[1024];
            int anzahlBytes = stream.Read(buffer, 0, buffer.Length);
            string empfangenesPasswort = Encoding.UTF8.GetString(buffer, 0, anzahlBytes);
            Console.WriteLine("Passwort vom Client erhalten: " + empfangenesPasswort);
            IPEndPoint endpoint = (IPEndPoint)client.Client.RemoteEndPoint;
            File.AppendAllText("protokoll.txt", DateTime.Now + "," + endpoint.Address + "," + empfangenesPasswort + "\n");

        }

        catch
        {
            Console.WriteLine("Ein Problem mit der Verbindung!");
        }



    }
}
Task.Run(FtpServerStarten);

Dictionary<string, int> zeitZähler = new Dictionary<string, int>();
Dictionary<string, int> ipZähler = new Dictionary<string, int>();
Dictionary<string, int> passwortZähler = new Dictionary<string, int>();
Dictionary<string, List<string>> ipPasswörter = new Dictionary<string, List<string>>();

if (!File.Exists("protokoll.txt"))
{
    File.WriteAllText("protokoll.txt", "");
}


void Dateneinlesen()
{
    string[] zeilen = File.ReadAllLines("protokoll.txt");


    foreach (string zeile in zeilen)
    {
        string[] teile = zeile.Split(',');

        if (teile.Length >= 3)
        {

            if (zeitZähler.ContainsKey(teile[0]))
            {
                zeitZähler[teile[0]] = zeitZähler[teile[0]] + 1;
            }
            else
            {
                zeitZähler[teile[0]] = 1;
            }

            if (ipZähler.ContainsKey(teile[1]))
            {
                ipZähler[teile[1]] = ipZähler[teile[1]] + 1;
            }
            else
            {
                ipZähler[teile[1]] = 1;
            }
            if (passwortZähler.ContainsKey(teile[2]))
            {
                passwortZähler[teile[2]] = passwortZähler[teile[2]] + 1;
            }
            else
            {
                passwortZähler[teile[2]] = 1;
            }
            if (ipPasswörter.ContainsKey(teile[1]))
            {
                ipPasswörter[teile[1]].Add(teile[2]);
            }
            else
            {
                List<string> neueListe = new List<string>();
                neueListe.Add(teile[2]);
                ipPasswörter[teile[1]] = neueListe;
            }


        }
    }
}
Dateneinlesen();

string meistesPasswort = "";
int meisteAnzahl = 0;
string meisteIP = "";
int meisteipanzahl = 0;
string meistezeit = "";
int meistzeitanzahl = 0;

void Angreiferprofil()
{
    foreach (KeyValuePair<string, int> eintrag in ipZähler)
    {
        Console.WriteLine("===Angreifer-Profil===");
        Console.WriteLine("IP: " + eintrag.Key);
        Console.WriteLine("Anzahl der Verbindungsversuche: " + eintrag.Value);
        Console.WriteLine("Anzahl der verschiedenen Passwörter: " + ipPasswörter[eintrag.Key].Count);
        Console.WriteLine("Die Einzelnen Passwörter: " + string.Join(", ", ipPasswörter[eintrag.Key]));
        if (eintrag.Value > 5 || ipPasswörter[eintrag.Key].Count > 3)
        {
            Console.WriteLine("VERDÄCHTIG");
        }
        else
        {
            Console.WriteLine("unauffällig");
        }

    }
}
Angreiferprofil();


void AuswertungDurchführen()
{
    foreach (KeyValuePair<string, int> eintrag in zeitZähler)
    {
        Console.WriteLine("Zeit: " + eintrag.Key + " Häufigkeit:" + eintrag.Value);
    }




    foreach (KeyValuePair<string, int> eintrag in ipZähler)
    {
        Console.WriteLine("IP: " + eintrag.Key + " Häufigkeit:" + eintrag.Value);
    }
    foreach (KeyValuePair<string, int> eintrag in passwortZähler)
    {
        Console.WriteLine("Passwort: " + eintrag.Key + " Häufigkeit:" + eintrag.Value);
    }

    foreach (KeyValuePair<string, int> eintrag in passwortZähler)
    {
        if (eintrag.Value > meisteAnzahl)
        {
            meisteAnzahl = eintrag.Value;
            meistesPasswort = eintrag.Key;
        }
    }
    Console.WriteLine("Häufigstes Passwort: " + meistesPasswort + " (" + meisteAnzahl + "x)");

    foreach (KeyValuePair<string, int> eintrag in ipZähler)
    {
        if (eintrag.Value > meisteipanzahl)
        {
            meisteipanzahl = eintrag.Value;
            meisteIP = eintrag.Key;
        }
    }

    foreach (KeyValuePair<string, int> eintrag in zeitZähler)
    {
        if (eintrag.Value > meistzeitanzahl)
        {
            meistzeitanzahl = eintrag.Value;
            meistezeit = eintrag.Key;
        }
    }
}
AuswertungDurchführen();



void AlarmierungPrüfen()
{
    int alarmZähler = 0;
    foreach (KeyValuePair<string, int> eintrag in ipZähler)
    {
        if (eintrag.Value > 5)
        {
            Console.WriteLine("Häufigste IP: " + eintrag.Key + " (" + eintrag.Value + "x)");
            File.AppendAllText("alarme.txt", DateTime.Now + " ALARM: IP " + eintrag.Key + " (" + eintrag.Value + "x)\n");
            alarmZähler += 1;
        }
    }
    foreach (KeyValuePair<string, List<string>> eintrag in ipPasswörter)
    {
        if (eintrag.Value.Count > 3)
        {
            Console.WriteLine("⚠️ ALARM: IP " + eintrag.Key + " hat " + eintrag.Value.Count + " verschiedene Passwörter probiert");
            File.AppendAllText("alarme.txt", DateTime.Now + " ALARM: IP " + eintrag.Key + " (" + eintrag.Value.Count + " Passwörter)\n");
            alarmZähler += 1;
        }
    }

    Console.WriteLine("Abschlussbericht: " + alarmZähler + " Alarme ausgelöst.");
}
AlarmierungPrüfen();









HttpListener listener = new HttpListener();
listener.Prefixes.Add("http://localhost:5050/");
listener.Start();
Console.WriteLine("Server läuft auf http://localhost:5050/");



Console.WriteLine("Häufigste Zeit: " + meistezeit + " (" + meistzeitanzahl + "x)");
void DashboardServerStarten()
{
    while (true)
    {
        try
        {
            HttpListenerContext context = listener.GetContext();
            HttpListenerResponse response = context.Response;
            response.ContentType = "text/html; charset=utf-8";

            string html = "<html><head><meta charset='utf-8'><style>" +
                          "body { background-color: #1e1e1e; color: #e0e0e0; font-family: Arial, sans-serif; padding: 40px; }" +
                          "h1 { color: #ff4c4c; border-bottom: 2px solid #ff4c4c; padding-bottom: 10px; }" +
                          ".karte { background-color: #2b2b2b; border-radius: 8px; padding: 15px 20px; margin: 10px 0; box-shadow: 0 2px 5px rgba(0,0,0,0.5); }" +
                          ".label { color: #888; }" +
                          ".wert { color: #4cafef; font-weight: bold; }" +
                          "</style></head><body>" +
                          "<h1> Honeypot Dashboard</h1>" +
                          "<div class='karte'><span class='label'>Häufigstes Passwort:</span> <span class='wert'>" + meistesPasswort + " (" + meisteAnzahl + "x)</span></div>" +
                          "<div class='karte'><span class='label'>Häufigste IP:</span> <span class='wert'>" + meisteIP + " (" + meisteipanzahl + "x)</span></div>" +
                          "<div class='karte'><span class='label'>Häufigste Zeit:</span> <span class='wert'>" + meistezeit + " (" + meistzeitanzahl + "x)</span></div>" +
                          "</body></html>";

            byte[] buffer = Encoding.UTF8.GetBytes(html);
            response.ContentLength64 = buffer.Length;
            response.OutputStream.Write(buffer, 0, buffer.Length);
            response.OutputStream.Close();
        }
        catch
        {
            Console.WriteLine("Verbindungsproblem! Erneut versuchen");
        }
    }
}



Task.Run(DashboardServerStarten);

while (true)
{
    try
    {
        TcpClient client = server.AcceptTcpClient();
        Console.WriteLine("Verbindung erhalten!");
        Task.Run(() =>
        {




            NetworkStream stream = client.GetStream();
            byte[] nachricht = Encoding.UTF8.GetBytes("Willkommen! Bitte Passwort eingeben:");
            stream.Write(nachricht, 0, nachricht.Length);

            byte[] buffer = new byte[1024];
            int anzahlBytes = stream.Read(buffer, 0, buffer.Length);
            string empfangenesPasswort = Encoding.UTF8.GetString(buffer, 0, anzahlBytes);
           IPEndPoint endpoint = (IPEndPoint)client.Client.RemoteEndPoint;
            File.AppendAllText("protokoll.txt", DateTime.Now + "," + endpoint.Address + "," + empfangenesPasswort + "\n");
        });
    }

    catch
    {
        Console.WriteLine("Ein Problem mit der Verbindung!");
    }



}

