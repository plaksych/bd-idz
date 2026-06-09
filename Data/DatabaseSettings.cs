using System;
using System.IO;
using System.Windows;

namespace DatabaseIDZ.Data
{
    public static class DatabaseSettings
    {
        private static string _password = string.Empty;

        public static string Password
        {
            get
            {
                if (string.IsNullOrEmpty(_password))
                {
                    _password = LoadPassword();
                }
                return _password;
            }
        }

        public static string ConnectionString 
            => $"Host=localhost;Port=5432;Database=tech-service;Username=postgres;Password={Password};";

        private static string LoadPassword()
        {
            // Search for db_config.txt in the executable directory and its parent directories
            string currentDir = AppDomain.CurrentDomain.BaseDirectory;
            while (!string.IsNullOrEmpty(currentDir))
            {
                string configPath = Path.Combine(currentDir, "db_config.txt");
                if (File.Exists(configPath))
                {
                    try
                    {
                        return File.ReadAllText(configPath).Trim();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при чтении файла db_config.txt: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        break;
                    }
                }

                // Move one level up
                string parentDir = Directory.GetParent(currentDir)?.FullName;
                if (parentDir == currentDir) break;
                currentDir = parentDir;
            }

            // Configuration file not found
            string message = "Критическая ошибка: Файл конфигурации db_config.txt не найден!\n\n" +
                             "В целях безопасности пароль базы данных полностью удален из кода.\n" +
                             "Пожалуйста, создайте файл 'db_config.txt' в корне проекта " +
                             "(или в папке с .exe файлом) и запишите в него ваш пароль PostgreSQL.\n\n" +
                             "Приложение будет закрыто.";
            MessageBox.Show(message, "Конфигурация отсутствует", MessageBoxButton.OK, MessageBoxImage.Stop);
            
            Application.Current?.Shutdown();
            throw new FileNotFoundException("Файл конфигурации db_config.txt не найден.");
        }
    }
}
