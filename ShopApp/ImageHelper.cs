using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace ShopApp
{
    public class ImageHelper : IValueConverter
    {
        // Загрузка изображения
        public static BitmapImage? Load(string? path)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(path))
                {
                    return null;
                }

                // Получение полного пути
                if (!path.StartsWith("pack://") &&
                    !Path.IsPathRooted(path))
                {
                    path = Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        path);
                }

                // Создание изображения
                BitmapImage image = new BitmapImage();

                image.BeginInit();

                image.CacheOption =
                    BitmapCacheOption.OnLoad;

                image.UriSource =
                    new Uri(path, UriKind.Absolute);

                image.EndInit();

                image.Freeze();

                return image;
            }
            catch
            {
                return null;
            }
        }

        // Преобразование изображения
        public object Convert(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture)
        {
            return Load(value as string)!;
        }

        public object ConvertBack(
            object value,
            Type targetType,
            object parameter,
            CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}