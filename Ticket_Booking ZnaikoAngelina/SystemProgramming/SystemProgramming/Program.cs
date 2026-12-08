
using System;
using System.IO;
using System.IO.Pipes;
using System.Threading;
using MyLibrary;

class Program
{
    static int counter = 0;
    static object locker = new object();

    static void Main()
    {
        Console.WriteLine("=== СИСТЕМНОЕ ПРОГРАММИРОВАНИЕ ===");
        Console.WriteLine();
        Console.WriteLine("5. Работа с DLL-библиотекой");

        Console.WriteLine(Calculator.GetMessage());

        int result = Calculator.Add(10, 20);

        Console.WriteLine("Результат сложения 10 + 20 = " + result);
        Console.WriteLine();

       
        Console.WriteLine("1. Создание потоков");

        Thread thread1 = new Thread(Work);
        Thread thread2 = new Thread(Work);

        thread1.Start();
        thread2.Start();

        thread1.Join();
        thread2.Join();

        Console.WriteLine("Потоки завершили работу.");
        Console.WriteLine();

        Console.WriteLine("2. Синхронизация потоков");
        Console.WriteLine("Итоговый счетчик: " + counter);
        Console.WriteLine();

     
        Console.WriteLine("3. Использование пула потоков");

        ThreadPool.QueueUserWorkItem(PrintMessage);
        ThreadPool.QueueUserWorkItem(PrintMessage);

        Thread.Sleep(500);
        Console.WriteLine();

       
        Console.WriteLine("4. Обмен данными между процессами");
        Console.WriteLine("1 - Сервер");
        Console.WriteLine("2 - Клиент");
        Console.Write("Выберите режим: ");

        string choice = Console.ReadLine();

        if (choice == "1")
        {
            StartServer();
        }
        else if (choice == "2")
        {
            StartClient();
        }
        else
        {
            Console.WriteLine("Неверный выбор.");
        }

        Console.WriteLine();
        Console.WriteLine("Нажмите Enter для выхода.");
        Console.ReadLine();
    }

  
    static void Work()
    {
        for (int i = 0; i < 5; i++)
        {
            lock (locker)
            {
                counter++;

                Console.WriteLine(
                    "Поток " +
                    Thread.CurrentThread.ManagedThreadId +
                    ": счетчик = " + counter);
            }
        }
    }

  
    static void PrintMessage(object state)
    {
        Console.WriteLine(
            "Задача выполнена в потоке " +
            Thread.CurrentThread.ManagedThreadId);
    }

    
    static void StartServer()
    {
        using (NamedPipeServerStream server =
            new NamedPipeServerStream("TicketPipe"))
        {
            Console.WriteLine("Сервер ожидает подключения...");

            server.WaitForConnection();

            using (StreamReader reader = new StreamReader(server))
            using (StreamWriter writer = new StreamWriter(server))
            {
                writer.AutoFlush = true;

                string message = reader.ReadLine();

                Console.WriteLine("Получено сообщение: " + message);

                writer.WriteLine("Сообщение успешно получено!");
            }
        }
    }

    
    static void StartClient()
    {
        using (NamedPipeClientStream client =
            new NamedPipeClientStream(".", "TicketPipe"))
        {
            Console.WriteLine("Подключение к серверу...");

            client.Connect();

            using (StreamReader reader = new StreamReader(client))
            using (StreamWriter writer = new StreamWriter(client))
            {
                writer.AutoFlush = true;

                writer.WriteLine("Привет от клиента!");

                string response = reader.ReadLine();

                Console.WriteLine("Ответ сервера: " + response);
            }
        }
    }
}

