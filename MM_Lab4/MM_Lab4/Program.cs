namespace MonteCarloIntegration
{
    class Program
    {
        // ================ ПЕРВЫЙ ИНТЕГРАЛ: ∫_{-∞}^∞ 1/(x⁴ + 3x² + 17) dx ================
        // Точное значение:
        private const double ExactValue1 = 0.22720731;

        // Подынтегральная функция для первого интеграла
        private static double Integrand1(double x)
        {
            return 1.0 / (Math.Pow(x, 4) + 3 * Math.Pow(x, 2) + 17);
        }

        // ================ ВТОРОЙ ИНТЕГРАЛ: ∬_{|x|+|y|<3} (xy² + 1)sin(x) dx dy ================
        // Точное значение: 
        private const double ExactValue2 = 11.7071203;

        // Подынтегральная функция для второго интеграла
        private static double Integrand2(double x, double y)
        {
            return (x * y * y + 1) * Math.Sin(x);
        }

        // Площадь области |x| + |y| < 3 (ромб с диагоналями 6 и 6)
        private const double Area2 = 18.0;

        static void Main(string[] args)
        {
            Console.WriteLine("=== Вычисление интегралов методом Монте-Карло ===\n");

            // Обработка первого интеграла
            ProcessSingleIntegral();

            // Обработка второго интеграла
            ProcessDoubleIntegral();

            Console.WriteLine("\nАнализ завершен. Результаты сохранены в CSV-файлы.");
            Console.WriteLine("Для построения графиков используйте данные из файлов:");
            Console.WriteLine("- monte_carlo_results_1.csv (одномерный интеграл)");
            Console.WriteLine("- monte_carlo_results_2.csv (двумерный интеграл)");
        }

        /// <summary>
        /// Обработка одномерного несобственного интеграла ∫_{-∞}^∞ 1/(x⁴ + 3x² + 17) dx
        /// </summary>
        private static void ProcessSingleIntegral()
        {
            Console.WriteLine("=== Первый интеграл: ∫_{-∞}^∞ 1/(x⁴ + 3x² + 17) dx ===");
            Console.WriteLine($"Точное значение: {ExactValue1:F6}\n");
            Console.WriteLine("n\tПриближение\tПогрешность");

            const double A = 10.0; // Ограничение области интегрирования [-A, A]
            double intervalLength = 2 * A;
            List<(int n, double error)> results = new List<(int, double)>();
            int[] nValues = { 1000, 5000, 10000, 50000, 100000, 500000, 1000000 };

            Random random = new Random();

            foreach (int n in nValues)
            {
                double sum = 0;
                for (int i = 0; i < n; i++)
                {
                    double x = random.NextDouble() * intervalLength - A;
                    sum += Integrand1(x);
                }

                double estimate = intervalLength * (sum / n);
                double error = Math.Abs(estimate - ExactValue1);
                results.Add((n, error));

                Console.WriteLine($"{n}\t{estimate:F6}\t{error:E2}");
            }

            // Сохранение результатов в CSV
            SaveResultsToCsv("monte_carlo_results_1.csv", results);
        }

        /// <summary>
        /// Обработка двумерного интеграла ∬_{|x|+|y|<3} (xy² + 1)sin(x) dx dy
        /// </summary>
        private static void ProcessDoubleIntegral()
        {
            Console.WriteLine("\n=== Второй интеграл: ∬_{|x|+|y|<3} (xy² + 1)sin(x) dx dy ===");
            Console.WriteLine($"Точное значение: {ExactValue2:F6}");
            Console.WriteLine($"Площадь области интегрирования: {Area2:F1}\n");
            Console.WriteLine("n\tПриближение\tПогрешность");

            List<(int n, double error)> results = new List<(int, double)>();
            int[] nValues = { 1000, 5000, 10000, 50000, 100000, 500000, 1000000 };
            Random random = new Random();

            foreach (int n in nValues)
            {
                double sum = 0;
                int pointsInside = 0; // Счетчик точек внутри области

                while (pointsInside < n)
                {
                    // Генерация точки в квадрате [-3, 3] × [-3, 3]
                    double x = random.NextDouble() * 6 - 3;
                    double y = random.NextDouble() * 6 - 3;

                    // Проверка условия |x| + |y| < 3
                    if (Math.Abs(x) + Math.Abs(y) < 3)
                    {
                        sum += Integrand2(x, y);
                        pointsInside++;
                    }
                }

                // Вычисление интеграла: I = площадь * (сумма / n)
                double estimate = Area2 * (sum / n);
                double error = Math.Abs(estimate - ExactValue2);
                results.Add((n, error));

                Console.WriteLine($"{n}\t{estimate:F6}\t{error:E2}");
            }

            // Сохранение результатов в CSV
            SaveResultsToCsv("monte_carlo_results_2.csv", results);
        }

        /// <summary>
        /// Сохранение результатов в CSV-файл
        /// </summary>
        private static void SaveResultsToCsv(string filePath, List<(int n, double error)> results)
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.WriteLine("n,error");
                foreach (var (n, error) in results)
                {
                    writer.WriteLine($"{n},{error}");
                }
            }
        }
    }
}
